using IerOverlay;
using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

public class HealthTests
{
    private readonly HealthWatch _watch = new();

    private static TelemetryStreamResponse OnFoot(float health, float max = 100)
    {
        var frame = Frames.Flying(health);
        frame.Vehicle = null;
        frame.Actor.State.Locomotion = ActorLocomotionState.OnFoot;
        frame.Actor.Vitals.Health.Max = max;
        return frame;
    }

    private bool Warns(TelemetryStreamResponse frame, int below = 30) => new HealthWatch().Read(frame, below, TimeSpan.Zero) == Hit.OnPilot;

    [Theory]
    [InlineData(30, 30, false)]
    [InlineData(29, 30, true)]
    [InlineData(29, 20, false)]
    [InlineData(9, 10, true)]
    [InlineData(49, 50, true)]
    [InlineData(1, 0, false)]
    [InlineData(0, 30, false)]
    [InlineData(float.NaN, 30, false)]
    public void Warns_below_the_chosen_level(float health, int below, bool expected) => Assert.Equal(expected, this.Warns(OnFoot(health), below));

    [Fact]
    public void The_default_is_30() => Assert.Equal(30, new Settings().HealthFlashes);

    // An injury lowers the maximum. The panel shows 100% then.
    [Fact]
    public void A_lower_maximum_is_not_low_health() => Assert.False(this.Warns(OnFoot(25, 25)));

    [Fact]
    public void Not_in_control_of_a_ship_or_in_the_menus()
    {
        Assert.False(this.Warns(Frames.Flying(10)));
        Assert.False(this.Warns(Frames.Fighting()));
        var menu = OnFoot(10);
        menu.Game.State = GameState.FrontEnd;
        Assert.False(this.Warns(menu));
        Assert.False(this.Warns(null));
    }

    [Fact]
    public void Repeats_every_two_seconds_until_healed()
    {
        var pulses = Enumerable.Range(0, 200).Count(i => !this._watch.Read(OnFoot(10), 30, TimeSpan.FromMilliseconds(i * 50)).IsNone);
        Assert.Equal(5, pulses);
        Assert.True(this._watch.Read(OnFoot(80), 30, TimeSpan.FromSeconds(20)).IsNone);
    }
}
