namespace IerOverlay
{
    using System;
    using System.Threading;
    using System.Windows;

    using IerOverlay.Game;

    internal static class App
    {
        // For example "1.2.0".
        public static String Version { get; } = typeof(App).Assembly.GetName().Version.ToString(3);

        [STAThread]
        private static Int32 Main(String[] arguments)
        {
            if (arguments is ["--check"])
            {
                return SelfCheck.Run();
            }

            using var single = new Mutex(true, @"Local\IER-Overlay", out var first);
            if (!first)
            {
                MessageBox.Show($"IER Overlay is already running, so this version ({Version}) didn't start.\n\nTo change versions, right-click the eagle icon in the tray and choose Exit. Then start this one again.", "IER Overlay");
                return 0;
            }

            Log.Start();
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            using var telemetry = new TelemetryClient(new TelemetryOptions(), GameLocator.Locate, Log.Write);
            using var controller = new Controller(
                app, telemetry, new SettingsFile(SettingsFile.DefaultPath), new StartupEntry(StartupEntry.RunKey, Environment.ProcessPath));
            telemetry.Start();
            return app.Run();
        }
    }
}
