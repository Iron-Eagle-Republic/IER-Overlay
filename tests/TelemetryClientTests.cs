using System.Collections.Concurrent;
using System.IO;
using System.Net;

using Grpc.Core;

using IerOverlay.Game;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Sc.Game.Telemetry.V1;

using Xunit;

// A fake game that follows the rules in api.proto.
public sealed class FakeGame : GameTelemetryService.GameTelemetryServiceBase, IAsyncDisposable
{
    private WebApplication _app;
    private CancellationTokenSource _drop = new();

    public volatile string Passphrase = "right words";
    public volatile bool Sending = true;
    public volatile bool NewSequence = true;
    public int Calls;
    public int Rejected;
    public int OtherCalls;
    public int Streams;

    public string Address { get; private set; } = "";

    public static async Task<FakeGame> StartAsync(int port = 0)
    {
        var game = new FakeGame();
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.Services.AddGrpc();
        builder.Services.AddSingleton(game);
        builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, port, l => l.Protocols = HttpProtocols.Http2));
        game._app = builder.Build();
        game._app.MapGrpcService<FakeGame>();
        await game._app.StartAsync();
        game.Address = game._app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>().Addresses.First();
        return game;
    }

    public void DropStreams() => Interlocked.Exchange(ref this._drop, new CancellationTokenSource()).Cancel();

    private void Check(ServerCallContext context)
    {
        Interlocked.Increment(ref this.Calls);
        if (context.RequestHeaders.GetValue("authorization") != $"Bearer {this.Passphrase}")
        {
            Interlocked.Increment(ref this.Rejected);
            throw new RpcException(new Status(StatusCode.Unauthenticated, "bad passphrase"));
        }
    }

    public override Task<ListTriggerableActionsResponse> ListTriggerableActions(ListTriggerableActionsRequest request, ServerCallContext context)
    {
        Interlocked.Increment(ref this.OtherCalls);
        return Task.FromResult(new ListTriggerableActionsResponse());
    }

    public override Task<TriggerGameActionResponse> TriggerGameAction(TriggerGameActionRequest request, ServerCallContext context)
    {
        Interlocked.Increment(ref this.OtherCalls);
        return Task.FromResult(new TriggerGameActionResponse());
    }

    public override async Task TelemetryStream(TelemetryStreamRequest request, IServerStreamWriter<TelemetryStreamResponse> responseStream, ServerCallContext context)
    {
        this.Check(context);
        Interlocked.Increment(ref this.Streams);
        var drop = this._drop.Token;
        ulong sequence = 1;
        while (!drop.IsCancellationRequested && !context.CancellationToken.IsCancellationRequested)
        {
            if (this.Sending)
            {
                await responseStream.WriteAsync(new TelemetryStreamResponse
                {
                    Header = new FrameHeader { Sequence = this.NewSequence ? ++sequence : sequence },
                    Vehicle = new VehicleFrame { State = new VehicleState { Flight = new VehicleFlight { Instruments = new VehicleFlightInstruments { Speed = 123.5f } } } },
                });
            }

            await Task.Delay(20);
        }
    }

    public async ValueTask DisposeAsync()
    {
        this.DropStreams();
        await this._app.StopAsync();
        await this._app.DisposeAsync();
    }
}

public class TelemetryClientTests
{
    private readonly ConcurrentQueue<string> _log = new();
    private readonly object _gate = new();
    private GameTarget _target = new(true, "right words");

    private GameTarget Target
    {
        get { lock (this._gate) { return this._target; } }
        set { lock (this._gate) { this._target = value; } }
    }

    private TelemetryClient Start(string address)
    {
        var client = new TelemetryClient(
            new TelemetryOptions
            {
                Address = address,
                StaleAfter = TimeSpan.FromMilliseconds(400),
                PollInterval = TimeSpan.FromMilliseconds(50),
                FirstFrameTimeout = TimeSpan.FromSeconds(1),
                MinBackoff = TimeSpan.FromMilliseconds(50),
                MaxBackoff = TimeSpan.FromMilliseconds(200),
            },
            () => this.Target,
            this._log.Enqueue);
        client.Start();
        return client;
    }

