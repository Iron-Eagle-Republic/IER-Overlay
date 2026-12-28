using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using IerOverlay.Game;
using IerOverlay.Overlay;

using Sc.Game.Telemetry.V1;

using Xunit;

// Draws the pictures for the examples folder of the package, with the real panel and invented values.
// They go to "examples" next to the tests. After a change that players can see, copy them to package\examples.
public class ExampleTests
{
    private static readonly Whereabouts Station = new("Everus Harbor, Hurston", "Hurston Dynamics", true, 0);
    private static readonly Whereabouts Space = new("Stanton System", "United Empire of Earth", false, 0);

    private static FrameworkElement Panel(PanelData data, string maker = null)
    {
        var panel = new StatPanel { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 18) };
        panel.SetAccent(MakerColors.For(maker, new Dictionary<string, string>()));
        panel.Update(data, false);
        return panel;
    }

    private static TextBlock Caption(string text, double size = 15) => new()
    {
        Text = text,
        FontFamily = new FontFamily("Segoe UI"),
        FontSize = size,
        Foreground = Brushes.White,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 0, 0, 4),
    };

    // A small screen with its edges lit.
    private static FrameworkElement Screen(string text, Hit hit)
    {
        var area = new ScreenArea(0, 0, 420, 236);
        var screen = new Canvas { Width = area.Width, Height = area.Height, Background = new SolidColorBrush(Color.FromRgb(0x0B, 0x10, 0x1A)), ClipToBounds = true };
        foreach (var edge in Enum.GetValues<Edge>())
        {
            if (EdgeLights.ColorOf(hit, edge) is { } color)
            {
                var strip = EdgeLights.Strip(area, edge);
                var glow = new EdgeLights.Glow(edge) { Width = strip.Width, Height = strip.Height, Opacity = 0.9 };
                glow.SetColor(color);
                Canvas.SetLeft(glow, strip.X);
                Canvas.SetTop(glow, strip.Y);
                screen.Children.Add(glow);
            }
        }

        var caption = Caption(text, 14);
        caption.Width = 340;
        caption.TextAlignment = TextAlignment.Center;
        Canvas.SetLeft(caption, 40);
        Canvas.SetTop(caption, 90);
        screen.Children.Add(caption);
        return new Border { Child = screen, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(1), Margin = new Thickness(0, 4, 14, 14) };
    }

    private static void Save(string name, params UIElement[] parts)
    {
        var page = new StackPanel { Margin = new Thickness(24, 20, 24, 6) };
        foreach (var part in parts)
        {
            page.Children.Add(part);
        }

        var root = new Border { Child = page, Background = new SolidColorBrush(Color.FromRgb(0x2B, 0x35, 0x45)) };
        root.Measure(new Size(920, double.PositiveInfinity));
        root.Arrange(new Rect(root.DesiredSize));
        root.UpdateLayout();
        var picture = new RenderTargetBitmap((int)Math.Ceiling(root.ActualWidth * 1.5), (int)Math.Ceiling(root.ActualHeight * 1.5), 144, 144, PixelFormats.Pbgra32);
        picture.Render(root);
        var folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "examples")).FullName;
        var encoder = new PngBitmapEncoder { Frames = { BitmapFrame.Create(picture) } };
        using var file = File.Create(Path.Combine(folder, name + ".png"));
        encoder.Save(file);
        Assert.True(file.Length > 10_000);
    }

    private static PanelData Data(TelemetryStreamResponse frame, Whereabouts place) =>
        new(PanelContent.Read(frame), place, null, LandedReminder.Read(frame), SystemWarnings.Read(frame), DriveStart.Read(frame));

    [Fact]
    public void Draws_the_examples() => PanelThread.Run(() =>
    {
        var low = Frames.OnFoot(false);
        (low.Actor.Vitals.Hunger.Current, low.Actor.Vitals.Thirst.Current) = (22, 8);
        Save(
            "1-on-foot",
            Caption("On foot: your condition, and whether you can breathe the air"), Panel(Data(Frames.OnFoot(true), Station)),
            Caption("Outside, hungry and thirsty: amber and red need your attention"), Panel(Data(low, Space with { CrimeStat = 1 })));

        TelemetryStreamResponse Fight(TelemetryStreamResponse frame)
        {
            frame.Weapons.Weapons[2].ReadyToFire = true;
            frame.Weapons.Countermeasures[2].Amount = 30;
            return frame;
        }

        var hit = Fight(Frames.Quadrant(0.9f, 0.15f, 0.7f, 0.62f));
        hit.Vehicle.State.Health = 0.44f;
        hit.Vehicle.State.Annunciators = new VehicleAnnunciator { Shld = VehicleAnnunciator.Types.AnnunciatorState.MinorOn, Cool = VehicleAnnunciator.Types.AnnunciatorState.MajorOn };
        var fresh = Fight(Frames.Fighting());
        (fresh.Vehicle.State.Health, fresh.Vehicle.State.Shields.Level) = (1, 1);
        Save(
            "2-combat",
            Caption("SCM mode: everything you need in a fight, in a colour for your ship's manufacturer"), Panel(Data(fresh, Space), "DRAK"),
            Caption("A shield with four sides shows each side. System warnings name what's broken"), Panel(Data(hit, Space), "AEGS"));

        var landed = Fight(Frames.Landed(0.82f, 0.45f));
        Save("3-after-landing", Caption("After landing: a reminder of what your ship could use"), Panel(Data(landed, Station), "ANVL"));

        TelemetryStreamResponse Drive(float spool, float calibration)
        {
            var frame = Frames.Flying();
            frame.Vehicle.State.MasterMode = new VehicleMasterModeState { Mode = VehicleMasterMode.Navigation };
            frame.Vehicle.State.Flight.Instruments.QuantumFuel = 0.8f;
            frame.Vehicle.State.QuantumTravel = new VehicleQuantumTravel { State = QuantumTravelState.Idle, SpoolRatio = spool, CalibrationRatio = calibration };
            return frame;
        }

        var jump = Frames.Travelling(83, 21_400_000_000);
        jump.Vehicle.State.QuantumTravel.Destination.DisplayName = "Lorville";
        jump.Vehicle.State.Flight.Instruments.QuantumFuel = 0.8f;
        Save(
            "4-quantum-travel",
            Caption("Before the jump: the quantum drive gets ready"), Panel(Data(Drive(0.92f, 0.77f), Space)), Panel(Data(Drive(1, 1), Space)),
            Caption("During the jump: a small ship flies along the line until you arrive"), Panel(Data(jump, Space) with { Travel = 0.62 }));

        var right = new Hit(default, default, default, ShieldLeft.Below50, false);
        var screens = new WrapPanel { Width = 880 };
        foreach (var (text, light) in new[]
        {
            ("Your shield is hit on the right side.\nBlue, purple and yellow show how much is left", right),
            ("Your hull is hit", Hit.OnHull),
            ("On foot: your health is low", Hit.OnPilot),
            ("Double pulse: you're close to the ground with the landing gear up", Hit.OnGear),
        })
        {
            screens.Children.Add(Screen(text, light));
        }

        Save("5-flashes", Caption("The edges of your screen light up in soft pulses (shown brighter here than in the game)"), screens);

        Save(
            "6-your-choice",
            Caption("Streamer mode hides where you are and where you're going"), Panel((Data(jump, Space) with { Travel = 0.62 }).Without(Array.Empty<string>(), true)),
            Caption("Show on panel: keep only what you want to see"),
            Panel(Data(Frames.OnFoot(true), Station).Without(new[] { "food", "hydration", "body_temperature", "law", "armistice", "crimestat" }, false)),
            Panel(Data(fresh, Space).Without(new[] { "weapons", "decoys", "noise", "boost", "location", "law", "armistice", "crimestat" }, false), "DRAK"));
    });
}

// WPF needs its own kind of thread.
internal static class PanelThread
{
    public static void Run(Action draw)
    {
        Exception error = null;
        var thread = new Thread(() => error = Record.Exception(draw));
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(error);
        }
    }
}
