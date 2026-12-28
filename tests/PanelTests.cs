using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using IerOverlay;
using IerOverlay.Game;
using IerOverlay.Overlay;

using Sc.Game.Telemetry.V1;

using Xunit;

public class PilotStatsTests
{
    private static TelemetryStreamResponse Frame(float health = 100, float temperature = 37, GameState state = GameState.InGame) => new()
    {
        Game = new GameFrame { State = state },
        Actor = new ActorFrame
        {
            Vitals = new ActorVitals
            {
                Health = new Gauge { Current = health, Max = 100 },
                Oxygen = new Gauge { Current = 1, Max = 1 },
                Hunger = new Gauge { Current = 24, Max = 100 },
                Thirst = new Gauge { Current = 9, Max = 100 },
                BodyTemperature = new Gauge { Current = temperature, Max = 50 },
            },
        },
    };

    [Fact]
    public void Shows_the_six_stats_in_order()
    {
        var stats = PilotStats.Read(Frame());
        Assert.Equal(
            new[] { "HEALTH 100%", "OXYGEN 100%", "FOOD 24%", "HYDRATION 9%", "BODY TEMP 37.0\u00B0C", "AIR --" },
            stats.Select(s => $"{s.Label} {s.Value}{s.Unit}"));
        Assert.Equal(new[] { Level.Normal, Level.Normal, Level.Low, Level.Critical, Level.Normal, Level.Normal }, stats.Select(s => s.Level));
    }

    [Theory]
    [InlineData(50, Level.Normal)]
    [InlineData(49, Level.Low)]
    [InlineData(25, Level.Low)]
    [InlineData(24, Level.Critical)]
    [InlineData(0, Level.Critical)]
    public void Warns_about_health(float health, Level expected) =>
        Assert.Equal(expected, PilotStats.Read(Frame(health))[0].Level);

    [Theory]
    [InlineData(35, Level.Critical)]
    [InlineData(35.4f, Level.Low)]
    [InlineData(36.5f, Level.Normal)]
    [InlineData(38, Level.Low)]
    [InlineData(39.2f, Level.Critical)]
    public void Warns_about_body_temperature(float value, Level expected) =>
        Assert.Equal(expected, PilotStats.Read(Frame(temperature: value))[4].Level);

    [Fact]
    public void Missing_or_broken_values_show_dashes()
    {
        var frame = Frame(float.NaN, 0);
        frame.Actor.Vitals.Oxygen = null;
        var stats = PilotStats.Read(frame);
        Assert.Equal("--", stats[0].Value);
        Assert.Equal("--", stats[1].Value);
        Assert.Equal("--", stats[4].Value);
    }

    [Fact]
    public void Shows_nothing_without_a_pilot()
    {
        Assert.Null(PilotStats.Read(null));
        Assert.Null(PilotStats.Read(new TelemetryStreamResponse()));
        Assert.Null(PilotStats.Read(Frame(state: GameState.FrontEnd)));
        Assert.Null(PilotStats.Read(Frame(state: GameState.Loading)));
    }
}

public class OverlayWindowTests
{
    private static readonly Whereabouts Place = new("Lorville, Hurston", "Hurston Dynamics", true, 1);

    private static readonly Stat[] Sample =
    {
        new("health", "HEALTH", "100", "%", 100),
        new("oxygen", "OXYGEN", "96", "%", 96),
        new("food", "FOOD", "22", "%", 22, Level.Low),
        new("hydration", "HYDRATION", "8", "%", 8, Level.Critical),
        new("body_temperature", "BODY TEMP", "36.8", "\u00B0C"),
        new("air", "AIR", "SAFE", "", 100, Level.Normal, 1.25),
    };

