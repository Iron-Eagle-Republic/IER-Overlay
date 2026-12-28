namespace IerOverlay.Game
{
    using System;
    using System.Globalization;

    using Sc.Game.Telemetry.V1;

    // What a landed ship could use: repair, fuel or ammunition. A part is null when it isn't needed.
    // The game doesn't say whether these services are available at this place.
    public sealed record LandedReminder(ShipNeed Repair, ShipNeed Refuel, ShipNeed Rearm)
    {
        // A nearly full tank isn't worth a stop.
        private const Int32 RefuelBelow = 90;

        // Null when the panel doesn't show a landed ship, or when it needs nothing.
        public static LandedReminder Read(TelemetryStreamResponse frame)
        {
            if (PilotStats.Read(frame) == null
                || PanelContent.ControlledShip(frame) is not { Type: VehicleType.Spaceship, Flight.State.IsLanded: true } ship
                || PanelContent.IsQuantumView(frame))
            {
                return null;
            }

            var hydrogen = Need("REFUEL", PanelContent.HydrogenFuel(ship), RefuelBelow);
            var quantum = Need("REFUEL", PanelContent.QuantumFuel(ship.Flight.Instruments), RefuelBelow);
            var reminder = new LandedReminder(
                Need("REPAIR", PanelContent.Hull(ship), 100),
                hydrogen == null || quantum?.Percent < hydrogen.Percent ? quantum : hydrogen,
                Ammunition(frame.Weapons));
            return reminder is { Repair: null, Refuel: null, Rearm: null } ? null : reminder;
        }

        private static ShipNeed Need(String name, Stat stat, Int32 below) =>
            stat?.Percent is { } percent && percent < below ? new ShipNeed(name, percent, stat.Level) : null;

        // The game doesn't send how much ammunition is left, so an armed ship always gets this one. It's a warning when the decoys or the noise are gone.
        private static ShipNeed Ammunition(WeaponsFrame weapons)
        {
            if (weapons == null || (weapons.Weapons.Count == 0 && weapons.Countermeasures.Count == 0))
            {
                return null;
            }

            var empty = PanelContent.Decoys(weapons)?.Level == Level.Critical || PanelContent.Noise(weapons)?.Level == Level.Critical;
            return new ShipNeed("REARM", null, empty ? Level.Critical : Level.Normal);
        }
    }

    // Percent is what's left, or null when the game doesn't say.
    public sealed record ShipNeed(String Name, Int32? Percent, Level Level)
    {
        public String Text => this.Percent is { } percent ? String.Create(CultureInfo.InvariantCulture, $"{this.Name} {percent}%") : this.Name;
    }
}