    [Fact]
    public async Task Gives_up_on_a_silent_service_and_tries_again()
    {
        await using var game = await FakeGame.StartAsync();
        game.Sending = false;
        using var client = this.Start(game.Address);
        await Until(() => game.Streams >= 2, "a second try");
        Assert.Equal(LinkState.Connecting, client.State);
        game.Sending = true;
        await Until(() => client.State == LinkState.Live, "live");

        // The time limit is only for the first frame.
        var streams = game.Streams;
        await Task.Delay(1500);
        Assert.Equal(LinkState.Live, client.State);
        Assert.Equal(streams, game.Streams);
    }

    private static async Task Until(Func<bool> condition, string what)
    {
        for (var i = 0; i < 1000; i++)
        {
            if (condition())
            {
                return;
            }

            await Task.Delay(10);
        }

        Assert.Fail($"Timed out waiting for: {what}");
    }

    [Fact]
    public async Task Connects_publishes_frames_and_only_reads()
    {
        await using var game = await FakeGame.StartAsync();
        using var client = this.Start(game.Address);
        await Until(() => client.State == LinkState.Live, "live");
        Assert.Equal(123.5f, client.Frame.Vehicle.State.Flight.Instruments.Speed);
        Assert.Equal(0, game.OtherCalls);
    }

    [Fact]
    public async Task Stays_offline_without_dialling_while_the_game_is_closed()
    {
        await using var game = await FakeGame.StartAsync();
        this.Target = GameTarget.NotRunning;
        using var client = this.Start(game.Address);
        await Task.Delay(300);
        Assert.Equal(LinkState.Offline, client.State);
        Assert.Equal(0, game.Calls);

        this.Target = new GameTarget(true, "right words");
        await Until(() => client.State == LinkState.Live, "live after launch");
    }

    // The overlay sleeps while the game is closed, and only wakes because of this event.
    [Fact]
    public async Task Tells_when_the_game_starts_and_closes_and_is_quiet_in_between()
    {
        var game = await FakeGame.StartAsync();
        this.Target = GameTarget.NotRunning;
        using var client = new TelemetryClient(
            new TelemetryOptions { Address = game.Address, PollInterval = TimeSpan.FromMilliseconds(50), MinBackoff = TimeSpan.FromMilliseconds(50), MaxBackoff = TimeSpan.FromMilliseconds(200) },
            () => this.Target,
            this._log.Enqueue);
        var seen = new ConcurrentQueue<LinkState>();
        client.LinkChanged += () => seen.Enqueue(client.State);
        client.Start();
        await Task.Delay(300);
        Assert.Empty(seen);

        this.Target = new GameTarget(true, "right words");
        await Until(() => seen.Contains(LinkState.Live), "live");
        await Task.Delay(300);
        Assert.Equal(new[] { LinkState.Connecting, LinkState.Live }, seen);

        this.Target = GameTarget.NotRunning;
        await game.DisposeAsync();
        await Until(() => seen.LastOrDefault() == LinkState.Offline, "offline");
        Assert.Null(client.Frame);
        await Task.Delay(300);
        Assert.Equal(new[] { LinkState.Connecting, LinkState.Live, LinkState.Connecting, LinkState.Offline }, seen);
    }

    [Fact]
    public async Task Reports_a_missing_passphrase()
    {
        this.Target = new GameTarget(true, null);
        using var client = this.Start("http://127.0.0.1:1");
        await Until(() => client.State == LinkState.NoPassphrase, "no passphrase");
    }

