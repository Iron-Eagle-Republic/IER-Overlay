namespace IerOverlay.Game
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using Sc.Game.Telemetry.V1;

    public enum Level
    {
        Normal,
        Low,
        Critical,
    }

    // One value on a panel. Two equal stats look the same, so a redraw is only needed when one changes.
    // Percent fills the bar, and is null for stats without one.
    // Columns is the width, where 1 fits a percentage. A longer text is cut off with an ellipsis.
    // Faces is only set for a shield with four faces.
    public sealed record Stat(
        String Icon, String Label, String Value, String Unit = "", Int32? Percent = null, Level Level = Level.Normal, Double Columns = 1, ShieldFaces Faces = null);

    public sealed record ShieldFaces(ShieldFace Front, ShieldFace Back, ShieldFace Left, ShieldFace Right);

    // Percent is null when the game sends no usable number.
    public sealed record ShieldFace(Int32? Percent, Level Level);

    // The pilot's condition. The warning levels are the same as in IER Flight Deck.
    public static class PilotStats
    {
        public const String NoData = "--";

        // Null when there's no pilot to show: in the main menu, or while loading.
        public static IReadOnlyList<Stat> Read(TelemetryStreamResponse frame)
        {
            if (frame?.Actor?.Vitals is not { } vitals || frame.Game?.State is GameState.FrontEnd or GameState.Loading)
            {
                return null;
            }

            return new[]
            {
                Ratio("health", "HEALTH", vitals.Health, 0.50, 0.25),
                Ratio("oxygen", "OXYGEN", vitals.Oxygen, 0.50, 0.25),

                // The game calls these hunger and thirst, but both count down and are refilled by eating and drinking.
                Ratio("food", "FOOD", vitals.Hunger, 0.25, 0.10),
                Ratio("hydration", "HYDRATION", vitals.Thirst, 0.25, 0.10),
                BodyTemperature(vitals.BodyTemperature),
                Air(frame.Actor.Environment),
            };
        }

        private static Stat Ratio(String icon, String label, Gauge gauge, Double low, Double critical) =>
            Ratio(icon, label, gauge != null && gauge.Max > 0 ? (Double)gauge.Current / gauge.Max : Double.NaN, low, critical);

        // A percentage that turns amber below "low" and red below "critical".
        internal static Stat Ratio(String icon, String label, Double value, Double low, Double critical)
        {
            if (!Double.IsFinite(value))
            {
                return new Stat(icon, label, NoData);
            }

            value = Math.Clamp(value, 0, 1);
            var percent = (Int32)Math.Round(value * 100, MidpointRounding.AwayFromZero);
            var level = value < critical ? Level.Critical : value < low ? Level.Low : Level.Normal;
            return new Stat(icon, label, percent.ToString(CultureInfo.InvariantCulture), "%", percent, level);
        }

        // Whether the player can breathe without a helmet. The game doesn't say whether the helmet is on.
        // The ring is always full, so this never counts as a low value that is added to the ship's views.
        private static Stat Air(ActorEnvironment environment) => environment == null
            ? new Stat("air", "AIR", NoData, Columns: 1.25)
            : environment.BreathableAtmosphere
                ? new Stat("air", "AIR", "SAFE", Percent: 100, Columns: 1.25)
                : new Stat("air", "AIR", "UNSAFE", Percent: 100, Level: Level.Critical, Columns: 1.25);

        private static Stat BodyTemperature(Gauge gauge)
        {
            if (gauge == null || !Single.IsFinite(gauge.Current) || gauge.Current <= 0)
            {
                return new Stat("body_temperature", "BODY TEMP", NoData);
            }

            // Rounded first, so that the colour always fits the number shown.
            var value = Math.Round((Double)gauge.Current, 1, MidpointRounding.AwayFromZero);
            var level = value is <= 35 or >= 39 ? Level.Critical : value is <= 35.5 or >= 38 ? Level.Low : Level.Normal;
            return new Stat("body_temperature", "BODY TEMP", value.ToString("0.0", CultureInfo.InvariantCulture), "\u00B0C", Level: level);
        }
    }
}
