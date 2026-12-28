namespace IerOverlay.Overlay
{
    using System;
    using System.Collections.Generic;
    using System.Windows.Media;

    // A flat two-tone icon on a 24 x 24 grid: a soft fill, lines on top, and small solid details. For the small icons.
    internal sealed record IconShape(Geometry Soft, Geometry Lines, Geometry Solid);

    // An icon that looks solid, on the same grid: a body and rods with a lit front and a dark side, and dark lines and holes in the body.
    internal sealed record RaisedShape(Geometry Body, Geometry Rods, Geometry Cuts, Geometry Holes);

    // Our own icons. None of them comes from Star Citizen.
    internal static class Icons
    {
        private const String Heart = "M12 20.5C7 16.8 3 13.6 3 9.2A4.8 4.8 0 0 1 12 6.8A4.8 4.8 0 0 1 21 9.2C21 13.6 17 16.8 12 20.5z";
        private const String LeftLung = "M9.2 7.5C6.6 7.5 4 11.5 3.4 16C3 19 3.9 20.5 5.5 20.5C7.6 20.5 9.7 19.3 9.7 17V8.5C9.7 7.8 9.6 7.5 9.2 7.5z";
        private const String RightLung = "M14.8 7.5C17.4 7.5 20 11.5 20.6 16C21 19 20.1 20.5 18.5 20.5C16.4 20.5 14.3 19.3 14.3 17V8.5C14.3 7.8 14.4 7.5 14.8 7.5z";
        private const String TopBun = "M3.5 10.5C3.5 6.5 7.2 4 12 4S20.5 6.5 20.5 10.5z";
        private const String BottomBun = "M4 16.5h16v1a3 3 0 0 1-3 3H7a3 3 0 0 1-3-3z";
        private const String Drop = "M12 2.5C15.5 6.8 18.5 10.3 18.5 14.2A6.5 6.5 0 0 1 5.5 14.2C5.5 10.3 8.5 6.8 12 2.5z";
        private const String Water = "M5.6 13.5C7.7 12 9.9 12 12 13.5S16.3 15 18.4 13.5";
        private const String Thermometer = "M13.5 13.3V5a3 3 0 0 0-6 0v8.3a4.8 4.8 0 1 0 6 0z";
        private const String Shield = "M12 2.5L20 5.5V11.5C20 16.5 16.7 19.9 12 21.5C7.3 19.9 4 16.5 4 11.5V5.5z";
        private const String Ship = "M12 2L14 8L14.5 12L21.5 16.5V18.5L14.8 17.2L13.8 20.5H10.2L9.2 17.2L2.5 18.5V16.5L9.5 12L10 8z";
        private const String Tank = "M6.5 7.5a2.5 2.5 0 0 1 2.5-2.5h6a2.5 2.5 0 0 1 2.5 2.5v11a2.5 2.5 0 0 1-2.5 2.5H9a2.5 2.5 0 0 1-2.5-2.5z";
        private const String Orbits = "M2.5 12A9.5 3.6 0 1 1 21.5 12A9.5 3.6 0 1 1 2.5 12zM7.25 3.77A9.5 3.6 60 1 1 16.75 20.23A9.5 3.6 60 1 1 7.25 3.77zM16.75 3.77A9.5 3.6 -60 1 1 7.25 20.23A9.5 3.6 -60 1 1 16.75 3.77z";
        private const String Flame = "M12.5 2C13 6 18.5 8.5 18.5 14.5A6.5 6.5 0 0 1 5.5 14.5C5.5 11.5 7 9.8 8 8C8.5 9.8 9.2 10.6 10 11C10 7.5 10.8 4.5 12.5 2z";
        private const String Pin = "M12 21.5C8 17 5.5 13.8 5.5 9.5A6.5 6.5 0 0 1 18.5 9.5C18.5 13.8 16 17 12 21.5z";

        private const String Rays = "M12 8V4.5M12 16v3.5M8 12H4.5M16 12h3.5M9.2 9.2L6 6M14.8 14.8L18 18M14.8 9.2L18 6M9.2 14.8L6 18";

        private static readonly Dictionary<String, IconShape> Flat = new()
        {
            ["destination"] = new(Shape(Pin), Shape(Pin), Shape(Dot(12, 9.5, 2.5))),
            ["law"] = new(
                Shape("M2 13.5h6.5a3.25 3.25 0 0 1-6.5 0zM15.5 13.5h6.5a3.25 3.25 0 0 1-6.5 0z"),
                Shape("M12 4V20M7.5 20.5h9M5 6.5h14M5.25 6.5L2 13.5h6.5zM18.75 6.5L15.5 13.5h6.5zM2 13.5a3.25 3.25 0 0 0 6.5 0M15.5 13.5a3.25 3.25 0 0 0 6.5 0"),
                Shape(Dot(12, 4, 1.5))),
        };

        private static readonly Dictionary<String, RaisedShape> Raised = new()
        {
            ["health"] = Make(Heart, cuts: "M5.5 12h3.3l1.5-3 2.6 6 1.7-3h3.9"),
            ["oxygen"] = Make(LeftLung + RightLung, "M12 2.5V9.5M12 9.5L9.7 12M12 9.5L14.3 12"),
            ["food"] = Make(
                TopBun + BottomBun,
                "M3.5 13.5c1.4 1.2 2.8 1.2 4.2 0s2.9-1.2 4.3 0 2.9 1.2 4.3 0 2.8-1.2 4.2 0",
                holes: Dot(9, 7.5, 0.8) + Dot(12.5, 6.3, 0.8) + Dot(15.5, 8, 0.8)),
            ["hydration"] = Make(Drop, cuts: Water, holes: Dot(10, 17, 0.9) + Dot(13.5, 18, 0.7)),
            ["body_temperature"] = Make(Thermometer, "M17 5h3.5M17 8.5h2.3M17 12h3.5", "M10.5 8v7", Dot(10.5, 17, 2.3)),
            ["air"] = Make("", "M3 9h11a3 3 0 1 0-3-3M3 13h15.5a3 3 0 1 1-3 3M3 17h7a2.3 2.3 0 1 1-2.3 2.3"),
            ["shields"] = Make(Shield, holes: "M12 6.5L16.5 8.2V11.7C16.5 14.6 14.7 16.6 12 17.7z"),
            ["hull"] = Make(Ship, "M10.8 22.5h2.4", holes: "M12 6L13.2 11L12 14L10.8 11z"),
            ["hydrogen"] = Make(Tank, "M10 5V2.5h4V5", "M9.8 10.5v6M14.2 10.5v6M9.8 13.5h4.4"),
            ["quantum"] = Make(Dot(12, 12, 3), Orbits),
            ["boost"] = Make(Flame, holes: "M12 12.5C13 14 15 15 15 17.2A3 3 0 0 1 9 17.2C9 15 11 14.2 12 12.5z"),
            ["weapons"] = Make(Dot(12, 12, 2.2), Dot(12, 12, 7) + "M12 1.8V7M12 17V22.2M1.8 12H7M17 12H22.2"),
            ["decoys"] = Make(Dot(12, 12, 3) + Dot(12, 2.5, 1.2) + Dot(12, 21.5, 1.2) + Dot(2.5, 12, 1.2) + Dot(21.5, 12, 1.2), Rays),
            ["noise"] = Make("", "M3.5 10.5v3M7 7.5v9M10.3 4v16M13.7 8.5v7M17 5.5v13M20.5 10v4"),
            ["destination"] = Make(Pin, holes: Dot(12, 9.5, 2.5)),
            ["arrival"] = Make(Dot(12, 12, 9), cuts: "M12 6.5V12l4 2.3"),
            ["distance"] = Make(
                Dot(5, 18.5, 3) + Dot(19, 5.5, 3), "M8 18.5h6.5a3.3 3.3 0 0 0 0-6.6h-5a3.2 3.2 0 0 1 0-6.4H16", holes: Dot(5, 18.5, 1.2) + Dot(19, 5.5, 1.2)),
        };

        // The ship on the line of a quantum jump.
        public static Geometry TravelShip => Raised["hull"].Body;

        public static IconShape GetFlat(String id) => Flat[id];

        public static RaisedShape Get(String id) => Raised[id];

        private static String Dot(Double x, Double y, Double radius) =>
            FormattableString.Invariant($"M{x - radius} {y}a{radius} {radius} 0 1 1 {2 * radius} 0a{radius} {radius} 0 1 1 {-2 * radius} 0z");

        private static RaisedShape Make(String body, String rods = "", String cuts = "", String holes = "") => new(Shape(body), Shape(rods), Shape(cuts), Shape(holes));

        // F1 fills overlapping parts instead of cutting holes.
        private static Geometry Shape(String path)
        {
            var geometry = path.Length == 0 ? Geometry.Empty : Geometry.Parse("F1 " + path);
            if (geometry.CanFreeze)
            {
                geometry.Freeze();
            }

            return geometry;
        }
    }
}
