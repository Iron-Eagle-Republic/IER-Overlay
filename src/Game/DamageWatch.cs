namespace IerOverlay.Game
{
    using System;
    using System.Linq;

    using Sc.Game.Telemetry.V1;

    public enum Edge
    {
        Top,
        Bottom,
        Left,
        Right,
    }

    // How strong a side of the shield still is after a hit. None means that it wasn't hit.
    public enum ShieldLeft
    {
        None,
        Good,
        Below50,
        Below25,
    }

    // What was hit: the sides of the shield, by the edge of the screen that shows them, and whether the hull was hit.
    // Pilot and Gear aren't hits, but warnings: the pilot's health is low, or the ship is about to land with its gear up.
    public readonly record struct Hit(ShieldLeft Top, ShieldLeft Bottom, ShieldLeft Left, ShieldLeft Right, Boolean Hull, Boolean Pilot = false, Boolean Gear = false)
    {
        public static readonly Hit OnHull = new(default, default, default, default, true);

        public static readonly Hit OnPilot = new(default, default, default, default, false, true);

        public static readonly Hit OnGear = new(default, default, default, default, false, false, true);

        public Boolean IsNone => this == default;

        public ShieldLeft this[Edge edge] => edge switch
        {
            Edge.Top => this.Top,
            Edge.Bottom => this.Bottom,
            Edge.Left => this.Left,
            _ => this.Right,
        };

        // A shield with one side, all around the ship.
        public static Hit OnBubble(ShieldLeft left) => new(left, left, left, left, false);

        // Keeps the weakest state of each side.
        public static Hit operator +(Hit a, Hit b) =>
            new(
                Weakest(a.Top, b.Top), Weakest(a.Bottom, b.Bottom), Weakest(a.Left, b.Left), Weakest(a.Right, b.Right),
                a.Hull || b.Hull, a.Pilot || b.Pilot, a.Gear || b.Gear);

        private static ShieldLeft Weakest(ShieldLeft a, ShieldLeft b) => a > b ? a : b;
    }

    // Compares each frame with the one before it, to see where the player's ship is being hit.
    // The game also has a hit warning light, but it stays off in some ships, such as the Cutlass Black.
    public sealed class DamageWatch
    {
        // Smaller changes are rounding.
        private const Single SmallestDrop = 0.0002f;

        private String _ship;
        private Single[] _faces = Array.Empty<Single>();
        private Single? _hull;

        public Hit Read(TelemetryStreamResponse frame)
        {
            if (frame?.Vehicle?.State is not { } ship)
            {
                this.Reset();
                return default;
            }

            // In NAV mode, and without power, the shields also drop without a hit.
            var faces = ship.Shields == null || ship.MasterMode?.Mode == VehicleMasterMode.Navigation
                || ship.Annunciators?.Shld == VehicleAnnunciator.Types.AnnunciatorState.Off ? Array.Empty<Single>()
                : ship.Shields.Faces.Count > 0 ? ship.Shields.Faces.ToArray()
                : new[] { ship.Shields.Level };
            Single? hull = ship.HasHealth ? ship.Health : null;
            var hit = default(Hit);
            if (ship.ClassName == this._ship)
            {
                hit = (faces.Length == this._faces.Length ? OnShield(this._faces, faces) : default) with { Hull = hull < this._hull - SmallestDrop };
            }

            (this._ship, this._faces, this._hull) = (ship.ClassName, faces, hull);
            return hit;
        }

        public void Reset() => this._ship = null;

        // The game sends the faces in the order front, back, left, right.
        private static Hit OnShield(Single[] before, Single[] now)
        {
            var left = now.Select((value, i) => value < before[i] - SmallestDrop ? Left(value) : ShieldLeft.None).ToArray();
            return left.Length switch
            {
                4 => new Hit(left[0], left[1], left[2], left[3], false),
                2 => new Hit(left[0], left[1], ShieldLeft.None, ShieldLeft.None, false),
                _ => Hit.OnBubble(left.DefaultIfEmpty().Max()),
            };
        }

        private static ShieldLeft Left(Single value) => value switch
        {
            < 0.25f => ShieldLeft.Below25,
            < 0.50f => ShieldLeft.Below50,
            _ => ShieldLeft.Good,
        };
    }
}
