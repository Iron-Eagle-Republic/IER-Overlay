namespace IerOverlay.Overlay
{
    using System;

    internal readonly record struct ScreenArea(Int32 X, Int32 Y, Int32 Width, Int32 Height);

    // The position is kept as a part of the game's picture, so that it also fits another resolution or monitor.
    internal static class Placement
    {
        // Kept inside the game's picture, because the panel is wider in some views than in others.
        public static (Int32 X, Int32 Y) ToPixels(ScreenArea game, Double partX, Double partY, Int32 width, Int32 height) =>
            (game.X + Inside(game.Width * partX, game.Width - width), game.Y + Inside(game.Height * partY, game.Height - height));

        public static (Double X, Double Y) ToParts(ScreenArea game, Int32 x, Int32 y) =>
            (Math.Clamp((Double)(x - game.X) / game.Width, 0, 1), Math.Clamp((Double)(y - game.Y) / game.Height, 0, 1));

        private static Int32 Inside(Double value, Int32 max) => Math.Clamp((Int32)Math.Round(value), 0, Math.Max(max, 0));
    }
}
