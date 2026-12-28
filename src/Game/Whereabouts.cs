namespace IerOverlay.Game
{
    using System;
    using System.Linq;

    using Sc.Game.Telemetry.V1;

    // Where the player is, whose law applies there, and how the law sees them. Location and Law are null when the game names none.
    public sealed record Whereabouts(String Location, String Law, Boolean Armistice, UInt32 CrimeStat)
    {
        // False for what the user has hidden.
        public Boolean ShowLocation { get; init; } = true;

        public Boolean ShowLaw { get; init; } = true;

        public Boolean ShowCrimeStat { get; init; } = true;

        // The same levels as in IER Flight Deck. 0 means clean, and the game's highest level is 5.
        public Level CrimeLevel => this.CrimeStat >= 3 ? Level.Critical : this.CrimeStat > 0 ? Level.Low : Level.Normal;

        // Null when the game sends nothing about the player.
        public static Whereabouts Read(TelemetryStreamResponse frame)
        {
            if (frame?.Actor?.State is not { } actor)
            {
                return null;
            }

            // The game sends the outermost place first. The two innermost ones say enough: "Lorville, Hurston".
            var names = actor.Location?.Hierarchy.Select(Name).Where(n => n != null).Reverse().Take(2).ToArray() ?? Array.Empty<String>();
            return new Whereabouts(
                names.Length == 0 ? null : String.Join(", ", names),
                Name(actor.Location?.Jurisdiction),
                actor.Location?.ArmisticeZone ?? false,
                actor.CrimeStat);
        }

        private static String Name(LocationName name) => String.IsNullOrWhiteSpace(name?.DisplayName) ? null : name.DisplayName.Trim();
    }
}
