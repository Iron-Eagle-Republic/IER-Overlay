using System.Text.Json;

using IerOverlay;
using IerOverlay.Game;

using Xunit;

public class CustomizeTests
{
    private static readonly PanelData Full = new(
        new[] { new Stat("hull", "HULL", "40", "%", 40, Level.Low), new Stat("destination", "DESTINATION", "Lorville"), new Stat("arrival", "ARRIVAL", "1:24") },
        new Whereabouts("Lorville, Hurston", "Hurston Dynamics", true, 2),
        0.5,
        new LandedReminder(null, null, new ShipNeed("REARM", null, Level.Normal)),
        SystemWarnings.None with { Power = Level.Critical, Doors = Level.Low },
        new DriveStart(50, 50));

    private static PanelData Without(params string[] hidden) => Full.Without(hidden, false);

    [Fact]
    public void Everything_is_shown_by_default()
    {
        var data = Full.Without(new Settings().Hidden, new Settings().StreamerMode);
        Assert.Equal(Full.Stats, data.Stats);
        Assert.Equal(Full with { Stats = data.Stats }, data);
    }

    [Fact]
    public void Every_item_hides_only_itself()
    {
        Assert.Equal(new[] { "destination", "arrival" }, Without("hull").Stats.Select(s => s.Icon));
        Assert.Null(Without("travel_line").Travel);
        Assert.Null(Without("drive_bars").Drive);
        Assert.Null(Without("landing").Reminder);
        Assert.Equal(SystemWarnings.None with { Doors = Level.Low }, Without("system_warnings").Warnings);
        Assert.Equal(SystemWarnings.None with { Power = Level.Critical }, Without("doors").Warnings);
        Assert.Null(Without("doors", "system_warnings").Warnings);
        Assert.Equal(Full.Place with { ShowLocation = false }, Without("location").Place);
        Assert.Equal(Full.Place with { ShowLaw = false }, Without("law").Place);
        Assert.Equal(Full.Place with { ShowCrimeStat = false }, Without("crimestat").Place);
        Assert.Equal(Full.Place with { Armistice = false }, Without("armistice").Place);
        Assert.Null(Without("location", "law", "crimestat", "armistice").Place);
    }

    [Fact]
    public void Nothing_is_left_when_everything_is_hidden()
    {
        var all = PanelItems.Groups.SelectMany(g => g.Items).Select(i => i.Id).ToArray();
        Assert.True(Without(all).IsEmpty);
        Assert.False(Without(all.Where(i => i != "doors").ToArray()).IsEmpty);
        Assert.Equal(all.Length, all.Distinct().Count());
    }

    // Otherwise a dial couldn't be hidden.
    [Fact]
    public void Every_dial_is_in_the_menu()
    {
        var frames = new[] { Frames.OnFoot(true), Frames.Flying(), Frames.Fighting(), Frames.Travelling() };
        Assert.All(frames.SelectMany(f => PanelContent.Read(f)), s => Assert.True(PanelItems.Exists(s.Icon), s.Icon));
    }

    // Also when it would be a warning in a ship.
    [Fact]
    public void A_hidden_dial_stays_hidden_when_it_is_low()
    {
        var data = new PanelData(PanelContent.Read(Frames.Flying(food: 5)), null);
        Assert.Contains("food", data.Stats.Select(s => s.Icon));
        Assert.DoesNotContain("food", data.Without(new[] { "food" }, false).Stats.Select(s => s.Icon));
    }

    [Fact]
    public void Streamer_mode_hides_where_the_player_is_and_goes()
    {
        var data = Full.Without(Array.Empty<string>(), true);
        Assert.Equal("HIDDEN", data.Stats[1].Value);
        Assert.Equal("1:24", data.Stats[2].Value);
        Assert.Equal(Full.Place with { ShowLocation = false, ShowLaw = false }, data.Place);
        Assert.Equal(0.5, data.Travel);
    }

    [Fact]
    public void Settings_remember_the_choices()
    {
        var settings = new Settings { StreamerMode = true }.WithHidden("food", true).WithHidden("hull", true).WithHidden("food", true).WithHidden("hull", false);
        Assert.Equal(new[] { "food" }, settings.Hidden);
        var loaded = JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(settings)).Checked();
        Assert.True(loaded.StreamerMode);
        Assert.Equal(new[] { "food" }, loaded.Hidden);
        Assert.Equal(new[] { "air" }, new Settings { Hidden = new[] { "air", null, "unknown", "air" } }.Checked().Hidden);
        Assert.Empty(new Settings { Hidden = null }.Checked().Hidden);
    }
}
