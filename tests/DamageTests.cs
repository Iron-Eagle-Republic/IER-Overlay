using IerOverlay.Game;
using IerOverlay.Overlay;

using Sc.Game.Telemetry.V1;

using Xunit;

using Color = System.Windows.Media.Color;
using Light = Sc.Game.Telemetry.V1.VehicleAnnunciator.Types.AnnunciatorState;

public class DamageTests
{
    private static readonly Hit None = default;

    private readonly DamageWatch _watch = new();

    private Hit Next(float[] faces, float hull = 1, Light shieldLight = Light.Nominal, string ship = "DRAK_Corsair", VehicleMasterMode mode = VehicleMasterMode.Scm)
    {
        var state = new VehicleState { ClassName = ship, Health = hull, Shields = new VehicleShields { Faces = { faces } }, MasterMode = new VehicleMasterModeState { Mode = mode } };
        state.Annunciators = new VehicleAnnunciator { Hit = Light.Nominal, Shld = shieldLight };
        return this._watch.Read(new TelemetryStreamResponse { Vehicle = new VehicleFrame { State = state } });
    }

    [Theory]
    [InlineData(0, Edge.Top)]
    [InlineData(1, Edge.Bottom)]
    [InlineData(2, Edge.Left)]
    [InlineData(3, Edge.Right)]
    public void A_quadrant_lights_only_the_side_that_is_hit(int face, Edge expected)
    {
        var faces = new float[] { 1, 1, 1, 1 };
        Assert.Equal(None, this.Next(faces));
        faces[face] = 0.99f;
        var hit = this.Next(faces);
        Assert.All(Enum.GetValues<Edge>(), e => Assert.Equal(e == expected ? ShieldLeft.Good : ShieldLeft.None, hit[e]));
        Assert.False(hit.Hull);
        Assert.Equal(None, this.Next(faces));
    }

    [Fact]
    public void Each_side_has_its_own_state_and_a_recharging_side_stays_dark()
    {
        this.Next(new[] { 0.6f, 0.5f, 0.3f, 0.4f });
        Assert.Equal(new Hit(ShieldLeft.Good, ShieldLeft.None, ShieldLeft.Below50, ShieldLeft.Below25, false), this.Next(new[] { 0.55f, 0.6f, 0.29f, 0 }));
    }

    [Theory]
    [InlineData(0.5f, ShieldLeft.Good)]
    [InlineData(0.49f, ShieldLeft.Below50)]
    [InlineData(0.25f, ShieldLeft.Below50)]
    [InlineData(0.24f, ShieldLeft.Below25)]
    [InlineData(0, ShieldLeft.Below25)]
    public void A_bubble_lights_every_side_by_what_is_left(float left, ShieldLeft expected)
    {
        this.Next(new[] { 1f });
        Assert.Equal(Hit.OnBubble(expected), this.Next(new[] { left }));
    }

    [Fact]
    public void The_shield_is_blue_then_purple_then_yellow_and_the_hull_is_red()
    {
        // The strongest parts of each colour.
        static string Name(Color? color) => color is not { } c ? "dark" : $"{(c.R > 150 ? "R" : "")}{(c.G > 150 ? "G" : "")}{(c.B > 150 ? "B" : "")}";
        Assert.Equal("GB", Name(EdgeLights.ColorOf(Hit.OnBubble(ShieldLeft.Good), Edge.Left)));
        Assert.Equal("RB", Name(EdgeLights.ColorOf(Hit.OnBubble(ShieldLeft.Below50), Edge.Left)));
        Assert.Equal("RG", Name(EdgeLights.ColorOf(Hit.OnBubble(ShieldLeft.Below25), Edge.Left)));
        Assert.Equal("R", Name(EdgeLights.ColorOf(Hit.OnHull, Edge.Left)));
        Assert.All(Enum.GetValues<Edge>(), e => Assert.Equal("RG", Name(EdgeLights.ColorOf(Hit.OnPilot, e))));
        Assert.All(Enum.GetValues<Edge>(), e => Assert.Equal("R", Name(EdgeLights.ColorOf(Hit.OnGear, e))));
        Assert.Equal("dark", Name(EdgeLights.ColorOf(new Hit(ShieldLeft.Good, default, default, default, false), Edge.Left)));
    }

    [Fact]
    public void Hull_damage_is_seen_also_when_the_shield_is_down()
    {
        this.Next(new[] { 0f, 1, 1, 1 });
        Assert.Equal(Hit.OnHull, this.Next(new[] { 0f, 1, 1, 1 }, 0.9991f));
    }

