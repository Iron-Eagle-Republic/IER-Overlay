using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using IerOverlay.Game;
using IerOverlay.Overlay;

using Xunit;

public class IconTests
{
    // The space for the icon inside the ring.
    private static byte[] Picture(string icon, Level level)
    {
        var panel = new StatPanel();
        panel.Update(new[] { new Stat(icon, "TEST", "9", "%", 9, level) }, null, false);
        panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        panel.Arrange(new Rect(panel.DesiredSize));
        panel.UpdateLayout();
        var picture = new RenderTargetBitmap((int)panel.ActualWidth, (int)panel.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        picture.Render(panel);
        var pixels = new byte[24 * 24 * 4];
        picture.CopyPixels(new Int32Rect(23, 19, 24, 24), pixels, 24 * 4, 0);
        return pixels;
    }

    [Fact]
    public void Every_icon_is_drawn_and_looks_different() => PanelThread.Run(() =>
    {
        string[] icons =
        {
            "health", "oxygen", "food", "hydration", "body_temperature", "air", "shields", "hull", "hydrogen", "quantum", "boost", "weapons", "decoys", "noise",
            "destination", "arrival", "distance",
        };
        foreach (var level in Enum.GetValues<Level>())
        {
            var pictures = icons.Select(i => Convert.ToHexString(Picture(i, level))).ToArray();
            Assert.Equal(icons.Length, pictures.Distinct().Count());
        }
    });
}
