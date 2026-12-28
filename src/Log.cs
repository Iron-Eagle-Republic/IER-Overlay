namespace IerOverlay
{
    using System;
    using System.IO;

    // A short log of connection events, started again on each launch. It never holds the passphrase or any stats.
    internal static class Log
    {
        private static readonly Object Gate = new();
        private static readonly String LogFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IER-Overlay", "overlay.log");

        public static void Start() => Try(() =>
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogFile));
            File.WriteAllText(LogFile, "");
        });

        public static void Write(String message) =>
            Try(() => File.AppendAllText(LogFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}"));

        // The overlay works without a log, so a failure here is ignored.
        private static void Try(Action write)
        {
            lock (Gate)
            {
                try
                {
                    write();
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                }
            }
        }
    }
}
