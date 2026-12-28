namespace IerOverlay.Game
{
    using System;

    using Sc.Game.Telemetry.V1;

    // Asks for a double pulse every two seconds while the ship is slow and close to the ground with its landing gear up.
    public sealed class GearWatch
    {
        // In metres above the ground, and metres a second.
        private const Single LowBelow = 30;
        private const Single SlowBelow = 50;
        private const Single ClimbFrom = 0.5f;

        // After the gear went up, so that a takeoff doesn't flash.
        private static readonly TimeSpan Grace = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);

        private TimeSpan? _up;
        private TimeSpan? _first;
        private Boolean _second;

        // "now" is the time on any clock that only runs forward.
        public Hit Read(TelemetryStreamResponse frame, TimeSpan now)
        {
            // Gear that is on its way down counts as down: the pilot has already thought of it.
            var flight = PilotStats.Read(frame) == null || PanelContent.ControlledShip(frame) is not { Type: VehicleType.Spaceship } ship ? null : ship.Flight;
            if (flight?.State is not { HasGear: true, Gear: VehicleComponentDeploymentState.Retracted, IsLanded: false })
            {
                this._up = null;
                return default;
            }

            this._up ??= now;
            if (now - this._up < Grace || !IsLanding(flight.Instruments))
            {
                return default;
            }

            if (this._first == null || now - this._first >= Interval)
            {
                (this._first, this._second) = (now, false);
                return Hit.OnGear;
            }

            if (!this._second && now - this._first >= FlashPulse.Length)
            {
                this._second = true;
                return Hit.OnGear;
            }

            return default;
        }

        // A height of 0 means that there's no ground below: a ship that stands on the ground still reports a few metres.
        private static Boolean IsLanding(VehicleFlightInstruments flight) =>
            flight is { RadarAltitude: > 0 and < LowBelow, Speed: < SlowBelow, VerticalSpeedIndicator: < ClimbFrom };
    }
}
