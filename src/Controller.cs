namespace IerOverlay
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Drawing;
    using System.Linq;
    using System.Security;
    using System.Windows;
    using System.Windows.Threading;

    using IerOverlay.Game;
    using IerOverlay.Overlay;

    using Forms = System.Windows.Forms;

    // Twenty times a second, as often as the game sends data, decides whether the panel is visible, and what it shows. Also owns the tray menu.
    // While the game is closed it sleeps: nothing is refreshed until the game starts or the user changes something.
    internal sealed class Controller : IDisposable
    {
        private static readonly TimeSpan PreviewTime = TimeSpan.FromSeconds(4);
        private static readonly TimeSpan Refresh = TimeSpan.FromMilliseconds(50);

        // While the edges are lit, so that they fade smoothly.
        private static readonly TimeSpan FastRefresh = TimeSpan.FromMilliseconds(25);

        // Shown while the user changes a setting and there's no pilot to show.
        private static readonly IReadOnlyList<Stat> Example = new[]
        {
            new Stat("health", "HEALTH", "100", "%", 100),
            new Stat("oxygen", "OXYGEN", "100", "%", 100),
            new Stat("food", "FOOD", "75", "%", 75),
            new Stat("hydration", "HYDRATION", "50", "%", 50),
            new Stat("body_temperature", "BODY TEMP", "37.0", "\u00B0C"),
            new Stat("air", "AIR", "SAFE", Percent: 100, Columns: 1.25),
        };

        private static readonly Whereabouts ExamplePlace = new("Example location", "Example jurisdiction", false, 0);

        private readonly TelemetryClient _telemetry;
        private readonly SettingsFile _file;
        private readonly StartupEntry _startup;
        private readonly StatPanel _panel = new();
        private readonly OverlayWindow _window;
        private readonly DispatcherTimer _timer;
        private readonly EdgeLights _edges = new();
        private readonly DamageWatch _damage = new();
        private readonly HealthWatch _health = new();
        private readonly GearWatch _gear = new();
        private readonly TravelWatch _travel = new();
        private readonly WarningWatch _warnings = new();
        private readonly FlashPulse _pulse = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly Icon _icon;
        private readonly Forms.NotifyIcon _tray;
        private readonly Forms.ToolStripMenuItem _status = new() { Enabled = false };
        private readonly Forms.ToolStripMenuItem _show = new("Show overlay") { Checked = true, CheckOnClick = true };
        private readonly Forms.ToolStripMenuItem _move = new("Move panel") { CheckOnClick = true };

        private Settings _settings;
        private DateTime _previewUntil;
        private TimeSpan _flashPreviewUntil;

        // The last ship that the player controlled, so that its colour can also be set after standing up.
        private ShipMaker _maker;

        public Controller(Application app, TelemetryClient telemetry, SettingsFile file, StartupEntry startup)
        {
            this._telemetry = telemetry;
            this._file = file;
            this._startup = startup;
            this._settings = file.Load();
            this._window = new OverlayWindow(this._panel);
            this._window.Dropped += this.OnDropped;
            this._window.RightClicked += () => this._move.Checked = false;
            this._move.CheckedChanged += (_, _) => this.SetMoving(this._move.Checked);

            this._icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
            this._tray = new Forms.NotifyIcon { Icon = this._icon, ContextMenuStrip = this.BuildMenu(app), Visible = true };

            TryStartup(startup.PointToThisVersion);
            this.ApplyLook();
            this._timer = new DispatcherTimer(Refresh, DispatcherPriority.Normal, (_, _) => this.Tick(), app.Dispatcher);
            this._telemetry.LinkChanged += this.OnLinkChanged;
            this.Tick();
        }

        public void Dispose()
        {
            this._telemetry.LinkChanged -= this.OnLinkChanged;
            this._timer.Stop();
            this._tray.Dispose();
            this._icon?.Dispose();
        }

        private static String Describe(LinkState state) => state switch
        {
            LinkState.Offline => "Game not running",
            LinkState.Connecting => "Connecting to the game",
            LinkState.NoPassphrase => "No telemetry passphrase in the game",
            LinkState.Refused => "The game refused the passphrase",
            LinkState.Live => "Live",
            _ => "No new data from the game",
        };

        private static Boolean TryStartup(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or System.IO.IOException)
            {
                Log.Write($"Start with Windows couldn't be read or changed: {ex.GetType().Name}");
                return false;
            }
        }

        private Forms.ContextMenuStrip BuildMenu(Application app)
        {
            var opacity = this.Choices("Opacity", new[] { 1, 0.85, 0.7, 0.55, 0.4 }, s => s.Opacity, v => this._settings with { Opacity = v });
            var size = this.Choices("Size", new[] { 0.75, 0.9, 1, 1.15, 1.3, 1.5 }, s => s.Size, v => this._settings with { Size = v });

            var health = this.Choices("Low health flashes", new[] { 0, 0.1, 0.2, 0.3, 0.4, 0.5 }, s => s.HealthFlashes / 100.0, this.WithHealthFlashes);

            var startup = new Forms.ToolStripMenuItem("Start with Windows");
            startup.Click += (_, _) => TryStartup(() => this._startup.Enabled = !this._startup.Enabled);

            var streamer = new Forms.ToolStripMenuItem("Streamer mode", null, (_, _) => this.Change(this._settings with { StreamerMode = !this._settings.StreamerMode }));

            var flashes = new Forms.ToolStripMenuItem("Damage flashes", null, (_, _) => this.ToggleFlashes());
            var gear = new Forms.ToolStripMenuItem("Landing gear flashes", null, (_, _) => this.ToggleGearFlashes());

            var menu = new Forms.ContextMenuStrip();
            menu.Items.AddRange(new Forms.ToolStripItem[]
            {
                this._status,
                new Forms.ToolStripSeparator(),
                this._show,
                streamer,
                this.ItemsMenu(),
                Group(
                    "Position and look",
                    this._move,
                    new Forms.ToolStripMenuItem("Reset position", null, (_, _) => this.Change(this._settings with { X = Settings.DefaultX, Y = Settings.DefaultY })),
                    opacity,
                    size,
                    this.ColorMenu()),
                Group("Flashes", flashes, health, gear),
                new Forms.ToolStripSeparator(),
                startup,
                new Forms.ToolStripMenuItem("Reconnect", null, (_, _) => this._telemetry.ReconnectNow()),
                new Forms.ToolStripMenuItem("Exit", null, (_, _) => app.Shutdown()),
            });
            menu.Opening += (_, _) =>
            {
                streamer.Checked = this._settings.StreamerMode;
                flashes.Checked = this._settings.DamageFlashes;
                gear.Checked = this._settings.GearFlashes;
                TryStartup(() => startup.Checked = this._startup.Enabled);
            };
            return menu;
        }

        private static Forms.ToolStripMenuItem Group(String name, params Forms.ToolStripItem[] items)
        {
            var menu = new Forms.ToolStripMenuItem(name);
            menu.DropDownItems.AddRange(items);
            return menu;
        }

        // A submenu for each group, with a tick for everything that's shown. It stays open, so that several can be changed at once.
        private Forms.ToolStripMenuItem ItemsMenu()
        {
            var all = new Forms.ToolStripMenuItem("Show everything", null, (_, _) => this.Change(this._settings with { Hidden = Array.Empty<String>() }));
            var menu = Group("Show on panel");
            foreach (var group in PanelItems.Groups)
            {
                var items = group.Items.Select(i => new Forms.ToolStripMenuItem(i.Name) { Tag = i.Id }).ToArray();
                void Tick()
                {
                    foreach (var item in items)
                    {
                        item.Checked = !this._settings.Hidden.Contains((String)item.Tag);
                    }
                }

                foreach (var item in items)
                {
                    item.Click += (_, _) =>
                    {
                        this.Change(this._settings.WithHidden((String)item.Tag, item.Checked));
                        Tick();
                    };
                }

                var submenu = Group(group.Name, items);
                submenu.DropDownOpening += (_, _) => Tick();
                submenu.DropDown.Closing += (_, e) => e.Cancel = e.CloseReason == Forms.ToolStripDropDownCloseReason.ItemClicked;
                menu.DropDownItems.Add(submenu);
            }

            menu.DropDownItems.Add(new Forms.ToolStripSeparator());
            menu.DropDownItems.Add(all);
            return menu;
        }

        // A submenu of percentages, where 0 is called Off, with a tick at the current one.
        private Forms.ToolStripMenuItem Choices(String name, Double[] values, Func<Settings, Double> current, Func<Double, Settings> change)
        {
            var menu = new Forms.ToolStripMenuItem(name);
            foreach (var value in values)
            {
                menu.DropDownItems.Add(new Forms.ToolStripMenuItem(value == 0 ? "Off" : $"{value * 100:0}%", null, (_, _) => this.Change(change(value))) { Tag = value });
            }

            menu.DropDownOpening += (_, _) =>
            {
                foreach (Forms.ToolStripMenuItem item in menu.DropDownItems)
                {
                    item.Checked = Math.Abs((Double)item.Tag - current(this._settings)) < 0.001;
                }
            };
            return menu;
        }

        private Forms.ToolStripMenuItem ColorMenu()
        {
            var match = new Forms.ToolStripMenuItem("Match the ship", null, (_, _) => this.Change(this._settings with { MatchShip = !this._settings.MatchShip }));
            var pick = new Forms.ToolStripMenuItem("", null, (_, _) => this.PickColor(this._maker));
            var undo = new Forms.ToolStripMenuItem("", null, (_, _) => this.Change(this._settings.WithShipColor(this._maker.Code, null)));
            var menu = new Forms.ToolStripMenuItem("Colours");
            menu.DropDownItems.AddRange(new Forms.ToolStripItem[] { match, new Forms.ToolStripSeparator(), pick, undo });
            menu.DropDownOpening += (_, _) =>
            {
                var name = this._maker?.Name.Replace("&", "&&") ?? "a ship (sit in one first)";
                match.Checked = this._settings.MatchShip;
                pick.Text = $"Choose the colour for {name}...";
                pick.Enabled = this._maker != null;
                undo.Text = $"Undo the choice for {name}";
                undo.Enabled = this._maker != null && this._settings.ShipColors.ContainsKey(this._maker.Code);
            };
            return menu;
        }

        private void PickColor(ShipMaker maker)
        {
            var now = MakerColors.For(maker.Code, this._settings.ShipColors);
            using var dialog = new Forms.ColorDialog { FullOpen = true, Color = Color.FromArgb(now.R, now.G, now.B) };
            if (dialog.ShowDialog() == Forms.DialogResult.OK)
            {
                var color = MakerColors.Format(dialog.Color.R, dialog.Color.G, dialog.Color.B);
                this.Change(this._settings.WithShipColor(maker.Code, color) with { MatchShip = true });
            }
        }

        // Saves a choice, and shows the result for a moment, also while the game isn't the active window.
        private void Change(Settings settings)
        {
            this._settings = settings;
            if (!this._file.Save(settings))
            {
                Log.Write("The settings couldn't be saved");
            }

            this._previewUntil = DateTime.UtcNow + PreviewTime;
            this.ApplyLook();
            this.Tick();
        }

        // Shows every colour once when they are turned on: the shield from strong to weak, then the hull.
        private void ToggleFlashes()
        {
            this._pulse.Clear();
            if (!this._settings.DamageFlashes)
            {
                Hit[] example =
                {
                    Hit.OnBubble(ShieldLeft.Good), Hit.OnBubble(ShieldLeft.Below50), Hit.OnBubble(ShieldLeft.Below25), Hit.OnHull,
                };
                this.ShowExample(example);
            }

            this.Change(this._settings with { DamageFlashes = !this._settings.DamageFlashes });
        }

        // Shows one double pulse when they are turned on.
        private void ToggleGearFlashes()
        {
            this._pulse.Clear();
            if (!this._settings.GearFlashes)
            {
                this.ShowExample(Hit.OnGear, Hit.OnGear);
            }

            this.Change(this._settings with { GearFlashes = !this._settings.GearFlashes });
        }

        // Shows an example, unless they are turned off.
        private Settings WithHealthFlashes(Double below)
        {
            this._pulse.Clear();
            if (below > 0)
            {
                this.ShowExample(Hit.OnPilot);
            }

            return this._settings with { HealthFlashes = (Int32)Math.Round(below * 100) };
        }

        private void ShowExample(params Hit[] example)
        {
            this._pulse.Play(example);

            // One pulse more, because each one ends at a refresh.
            this._flashPreviewUntil = this._clock.Elapsed + ((example.Length + 1) * FlashPulse.Length);
        }

        private void ApplyLook()
        {
            this._window.Opacity = this._settings.Opacity;
            this._panel.SetSize(this._settings.Size);
        }

        private void SetMoving(Boolean moving)
        {
            this._window.AcceptsMouse = moving;
            this._panel.SetMoving(moving);
            this.Tick();
        }

        private void OnDropped(Int32 x, Int32 y)
        {
            var (partX, partY) = Placement.ToParts(Area(), x, y);
            this.Change(this._settings with { X = partX, Y = partY });
        }

        // The game's window, or the main monitor while the game isn't visible.
        private static ScreenArea Area()
        {
            if (GameWindow.Find(false) is { } area)
            {
                return area;
            }

            var screen = Forms.Screen.PrimaryScreen.Bounds;
            return new ScreenArea(screen.X, screen.Y, screen.Width, screen.Height);
        }

        // Comes from the telemetry's thread.
        private void OnLinkChanged() => this._timer.Dispatcher.BeginInvoke(this.Tick);

        private void Tick()
        {
            var state = this._telemetry.State;
            var flashing = this.Flash(state);
            var text = $"IER Overlay {App.Version}: {Describe(state)}";
            if (this._status.Text != text)
            {
                this._status.Text = text;
                this._tray.Text = text;
            }

            var stats = state is LinkState.Live or LinkState.Stale ? PanelContent.Read(this._telemetry.Frame) : null;
            var maker = stats == null ? null : ShipMaker.Read(this._telemetry.Frame);
            this._maker = maker ?? this._maker;
            this._panel.SetAccent(MakerColors.For(this._settings.MatchShip ? maker?.Code : null, this._settings.ShipColors));

            // Also read while the panel is hidden, so that the start of a jump isn't missed.
            var travel = state == LinkState.Stale ? this._travel.Hold() : this._travel.Read(this._telemetry.Frame, this._clock.Elapsed);
            var warnings = state == LinkState.Stale ? this._warnings.Current : this._warnings.Read(this._telemetry.Frame, this._clock.Elapsed);

            var full = stats == null ? new PanelData(Example, ExamplePlace)
                : new PanelData(
                    stats, Whereabouts.Read(this._telemetry.Frame), travel, LandedReminder.Read(this._telemetry.Frame), warnings, DriveStart.Read(this._telemetry.Frame));
            var data = full.Without(this._settings.Hidden, this._settings.StreamerMode);

            // There must be something to take hold of.
            data = data.IsEmpty && this._move.Checked ? new PanelData(Example, ExamplePlace) : data;

            var changing = this._move.Checked || DateTime.UtcNow < this._previewUntil;

            // Asleep while the game is closed. OnLinkChanged wakes it, and so does every choice in the tray menu that shows something.
            this._timer.IsEnabled = state != LinkState.Offline || changing || flashing;

            var area = data.IsEmpty ? null
                : changing ? Area()
                : this._show.Checked && stats != null ? GameWindow.Find(true)
                : null;
            if (area == null)
            {
                if (this._window.IsVisible)
                {
                    this._window.Hide();
                }

                return;
            }

            this._panel.Update(data, stats != null && state == LinkState.Stale);
            if (!this._window.IsVisible)
            {
                this.Place(area.Value);
                this._window.Show();
            }

            // Also after showing it: WPF may move a window, and only then knows its size.
            this._window.UpdateLayout();
            this.Place(area.Value);
        }

        // Lights the edges of the game where the ship is being hit, while the pilot's health is low, and before a landing with the gear up.
        // Returns whether there is still something to show.
        private Boolean Flash(LinkState state)
        {
            var now = this._clock.Elapsed;
            var preview = now < this._flashPreviewUntil;
            var area = preview ? Area() : this._show.Checked && (this._settings.DamageFlashes || this._settings.HealthFlashes > 0 || this._settings.GearFlashes) ? GameWindow.Find(true) : null;
            var live = area != null && state == LinkState.Live;
            if (!live || !this._settings.DamageFlashes)
            {
                this._damage.Reset();
            }
            else
            {
                this._pulse.Add(this._damage.Read(this._telemetry.Frame));
            }

            if (live)
            {
                this._pulse.Add(this._health.Read(this._telemetry.Frame, this._settings.HealthFlashes, now));
                this._pulse.Add(this._settings.GearFlashes ? this._gear.Read(this._telemetry.Frame, now) : default);
            }

            if (area == null)
            {
                this._pulse.Clear();
            }

            var (hit, strength) = this._pulse.At(now);
            if (area is { } game && strength > 0)
            {
                this._edges.Show(game, hit, strength);
            }
            else
            {
                this._edges.Hide();
            }

            var refresh = strength > 0 ? FastRefresh : Refresh;
            if (this._timer != null && this._timer.Interval != refresh)
            {
                this._timer.Interval = refresh;
            }

            return preview || strength > 0;
        }

        private void Place(ScreenArea area)
        {
            if (!this._window.IsDragged)
            {
                var (width, height) = this._window.PixelSize;
                var (x, y) = Placement.ToPixels(area, this._settings.X, this._settings.Y, width, height);
                this._window.Place(x, y);
            }
        }
    }
}
