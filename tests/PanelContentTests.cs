using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

internal static class Frames
{
    public static TelemetryStreamResponse Flying(float health = 100, float food = 80, float thirst = 80, float temperature = 37) => new()
    {
        Game = new GameFrame { State = GameState.InGame },
        Actor = new ActorFrame
        {
            State = new ActorState { Locomotion = ActorLocomotionState.Seated, CrewRole = ActorCrewRole.Pilot },
            Vitals = new ActorVitals
            {
                Health = new Gauge { Current = health, Max = 100 },
                Oxygen = new Gauge { Current = 100, Max = 100 },
                Hunger = new Gauge { Current = food, Max = 100 },
                Thirst = new Gauge { Current = thirst, Max = 100 },
                BodyTemperature = new Gauge { Current = temperature, Max = 50 },
            },
        },
        Vehicle = new VehicleFrame
        {
            State = new VehicleState
            {
                Type = VehicleType.Spaceship,
                Health = 0.9f,
                Shields = new VehicleShields { Level = 0.8f, Faces = { 1, 0.6f } },
                QuantumTravel = new VehicleQuantumTravel { State = QuantumTravelState.Idle },
                Flight = new VehicleFlight
                {
                    Instruments = new VehicleFlightInstruments { HydrogenFuel = 0.7f, QuantumFuel = 0.15f, Boost = new VehicleThrusterBoost { Reserves = 1 } },
                },
            },
        },
    };

    public static TelemetryStreamResponse OnFoot(bool breathable)
    {
        var frame = Flying();
        frame.Vehicle = null;
        frame.Actor.State.Locomotion = ActorLocomotionState.OnFoot;
        frame.Actor.Environment = new ActorEnvironment { BreathableAtmosphere = breathable };
        return frame;
    }

    public static TelemetryStreamResponse Travelling(float seconds = 83.2f, double metres = 12_345_678_901)
    {
        var frame = Flying();
        frame.Vehicle.State.QuantumTravel = new VehicleQuantumTravel
        {
            State = QuantumTravelState.Traveling,
            Destination = new LocationName { DisplayName = "Everus Harbor Station Above Hurston" },
            EtaSeconds = seconds,
            RemainingDistanceM = metres,
        };
        return frame;
    }

    public static TelemetryStreamResponse Fighting(float hydrogen = 0.7f, float quantum = 0.6f)
    {
        var frame = Flying();
        frame.Vehicle.State.MasterMode = new VehicleMasterModeState { Mode = VehicleMasterMode.Scm, Spooled = true };
        frame.Vehicle.State.Flight.Instruments.HydrogenFuel = hydrogen;
        frame.Vehicle.State.Flight.Instruments.QuantumFuel = quantum;
        frame.Weapons = new WeaponsFrame
        {
            Weapons = { new WeaponState { ReadyToFire = true }, new WeaponState { ReadyToFire = true }, new WeaponState() },
            Countermeasures =
            {
                new Countermeasures { Type = Countermeasures.Types.CountermeasureType.Decoy, Amount = 24 },
                new Countermeasures { Type = Countermeasures.Types.CountermeasureType.Decoy, Amount = 12 },
                new Countermeasures { Type = Countermeasures.Types.CountermeasureType.Noise, Amount = 0 },
            },
        };
        return frame;
    }

    public static TelemetryStreamResponse Landed(float hull = 1, float quantum = 0.62f, uint noise = 30)
    {
        var frame = Fighting(hydrogen: 0.96f, quantum: quantum);
        frame.Vehicle.State.Health = hull;
        frame.Vehicle.State.Flight.State = new VehicleFlightState { IsLanded = true };
        frame.Weapons.Countermeasures[2].Amount = noise;
        return frame;
    }

    public static TelemetryStreamResponse Quadrant(float front, float back, float left, float right)
    {
        var frame = Fighting();
        frame.Vehicle.State.Shields = new VehicleShields { Level = (front + back + left + right) / 4, Faces = { front, back, left, right } };
        return frame;
    }
}

public class PanelContentTests
{
    private const string ShipView = "SHIELDS 80%, HULL 90%, HYDROGEN 70%, QT FUEL 15%, BOOST 100%";

    private static string Read(TelemetryStreamResponse frame) =>
        string.Join(", ", PanelContent.Read(frame).Select(s => $"{s.Label} {s.Value}{s.Unit}"));

    [Fact]
    public void Shows_the_ship_in_a_seat() => Assert.Equal(ShipView, Read(Frames.Flying()));

