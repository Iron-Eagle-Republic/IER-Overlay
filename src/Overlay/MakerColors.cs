namespace IerOverlay.Overlay
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Windows.Media;

    // The game doesn't send its HUD colour, only the manufacturer. These are estimates, which the user can replace in the tray menu.
    internal static class MakerColors
    {
        public static readonly Color Standard = Color.FromRgb(0x5A, 0xC8, 0xFF);

        private static readonly Dictionary<String, Color> Estimates = new()
        {
            ["AEGS"] = Color.FromRgb(0x6F, 0xE3, 0xB4),
            ["ANVL"] = Color.FromRgb(0x8C, 0xE0, 0x6A),
            ["ARGO"] = Color.FromRgb(0xFF, 0xC2, 0x33),
            ["BANU"] = Color.FromRgb(0xD9, 0x9B, 0xFF),
            ["CNOU"] = Color.FromRgb(0xFF, 0x96, 0x5A),
            ["CRUS"] = Color.FromRgb(0x4F, 0xE0, 0xD6),
            ["DRAK"] = Color.FromRgb(0xFF, 0xA0, 0x3C),
            ["ESPR"] = Color.FromRgb(0xFF, 0x7A, 0x8C),
            ["GAMA"] = Color.FromRgb(0xB0, 0x92, 0xFF),
            ["GRIN"] = Color.FromRgb(0xFF, 0xD8, 0x4A),
            ["KRIG"] = Color.FromRgb(0x8F, 0xB4, 0xFF),
            ["MISC"] = Color.FromRgb(0xF2, 0xD2, 0x7A),
            ["MRAI"] = Color.FromRgb(0xFF, 0x78, 0xB4),
            ["ORIG"] = Color.FromRgb(0xD6, 0xE6, 0xFF),
            ["RSI"] = Standard,
            ["TMBL"] = Color.FromRgb(0xC6, 0xE0, 0x62),
            ["XNAA"] = Color.FromRgb(0x62, 0xF0, 0xC0),
        };

        // The user's own choice first, then the estimate, then the standard colour.
        public static Color For(String code, IReadOnlyDictionary<String, String> chosen) =>
            code == null ? Standard
                : chosen.TryGetValue(code, out var text) && TryParse(text, out var own) ? own
                : Estimates.TryGetValue(code, out var estimate) ? estimate
                : Standard;

        public static String Format(Byte red, Byte green, Byte blue) => $"#{red:X2}{green:X2}{blue:X2}";

        private static Boolean TryParse(String text, out Color color)
        {
            color = default;
            if (text is not { Length: 7 } || text[0] != '#' || !Int32.TryParse(text.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var rgb))
            {
                return false;
            }

            color = Color.FromRgb((Byte)(rgb >> 16), (Byte)(rgb >> 8), (Byte)rgb);
            return true;
        }
    }
}
