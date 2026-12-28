namespace IerOverlay
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.Json;

    using IerOverlay.Game;

    // What the user chose in the tray menu. X and Y are the panel's top left corner, as a part of the game's width and height.
    public sealed record Settings
    {
        public const Double DefaultX = 0.2;
        public const Double DefaultY = 1.0 / 180;

        public Double X { get; init; } = DefaultX;

        public Double Y { get; init; } = DefaultY;

        public Double Opacity { get; init; } = 1;

        public Double Size { get; init; } = 1;

        public Boolean MatchShip { get; init; } = true;

        // Light at the edges of the screen while the ship is being hit.
        public Boolean DamageFlashes { get; init; } = true;

        // Light at the edges while the pilot's health is below this percentage. 0 turns it off.
        public Int32 HealthFlashes { get; init; } = 30;

        // Light at the edges while the ship is close to the ground with its landing gear up.
        public Boolean GearFlashes { get; init; } = true;

        // Hides where the player is and goes.
        public Boolean StreamerMode { get; init; }

        // The ids of what the user has hidden, from PanelItems.
        public IReadOnlyList<String> Hidden { get; init; } = Array.Empty<String>();

        // The user's own colours as #RRGGBB, by the manufacturer's code.
        public IReadOnlyDictionary<String, String> ShipColors { get; init; } = new Dictionary<String, String>();

        public Settings WithHidden(String id, Boolean hidden) =>
            this with { Hidden = this.Hidden.Where(h => h != id).Concat(hidden ? new[] { id } : Array.Empty<String>()).ToArray() };

        // Null removes the user's choice.
        public Settings WithShipColor(String code, String color)
        {
            var colors = this.ShipColors.Where(c => c.Key != code).ToDictionary(c => c.Key, c => c.Value);
            if (color != null)
            {
                colors[code] = color;
            }

            return this with { ShipColors = colors };
        }

        // Replaces values that would make the panel unusable, for example after the file was edited by hand.
        public Settings Checked() => new()
        {
            X = InRange(this.X, 0, 1, DefaultX),
            Y = InRange(this.Y, 0, 1, DefaultY),
            Opacity = InRange(this.Opacity, 0.2, 1, 1),
            Size = InRange(this.Size, 0.5, 3, 1),
            MatchShip = this.MatchShip,
            DamageFlashes = this.DamageFlashes,
            HealthFlashes = this.HealthFlashes is >= 0 and <= 100 ? this.HealthFlashes : 30,
            GearFlashes = this.GearFlashes,
            StreamerMode = this.StreamerMode,
            Hidden = (this.Hidden ?? Array.Empty<String>()).Where(PanelItems.Exists).Distinct().ToArray(),
            ShipColors = this.ShipColors ?? new Dictionary<String, String>(),
        };

        private static Double InRange(Double value, Double min, Double max, Double otherwise) =>
            value >= min && value <= max ? value : otherwise;
    }

    public sealed class SettingsFile
    {
        private static readonly JsonSerializerOptions Format = new() { WriteIndented = true };

        private readonly String _path;

        public SettingsFile(String path) => this._path = path;

        public static String DefaultPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "IER-Overlay", "settings.json");

        // The defaults when there's no usable file.
        public Settings Load()
        {
            try
            {
                return (JsonSerializer.Deserialize<Settings>(File.ReadAllText(this._path)) ?? new Settings()).Checked();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return new Settings();
            }
        }

        // Returns false when the file can't be written.
        public Boolean Save(Settings settings)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(this._path));

                // Written next to the old file first, so that a crash can't leave half a file.
                var draft = this._path + ".new";
                File.WriteAllText(draft, JsonSerializer.Serialize(settings, Format));
                File.Move(draft, this._path, true);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
