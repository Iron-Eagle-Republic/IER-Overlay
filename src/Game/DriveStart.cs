namespace IerOverlay.Game
{
    using System;

    using Sc.Game.Telemetry.V1;

    // How far the quantum drive is with getting ready for a jump, in percent.
    public sealed record DriveStart(Int32 Spool, Int32 Calibration)
    {
        public Boolean IsReady => this.Spool == 100 && this.Calibration == 100;

        // Null when nothing is going on. A drive that has spooled up stays at 100% in NAV mode, so that alone isn't shown.
        // It doesn't look for the "aligning" state or a destination, because the game sent neither (Origin m80, 2026-12-27).
        public static DriveStart Read(TelemetryStreamResponse frame)
        {
            if (PilotStats.Read(frame) == null
                || PanelContent.ControlledShip(frame)?.QuantumTravel is not { State: QuantumTravelState.Idle or QuantumTravelState.Aligning } drive)
            {
                return null;
            }

            var start = new DriveStart(Percent(drive.SpoolRatio), Percent(drive.CalibrationRatio));
            return start.Calibration > 0 || start.Spool is > 0 and < 100 ? start : null;
        }

        // Rounded down, so that 100% means done.
        private static Int32 Percent(Single ratio) => Single.IsFinite(ratio) ? (Int32)Math.Floor((Math.Clamp(ratio, 0, 1) * 100) + 0.001) : 0;
    }
}
