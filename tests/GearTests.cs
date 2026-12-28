using IerOverlay;
using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

using Gear = Sc.Game.Telemetry.V1.VehicleComponentDeploymentState;

public class GearTests
{
    private readonly GearWatch _watch = new();

    private static TelemetryStreamResponse Ship(Gear? gear = Gear.Retracted, float height = 10, float speed = 5, float climb = -1, bool landed = false)
    {
        var frame = Frames.Landed();
        var flight = frame.Vehicle.State.Flight;
        flight.State = new VehicleFlightState { IsLanded = landed };
        if (gear is { } state)
        {
            flight.State.Gear = state;
        }

        (flight.Instruments.RadarAltitude, flight.Instruments.Speed, flight.Instruments.VerticalSpeedIndicator) = (height, speed, climb);
        return frame;
    }

    private bool At(double second, TelemetryStreamResponse frame) => this._watch.Read(frame, TimeSpan.FromSeconds(second)) == Hit.OnGear;

    // The gear has been up for a minute.
    private static bool Warns(TelemetryStreamResponse frame)
    {
        var watch = new GearWatch();
        watch.Read(Ship(height: 500), TimeSpan.Zero);
        return !watch.Read(frame, TimeSpan.FromMinutes(1)).IsNone;
    }

    [Theory]
    [InlineData(29.9f, 5, -1, true)]
    [InlineData(30, 5, -1, false)]
    [InlineData(3.8f, 0, 0, true)]
    [InlineData(0, 5, -1, false)]
    [InlineData(-1, 5, -1, false)]
    [InlineData(float.NaN, 5, -1, false)]
    [InlineData(10, 49, -1, true)]
    [InlineData(10, 50, -1, false)]
    [InlineData(10, 5, 0.4f, true)]
    [InlineData(10, 5, 0.5f, false)]
    public void Low_slow_and_not_climbing(float height, float speed, float climb, bool expected) =>
        Assert.Equal(expected, Warns(Ship(height: height, speed: speed, climb: climb)));

    [Theory]
    [InlineData(Gear.Retracted, true)]
    [InlineData(Gear.Deploying, false)]
    [InlineData(Gear.Deployed, false)]
    [InlineData(Gear.Retracting, false)]
    [InlineData(Gear.Unspecified, false)]
    [InlineData(null, false)]
    public void Only_with_the_gear_up(Gear? gear, bool expected) => Assert.Equal(expected, Warns(Ship(gear)));

    [Fact]
    public void Only_in_a_flying_spaceship()
    {
        Assert.False(Warns(null));
        Assert.False(Warns(Ship(landed: true)));
        var changes = new Action<TelemetryStreamResponse>[]
        {
            f => f.Vehicle.State.Type = VehicleType.Ground,
            f => f.Vehicle.State.Flight.State = null,
            f => f.Vehicle.State.Flight.Instruments = null,
            f => f.Vehicle = null,
            f => f.Actor.State.Locomotion = ActorLocomotionState.OnFoot,
            f => f.Game.State = GameState.FrontEnd,
        };
        foreach (var change in changes)
        {
            var frame = Ship();
            change(frame);
            Assert.False(Warns(frame));
        }
    }

    [Fact]
    public void A_double_pulse_every_two_seconds()
    {
        this.At(0, Ship(height: 500));
        var pulses = Enumerable.Range(0, 200).Select(i => 10 + (i * 0.025)).Where(t => this.At(t, Ship())).ToArray();
        Assert.Equal(new[] { 10, 10.5, 12, 12.5, 14, 14.5 }, pulses.Select(t => Math.Round(t, 3)));
    }

    // Together with hits, there are still never more than two pulses a second.
    [Fact]
    public void Two_separate_pulses_on_the_screen()
    {
        var pulse = new FlashPulse();
        this.At(0, Ship(height: 500));
        var lit = new List<double>();
        var before = 0.0;
        for (var time = 10.0; time < 11.9; time += 0.025)
        {
            pulse.Add(this._watch.Read(Ship(), TimeSpan.FromSeconds(time)));
            var strength = pulse.At(TimeSpan.FromSeconds(time)).Strength;
            if (strength > before && before < 0.35)
            {
                lit.Add(Math.Round(time, 2));
            }

            before = strength;
        }

        Assert.Equal(new[] { 10, 10.5 }, lit);
    }

    // An Origin m80 in a hangar on 2026-12-27.
    [Fact]
    public void A_takeoff_does_not_flash_but_hovering_afterwards_does()
    {
        Assert.False(this.At(0, Ship(Gear.Deployed, 3.7f, 0, 0, landed: true)));
        Assert.False(this.At(4, Ship(Gear.Retracting, 5.1f, 0, 0)));
        Assert.False(this.At(8, Ship(Gear.Retracted, 13.6f, 6, 6.3f)));
        Assert.False(this.At(11, Ship(Gear.Retracted, 17.5f, 0, 0)));
        Assert.True(this.At(13, Ship(Gear.Retracted, 17.5f, 0, 0)));
        Assert.False(this.At(13.5, Ship(Gear.Deploying, 13.8f, 0, 0)));
        Assert.False(this.At(17, Ship(Gear.Deployed, 6, 5, -5.3f)));
    }

    [Fact]
    public void On_by_default() => Assert.True(new Settings().GearFlashes);
}
