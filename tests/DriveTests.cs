using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

public class DriveTests
{
    private static TelemetryStreamResponse Ship(float spool, float calibration, QuantumTravelState state = QuantumTravelState.Idle)
    {
        var frame = Frames.Flying();
        frame.Vehicle.State.QuantumTravel = new VehicleQuantumTravel { State = state, SpoolRatio = spool, CalibrationRatio = calibration };
        return frame;
    }

    // The first five are from an Origin m80 on 2026-12-27.
    [Theory]
    [InlineData(0.069f, 0, 6, 0, false)]
    [InlineData(0.920f, 0.770f, 92, 77, false)]
    [InlineData(1, 0.853f, 100, 85, false)]
    [InlineData(1, 1, 100, 100, true)]
    [InlineData(1, 0.090f, 100, 9, false)]
    [InlineData(0.9999f, 1, 99, 100, false)]
    [InlineData(float.NaN, 0.5f, 0, 50, false)]
    [InlineData(1.5f, 1.5f, 100, 100, true)]
    public void Getting_ready(float spool, float calibration, int spoolPercent, int calibrationPercent, bool ready)
    {
        var start = DriveStart.Read(Ship(spool, calibration));
        Assert.Equal(new DriveStart(spoolPercent, calibrationPercent), start);
        Assert.Equal(ready, start.IsReady);
        Assert.Equal(start, DriveStart.Read(Ship(spool, calibration, QuantumTravelState.Aligning)));
    }

    [Theory]
    [InlineData(0, 0, QuantumTravelState.Idle)]
    [InlineData(1, 0, QuantumTravelState.Idle)]
    [InlineData(1, 1, QuantumTravelState.Traveling)]
    [InlineData(0.5f, 0, QuantumTravelState.Cooldown)]
    [InlineData(0.5f, 0, QuantumTravelState.Off)]
    public void Nothing_to_show(float spool, float calibration, QuantumTravelState state) => Assert.Null(DriveStart.Read(Ship(spool, calibration, state)));

    [Fact]
    public void Only_in_control_of_a_ship_with_a_drive()
    {
        Assert.Null(DriveStart.Read(null));
        var changes = new Action<TelemetryStreamResponse>[]
        {
            f => f.Vehicle.State.QuantumTravel = null,
            f => f.Vehicle = null,
            f => f.Actor.State.Locomotion = ActorLocomotionState.OnFoot,
            f => f.Game.State = GameState.FrontEnd,
        };
        foreach (var change in changes)
        {
            var frame = Ship(0.5f, 0.5f);
            change(frame);
            Assert.Null(DriveStart.Read(frame));
        }
    }
}
