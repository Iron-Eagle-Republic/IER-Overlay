namespace IerOverlay.Game
{
    using System;

    using Sc.Game.Telemetry.V1;

    // How much of a quantum jump is done, from 0 to 1. The game only sends the time left, so the time since the start is measured here.
    // An overlay that starts during a jump counts from that moment.
    public sealed class TravelWatch
    {
        private TimeSpan? _start;
        private String _destination;
        private Double _done;

        // Null when the ship isn't in quantum travel.
        public Double? Read(TelemetryStreamResponse frame, TimeSpan now)
        {
            if (!PanelContent.IsQuantumView(frame))
            {
                this.Reset();
                return null;
            }

            // The name can be missing for a moment, so only another name means another jump.
            var travel = frame.Vehicle.State.QuantumTravel;
            var destination = travel.Destination?.DisplayName;
            if (!String.IsNullOrWhiteSpace(destination))
            {
                if (this._destination != null && this._destination != destination)
                {
                    this.Reset();
                }

                this._destination = destination;
            }

            // Without a usable time the line stays where it was.
            if (!travel.HasEtaSeconds || !Single.IsFinite(travel.EtaSeconds) || (this._start == null && travel.EtaSeconds <= 0))
            {
                return this._done;
            }

            this._start ??= now;
            var passed = (now - this._start.Value).TotalSeconds;
            var left = Math.Max((Double)travel.EtaSeconds, 0);
            this._done = left == 0 ? 1 : Math.Round(Math.Clamp(passed / (passed + left), 0, 1), 3);
            return this._done;
        }

        // Keeps the last value while the game sends nothing new.
        public Double? Hold() => this._start == null ? null : this._done;

        private void Reset() => (this._start, this._destination, this._done) = (null, null, 0);
    }
}
