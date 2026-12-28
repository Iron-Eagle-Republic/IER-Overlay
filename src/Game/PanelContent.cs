namespace IerOverlay.Game
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    using Sc.Game.Telemetry.V1;

    // Chooses what the panel shows: quantum travel first, then combat (in SCM mode), then the ship, then the pilot.
    // In every view but the pilot's own, pilot stats that need attention are added at the end.
    public static class PanelContent
    {
        // Below this percentage a pilot stat also appears in the other views.
        private const Int32 PilotWarningPercent = 20;

        // Null when there's nothing to show: in the main menu, while loading, or without a pilot.
        public static IReadOnlyList<Stat> Read(TelemetryStreamResponse frame)
        {
            if (PilotStats.Read(frame) is not { } pilot)
            {
                return null;
            }

            var main = Situation(frame);
            return main.Count == 0 ? pilot : main.Concat(pilot.Where(NeedsAttention)).ToArray();
        }

        // Whether the panel shows the pilot, and not a ship.
        public static Boolean IsPilotView(TelemetryStreamResponse frame) => PilotStats.Read(frame) != null && Situation(frame).Count == 0;

        // Whether the panel shows a quantum jump.
        public static Boolean IsQuantumView(TelemetryStreamResponse frame) =>
            PilotStats.Read(frame) != null && ControlledShip(frame)?.QuantumTravel is { State: QuantumTravelState.Traveling };

        // Null on foot and in EVA, also when the game still sends a ship.
        internal static VehicleState ControlledShip(TelemetryStreamResponse frame) =>
            frame.Actor.State?.Locomotion is ActorLocomotionState.OnFoot or ActorLocomotionState.Eva ? null : frame.Vehicle?.State;

        // Empty when the pilot stats should be shown.
        private static IReadOnlyList<Stat> Situation(TelemetryStreamResponse frame)
        {
            if (ControlledShip(frame) is not { } ship)
            {
                return Array.Empty<Stat>();
            }

            return ship.QuantumTravel is { State: QuantumTravelState.Traveling } travel ? Quantum(ship, travel)
                : ship.MasterMode?.Mode == VehicleMasterMode.Scm ? Combat(ship, frame.Weapons)
                : Ship(ship);
        }

        // Body temperature has no percentage, so it appears as soon as it's amber.
        private static Boolean NeedsAttention(Stat stat) =>
            stat.Percent is { } percent ? percent < PilotWarningPercent : stat.Level != Level.Normal;

        // Leaves out what this vehicle doesn't have.
        private static Stat[] Ship(VehicleState ship)
        {
            var instruments = ship.Flight?.Instruments;
            return new[]
            {
                // The shields are off in NAV mode.
                ship.MasterMode?.Mode == VehicleMasterMode.Navigation ? null : Shields(ship.Shields),
                Hull(ship),
                HydrogenFuel(ship),
                QuantumFuel(instruments),
                Boost(instruments?.Boost),
            }.Where(s => s != null).ToArray();
        }

        // Fuel isn't part of this view, so it's added when it runs low.
        private static Stat[] Combat(VehicleState ship, WeaponsFrame weapons)
        {
            var instruments = ship.Flight?.Instruments;
            return new[]
            {
                Shields(ship.Shields),
                Hull(ship),
                Weapons(weapons),
                Decoys(weapons),
                Noise(weapons),
                Boost(instruments?.Boost),
                OnlyWhenLow(HydrogenFuel(ship)),
                OnlyWhenLow(QuantumFuel(instruments)),
            }.Where(s => s != null).ToArray();
        }

        private static Stat OnlyWhenLow(Stat stat) => stat == null || stat.Level == Level.Normal ? null : stat;

        // Amber when a weapon can't fire, for example without power or in an armistice zone. Never red, because that's often normal.
        private static Stat Weapons(WeaponsFrame frame)
        {
            if (frame == null || frame.Weapons.Count == 0)
            {
                return null;
            }

            var (ready, all) = (frame.Weapons.Count(w => w.ReadyToFire), frame.Weapons.Count);
            return new Stat("weapons", "WEAPONS", $"{ready}/{all}", "", ready * 100 / all, ready < all ? Level.Low : Level.Normal);
        }

        internal static Stat Decoys(WeaponsFrame weapons) => Charges("decoys", "DECOYS", weapons, Countermeasures.Types.CountermeasureType.Decoy);

        internal static Stat Noise(WeaponsFrame weapons) => Charges("noise", "NOISE", weapons, Countermeasures.Types.CountermeasureType.Noise);

        // The total of all pods. Red when empty; the game doesn't say how many a full pod holds.
        private static Stat Charges(String icon, String label, WeaponsFrame frame, Countermeasures.Types.CountermeasureType type)
        {
            var pods = frame?.Countermeasures.Where(c => c.Type == type).ToArray() ?? Array.Empty<Countermeasures>();
            if (pods.Length == 0)
            {
                return null;
            }

            var left = pods.Sum(p => (Int64)p.Amount);
            return new Stat(icon, label, left.ToString(CultureInfo.InvariantCulture), Level: left == 0 ? Level.Critical : Level.Normal);
        }

        internal static Stat Hull(VehicleState ship) =>
            ship.HasHealth ? PilotStats.Ratio("hull", "HULL", ship.Health, 0.50, 0.25) : null;

        // The game always sends a hydrogen level, so 0 may only mean that a ground vehicle has no tank.
        internal static Stat HydrogenFuel(VehicleState ship) =>
            ship.Flight?.Instruments is { } instruments && (instruments.HydrogenFuel > 0 || ship.Type == VehicleType.Spaceship)
                ? PilotStats.Ratio("hydrogen", "HYDROGEN", instruments.HydrogenFuel, 0.20, 0.10)
                : null;

        private static Stat[] Quantum(VehicleState ship, VehicleQuantumTravel travel)
        {
            var name = travel.Destination?.DisplayName;
            return new[]
            {
                new Stat("destination", "DESTINATION", String.IsNullOrWhiteSpace(name) ? PilotStats.NoData : name.Trim(), Columns: 2.2),
                new Stat("arrival", "ARRIVAL", travel.HasEtaSeconds ? Duration(travel.EtaSeconds) : PilotStats.NoData, Columns: 1.3),
                Distance(travel.HasRemainingDistanceM ? travel.RemainingDistanceM : Double.NaN),
                QuantumFuel(ship.Flight?.Instruments),
            }.Where(s => s != null).ToArray();
        }

        internal static Stat QuantumFuel(VehicleFlightInstruments instruments) =>
            instruments is { HasQuantumFuel: true } ? PilotStats.Ratio("quantum", "QT FUEL", instruments.QuantumFuel, 0.20, 0.10) : null;

        private static Stat Boost(VehicleThrusterBoost boost) =>
            boost == null
                ? null
                : PilotStats.Ratio("boost", "BOOST", boost.Reserves, 0, 0) with { Level = boost.Critical ? Level.Critical : Level.Normal };

        // Low when any face is low, and critical when every face is down. Same rule as IER Flight Deck.
        private static Stat Shields(VehicleShields shields)
        {
            if (shields == null)
            {
                return null;
            }

            var faces = shields.Faces.Count > 0 ? shields.Faces.ToArray() : new[] { shields.Level };
            var level = faces.All(f => f <= 0) ? Level.Critical : faces.Any(f => f < 0.25) ? Level.Low : Level.Normal;
            var stat = PilotStats.Ratio("shields", "SHIELDS", shields.Level, 0, 0) with { Level = level };

            // The game sends as many faces as the ship's shield has: 1, 2 or 4. Four are also shown one by one.
            return faces.Length == 4
                ? stat with { Faces = new ShieldFaces(Face(faces[0]), Face(faces[1]), Face(faces[2]), Face(faces[3])) }
                : stat;
        }

        // The same levels as for the whole shield: low below 25%, and critical when it's down.
        private static ShieldFace Face(Single value)
        {
            var stat = PilotStats.Ratio("", "", value, 0.25, 0);
            return new ShieldFace(stat.Percent, value <= 0 ? Level.Critical : stat.Level);
        }

        // Rounded up, as m:ss, or h:mm:ss from an hour.
        private static String Duration(Single seconds)
        {
            if (!Single.IsFinite(seconds) || seconds > 359_999)
            {
                return PilotStats.NoData;
            }

            var time = TimeSpan.FromSeconds(Math.Ceiling(Math.Max((Double)seconds, 0)));
            return time.TotalHours >= 1
                ? String.Create(CultureInfo.InvariantCulture, $"{(Int32)time.TotalHours}:{time:mm\\:ss}")
                : String.Create(CultureInfo.InvariantCulture, $"{time.Minutes}:{time:ss}");
        }

        // In the units of the game's own HUD.
        private static Stat Distance(Double metres)
        {
            if (!Double.IsFinite(metres))
            {
                return new Stat("distance", "DISTANCE", PilotStats.NoData, Columns: 1.3);
            }

            metres = Math.Max(metres, 0);
            var (divisor, unit, format) = metres switch
            {
                >= 1e9 => (1e9, "Gm", "0.00"),
                >= 1e6 => (1e6, "Mm", "0.00"),
                >= 1e3 => (1e3, "km", "0.0"),
                _ => (1, "m", "0"),
            };
            return new Stat("distance", "DISTANCE", (metres / divisor).ToString(format, CultureInfo.InvariantCulture), unit, Columns: 1.3);
        }
    }
}
