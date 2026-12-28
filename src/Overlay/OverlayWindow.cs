namespace IerOverlay.Overlay
{
    using System;
    using System.Runtime.InteropServices;
    using System.Windows;
    using System.Windows.Input;
    using System.Windows.Interop;
    using System.Windows.Media;

    // An ordinary see-through window that stays on top. It never takes the focus, and ignores the mouse unless the user is moving it.
    // Nothing is injected into the game.
    internal sealed class OverlayWindow : Window
    {
        // WS_EX_TRANSPARENT, WS_EX_TOOLWINDOW, WS_EX_LAYERED and WS_EX_NOACTIVATE.
        internal const Int64 IgnoreMouseStyle = 0x20;
        internal const Int64 ClickThroughStyles = IgnoreMouseStyle | 0x80 | 0x80000 | 0x08000000;

        private const Int32 ExStyleIndex = -20;

        // SWP_NOSIZE and SWP_NOACTIVATE.
        private const UInt32 PlaceFlags = 0x0001 | 0x0010;
        private static readonly IntPtr AboveOthers = new(-1);

        // Where the mouse took hold of the window, in screen pixels from its top left corner.
        private NativePoint _hold;

        public OverlayWindow(UIElement content)
        {
            this.Title = "IER Overlay";
            this.WindowStyle = WindowStyle.None;
            this.ResizeMode = ResizeMode.NoResize;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.ShowInTaskbar = false;
            this.ShowActivated = false;
            this.Focusable = false;
            this.IsHitTestVisible = false;
            this.Topmost = true;
            this.SizeToContent = SizeToContent.WidthAndHeight;
            this.Content = content;

            // Creates the window without showing it, so that the styles are set before it first appears.
            this.Handle = new WindowInteropHelper(this).EnsureHandle();
            SetWindowLongPtr(this.Handle, ExStyleIndex, new IntPtr(this.ExStyle | ClickThroughStyles));

            // Draws on the processor. The game keeps the graphics card so busy that the panel would freeze for seconds.
            HwndSource.FromHwnd(this.Handle).CompositionTarget.RenderMode = RenderMode.SoftwareOnly;
        }

        // The new top left corner in screen pixels, after the user dragged the window.
        public event Action<Int32, Int32> Dropped;

        public event Action RightClicked;

        public IntPtr Handle { get; }

        public Boolean IsDragged { get; private set; }

        public Boolean AcceptsMouse
        {
            get => this.IsHitTestVisible;
            set
            {
                this.IsHitTestVisible = value;
                SetWindowLongPtr(this.Handle, ExStyleIndex, new IntPtr(value ? this.ExStyle & ~IgnoreMouseStyle : this.ExStyle | IgnoreMouseStyle));
                if (!value && this.IsDragged)
                {
                    this.ReleaseMouseCapture();
                }
            }
        }

        public (Int32 Width, Int32 Height) PixelSize
        {
            get
            {
                GetWindowRect(this.Handle, out var rect);
                return (rect.Right - rect.Left, rect.Bottom - rect.Top);
            }
        }

        public Int64 ExStyle => GetWindowLongPtr(this.Handle, ExStyleIndex).ToInt64();

        // Moves to a point in screen pixels, above other windows.
        public void Place(Int32 x, Int32 y) => SetWindowPos(this.Handle, AboveOthers, x, y, 0, 0, PlaceFlags);

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            GetCursorPos(out var mouse);
            GetWindowRect(this.Handle, out var rect);
            this._hold = new NativePoint { X = mouse.X - rect.Left, Y = mouse.Y - rect.Top };
            this.IsDragged = this.CaptureMouse();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.IsDragged)
            {
                GetCursorPos(out var mouse);
                this.Place(mouse.X - this._hold.X, mouse.Y - this._hold.Y);
            }
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e) => this.ReleaseMouseCapture();

        // Also reached when something else ends the drag, so that the window can't stay stuck to the mouse.
        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            if (this.IsDragged)
            {
                this.IsDragged = false;
                GetWindowRect(this.Handle, out var rect);
                this.Dropped?.Invoke(rect.Left, rect.Top);
            }
        }

        protected override void OnMouseRightButtonUp(MouseButtonEventArgs e) => this.RightClicked?.Invoke();

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public Int32 X;
            public Int32 Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect
        {
            public Int32 Left;
            public Int32 Top;
            public Int32 Right;
            public Int32 Bottom;
        }

        [DllImport("user32.dll")]
        private static extern Boolean GetCursorPos(out NativePoint point);

        [DllImport("user32.dll")]
        private static extern Boolean GetWindowRect(IntPtr window, out NativeRect rect);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr(IntPtr window, Int32 index);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        private static extern IntPtr SetWindowLongPtr(IntPtr window, Int32 index, IntPtr value);

        [DllImport("user32.dll")]
        private static extern Boolean SetWindowPos(IntPtr window, IntPtr after, Int32 x, Int32 y, Int32 width, Int32 height, UInt32 flags);
    }
}
