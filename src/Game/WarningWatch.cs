namespace IerOverlay.Game
{
    using System;

    using Sc.Game.Telemetry.V1;

    // Holds a warning back for a moment, because some lights go on briefly when the ship changes its mode, and a door may just be closing.
    public sealed class WarningWatch
    {
        private static readonly TimeSpan Delay = TimeSpan.FromSeconds(2);

        private readonly TimeSpan?[] _since = new TimeSpan?[7];

        // The last result, for while the game sends nothing new. Null without a warning.
        public SystemWarnings Current { get; private set; }

        public SystemWarnings Read(TelemetryStreamResponse frame, TimeSpan now)
        {
            var lights = SystemWarnings.Read(frame) ?? SystemWarnings.None;
            Level Steady(Int32 system, Level level)
            {
                this._since[system] = level == Level.Normal ? null : this._since[system] ?? now;
                return now - this._since[system] >= Delay ? level : Level.Normal;
            }

            var steady = new SystemWarnings(
                Steady(0, lights.Power), Steady(1, lights.Engines), Steady(2, lights.Cooling),
                Steady(3, lights.QuantumDrive), Steady(4, lights.Radar), Steady(5, lights.Shields), Steady(6, lights.Doors));
            return this.Current = steady == SystemWarnings.None ? null : steady;
        }
    }
}
