using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

using Door = Sc.Game.Telemetry.V1.VehicleDoorState.Types.DoorOpenState;
using Light = Sc.Game.Telemetry.V1.VehicleAnnunciator.Types.AnnunciatorState;

public class WarningTests
{
    private static TelemetryStreamResponse With(VehicleAnnunciator lights)
    {
        var frame = Frames.Flying();
        frame.Vehicle.State.Annunciators = lights;
        return frame;
    }

    [Theory]
    [InlineData(Light.Unspecified, Level.Normal)]
    [InlineData(Light.Nominal, Level.Normal)]
    [InlineData(Light.Off, Level.Normal)]
    [InlineData(Light.MinorFlashing, Level.Low)]
    [InlineData(Light.MinorOn, Level.Low)]
    [InlineData(Light.MajorFlashing, Level.Critical)]
    [InlineData(Light.MajorOn, Level.Critical)]
    public void Every_light(Light light, Level expected)
    {
        Assert.Equal(expected, SystemWarnings.Read(With(new VehicleAnnunciator { Pwr = light }))?.Power ?? Level.Normal);
        Assert.Equal(expected == Level.Normal, SystemWarnings.Read(With(new VehicleAnnunciator { Pwr = light })) == null);
    }

    [Fact]
    public void Every_system_has_its_own_light()
    {
        const Level N = Level.Normal;
        const Level C = Level.Critical;
        Assert.Equal(new SystemWarnings(C, N, N, N, N, N, N), SystemWarnings.Read(With(new VehicleAnnunciator { Pwr = Light.MajorOn })));
        Assert.Equal(new SystemWarnings(N, C, N, N, N, N, N), SystemWarnings.Read(With(new VehicleAnnunciator { Thr = Light.MajorOn })));
        Assert.Equal(new SystemWarnings(N, N, C, N, N, N, N), SystemWarnings.Read(With(new VehicleAnnunciator { Cool = Light.MajorOn })));
        Assert.Equal(new SystemWarnings(N, N, N, C, N, N, N), SystemWarnings.Read(With(new VehicleAnnunciator { Qdrv = Light.MajorOn })));
        Assert.Equal(new SystemWarnings(N, N, N, N, C, N, N), SystemWarnings.Read(With(new VehicleAnnunciator { Radr = Light.MajorOn })));
        Assert.Equal(new SystemWarnings(N, N, N, N, N, C, N), SystemWarnings.Read(With(new VehicleAnnunciator { Shld = Light.MajorOn })));
    }

    // The panel shows these in another way, or not at all.
    [Fact]
    public void Not_for_the_other_lights() => Assert.Null(SystemWarnings.Read(With(new VehicleAnnunciator
    {
        Wpn = Light.MajorOn, Prox = Light.MajorOn, Hit = Light.MajorFlashing, Misl = Light.MajorFlashing,
    })));

    [Fact]
    public void Only_in_control_of_a_vehicle()
    {
        var lights = new VehicleAnnunciator { Pwr = Light.MajorOn };
        Assert.Null(SystemWarnings.Read(null));
        Assert.Null(SystemWarnings.Read(With(null)));
        var onFoot = With(lights);
        onFoot.Actor.State.Locomotion = ActorLocomotionState.OnFoot;
        Assert.Null(SystemWarnings.Read(onFoot));
        var menu = With(lights);
        menu.Game.State = GameState.FrontEnd;
        Assert.Null(SystemWarnings.Read(menu));
        var travelling = Frames.Travelling();
        travelling.Vehicle.State.Annunciators = lights;
        Assert.NotNull(SystemWarnings.Read(travelling));
    }

    // An Origin m80 with a damaged shield generator on 2026-12-27, first switching from NAV to SCM.
    [Fact]
    public void Waits_until_a_light_stays_on()
    {
        var watch = new WarningWatch();
        SystemWarnings At(double second, Light shield) =>
            watch.Read(With(new VehicleAnnunciator { Shld = shield, Cool = Light.Off, Qdrv = Light.Off }), TimeSpan.FromSeconds(second));

        Assert.Null(At(0, Light.Off));
        Assert.Null(At(0.3, Light.MajorOn));
        Assert.Null(At(0.4, Light.MinorOn));
        Assert.Null(At(0.5, Light.Nominal));
        Assert.Null(At(10, Light.MinorOn));
        Assert.Null(At(11.9, Light.MinorOn));
        Assert.Equal(Level.Low, At(12, Light.MinorOn).Shields);
        Assert.Equal(Level.Critical, At(12.1, Light.MajorOn).Shields);
        Assert.Equal(Level.Critical, watch.Current.Shields);
        Assert.Null(At(13, Light.Nominal));
        Assert.Null(At(13.1, Light.MinorOn));
        Assert.Null(watch.Read(null, TimeSpan.FromSeconds(20)));
        Assert.Null(watch.Current);
    }

    private static TelemetryStreamResponse Doors(Door doors, bool landed = false)
    {
        var frame = Frames.Landed();
        frame.Vehicle.State.Flight.State.IsLanded = landed;
        frame.Vehicle.State.Doors = new VehicleDoorState { OpenState = doors };
        return frame;
    }

    [Fact]
    public void Open_doors_only_in_flight()
    {
        Assert.Equal(SystemWarnings.None with { Doors = Level.Low }, SystemWarnings.Read(Doors(Door.Opened)));
        Assert.Null(SystemWarnings.Read(Doors(Door.Opened, landed: true)));
        Assert.Null(SystemWarnings.Read(Doors(Door.Closed)));
        Assert.Null(SystemWarnings.Read(Doors(Door.Unspecified)));
        var changes = new Action<VehicleState>[] { s => s.Doors = null, s => s.Flight.State = null, s => s.Type = VehicleType.Ground };
        foreach (var change in changes)
        {
            var frame = Doors(Door.Opened);
            change(frame.Vehicle.State);
            Assert.Null(SystemWarnings.Read(frame));
        }
    }

    [Fact]
    public void Open_doors_appear_after_takeoff_and_go_when_closed()
    {
        var watch = new WarningWatch();
        SystemWarnings At(double second, TelemetryStreamResponse frame) => watch.Read(frame, TimeSpan.FromSeconds(second));
        Assert.Null(At(0, Doors(Door.Opened, landed: true)));
        Assert.Null(At(60, Doors(Door.Opened)));
        Assert.Null(At(61.9, Doors(Door.Opened)));
        Assert.Equal(Level.Low, At(62, Doors(Door.Opened)).Doors);
        Assert.Null(At(63, Doors(Door.Closed)));
    }

    // The game kept sending "unlocked" on 2026-12-27, whatever the pilot did.
    [Fact]
    public void Nothing_about_the_lock()
    {
        var frame = Doors(Door.Closed);
        frame.Vehicle.State.Doors.LockState = VehicleDoorState.Types.DoorLockState.Unlocked;
        Assert.Null(SystemWarnings.Read(frame));
    }
}
