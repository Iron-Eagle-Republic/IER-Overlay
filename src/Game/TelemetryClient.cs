namespace IerOverlay.Game
{
    using System;
    using System.Diagnostics;
    using System.Net.Http;
    using System.Threading;
    using System.Threading.Tasks;

    using Grpc.Core;
    using Grpc.Net.Client;

    using Sc.Game.Telemetry.V1;

    public enum LinkState
    {
        // The game isn't running.
        Offline,

        // The game is running, and no data has arrived yet.
        Connecting,

        // The game hasn't saved a telemetry passphrase.
        NoPassphrase,

        // The game refused the passphrase.
        Refused,

        // Connected, with fresh data.
        Live,

        // Connected, but the data has stopped changing.
        Stale,
    }

    public sealed class TelemetryOptions
    {
        public String Address { get; init; } = "http://127.0.0.1:2942";

        public TimeSpan StaleAfter { get; init; } = TimeSpan.FromSeconds(5);

        public TimeSpan FirstFrameTimeout { get; init; } = TimeSpan.FromSeconds(10);

        // How often to look for the game, or for a new passphrase.
        public TimeSpan PollInterval { get; init; } = TimeSpan.FromSeconds(3);

        public TimeSpan MinBackoff { get; init; } = TimeSpan.FromSeconds(1);

        public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromSeconds(10);
    }

    // Keeps one connection to the game's local telemetry service and holds the newest frame.
    // It only reads: this app has no code for sending game actions.
    public sealed class TelemetryClient : IDisposable
    {
        private const Int32 MaxMessageBytes = 1024 * 1024;
        private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);

        private readonly TelemetryOptions _options;
        private readonly Func<GameTarget> _locate;
        private readonly Action<String> _log;
        private readonly CancellationTokenSource _stop = new();
        private readonly SemaphoreSlim _wake = new(0, 1);

        private Task _task;
        private String _lastLogged;
        private volatile LinkState _linkState = LinkState.Offline;
        private volatile TelemetryStreamResponse _frame;
        private Int64 _freshAt;

        public TelemetryClient(TelemetryOptions options, Func<GameTarget> locate, Action<String> log)
        {
            this._options = options;
            this._locate = locate;
            this._log = log;
        }

        // Raised on a background thread after the connection changed, for example when the game starts or closes. Not for Stale, which is only a matter of time.
        public event Action LinkChanged;

        // The newest frame, or null when not connected. Frames are never changed after they're published.
        public TelemetryStreamResponse Frame => this._frame;

        public LinkState State
        {
            get
            {
                var state = this._linkState;
                return state == LinkState.Live && Stopwatch.GetElapsedTime(Interlocked.Read(ref this._freshAt)) >= this._options.StaleAfter
                    ? LinkState.Stale
                    : state;
            }
        }

        public void Start() => this._task ??= Task.Run(() => this.RunAsync(this._stop.Token));

        // Skips the current wait, and tries a refused passphrase once more.
        public void ReconnectNow()
        {
            try
            {
                this._wake.Release();
            }
            catch (SemaphoreFullException)
            {
                // A wake-up is already pending.
            }
        }

        public void Dispose()
        {
            this._stop.Cancel();
            try
            {
                this._task?.Wait(TimeSpan.FromSeconds(2));
            }
            catch (AggregateException)
            {
                // The task only ends by being cancelled.
            }
        }

        private async Task RunAsync(CancellationToken stop)
        {
            String refused = null;
            var attempt = 0;
            while (!stop.IsCancellationRequested)
            {
                var target = this.Locate();
                if (!target.IsRunning || target.Passphrase == null || target.Passphrase == refused)
                {
                    this.SetLink(!target.IsRunning ? LinkState.Offline
                        : target.Passphrase == null ? LinkState.NoPassphrase
                        : LinkState.Refused);
                    this.LogOnce($"State: {this._linkState}");
                    attempt = 0;

                    // A refused passphrase isn't retried by itself, because that only feeds the game's throttle.
                    var woken = await this.WaitAsync(this._options.PollInterval, stop).ConfigureAwait(false);
                    if (woken || this._linkState != LinkState.Refused)
                    {
                        refused = null;
                    }

                    continue;
                }

                this.SetLink(LinkState.Connecting);
                var started = Stopwatch.GetTimestamp();
                try
                {
                    await this.RunSessionAsync(target.Passphrase, stop).ConfigureAwait(false);
                    this.LogOnce("The game ended the telemetry stream");
                }
                catch (Exception) when (stop.IsCancellationRequested)
                {
                    return;
                }
                catch (RpcException ex) when (ex.StatusCode == StatusCode.Unauthenticated)
                {
                    refused = target.Passphrase;
                    continue;
                }
                catch (RpcException ex)
                {
                    this.LogOnce($"Telemetry call failed: {ex.StatusCode}");
                }
                catch (Exception ex)
                {
                    this.LogOnce($"Telemetry connection failed: {ex.GetType().Name}");
                }
                finally
                {
                    this.SetLink(LinkState.Connecting);
                    this._frame = null;
                }

                if (Stopwatch.GetElapsedTime(started) > this._options.MaxBackoff)
                {
                    attempt = 0;
                }

                if (await this.WaitAsync(this.Backoff(attempt++), stop).ConfigureAwait(false))
                {
                    attempt = 0;
                }
            }
        }

        private async Task RunSessionAsync(String passphrase, CancellationToken stop)
        {
            // No proxy: the passphrase must only go to this PC.
            using var channel = GrpcChannel.ForAddress(this._options.Address, new GrpcChannelOptions
            {
                HttpHandler = new SocketsHttpHandler { UseProxy = false, ConnectTimeout = ConnectTimeout },
                DisposeHttpClient = true,
                MaxReceiveMessageSize = MaxMessageBytes,
            });
            var client = new GameTelemetryService.GameTelemetryServiceClient(channel);
            var headers = new Metadata { { "authorization", $"Bearer {passphrase}" } };

            // A service that accepts the call but never sends anything is given up on, so that it can't block a reconnect.
            using var firstFrame = CancellationTokenSource.CreateLinkedTokenSource(stop);
            firstFrame.CancelAfter(this._options.FirstFrameTimeout);
            using var call = client.TelemetryStream(new TelemetryStreamRequest(), headers, cancellationToken: firstFrame.Token);

            UInt64? sequence = null;
            while (await call.ResponseStream.MoveNext(firstFrame.Token).ConfigureAwait(false))
            {
                var frame = call.ResponseStream.Current;
                this._frame = frame;
                if (sequence == null)
                {
                    firstFrame.CancelAfter(Timeout.InfiniteTimeSpan);
                }

                // The game repeats a sequence number when it sends the same frame again.
                if (frame.Header == null || frame.Header.Sequence != sequence)
                {
                    if (this._linkState != LinkState.Live)
                    {
                        this.LogOnce("Receiving telemetry");
                    }

                    sequence = frame.Header?.Sequence;
                    Interlocked.Exchange(ref this._freshAt, Stopwatch.GetTimestamp());
                    this.SetLink(LinkState.Live);
                }
            }
        }

        private void SetLink(LinkState state)
        {
            if (state != this._linkState)
            {
                this._linkState = state;
                this.LinkChanged?.Invoke();
            }
        }

        private GameTarget Locate()
        {
            try
            {
                return this._locate();
            }
            catch (Exception ex)
            {
                this.LogOnce($"Looking for the game failed: {ex.GetType().Name}");
                return GameTarget.NotRunning;
            }
        }

        // Doubles from MinBackoff up to MaxBackoff.
        private TimeSpan Backoff(Int32 attempt)
        {
            var delay = this._options.MinBackoff * Math.Pow(2, Math.Min(attempt, 10));
            return delay < this._options.MaxBackoff ? delay : this._options.MaxBackoff;
        }

        // Returns true when ReconnectNow ended the wait.
        private Task<Boolean> WaitAsync(TimeSpan delay, CancellationToken stop) => this._wake.WaitAsync(delay, stop);

        // Retries repeat the same message, so each one is logged only when it changes.
        private void LogOnce(String message)
        {
            if (message != this._lastLogged)
            {
                this._lastLogged = message;
                this._log(message);
            }
        }
    }
}
