namespace IerOverlay.Game
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public sealed record PanelItem(String Id, String Name);

    public sealed record PanelGroup(String Name, IReadOnlyList<PanelItem> Items);

    // Everything on the panel that the user can hide. The ids are saved in the settings. For a stat it's the name of its icon.
    public static class PanelItems
    {
        public const String TravelLine = "travel_line";
        public const String DriveBars = "drive_bars";
        public const String SystemWarnings = "system_warnings";
        public const String Doors = "doors";
        public const String Landing = "landing";
        public const String Location = "location";
        public const String Law = "law";
        public const String Armistice = "armistice";
        public const String CrimeStat = "crimestat";
        public const String Destination = "destination";

        public static readonly IReadOnlyList<PanelGroup> Groups = new[]
        {
            Group("On foot", ("health", "Health"), ("oxygen", "Oxygen"), ("food", "Food"), ("hydration", "Hydration"), ("body_temperature", "Body temperature"), ("air", "Air")),
            Group(
                "Ship",
                ("shields", "Shields"), ("hull", "Hull"), ("hydrogen", "Hydrogen fuel"), ("quantum", "Quantum fuel"), ("boost", "Boost"), ("weapons", "Weapons"),
                ("decoys", "Decoys"), ("noise", "Noise")),
            Group(
                "Quantum travel",
                (Destination, "Destination"), ("arrival", "Arrival time"), ("distance", "Distance"), (TravelLine, "Flying ship line"), (DriveBars, "Spool and calibration bars")),
            Group("Rows", (SystemWarnings, "System warnings"), (Doors, "Doors open"), (Landing, "Landing reminder")),
            Group("Bottom line", (Location, "Location"), (Law, "Jurisdiction"), (Armistice, "Armistice"), (CrimeStat, "CrimeStat")),
        };

        public static Boolean Exists(String id) => Groups.Any(g => g.Items.Any(i => i.Id == id));

        private static PanelGroup Group(String name, params (String Id, String Name)[] items) => new(name, items.Select(i => new PanelItem(i.Id, i.Name)).ToArray());
    }

    // All that the panel shows at one moment. Only Stats is never null.
    public sealed record PanelData(
        IReadOnlyList<Stat> Stats, Whereabouts Place, Double? Travel = null, LandedReminder Reminder = null, SystemWarnings Warnings = null, DriveStart Drive = null)
    {
        public Boolean IsEmpty => this is { Stats.Count: 0, Place: null, Travel: null, Reminder: null, Warnings: null, Drive: null };

        // Leaves out what the user has hidden, also when it would be a warning. Streamer mode also hides where the player is and goes.
        public PanelData Without(IReadOnlyCollection<String> hidden, Boolean streamer)
        {
            Boolean Shows(String id) => !hidden.Contains(id);
            var place = this.Place == null ? null : this.Place with
            {
                ShowLocation = Shows(PanelItems.Location) && !streamer,
                ShowLaw = Shows(PanelItems.Law) && !streamer,
                ShowCrimeStat = Shows(PanelItems.CrimeStat),
                Armistice = this.Place.Armistice && Shows(PanelItems.Armistice),
            };
            return new PanelData(
                this.Stats.Where(s => Shows(s.Icon)).Select(s => streamer && s.Icon == PanelItems.Destination ? s with { Value = "HIDDEN" } : s).ToArray(),
                place is { ShowLocation: false, ShowLaw: false, ShowCrimeStat: false, Armistice: false } ? null : place,
                Shows(PanelItems.TravelLine) ? this.Travel : null,
                Shows(PanelItems.Landing) ? this.Reminder : null,
                this.Warnings?.Without(!Shows(PanelItems.SystemWarnings), !Shows(PanelItems.Doors)),
                Shows(PanelItems.DriveBars) ? this.Drive : null);
        }
    }
}