    [Fact]
    public void Shows_combat_in_scm_mode()
    {
        var stats = PanelContent.Read(Frames.Fighting());
        Assert.Equal("SHIELDS 80%, HULL 90%, WEAPONS 2/3, DECOYS 36, NOISE 0, BOOST 100%", Read(Frames.Fighting()));
        Assert.Equal(new[] { Level.Normal, Level.Normal, Level.Low, Level.Normal, Level.Critical, Level.Normal }, stats.Select(s => s.Level));
    }

    [Theory]
    [InlineData(VehicleMasterMode.Unspecified)]
    [InlineData(VehicleMasterMode.Stealth)]
    public void Shows_the_ship_in_the_other_modes(VehicleMasterMode mode)
    {
        var frame = Frames.Fighting(quantum: 0.15f);
        frame.Vehicle.State.MasterMode.Mode = mode;
        Assert.Equal(ShipView, Read(frame));
    }

    [Fact]
    public void Leaves_out_the_shields_in_nav_mode()
    {
        var frame = Frames.Fighting(quantum: 0.15f);
        frame.Vehicle.State.MasterMode.Mode = VehicleMasterMode.Navigation;
        Assert.Equal(ShipView.Replace("SHIELDS 80%, ", ""), Read(frame));
    }

    [Fact]
    public void Quantum_travel_and_leaving_the_seat_come_before_combat()
    {
        var frame = Frames.Fighting();
        frame.Vehicle.State.QuantumTravel.State = QuantumTravelState.Traveling;
        Assert.StartsWith("DESTINATION", Read(frame));
        frame.Actor.State.Locomotion = ActorLocomotionState.OnFoot;
        Assert.StartsWith("HEALTH", Read(frame));
    }

    [Fact]
    public void Combat_adds_low_fuel_and_low_pilot_stats()
    {
        var frame = Frames.Fighting(hydrogen: 0.12f, quantum: 0.05f);
        frame.Actor.Vitals.Thirst.Current = 8;
        Assert.EndsWith("BOOST 100%, HYDROGEN 12%, QT FUEL 5%, HYDRATION 8%", Read(frame));
    }

    [Fact]
    public void Combat_leaves_out_weapons_that_the_ship_does_not_have()
    {
        var frame = Frames.Fighting();
        frame.Weapons = null;
        Assert.Equal("SHIELDS 80%, HULL 90%, BOOST 100%", Read(frame));
        frame.Weapons = new WeaponsFrame();
        Assert.Equal("SHIELDS 80%, HULL 90%, BOOST 100%", Read(frame));
    }

    [Theory]
    [InlineData(ActorLocomotionState.OnFoot)]
    [InlineData(ActorLocomotionState.Eva)]
    public void Shows_the_pilot_outside_a_seat(ActorLocomotionState state)
    {
        var frame = Frames.Flying();
        frame.Actor.State.Locomotion = state;
        Assert.StartsWith("HEALTH 100%, OXYGEN", Read(frame));
    }

    [Fact]
    public void Shows_the_pilot_in_a_seat_that_controls_nothing()
    {
        var frame = Frames.Flying();
        frame.Vehicle = null;
        Assert.StartsWith("HEALTH 100%, OXYGEN", Read(frame));
    }

    [Theory]
    [InlineData(true, "SAFE", Level.Normal)]
    [InlineData(false, "UNSAFE", Level.Critical)]
    public void The_air_is_the_last_dial_on_foot(bool breathable, string value, Level level)
    {
        var frame = Frames.OnFoot(breathable);
        var air = PanelContent.Read(frame)[^1];
        Assert.Equal(("AIR", value, level), (air.Label, air.Value, air.Level));
        frame.Actor.State.Locomotion = ActorLocomotionState.Eva;
        Assert.Equal(air, PanelContent.Read(frame)[^1]);
        frame.Actor.Environment = null;
        Assert.Equal(PilotStats.NoData, PanelContent.Read(frame)[^1].Value);
    }

    [Fact]
    public void The_air_is_not_part_of_the_ship_views()
    {
        foreach (var frame in new[] { Frames.Flying(), Frames.Fighting(), Frames.Travelling() })
        {
            frame.Actor.Environment = new ActorEnvironment();
            Assert.DoesNotContain("AIR", PanelContent.Read(frame).Select(s => s.Label));
        }
    }

    [Fact]
    public void Shows_quantum_travel_only_while_travelling()
    {
        var frame = Frames.Travelling();
        Assert.Equal("DESTINATION Everus Harbor Station Above Hurston, ARRIVAL 1:24, DISTANCE 12.35Gm, QT FUEL 15%", Read(frame));
        frame.Vehicle.State.QuantumTravel.State = QuantumTravelState.Aligning;
        Assert.Equal(ShipView, Read(frame));
    }

