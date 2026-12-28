using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

public class TravelTests
{
    private readonly TravelWatch _watch = new();

    private double? At(double second, float left, string destination = "Hurston")
    {
        var frame = Frames.Travelling(left);
        frame.Vehicle.State.QuantumTravel.Destination.DisplayName = destination;
        return this._watch.Read(frame, TimeSpan.FromSeconds(second));
    }

    [Fact]
    public void Goes_from_start_to_arrival()
    {
        Assert.Equal(0, this.At(1000, 80));
        Assert.Equal(0.25, this.At(1020, 60));
        Assert.Equal(0.5, this.At(1040, 40));
        Assert.Equal(1, this.At(1080, 0));
    }

    // The game may change its mind about the arrival.
    [Fact]
    public void Follows_a_corrected_arrival()
    {
        this.At(0, 100);
        Assert.Equal(0.5, this.At(20, 20));
    }

    [Fact]
    public void Starts_again_for_the_next_jump()
    {
        this.At(0, 80);
        this.At(40, 40);
        Assert.Null(this._watch.Read(Frames.Flying(), TimeSpan.FromSeconds(50)));
        Assert.Null(this._watch.Hold());
        Assert.Equal(0, this.At(60, 30));
        this.At(75, 15);
        Assert.Equal(0, this.At(80, 100, "Crusader"));
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(null)]
    public void Stays_in_place_without_a_time(float? left)
    {
        this.At(0, 80);
        this.At(40, 40);
        var frame = Frames.Travelling(left ?? 0);
        frame.Vehicle.State.QuantumTravel.Destination.DisplayName = "Hurston";
        if (left == null)
        {
            frame.Vehicle.State.QuantumTravel.ClearEtaSeconds();
            frame.Vehicle.State.QuantumTravel.Destination = null;
        }

        Assert.Equal(0.5, this._watch.Read(frame, TimeSpan.FromSeconds(41)));
        Assert.Equal(0.5, this._watch.Hold());
        Assert.Equal(0.75, this.At(60, 20));
    }

    [Fact]
    public void Waits_for_the_first_time()
    {
        Assert.Equal(0, this.At(0, 0));
        Assert.Equal(0, this.At(5, 60));
    }

    [Fact]
    public void Nothing_outside_a_jump()
    {
        Assert.Null(this._watch.Read(null, TimeSpan.Zero));
        var standing = Frames.Travelling();
        standing.Actor.State.Locomotion = ActorLocomotionState.OnFoot;
        Assert.Null(this._watch.Read(standing, TimeSpan.Zero));
        var menu = Frames.Travelling();
        menu.Game.State = GameState.FrontEnd;
        Assert.Null(this._watch.Read(menu, TimeSpan.Zero));
    }
}
