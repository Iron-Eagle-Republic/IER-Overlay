using System.IO;
using System.Text.Json;

using IerOverlay;

using Microsoft.Win32;

using Xunit;

public sealed class SettingsTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("ier-settings-").FullName;

    private string FilePath => Path.Combine(this._folder, "new folder", "settings.json");

    public void Dispose() => Directory.Delete(this._folder, true);

    [Fact]
    public void Remembers_what_was_saved()
    {
        var settings = new Settings { X = 0.4, Y = 0.9, Opacity = 0.55, Size = 1.3 };
        Assert.True(new SettingsFile(this.FilePath).Save(new Settings()));
        Assert.True(new SettingsFile(this.FilePath).Save(settings));
        Assert.Equal(Json(settings), Json(new SettingsFile(this.FilePath).Load()));
    }

    [Fact]
    public void Remembers_ship_colours()
    {
        var settings = new Settings { MatchShip = false, DamageFlashes = false, HealthFlashes = 0, GearFlashes = false }
            .WithShipColor("DRAK", "#112233").WithShipColor("RSI", "#445566").WithShipColor("DRAK", "#FF8800").WithShipColor("RSI", null);
        Assert.True(new SettingsFile(this.FilePath).Save(settings));
        var loaded = new SettingsFile(this.FilePath).Load();
        Assert.False(loaded.MatchShip);
        Assert.False(loaded.DamageFlashes);
        Assert.Equal(0, loaded.HealthFlashes);
        Assert.False(loaded.GearFlashes);
        Assert.Equal(new KeyValuePair<string, string>("DRAK", "#FF8800"), Assert.Single(loaded.ShipColors));
    }

    // A file from version 0.3.0 to 0.5.0.
    [Fact]
    public void Keeps_the_settings_of_older_versions()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(this.FilePath));
        File.WriteAllText(this.FilePath, "{ \"X\": 0.4, \"Y\": 0.1, \"Opacity\": 0.7, \"Size\": 1.15 }");
        Assert.Equal(Json(new Settings { X = 0.4, Y = 0.1, Opacity = 0.7, Size = 1.15 }), Json(new SettingsFile(this.FilePath).Load()));
    }

    private static string Json(Settings settings) => JsonSerializer.Serialize(settings);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ \"ShipColors\": null }")]
    [InlineData("{ \"ShipColors\": 5 }")]
    [InlineData("{ \"X\": 0.")]
    [InlineData("{ \"HealthFlashes\": -5 }")]
    [InlineData("{ \"X\": -4, \"Y\": 7, \"Opacity\": 0, \"Size\": 900 }")]
    public void Uses_the_defaults_without_a_usable_file(string content)
    {
        if (content != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(this.FilePath));
            File.WriteAllText(this.FilePath, content);
        }

        Assert.Equal(Json(new Settings()), Json(new SettingsFile(this.FilePath).Load()));
    }

    [Fact]
    public void Starts_with_windows_only_when_chosen_and_follows_new_versions()
    {
        // A key of our own, so that the test never touches the real start-up list.
        var key = $@"Software\IER-Overlay-Test-{Guid.NewGuid():N}";
        try
        {
            string Command() => Registry.CurrentUser.OpenSubKey(key)?.GetValue("IER Overlay") as string;

            var old = new StartupEntry(key, @"C:\old version\IER-Overlay.exe");
            old.PointToThisVersion();
            Assert.False(old.Enabled);
            Assert.Null(Command());

            old.Enabled = true;
            Assert.True(old.Enabled);
            Assert.Equal("\"C:\\old version\\IER-Overlay.exe\"", Command());

            var current = new StartupEntry(key, @"C:\new\IER-Overlay.exe");
            current.PointToThisVersion();
            Assert.Equal("\"C:\\new\\IER-Overlay.exe\"", Command());

            current.Enabled = false;
            current.Enabled = false;
            Assert.False(current.Enabled);
        }
        finally
        {
            Registry.CurrentUser.DeleteSubKeyTree(key, false);
        }
    }
}
