namespace IerOverlay.Overlay
{
    using System;
    using System.Linq;
    using System.Windows;
    using System.Windows.Media;

    using IerOverlay.Game;

    // Four see-through strips of light along the edges of the game. Small windows, because one over the whole screen would cost far more.
    internal sealed class EdgeLights
    {
        // The width of a strip, as a part of the game's height.
        private const Double Depth = 0.07;
        private const Double Brightest = 0.6;

        private static readonly Color Blue = Color.FromRgb(0x4F, 0xC3, 0xFF);
        private static readonly Color Yellow = Color.FromRgb(0xFF, 0xD6, 0x1F);
        private static readonly Color Red = Color.FromRgb(0xFF, 0x3B, 0x30);
        private static readonly Color Purple = Color.FromRgb(0xC0, 0x5C, 0xFF);

        private readonly Light[] _lights = Enum.GetValues<Edge>().Select(e => new Light(e)).ToArray();

        // Hull damage, low health and the landing gear have no direction, so they light every edge.
        public void Show(ScreenArea game, Hit hit, Double strength)
        {
            foreach (var light in this._lights)
            {
                if (strength > 0 && ColorOf(hit, light.Edge) is { } color)
                {
                    light.Show(game, color, strength * Brightest);
                }
                else
                {
                    light.Hide();
                }
            }
        }

        public void Hide()
        {
            foreach (var light in this._lights)
            {
                light.Hide();
            }
        }

        // Null when the edge stays dark.
        internal static Color? ColorOf(Hit hit, Edge edge) => hit.Hull || hit.Gear ? Red : hit.Pilot ? Yellow : hit[edge] switch
        {
            ShieldLeft.Good => Blue,
            ShieldLeft.Below50 => Purple,
            ShieldLeft.Below25 => Yellow,
            _ => null,
        };

        // In screen pixels.
        internal static ScreenArea Strip(ScreenArea game, Edge edge)
        {
            var depth = Math.Max((Int32)Math.Round(game.Height * Depth), 1);
            return edge switch
            {
                Edge.Top => game with { Height = depth },
                Edge.Bottom => game with { Y = game.Y + game.Height - depth, Height = depth },
                Edge.Left => game with { Width = depth },
                _ => game with { X = game.X + game.Width - depth, Width = depth },
            };
        }

        private sealed class Light
        {
            private readonly Glow _glow;
            private readonly OverlayWindow _window;

            public Light(Edge edge)
            {
                this.Edge = edge;
                this._glow = new Glow(edge);
                this._window = new OverlayWindow(this._glow);
            }

            public Edge Edge { get; }

            public void Show(ScreenArea game, Color color, Double opacity)
            {
                this._window.Opacity = opacity;
                this._glow.SetColor(color);
                if (this._window.IsVisible)
                {
                    return;
                }

                // Placed before the size is set, because the scaling depends on the monitor.
                var area = EdgeLights.Strip(game, this.Edge);
                this._window.Place(area.X, area.Y);
                var scale = VisualTreeHelper.GetDpi(this._window);
                (this._glow.Width, this._glow.Height) = (area.Width / scale.DpiScaleX, area.Height / scale.DpiScaleY);
                this._window.Show();
                this._window.UpdateLayout();
                this._window.Place(area.X, area.Y);
            }

            public void Hide()
            {
                if (this._window.IsVisible)
                {
                    this._window.Hide();
                }
            }
        }

        // Brightest at the edge of the screen, and gone at the inner side.
        internal sealed class Glow : FrameworkElement
        {
            private readonly Edge _edge;
            private Color _color;

            public Glow(Edge edge) => this._edge = edge;

            public void SetColor(Color color)
            {
                if (color != this._color)
                {
                    this._color = color;
                    this.InvalidateVisual();
                }
            }

            protected override void OnRender(DrawingContext dc)
            {
                var (from, to) = this._edge switch
                {
                    Edge.Top => (new Point(0, 0), new Point(0, 1)),
                    Edge.Bottom => (new Point(0, 1), new Point(0, 0)),
                    Edge.Left => (new Point(0, 0), new Point(1, 0)),
                    _ => (new Point(1, 0), new Point(0, 0)),
                };
                Color Part(Byte alpha) => Color.FromArgb(alpha, this._color.R, this._color.G, this._color.B);
                var brush = new LinearGradientBrush(
                    new GradientStopCollection { new(Part(255), 0), new(Part(110), 0.3), new(Part(30), 0.65), new(Part(0), 1) }, from, to);
                brush.Freeze();
                dc.DrawRectangle(brush, null, new Rect(this.RenderSize));
            }
        }
    }
}
