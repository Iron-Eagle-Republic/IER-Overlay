namespace IerOverlay.Overlay
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Windows;
    using System.Windows.Media;

    using IerOverlay.Game;

    // A see-through panel with one ring gauge per stat, and a line about the place below them. Between the two are the ship's problems, and one of three: a small ship on a line in quantum travel, the quantum drive getting ready, or a reminder after landing.
    internal sealed class StatPanel : FrameworkElement
    {
        private const Double Cell = 116;
        private const Double Pad = 8;
        private const Double PanelHeight = 62;
        private const Double HintHeight = 22;

        // Instead of the stats, when the user has hidden all of them.
        private const Double NoStatsHeight = 4;

        // The frame's two cut corners.
        private const Double Cut = 12;

        // Inside a cell: the ring with the icon, and the text to the right of it.
        private const Double RingCentre = 27;
        private const Double RingMiddle = 31;
        private const Double RingRadius = 18.5;
        private const Double IconSize = 21;
        private const Double TextLeft = 52;

        // The circle of a shield with four faces.
        private const Double FacesRadius = 20;

        // The line of a quantum jump.
        private const Double TravelHeight = 24;
        private const Double TravelMargin = 22;
        private const Double TravelShip = 20;
        private const Double TravelPercent = 44;

        // The quantum drive getting ready. As high as the line of a jump, which takes its place.
        private const Double DriveNumber = 40;
        private const Double DriveReady = 58;
        private const Double DriveGap = 10;
        private const Double DriveShortest = 60;

        // A line of badges: the ship's problems, or the reminder after landing.
        private const Double BadgesHeight = 24;
        private const Double BadgesGap = 10;

        // The line about the place.
        private const Double PlaceHeight = 24;
        private const Double PlaceMargin = 16;
        private const Double PlaceGap = 16;
        private const Double PlaceIcon = 14;
        private const Double PlaceIconGap = 5;
        private const Double ShortestLocation = 130;
        private const Double LongestLaw = 150;

        private static readonly Color Dark = Color.FromRgb(0x06, 0x0A, 0x12);
        private static readonly Color Amber = Color.FromRgb(0xFF, 0xBE, 0x3C);
        private static readonly Color Red = Color.FromRgb(0xFF, 0x4B, 0x46);
        private static readonly Color Grey = Color.FromRgb(0x7C, 0x87, 0x98);
        private static readonly Typeface Font = new(new FontFamily("Bahnschrift, Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

        private IReadOnlyList<Stat> _stats = Array.Empty<Stat>();
        private Whereabouts _place;
        private Double? _travel;
        private LandedReminder _reminder;
        private SystemWarnings _warnings;
        private DriveStart _drive;
        private Boolean _stale;
        private Boolean _moving;
        private Color _accent = MakerColors.Standard;

        private Double StatsHeight => this._stats.Count == 0 ? NoStatsHeight : PanelHeight;

        // Where the line of a jump or the reminder starts.
        private Double ExtraTop => this.StatsHeight + (this._warnings == null ? 0 : BadgesHeight);

        private Double PlaceTop => this.ExtraTop + (this._travel != null || this._drive != null ? TravelHeight : this._reminder != null ? BadgesHeight : 0);

        private Double HintTop => this.PlaceTop + (this._place == null ? 0 : PlaceHeight);

        // For labels: the accent, made lighter so that small text stays readable.
        private Color Soft => this._stale ? Grey : Mix(this._accent, Colors.White, 0.45);

        // Travel is the part of a quantum jump that's done, or null without one.
        // Redraws only when something visible changed. Returns whether it did.
        public Boolean Update(PanelData data, Boolean stale) =>
            this.Update(data.Stats, data.Place, stale, data.Travel, data.Reminder, data.Warnings, data.Drive);

        internal Boolean Update(IReadOnlyList<Stat> stats, Whereabouts place, Boolean stale, Double? travel = null, LandedReminder reminder = null, SystemWarnings warnings = null, DriveStart drive = null)
        {
            if (stale == this._stale && travel == this._travel
                && reminder == this._reminder && warnings == this._warnings && drive == this._drive && place == this._place && stats.SequenceEqual(this._stats))
            {
                return false;
            }

            (this._stats, this._place, this._stale, this._travel, this._reminder, this._warnings, this._drive) = (stats, place, stale, travel, reminder, warnings, drive);
            this.Redraw();
            return true;
        }

        // The colour of everything that isn't a warning.
        public void SetAccent(Color accent)
        {
            if (accent != this._accent)
            {
                this._accent = accent;
                this.Redraw();
            }
        }

        // 1 is the normal size.
        public void SetSize(Double size) => this.LayoutTransform = new ScaleTransform(size, size);

        // Adds a bright border and a hint while the user is moving the panel.
        public void SetMoving(Boolean moving)
        {
            this._moving = moving;
            this.Redraw();
        }

        protected override Size MeasureOverride(Size availableSize) => new(
            Math.Max(Math.Max(this._stats.Sum(CellWidth) + (2 * Pad), Math.Max(this.DriveWidth(), Math.Max(BadgesWidth(this.ReminderParts()), BadgesWidth(this.WarningParts())))), this._place == null ? 0 : this.PlaceParts().Sum(p => p.Width + PlaceGap) + (this._place.ShowLocation ? ShortestLocation : 0) + (2 * PlaceMargin)),
            this.HintTop + (this._moving ? HintHeight : 0));

        protected override void OnRender(DrawingContext dc)
        {
            this.DrawFrame(dc);
            if (this._moving)
            {
                var hint = this.Text("Drag to move. Right-click when done", 12, this._accent);
                dc.DrawText(hint, new Point((this.ActualWidth - hint.Width) / 2, this.HintTop));
            }

            DrawBadges(dc, this.WarningParts(), this.StatsHeight);
            if (this._travel is { } travel)
            {
                this.DrawTravel(dc, travel);
            }
            else if (this._drive != null)
            {
                this.DrawDrive(dc);
            }
            else
            {
                DrawBadges(dc, this.ReminderParts(), this.ExtraTop);
            }

            if (this._place != null)
            {
                this.DrawPlace(dc);
            }

            // Centred, in case the line about the place is wider.
            var left = (this.ActualWidth - this._stats.Sum(CellWidth)) / 2;
            foreach (var stat in this._stats)
            {
                this.DrawStat(dc, stat, left);
                left += CellWidth(stat);
            }
        }

        private static Double CellWidth(Stat stat) => Math.Round(stat.Columns * Cell);

        private void Redraw()
        {
            this.InvalidateMeasure();
            this.InvalidateVisual();
        }

        // A dark plate with two cut corners, and brighter lines at those corners.
        private void DrawFrame(DrawingContext dc)
        {
            var accent = this._stale ? Grey : this._accent;
            var (right, bottom) = (this.ActualWidth - 1, this.ActualHeight - 1);
            var back = new LinearGradientBrush(WithAlpha(Mix(Dark, accent, 0.14), 0.80), WithAlpha(Dark, 0.72), 90);
            back.Freeze();
            dc.DrawGeometry(back, Line(accent, this._moving ? 1 : 0.35, this._moving ? 2 : 1), Path(
                true, new(1 + Cut, 1), new(right, 1), new(right, bottom - Cut), new(right - Cut, bottom), new(1, bottom), new(1, 1 + Cut)));

            var bright = Line(accent, 0.95, 2);
            dc.DrawGeometry(null, bright, Path(false, new(1, 1 + Cut + 14), new(1, 1 + Cut), new(1 + Cut, 1), new(1 + Cut + 46, 1)));
            dc.DrawGeometry(null, bright, Path(false, new(right, bottom - Cut - 14), new(right, bottom - Cut), new(right - Cut, bottom), new(right - Cut - 46, bottom)));
        }

        private void DrawStat(DrawingContext dc, Stat stat, Double left)
        {
            var cell = CellWidth(stat);
            var dimmed = this._stale || stat.Value == PilotStats.NoData;
            var warning = !dimmed && stat.Level != Level.Normal;
            var color = dimmed ? Grey
                : stat.Level == Level.Critical ? Red
                : stat.Level == Level.Low ? Amber
                : this._accent;

            // Some ships have an amber or red colour of their own, so a warning also gets a lit background.
            if (warning)
            {
                var glow = new LinearGradientBrush(WithAlpha(color, 0.34), WithAlpha(color, 0.06), 0);
                glow.Freeze();
                dc.DrawRoundedRectangle(glow, Line(color, 0.55, 1), new Rect(left + 3, 6, cell - 6, PanelHeight - 12), 5, 5);
            }

            if (stat.Faces == null)
            {
                var centre = new Point(left + RingCentre, RingMiddle);
                DrawRing(dc, centre, stat.Percent, color);
                DrawRaisedIcon(dc, stat.Icon, centre, color);
            }
            else
            {
                this.DrawFaces(dc, stat.Faces, new Point(left + RingCentre, RingMiddle), dimmed);
            }

            var unit = this.Text(stat.Unit, 12, dimmed ? Grey : warning ? color : this.Soft);
            var value = this.Text(stat.Value, 20, dimmed ? Grey : warning ? color : Colors.White);
            Shorten(value, cell - TextLeft - 6 - unit.Width);
            dc.DrawText(value, new Point(left + TextLeft, 11));
            dc.DrawText(unit, new Point(left + TextLeft + value.Width + 2, 11 + value.Baseline - unit.Baseline));
            dc.DrawText(this.Text(this._stale ? "STALE" : stat.Label, 10, dimmed ? Grey : this.Soft), new Point(left + TextLeft, 37));
        }

        // A circle in four quadrants, as seen from above with the ship's nose up. Each fills from the middle with the strength of its face.
        private void DrawFaces(DrawingContext dc, ShieldFaces faces, Point centre, Boolean dimmed)
        {
            foreach (var (face, x, y) in new[] { (faces.Front, 0, -1), (faces.Right, 1, 0), (faces.Back, 0, 1), (faces.Left, -1, 0) })
            {
                var color = dimmed || face.Percent == null ? Grey
                    : face.Level == Level.Critical ? Red
                    : face.Level == Level.Low ? Amber
                    : this._accent;

                // Moved outwards a little, which leaves a gap between the quadrants.
                var tip = new Point(centre.X + (x * 1.8), centre.Y + (y * 1.8));
                const Double Radius = FacesRadius - 1.8;
                dc.DrawGeometry(Fill(color, 0.2), Line(color, 0.6, 1), Quadrant(tip, x, y, Radius));
                if (face.Percent is > 0)
                {
                    dc.DrawGeometry(Fill(color, 1), null, Quadrant(tip, x, y, Radius * face.Percent.Value / 100));
                }
            }
        }

        // A quarter of a circle that points up, right, down or left.
        private static Geometry Quadrant(Point tip, Int32 x, Int32 y, Double radius)
        {
            var part = radius * Math.Sqrt(0.5);
            var geometry = new StreamGeometry();
            using (var draw = geometry.Open())
            {
                draw.BeginFigure(tip, true, true);
                draw.LineTo(new Point(tip.X + ((x + y) * part), tip.Y + ((y - x) * part)), true, true);
                draw.ArcTo(new Point(tip.X + ((x - y) * part), tip.Y + ((y + x) * part)), new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, true);
            }

            geometry.Freeze();
            return geometry;
        }

        // Three quarters of a circle that fills with the percentage, or a thin broken circle for stats without one.
        private static void DrawRing(DrawingContext dc, Point centre, Int32? percent, Color color)
        {
            dc.DrawEllipse(Fill(color, 0.07), null, centre, RingRadius - 3, RingRadius - 3);
            if (percent is not { } value)
            {
                var thin = new Pen(Fill(color, 0.6), 1.5) { DashStyle = new DashStyle(new[] { 8.0, 4.0 }, 0) };
                thin.Freeze();
                dc.DrawEllipse(null, thin, centre, RingRadius, RingRadius);
                return;
            }

            dc.DrawGeometry(null, Line(color, 0.2, 3), Arc(centre, 100));
            if (value > 0)
            {
                var arc = Arc(centre, Math.Clamp(value, 2, 100));
                dc.DrawGeometry(null, Line(color, 0.25, 7), arc);
                dc.DrawGeometry(null, Line(color, 1, 3), arc);
            }
        }

        private static Geometry Arc(Point centre, Int32 percent)
        {
            var sweep = 270.0 * percent / 100;
            Point At(Double degrees) => new(
                centre.X + (RingRadius * Math.Cos(degrees * Math.PI / 180)),
                centre.Y + (RingRadius * Math.Sin(degrees * Math.PI / 180)));
            var geometry = new StreamGeometry();
            using (var draw = geometry.Open())
            {
                draw.BeginFigure(At(135), false, false);
                draw.ArcTo(At(135 + sweep), new Size(RingRadius, RingRadius), 0, sweep > 180, SweepDirection.Clockwise, true, false);
            }

            geometry.Freeze();
            return geometry;
        }

        // A line from the start to the destination. It fills behind the ship, and the percentage is to the right of it.
        private void DrawTravel(DrawingContext dc, Double done)
        {
            var middle = this.ExtraTop + (TravelHeight / 2) - 3;
            var accent = this._stale ? Grey : this._accent;
            var (start, end) = (TravelMargin, this.ActualWidth - TravelMargin - TravelPercent);

            // The ship stops with its nose at the destination.
            var ship = start + (TravelShip / 2) + ((end - start - TravelShip) * done);
            dc.DrawLine(Line(accent, 0.25, 3), new Point(start, middle), new Point(end, middle));
            dc.DrawLine(Line(accent, 0.25, 7), new Point(start, middle), new Point(ship, middle));
            dc.DrawLine(Line(accent, 1, 3), new Point(start, middle), new Point(ship, middle));
            dc.DrawEllipse(Fill(accent, 1), null, new Point(start, middle), 3.5, 3.5);
            dc.DrawEllipse(Fill(Dark, 1), Line(accent, 1, 2), new Point(end, middle), 4.5, 4.5);

            // The icon points up, so it's turned to the right.
            dc.PushTransform(new RotateTransform(90, ship, middle));
            dc.PushTransform(new TranslateTransform(ship - (TravelShip / 2), middle - (TravelShip / 2)));
            dc.PushTransform(new ScaleTransform(TravelShip / 24, TravelShip / 24));
            dc.DrawGeometry(Fill(this._stale ? Grey : Colors.White, 1), Line(Dark, 1, 1.5), Icons.TravelShip);
            dc.Pop();
            dc.Pop();
            dc.Pop();

            // Rounded down, so that 100% means arrived.
            var percent = this.Text(String.Create(CultureInfo.InvariantCulture, $"{Math.Floor(done * 100):0}%"), 12.5, this._stale ? Grey : Colors.White);
            dc.DrawText(percent, new Point(this.ActualWidth - TravelMargin - percent.Width, middle - (percent.Height / 2)));
        }

        // Two bars with their percentages, and a badge when both are full.
        private void DrawDrive(DrawingContext dc)
        {
            var middle = this.ExtraTop + (TravelHeight / 2) - 3;
            var accent = this._stale ? Grey : this._accent;
            var (spool, calibration) = this.DriveLabels();
            var bar = (this.ActualWidth - (2 * PlaceMargin) - DriveReady - spool.Width - calibration.Width - (2 * (DriveNumber + (2 * DriveGap)))) / 2;
            var left = PlaceMargin;
            foreach (var (label, percent) in new[] { (spool, this._drive.Spool), (calibration, this._drive.Calibration) })
            {
                dc.DrawText(label, new Point(left, middle - (label.Height / 2)));
                left += label.Width + DriveGap;
                dc.DrawLine(Line(accent, 0.25, 3), new Point(left, middle), new Point(left + bar, middle));
                if (percent > 0)
                {
                    var end = new Point(left + (bar * percent / 100), middle);
                    dc.DrawLine(Line(accent, 0.25, 7), new Point(left, middle), end);
                    dc.DrawLine(Line(accent, 1, 3), new Point(left, middle), end);
                }

                left += bar;
                var number = this.Text(String.Create(CultureInfo.InvariantCulture, $"{percent}%"), 12.5, this._stale ? Grey : Colors.White);
                dc.DrawText(number, new Point(left + DriveNumber - number.Width, middle - (number.Height / 2)));
                left += DriveNumber + DriveGap;
            }

            if (this._drive.IsReady)
            {
                DrawText(dc, new PlacePart(null, this.Text("READY", 11, accent), accent, true), this.ActualWidth - PlaceMargin, middle);
            }
        }

        private (FormattedText Spool, FormattedText Calibration) DriveLabels()
        {
            var color = this._stale ? Grey : this.Soft;
            return (this.Text("SPOOL", 11, color), this.Text("CALIBRATION", 11, color));
        }

        private Double DriveWidth()
        {
            if (this._drive == null)
            {
                return 0;
            }

            var (spool, calibration) = this.DriveLabels();
            return (2 * PlaceMargin) + DriveReady + spool.Width + calibration.Width + (2 * (DriveShortest + DriveNumber + (2 * DriveGap)));
        }

        // The location takes the room that the other parts leave, and is cut off when it's longer.
        private void DrawPlace(DrawingContext dc)
        {
            var middle = this.PlaceTop + (PlaceHeight / 2) - 2;
            var accent = this._stale ? Grey : this._accent;
            if (this.PlaceTop > NoStatsHeight)
            {
                dc.DrawLine(Line(accent, 0.25, 1), new Point(PlaceMargin, this.PlaceTop - 1), new Point(this.ActualWidth - PlaceMargin, this.PlaceTop - 1));
            }

            var parts = this.PlaceParts();
            if (this._place.ShowLocation)
            {
                var location = this.Text(this._place.Location ?? "Unknown location", 12.5, this._place.Location == null || this._stale ? Grey : Colors.White);
                Shorten(location, this.ActualWidth - (2 * PlaceMargin) - PlaceIcon - PlaceIconGap - parts.Sum(p => p.Width + PlaceGap));
                DrawIcon(dc, "destination", PlaceMargin, middle - (PlaceIcon / 2), PlaceIcon, accent);
                dc.DrawText(location, new Point(PlaceMargin + PlaceIcon + PlaceIconGap, middle - (location.Height / 2)));
            }

            var right = this.ActualWidth - PlaceMargin;
            foreach (var part in parts.Reverse())
            {
                var left = right - part.Width;
                if (part.Icon != null)
                {
                    DrawIcon(dc, part.Icon, left, middle - (PlaceIcon / 2), PlaceIcon, part.Color);
                }

                DrawText(dc, part, right, middle);
                right = left - PlaceGap;
            }
        }

        // The text of a part, with a box around it for a badge.
        private static void DrawText(DrawingContext dc, PlacePart part, Double right, Double middle)
        {
            if (part.Badge)
            {
                dc.DrawRoundedRectangle(Fill(part.Color, 0.18), Line(part.Color, 0.6, 1), new Rect(right - part.Width, middle - 8, part.Width, 16), 3, 3);
            }

            dc.DrawText(part.Text, new Point(right - part.Text.Width - (part.Badge ? PlacePart.BadgePad : 0), middle - (part.Text.Height / 2)));
        }

        private static void DrawBadges(DrawingContext dc, PlacePart[] parts, Double top)
        {
            var left = PlaceMargin;
            foreach (var part in parts)
            {
                DrawText(dc, part, left + part.Width, top + (BadgesHeight / 2) - 3);
                left += part.Width + BadgesGap;
            }
        }

        private static Double BadgesWidth(PlacePart[] parts) => parts.Length == 0 ? 0 : parts.Sum(p => p.Width + BadgesGap) - BadgesGap + (2 * PlaceMargin);

        private PlacePart[] ReminderParts() => this._reminder is not { } reminder ? Array.Empty<PlacePart>() : this.Badges(
            "LANDED: IF AVAILABLE", new[] { reminder.Repair, reminder.Refuel, reminder.Rearm }.Where(n => n != null).Select(n => (n.Text, n.Level)));

        private PlacePart[] WarningParts() => this._warnings is not { } warnings ? Array.Empty<PlacePart>() : this.Badges(
            "SYSTEM WARNING",
            new[]
            {
                ("POWER", warnings.Power), ("ENGINES", warnings.Engines), ("COOLING", warnings.Cooling), ("QT DRIVE", warnings.QuantumDrive), ("RADAR", warnings.Radar),
                ("SHIELD SYSTEM", warnings.Shields), ("DOORS OPEN", warnings.Doors),
            }.Where(w => w.Item2 != Level.Normal));

        // A title with a badge for each item, in the colour of its level.
        private PlacePart[] Badges(String title, IEnumerable<(String Text, Level Level)> items)
        {
            PlacePart Badge(String text, Level level)
            {
                var color = this._stale ? Grey : level == Level.Critical ? Red : level == Level.Low ? Amber : this._accent;
                return new PlacePart(null, this.Text(text, 11, color), color, true);
            }

            var soft = this._stale ? Grey : this.Soft;
            return items.Select(i => Badge(i.Text, i.Level)).Prepend(new PlacePart(null, this.Text(title, 11, soft), soft, false)).ToArray();
        }

        // Everything on the line except the location, from left to right.
        private PlacePart[] PlaceParts()
        {
            var place = this._place;
            var wanted = place.CrimeLevel != Level.Normal;
            var crime = this._stale ? Grey : place.CrimeLevel == Level.Critical ? Red : wanted ? Amber : this.Soft;
            var law = this._stale || place.Law == null ? Grey : this.Soft;
            var armistice = this._stale ? Grey : this._accent;
            var lawText = this.Text(place.Law ?? "No jurisdiction", 12.5, law);
            Shorten(lawText, LongestLaw);
            return new[]
            {
                place.ShowLaw ? new PlacePart("law", lawText, law, false) : null,
                place.Armistice ? new PlacePart(null, this.Text("ARMISTICE", 11, armistice), armistice, true) : null,
                !place.ShowCrimeStat ? null : new PlacePart(null, this.Text($"CRIMESTAT {place.CrimeStat}", wanted ? 11 : 12, crime), crime, wanted),
            }.Where(p => p != null).ToArray();
        }

        // Lit from the top left, with a dark side at the bottom right.
        private static void DrawRaisedIcon(DrawingContext dc, String id, Point centre, Color color)
        {
            const Double Rod = 1.8;
            var icon = Icons.Get(id);
            var side = Mix(color, Dark, 0.62);
            var front = new LinearGradientBrush(
                new GradientStopCollection { new(Mix(color, Colors.White, 0.65), 0), new(color, 0.5), new(Mix(color, Dark, 0.35), 1) }, new Point(5, 2), new Point(17, 22))
            {
                MappingMode = BrushMappingMode.Absolute,
            };
            front.Freeze();

            dc.PushTransform(new TranslateTransform(centre.X - (IconSize / 2) - 0.4, centre.Y - (IconSize / 2) - 0.7));
            dc.PushTransform(new ScaleTransform(IconSize / 24, IconSize / 24));
            foreach (var depth in new[] { 1.0, 0.5 })
            {
                dc.PushTransform(new TranslateTransform(1.1 * depth, 2 * depth));
                dc.DrawGeometry(null, Line(side, 1, Rod), icon.Rods);
                dc.DrawGeometry(Fill(side, 1), null, icon.Body);
                dc.Pop();
            }

            dc.DrawGeometry(null, Line(front, Rod), icon.Rods);
            dc.DrawGeometry(front, Line(Mix(color, Colors.White, 0.65), 1, 0.7), icon.Body);
            dc.DrawGeometry(null, Line(Dark, 0.85, 1.5), icon.Cuts);
            dc.DrawGeometry(Fill(Dark, 0.5), null, icon.Holes);
            dc.Pop();
            dc.Pop();
        }

        private static void DrawIcon(DrawingContext dc, String id, Double x, Double y, Double size, Color color)
        {
            var icon = Icons.GetFlat(id);
            dc.PushTransform(new TranslateTransform(x, y));
            dc.PushTransform(new ScaleTransform(size / 24, size / 24));
            dc.DrawGeometry(Fill(color, 0.32), null, icon.Soft);
            dc.DrawGeometry(null, Line(color, 1, 1.5), icon.Lines);
            dc.DrawGeometry(Fill(color, 1), null, icon.Solid);
            dc.Pop();
            dc.Pop();
        }

        private static void Shorten(FormattedText text, Double width)
        {
            text.MaxTextWidth = Math.Max(width, 1);
            text.MaxLineCount = 1;
            text.Trimming = TextTrimming.CharacterEllipsis;
        }

        private static Geometry Path(Boolean closed, params Point[] points)
        {
            var geometry = new StreamGeometry();
            using (var draw = geometry.Open())
            {
                draw.BeginFigure(points[0], closed, closed);
                draw.PolyLineTo(points[1..], true, true);
            }

            geometry.Freeze();
            return geometry;
        }

        private FormattedText Text(String text, Double size, Color color) =>
            new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Font, size, Fill(color, 1), VisualTreeHelper.GetDpi(this).PixelsPerDip);

        private static Color Mix(Color from, Color to, Double part) => Color.FromRgb(
            (Byte)(from.R + ((to.R - from.R) * part)), (Byte)(from.G + ((to.G - from.G) * part)), (Byte)(from.B + ((to.B - from.B) * part)));

        private static Color WithAlpha(Color color, Double alpha) => Color.FromArgb((Byte)Math.Round(alpha * 255), color.R, color.G, color.B);

        private static Brush Fill(Color color, Double alpha)
        {
            var brush = new SolidColorBrush(WithAlpha(color, alpha));
            brush.Freeze();
            return brush;
        }

        private static Pen Line(Color color, Double alpha, Double width) => Line(Fill(color, alpha), width);

        private static Pen Line(Brush brush, Double width)
        {
            var pen = new Pen(brush, width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            pen.Freeze();
            return pen;
        }

        private sealed record PlacePart(String Icon, FormattedText Text, Color Color, Boolean Badge)
        {
            public const Double BadgePad = 6;

            public Double Width => this.Text.Width + (this.Icon == null ? 0 : PlaceIcon + PlaceIconGap) + (this.Badge ? 2 * BadgePad : 0);
        }
    }
}