    [Fact]
    public async Task Tries_a_refused_passphrase_once_then_recovers_with_a_new_one()
    {
        await using var game = await FakeGame.StartAsync();
        this.Target = new GameTarget(true, "wrong words");
        using var client = this.Start(game.Address);
        await Until(() => client.State == LinkState.Refused, "refused");
        await Task.Delay(400);
        Assert.Equal(1, game.Rejected);

        client.ReconnectNow();
        await Until(() => game.Rejected == 2, "one more try after a press");
        await Task.Delay(300);
        Assert.Equal(2, game.Rejected);

        this.Target = new GameTarget(true, "right words");
        await Until(() => client.State == LinkState.Live, "live with the new passphrase");
        Assert.DoesNotContain(this._log, l => l.Contains("words"));
    }

    [Fact]
    public async Task Goes_stale_when_data_stops_and_recovers()
    {
        await using var game = await FakeGame.StartAsync();
        using var client = this.Start(game.Address);
        await Until(() => client.State == LinkState.Live, "live");
        game.Sending = false;
        await Until(() => client.State == LinkState.Stale, "stale");
        Assert.NotNull(client.Frame);
        game.Sending = true;
        await Until(() => client.State == LinkState.Live, "live again");
    }

    [Fact]
    public async Task Goes_stale_when_the_game_repeats_the_same_frame()
    {
        await using var game = await FakeGame.StartAsync();
        using var client = this.Start(game.Address);
        await Until(() => client.State == LinkState.Live, "live");
        game.NewSequence = false;
        await Until(() => client.State == LinkState.Stale, "stale");
    }

    [Fact]
    public async Task Reconnects_after_a_dropped_stream_and_a_game_restart()
    {
        var game = await FakeGame.StartAsync();
        using var client = this.Start(game.Address);
        await Until(() => client.State == LinkState.Live, "live");
        game.DropStreams();
        await Until(() => game.Streams == 2 && client.State == LinkState.Live, "live after a drop");

        var port = new Uri(game.Address).Port;
        await game.DisposeAsync();
        await Until(() => client.State == LinkState.Connecting && client.Frame == null, "connecting");

        await using var restarted = await FakeGame.StartAsync(port);
        await Until(() => client.State == LinkState.Live, "live after a restart");
    }

    [Fact]
    public async Task Dispose_ends_the_connection_quickly()
    {
        await using var game = await FakeGame.StartAsync();
        var client = this.Start(game.Address);
        await Until(() => client.State == LinkState.Live, "live");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        client.Dispose();
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(1.5), $"took {watch.Elapsed}");
    }
}

public sealed class GameLocatorTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("ier-locator-").FullName;

    public void Dispose() => Directory.Delete(this._root, true);

    private void Profile(string client, string xml, int ageMinutes)
    {
        var folder = Directory.CreateDirectory(Path.Combine(this._root, "USER", "Client", client, "Profiles", "default")).FullName;
        var file = Path.Combine(folder, "attributes.xml");
        File.WriteAllText(file, xml);
        File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-ageMinutes));
    }

    private static string Attr(string value) =>
        $"<Attributes><Attr name=\"Other\" value=\"x\"/><Attr name=\"GameTelemetryPassphrase\" value=\"{value}\"/></Attributes>";

    [Fact]
    public void Reads_the_newest_profile_and_decodes_xml()
    {
        this.Profile("0", Attr("old"), 10);
        this.Profile("1", Attr(" pilot&amp;eagle "), 1);
        Assert.Equal("pilot&eagle", GameLocator.FindPassphrase(this._root));
    }

    [Theory]
    [InlineData("")]
    [InlineData("pilot-é")]
    public void Skips_unusable_passphrases(string value)
    {
        this.Profile("0", Attr("older but usable"), 10);
        this.Profile("1", Attr(value), 1);
        Assert.Equal("older but usable", GameLocator.FindPassphrase(this._root));
    }

    [Fact]
    public void Broken_or_missing_profiles_give_nothing()
    {
        Assert.Null(GameLocator.FindPassphrase(this._root));
        this.Profile("0", "<Attributes><Attr name=\"Game", 1);
        Assert.Null(GameLocator.FindPassphrase(this._root));
    }

    [Fact]
    public void A_target_never_prints_its_passphrase() =>
        Assert.DoesNotContain("secret", new GameTarget(true, "secret").ToString());
}