    [Fact]
    public void Sits_at_the_top_left_by_default_and_stays_inside_the_game()
    {
        var main = new ScreenArea(0, 0, 3440, 1440);
        Assert.Equal((688, 8), Placement.ToPixels(main, Settings.DefaultX, Settings.DefaultY, 476, 62));
        Assert.Equal((688, -1432), Placement.ToPixels(main with { Y = -1440 }, Settings.DefaultX, Settings.DefaultY, 476, 62));
        Assert.Equal((2964, 1378), Placement.ToPixels(main, 0.99, 1, 476, 62));
        Assert.Equal((0, 0), Placement.ToPixels(new ScreenArea(0, 0, 400, 50), 0.5, 0.5, 476, 62));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1234, 567)]
    [InlineData(2964, 1378)]
    public void A_dropped_panel_stays_where_it_was_dropped(int x, int y)
    {
        var above = new ScreenArea(0, -1440, 3440, 1440);
        var (partX, partY) = Placement.ToParts(above, x, y - 1440);
        Assert.Equal((x, y - 1440), Placement.ToPixels(above, partX, partY, 476, 62));
    }

    [Fact]
    public void Accepts_the_mouse_only_while_moving() => OnUiThread(() =>
    {
        var window = new OverlayWindow(new StatPanel());
        window.AcceptsMouse = true;
        Assert.Equal(OverlayWindow.ClickThroughStyles & ~OverlayWindow.IgnoreMouseStyle, window.ExStyle & OverlayWindow.ClickThroughStyles);
        window.AcceptsMouse = false;
        Assert.Equal(OverlayWindow.ClickThroughStyles, window.ExStyle & OverlayWindow.ClickThroughStyles);
        window.Close();
    });

    [Fact]
    public void Draws_on_the_processor_so_that_a_busy_graphics_card_cannot_freeze_it() => OnUiThread(() =>
    {
        var window = new OverlayWindow(new StatPanel());
        Assert.Equal(RenderMode.SoftwareOnly, HwndSource.FromHwnd(window.Handle).CompositionTarget.RenderMode);
        window.Close();
    });

    [Fact]
    public void Size_changes_the_window() => OnUiThread(() =>
    {
        var panel = new StatPanel();
        panel.Update(Sample, Place, false);
        var window = new OverlayWindow(panel);
        window.Place(-30000, -30000);
        window.Show();
        window.Place(-30000, -30000);
        var normal = window.PixelSize;
        panel.SetSize(1.5);
        window.UpdateLayout();
        Assert.InRange(window.PixelSize.Width, (normal.Width * 1.5) - 2, (normal.Width * 1.5) + 2);
        Assert.InRange(window.PixelSize.Height, (normal.Height * 1.5) - 2, (normal.Height * 1.5) + 2);
        window.Close();
    });

    [Fact]
    public void Ignores_the_mouse_and_never_takes_the_focus() => OnUiThread(() =>
    {
        var panel = new StatPanel();
        panel.Update(Sample, Place, false);
        var window = new OverlayWindow(panel);

        // Far outside every monitor, so that the test is never in the way.
        void Check()
        {
            window.Place(-30000, -30000);
            window.Show();
            window.Place(-30000, -30000);
            Assert.Equal(OverlayWindow.ClickThroughStyles, window.ExStyle & OverlayWindow.ClickThroughStyles);
            Assert.NotEqual(window.Handle, GetForegroundWindow());
            Assert.False(window.IsActive);
        }

        Check();
        Assert.True(window.ActualWidth is > 400 and < 800, $"width {window.ActualWidth}");

        // Also after it was hidden and shown again.
        window.Hide();
        Check();
        window.Close();
    });

    [Fact]
    public void Redraws_only_when_something_changed() => OnUiThread(() =>
    {
        var panel = new StatPanel();
        Assert.True(panel.Update(Sample, Place, false));
        Assert.False(panel.Update(Sample.ToArray(), Place with { }, false));
        Assert.True(panel.Update(Sample, Place with { CrimeStat = 5 }, false));
        Assert.True(panel.Update(Sample, Place, true));
        Assert.True(panel.Update(Sample.Take(4).ToArray(), Place, true));
    });

    // A side that starts to recharge must be seen to grow from the start.
    [Fact]
    public void A_weak_shield_side_grows_with_every_few_percent() => OnUiThread(() =>
    {
        int Lit(float back)
        {
            var panel = new StatPanel();
            panel.Update(PanelContent.Read(Frames.Quadrant(1, back, 1, 1)).Take(1).ToArray(), null, false);
            panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            panel.Arrange(new Rect(panel.DesiredSize));
            var bitmap = new RenderTargetBitmap((int)panel.ActualWidth * 4, (int)panel.ActualHeight * 4, 384, 384, PixelFormats.Pbgra32);
            bitmap.Render(panel);
            var pixels = new byte[bitmap.PixelWidth * bitmap.PixelHeight * 4];
            bitmap.CopyPixels(pixels, bitmap.PixelWidth * 4, 0);

            // Solid amber, only inside the bottom quadrant: the circle's middle is at (35, 31).
            var count = 0;
            for (var y = 32 * 4; y < 52 * 4; y++)
            {
                for (var x = 25 * 4; x < 45 * 4; x++)
                {
                    var i = ((y * bitmap.PixelWidth) + x) * 4;
                    count += pixels[i + 2] > 240 && pixels[i + 1] is > 170 and < 210 && pixels[i] < 80 ? 1 : 0;
                }
            }

            return count;
        }

        var sizes = new[] { 0.04f, 0.08f, 0.12f, 0.16f, 0.2f, 0.24f }.Select(Lit).ToArray();
        Assert.True(sizes.Zip(sizes.Skip(1)).All(p => p.First < p.Second), string.Join(" ", sizes));
    });

    [Fact]
    public void The_line_of_a_jump_only_takes_room_during_a_jump() => OnUiThread(() =>
    {
        double Height(double? travel)
        {
            var panel = new StatPanel();
            panel.Update(Sample, Place, false, travel);
            Assert.False(panel.Update(Sample, Place, false, travel));
            Assert.True(panel.Update(Sample, Place, false, 0.9));
            panel.Update(Sample, Place, false, travel);
            panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            return panel.DesiredSize.Height;
        }

        Assert.Equal(24, Height(0.5) - Height(null));
    });

    // Every way of hiding things still draws, also without any stats.
    [Theory]
    [InlineData("streamer", true, 90, new string[0])]
    [InlineData("streamer-jump", true, 110, new string[0])]
    [InlineData("only-place", false, 28, new[] { "health", "oxygen", "food", "hydration", "body_temperature", "air" })]
    [InlineData("only-law", true, 28, new[] { "health", "oxygen", "food", "hydration", "body_temperature", "air", "armistice" })]
    [InlineData("no-place", false, 62, new[] { "location", "law", "armistice", "crimestat", "food" })]
    public void Draws_what_is_left(string view, bool streamer, double highest, string[] hidden) => OnUiThread(() =>
    {
        var data = view == "streamer-jump"
            ? new PanelData(PanelContent.Read(Frames.Travelling()), Place, 0.4).Without(hidden, streamer)
            : new PanelData(Sample, Place).Without(hidden, streamer);
        var panel = new StatPanel();
        panel.Update(data, false);
        panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        panel.Arrange(new Rect(panel.DesiredSize));
        Assert.InRange(panel.ActualHeight, highest - 6, highest);
        var bitmap = new RenderTargetBitmap((int)panel.ActualWidth * 2, (int)panel.ActualHeight * 2, 192, 192, PixelFormats.Pbgra32);
        bitmap.Render(panel);
        var encoder = new PngBitmapEncoder { Frames = { BitmapFrame.Create(bitmap) } };
        using var file = File.Create(Path.Combine(AppContext.BaseDirectory, $"panel-{view}.png"));
        encoder.Save(file);
    });

    // Also saves a picture of the panel next to the tests, to look at.
    [Theory]
    [InlineData("pilot", false)]
    [InlineData("pilot", true)]
    [InlineData("pilot-outside", false)]
    [InlineData("ship", false)]
    [InlineData("moving", false)]
    [InlineData("quantum", false)]
    [InlineData("quantum", true)]
    [InlineData("quantum-start", false)]
    [InlineData("quantum-end", false)]
    [InlineData("quantum-long", false)]
    [InlineData("buggy", false)]
    [InlineData("combat", false)]
    [InlineData("quadrant", false)]
    [InlineData("quadrant", true)]
    [InlineData("quadrant-full", false)]
    [InlineData("landed", false)]
    [InlineData("landed", true)]
    [InlineData("landed-low", false)]
    [InlineData("warnings", false)]
    [InlineData("drive", false)]
    [InlineData("drive", true)]
    [InlineData("drive-ready", false)]
    [InlineData("drive-narrow", false)]
    [InlineData("warnings", true)]
    [InlineData("warnings-landed", false)]
    [InlineData("warnings-jump", false)]
    public void Draws_the_panel(string view, bool stale) => OnUiThread(() =>
    {
        var panel = new StatPanel();
        var places = new Dictionary<string, Whereabouts>
        {
            ["pilot"] = Place,
            ["pilot-outside"] = Place,
            ["moving"] = Place,
            ["ship"] = new("Nyx System", null, false, 0),
            ["quantum"] = new("Stanton System", "United Empire of Earth", false, 4),
            ["quantum-start"] = new("Stanton System", null, false, 0),
            ["quantum-end"] = new("Stanton System", null, false, 0),
            ["quantum-long"] = new(null, null, false, 0),
            ["combat"] = new("Nyx System", null, false, 0),
            ["quadrant"] = new("Nyx System", null, false, 0),
            ["landed"] = new("Everus Harbor Station, Hurston", "Hurston Dynamics", true, 0),
            ["drive"] = new("Nyx System", null, false, 0),
            ["drive-ready"] = new("Nyx System", null, false, 0),
            ["drive-narrow"] = new("Nyx System", null, false, 0),
            ["warnings"] = new("Nyx System", null, false, 0),
            ["warnings-landed"] = new("Everus Harbor Station, Hurston", "Hurston Dynamics", true, 0),
            ["warnings-jump"] = new("Stanton System", null, false, 0),
            ["landed-low"] = new("Everus Harbor Station, Hurston", "Hurston Dynamics", true, 0),
            ["quadrant-full"] = new("Nyx System", null, false, 0),
            ["buggy"] = new("Everus Harbor Station, Hurston", "Hurston Dynamics", true, 2),
        };
        panel.SetMoving(view == "moving");
        var maker = view switch { "combat" or "landed" => "DRAK", "quadrant" or "quadrant-full" => "AEGS", "ship" => "AEGS", "buggy" => "ORIG", _ => null };
        panel.SetAccent(MakerColors.For(maker, new Dictionary<string, string>()));
        var warnings = view switch
        {
            "warnings" => new SystemWarnings(Level.Critical, Level.Low, Level.Critical, Level.Low, Level.Low, Level.Low, Level.Low),
            "warnings-landed" or "warnings-jump" => new SystemWarnings(Level.Normal, Level.Normal, Level.Critical, Level.Low, Level.Normal, Level.Normal, Level.Low),
            _ => null,
        };
        var landed = view is "landed" or "warnings-landed" ? Frames.Landed() : view == "landed-low" ? Frames.Landed(0.4f, 0.08f, 0) : null;
        panel.Update(landed != null ? PanelContent.Read(landed) : view is "pilot" or "moving" ? Sample : view == "pilot-outside" ? PanelContent.Read(Frames.OnFoot(false)) : view is "buggy" or "drive-narrow" ? new[] { new Stat("hull", "HULL", "100", "%", 100) } : PanelContent.Read(view is "ship" or "drive" or "drive-ready" ? Frames.Flying(thirst: 8) : view == "quadrant" ? Frames.Quadrant(0.9f, 0, 0.18f, 0.62f) : view == "quadrant-full" ? Frames.Quadrant(1, 1, 1, 1) : view is "combat" or "warnings" ? Frames.Fighting(hydrogen: 0.12f) : view is "warnings-jump" or "quantum" or "quantum-start" or "quantum-end" ? Frames.Travelling() : Frames.Travelling(35_999, 999.99e9)), places[view], stale, view switch { "quantum" or "warnings-jump" => 0.62, "quantum-start" => 0, "quantum-end" => 1, "quantum-long" => 0.05, _ => null }, LandedReminder.Read(landed), warnings, view switch { "drive" or "drive-narrow" => new DriveStart(92, 77), "drive-ready" => new DriveStart(100, 100), _ => null });
        panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        panel.Arrange(new Rect(panel.DesiredSize));
        var bitmap = new RenderTargetBitmap((int)panel.ActualWidth * 2, (int)panel.ActualHeight * 2, 192, 192, PixelFormats.Pbgra32);
        bitmap.Render(panel);
        var encoder = new PngBitmapEncoder { Frames = { BitmapFrame.Create(bitmap) } };
        using var file = File.Create(Path.Combine(AppContext.BaseDirectory, $"panel-{view}{(stale ? "-stale" : "")}.png"));
        encoder.Save(file);
        Assert.True(file.Length > 2000);
    });

    // WPF needs its own kind of thread.
    private static void OnUiThread(Action test)
    {
        Exception error = null;
        var thread = new Thread(() =>
        {
            try
            {
                test();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error != null)
        {
            ExceptionDispatchInfo.Throw(error);
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
}