    [Fact]
    public void Missing_travel_values_show_dashes()
    {
        var frame = Frames.Travelling();
        frame.Vehicle.State.QuantumTravel = new VehicleQuantumTravel { State = QuantumTravelState.Traveling };
        Assert.Equal("DESTINATION --, ARRIVAL --, DISTANCE --, QT FUEL 15%", Read(frame));
    }

    [Theory]
    [InlineData(0, 950, "0:00", "950m")]
    [InlineData(59.2f, 12_340, "1:00", "12.3km")]
    [InlineData(3725, 5_600_000, "1:02:05", "5.60Mm")]
    public void Formats_time_and_distance(float seconds, double metres, string time, string distance)
    {
        var frame = Frames.Travelling();
        frame.Vehicle.State.QuantumTravel.EtaSeconds = seconds;
        frame.Vehicle.State.QuantumTravel.RemainingDistanceM = metres;
        Assert.Contains($"ARRIVAL {time}, DISTANCE {distance}", Read(frame));
    }

    [Fact]
    public void Adds_pilot_stats_below_20_percent_to_the_other_views()
    {
        Assert.Equal(ShipView, Read(Frames.Flying(health: 20, thirst: 20)));
        Assert.Equal(ShipView + ", HEALTH 19%, HYDRATION 8%", Read(Frames.Flying(health: 19, thirst: 8)));

        var travelling = Frames.Travelling();
        travelling.Actor.Vitals.Hunger.Current = 5;
        Assert.EndsWith("QT FUEL 15%, FOOD 5%", Read(travelling));
    }

    [Theory]
    [InlineData(37, false)]
    [InlineData(38.2f, true)]
    [InlineData(34, true)]
    public void Adds_an_unhealthy_body_temperature(float value, bool shown) =>
        Assert.Equal(shown, Read(Frames.Flying(temperature: value)).Contains("BODY TEMP"));

    [Fact]
    public void Leaves_out_what_a_vehicle_does_not_have()
    {
        var frame = Frames.Flying();
        frame.Vehicle.State = new VehicleState { Type = VehicleType.Ground, Health = 1, Flight = new VehicleFlight { Instruments = new VehicleFlightInstruments() } };
        Assert.Equal("HULL 100%", Read(frame));
        frame.Vehicle.State = new VehicleState();
        Assert.StartsWith("HEALTH 100%, OXYGEN", Read(frame));
    }

    [Fact]
    public void Splits_a_shield_with_four_faces()
    {
        var shields = PanelContent.Read(Frames.Quadrant(0.9f, 0, 0.18f, 0.61f))[0];
        Assert.Equal(new ShieldFaces(new(90, Level.Normal), new(0, Level.Critical), new(18, Level.Low), new(61, Level.Normal)), shields.Faces);
        Assert.Equal("42", shields.Value);
        Assert.Equal(Level.Low, shields.Level);
        Assert.Equal(new ShieldFace(null, Level.Normal), PanelContent.Read(Frames.Quadrant(float.NaN, 1, 1, 1))[0].Faces.Front);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Keeps_other_shields_in_one_piece(int count)
    {
        var frame = Frames.Fighting();
        frame.Vehicle.State.Shields = new VehicleShields { Level = 0.8f, Faces = { Enumerable.Repeat(0.8f, count) } };
        var shields = PanelContent.Read(frame)[0];
        Assert.Null(shields.Faces);
        Assert.Equal(1, shields.Columns);
    }

    [Fact]
    public void Hides_a_split_shield_in_nav_mode()
    {
        var frame = Frames.Quadrant(1, 1, 1, 1);
        frame.Vehicle.State.MasterMode.Mode = VehicleMasterMode.Navigation;
        Assert.DoesNotContain(PanelContent.Read(frame), s => s.Icon == "shields");
    }

    [Fact]
    public void Warns_about_shields_and_boost()
    {
        var frame = Frames.Flying();
        frame.Vehicle.State.Shields.Faces[1] = 0.1f;
        frame.Vehicle.State.Flight.Instruments.Boost.Critical = true;
        var stats = PanelContent.Read(frame);
        Assert.Equal(Level.Low, stats[0].Level);
        Assert.Equal(Level.Low, stats[3].Level);
        Assert.Equal(Level.Critical, stats[4].Level);
        frame.Vehicle.State.Shields = new VehicleShields { Faces = { 0, 0 } };
        Assert.Equal(Level.Critical, PanelContent.Read(frame)[0].Level);
    }

    [Fact]
    public void Shows_nothing_in_the_menu()
    {
        var frame = Frames.Flying();
        frame.Game.State = GameState.FrontEnd;
        Assert.Null(PanelContent.Read(frame));
    }
}