    // Recorded in the game. The hit warning light stayed off.
    [Fact]
    public void Every_hit_on_a_cutlass_black_lights_every_side()
    {
        this.Next(new[] { 1f }, ship: "DRAK_Cutlass_Black");
        foreach (var level in new[] { 0.9182f, 0.8364f, 0.7547f, 0.6729f })
        {
            Assert.Equal(Hit.OnBubble(ShieldLeft.Good), this.Next(new[] { level }, ship: "DRAK_Cutlass_Black"));
            Assert.Equal(None, this.Next(new[] { level }, ship: "DRAK_Cutlass_Black"));
        }
    }

    [Fact]
    public void Turning_the_shields_off_is_not_a_hit()
    {
        this.Next(new[] { 1f });
        Assert.Equal(None, this.Next(new[] { 0f }, shieldLight: Light.Off));
    }

    [Fact]
    public void Another_ship_or_nav_mode_or_no_ship_is_not_a_hit()
    {
        this.Next(new[] { 1f });
        Assert.Equal(None, this.Next(new[] { 0.2f }, 0.3f, ship: "RSI_Aurora"));
        Assert.Equal(None, this.Next(new[] { 0f }, 0.3f, ship: "RSI_Aurora", mode: VehicleMasterMode.Navigation));
        Assert.Equal(None, this._watch.Read(new TelemetryStreamResponse()));
        Assert.Equal(None, this._watch.Read(null));
        Assert.Equal(None, this.Next(new[] { 0.1f }, 0.1f, ship: "RSI_Aurora"));
    }

    [Fact]
    public void Constant_hits_never_pulse_more_than_twice_a_second()
    {
        var pulse = new FlashPulse();
        var (starts, before) = (0, 0.0);
        for (var time = 0; time < 10_000; time += 25)
        {
            pulse.Add(time % 300 == 0 ? Hit.OnHull : Hit.OnBubble(time % 100 == 0 ? ShieldLeft.Good : ShieldLeft.Below25));
            var strength = pulse.At(TimeSpan.FromMilliseconds(time)).Strength;
            Assert.InRange(strength, 0, 1);
            starts += strength > before && before < 0.35 ? 1 : 0;
            before = strength;
        }

        Assert.InRange(starts, 18, 20);
    }

    [Fact]
    public void One_hit_gives_one_pulse_that_starts_at_once()
    {
        var pulse = new FlashPulse();
        Assert.Equal(0, pulse.At(TimeSpan.Zero).Strength);
        pulse.Add(Hit.OnBubble(ShieldLeft.Good));
        Assert.True(pulse.At(TimeSpan.FromMilliseconds(50)).Strength > 0);
        Assert.Equal(0, pulse.At(TimeSpan.FromMilliseconds(551)).Strength);
    }

    [Fact]
    public void Hits_during_a_pulse_are_shown_in_the_next_one_with_the_weakest_state()
    {
        var pulse = new FlashPulse();
        pulse.Add(Hit.OnBubble(ShieldLeft.Good));
        pulse.At(TimeSpan.Zero);
        pulse.Add(Hit.OnBubble(ShieldLeft.Below25));
        pulse.Add(Hit.OnBubble(ShieldLeft.Below50));
        Assert.Equal(Hit.OnBubble(ShieldLeft.Good), pulse.At(TimeSpan.FromMilliseconds(499)).Hit);
        Assert.Equal(Hit.OnBubble(ShieldLeft.Below25), pulse.At(TimeSpan.FromMilliseconds(500)).Hit);
    }

    [Fact]
    public void An_example_shows_one_pulse_for_each()
    {
        var pulse = new FlashPulse();
        pulse.Play(Hit.OnBubble(ShieldLeft.Good), Hit.OnHull);
        Assert.Equal(Hit.OnBubble(ShieldLeft.Good), pulse.At(TimeSpan.Zero).Hit);
        Assert.Equal(Hit.OnHull, pulse.At(TimeSpan.FromMilliseconds(510)).Hit);
        Assert.Equal(0, pulse.At(TimeSpan.FromMilliseconds(1020)).Strength);
    }

    [Fact]
    public void Strips_lie_along_the_edges_of_the_game()
    {
        var game = new ScreenArea(100, -1440, 3440, 1440);
        Assert.Equal(new ScreenArea(100, -1440, 3440, 101), EdgeLights.Strip(game, Edge.Top));
        Assert.Equal(new ScreenArea(100, -101, 3440, 101), EdgeLights.Strip(game, Edge.Bottom));
        Assert.Equal(new ScreenArea(100, -1440, 101, 1440), EdgeLights.Strip(game, Edge.Left));
        Assert.Equal(new ScreenArea(3439, -1440, 101, 1440), EdgeLights.Strip(game, Edge.Right));
    }
}
