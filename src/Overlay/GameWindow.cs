namespace IerOverlay.Overlay
{
    using System;
    using System.Diagnostics;
    using System.Runtime.InteropServices;
    using System.Text;

    // Finds the game's window. It only asks Windows, never the game.
    internal static class GameWindow
    {
        private const String WindowClass = "CryENGINE";
        private const String ProcessName = "StarCitizen";

        // The last window that had the game's class, so that its process is looked up only once.
        private static IntPtr _known;
        private static Boolean _knownIsGame;

        // The game's picture in screen pixels. Null when there's none, when it's minimised, or when it must be the active window and isn't.
        public static ScreenArea? Find(Boolean active)
        {
            var window = active ? GetForegroundWindow() : FindWindow(WindowClass, null);
            var name = new StringBuilder(64);
            if (window == IntPtr.Zero || GetClassName(window, name, name.Capacity) == 0 || name.ToString() != WindowClass || IsIconic(window) || !IsGame(window))
            {
                return null;
            }

            var origin = default(NativePoint);
            return GetClientRect(window, out var size) && ClientToScreen(window, ref origin) && size.Right > 0 && size.Bottom > 0
                ? new ScreenArea(origin.X, origin.Y, size.Right, size.Bottom)
                : null;
        }

        private static Boolean IsGame(IntPtr window)
        {
            if (window != _known)
            {
                GetWindowThreadProcessId(window, out var processId);
                try
                {
                    using var process = Process.GetProcessById((Int32)processId);
                    (_known, _knownIsGame) = (window, process.ProcessName == ProcessName);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    // It has just closed.
                    return false;
                }
            }

            return _knownIsGame;
        }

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
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindow(String className, String title);

        [DllImport("user32.dll")]
        private static extern Boolean IsIconic(IntPtr window);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern Int32 GetClassName(IntPtr window, StringBuilder name, Int32 length);

        [DllImport("user32.dll")]
        private static extern UInt32 GetWindowThreadProcessId(IntPtr window, out UInt32 processId);

        [DllImport("user32.dll")]
        private static extern Boolean GetClientRect(IntPtr window, out NativeRect rect);

        [DllImport("user32.dll")]
        private static extern Boolean ClientToScreen(IntPtr window, ref NativePoint point);
    }
}
