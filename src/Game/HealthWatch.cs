namespace IerOverlay.Game
{
    using System;
    using System.Linq;

    using Sc.Game.Telemetry.V1;

    // Asks for a calm, repeated pulse while the pilot's health is low.
    public sealed class HealthWatch
    {
        // Slower than for hits, because this can go on for minutes.
        public static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);

        private TimeSpan? _last;

        // Below is a percentage, compared with the number on the panel. "now" is the time on any clock that only runs forward.
        public Hit Read(TelemetryStreamResponse frame, Int32 below, TimeSpan now)
        {
            if (!IsLow(frame, below) || now - this._last < Interval)
            {
                return default;
            }

            this._last = now;
            return Hit.OnPilot;
        }

        // Not in control of a ship, where the edges show the shield. At 0 the pilot is down, and a warning no longer helps.
        private static Boolean IsLow(TelemetryStreamResponse frame, Int32 below) =>
            PanelContent.IsPilotView(frame) && PilotStats.Read(frame).First(s => s.Icon == "health").Percent is { } health && health > 0 && health < below;
    }
}
