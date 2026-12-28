using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

public class LandedTests
{
    private static string Read(TelemetryStreamResponse frame) => LandedReminder.Read(frame) is { } r
        ? string.Join(", ", new[] { r.Repair, r.Refuel, r.Rearm }.Where(n => n != null).Select(n => $"{n.Text} {n.Level}"))
        : null;

    // The values of a real Ironclad on 2026-12-27.
    [Fact]
    public void An_undamaged_ship() => Assert.Equal("REFUEL 62% Normal, REARM Normal", Read(Frames.Landed()));

    [Fact]
    public void Everything_is_low() => Assert.Equal("REPAIR 40% Low, REFUEL 8% Critical, REARM Critical", Read(Frames.Landed(0.4f, 0.08f, 0)));

    [Theory]
    [InlineData(0.89f, true)]
    [InlineData(0.9f, false)]
    [InlineData(float.NaN, false)]
    public void Refuel_only_when_it_is_worth_it(float quantum, bool expected) =>
        Assert.Equal(expected, LandedReminder.Read(Frames.Landed(quantum: quantum)).Refuel != null);

    [Fact]
    public void The_lower_tank_counts()
    {
        var frame = Frames.Landed();
        frame.Vehicle.State.Flight.Instruments.HydrogenFuel = 0.3f;
        Assert.Equal(30, LandedReminder.Read(frame).Refuel.Percent);
        frame.Vehicle.State.Flight.Instruments.ClearQuantumFuel();
        Assert.Equal(30, LandedReminder.Read(frame).Refuel.Percent);
    }

    [Fact]
    public void Nothing_for_a_full_ship_without_weapons()
    {
        var frame = Frames.Landed(quantum: 1);
        frame.Weapons = null;
        Assert.Null(LandedReminder.Read(frame));
        frame.Vehicle.State.ClearHealth();
        Assert.Null(LandedReminder.Read(frame));
    }

    [Fact]
    public void Only_for_a_landed_ship_that_the_player_controls()
    {
        Assert.Null(LandedReminder.Read(null));
        Assert.Null(LandedReminder.Read(Frames.Fighting()));
        var changes = new Action<TelemetryStreamResponse>[]
        {
            f => f.Vehicle.State.Flight.State.IsLanded = false,
            f => f.Vehicle.State.Type = VehicleType.Ground,
            f => f.Vehicle = null,
            f => f.Actor.State.Locomotion = ActorLocomotionState.OnFoot,
            f => f.Game.State = GameState.FrontEnd,
            f => f.Vehicle.State.QuantumTravel.State = QuantumTravelState.Traveling,
        };
        foreach (var change in changes)
        {
            var frame = Frames.Landed();
            change(frame);
            Assert.Null(LandedReminder.Read(frame));
        }
    }
}
