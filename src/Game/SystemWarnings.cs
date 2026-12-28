namespace IerOverlay.Game
{
    using System;

    using Sc.Game.Telemetry.V1;

    using Light = Sc.Game.Telemetry.V1.VehicleAnnunciator.Types.AnnunciatorState;

    // The ship's own warning lights: low for a minor problem, critical for a major one. A system that is switched off isn't a problem.
    // The shield light is about the generator: it can be on while the shield is at 100%, and stays off when the shield is hit.
    // Open doors are a low warning in flight. On the ground they are normal.
    // Nothing about the lock: the game kept sending "unlocked" while the ship was locked and unlocked.
    // The weapon light is left out, because it goes on for seconds in NAV mode.
    public sealed record SystemWarnings(Level Power, Level Engines, Level Cooling, Level QuantumDrive, Level Radar, Level Shields, Level Doors)
    {
        public static readonly SystemWarnings None = new(Level.Normal, Level.Normal, Level.Normal, Level.Normal, Level.Normal, Level.Normal, Level.Normal);

        // Null when the player doesn't control a vehicle, or when it has no problem.
        public static SystemWarnings Read(TelemetryStreamResponse frame)
        {
            if (PilotStats.Read(frame) == null || PanelContent.ControlledShip(frame) is not { } ship)
            {
                return null;
            }

            var lights = ship.Annunciators ?? new VehicleAnnunciator();
            var warnings = new SystemWarnings(
                LevelOf(lights.Pwr), LevelOf(lights.Thr), LevelOf(lights.Cool), LevelOf(lights.Qdrv), LevelOf(lights.Radr), LevelOf(lights.Shld), DoorsOf(ship));
            return warnings == None ? null : warnings;
        }

        // Null when nothing is left.
        public SystemWarnings Without(Boolean systems, Boolean doors)
        {
            var left = (systems ? None with { Doors = this.Doors } : this) with { Doors = doors ? Level.Normal : this.Doors };
            return left == None ? null : left;
        }

        private static Level DoorsOf(VehicleState ship) =>
            ship is { Type: VehicleType.Spaceship, Flight.State.IsLanded: false, Doors.OpenState: VehicleDoorState.Types.DoorOpenState.Opened } ? Level.Low : Level.Normal;

        private static Level LevelOf(Light light) => light switch
        {
            Light.MinorFlashing or Light.MinorOn => Level.Low,
            Light.MajorFlashing or Light.MajorOn => Level.Critical,
            _ => Level.Normal,
        };
    }
}
