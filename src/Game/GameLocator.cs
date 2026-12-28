namespace IerOverlay.Game
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Xml;

    // What the connection needs to know about the game right now.
    // ToString is overridden so that the passphrase can't reach a log by accident.
    public readonly struct GameTarget
    {
        public static readonly GameTarget NotRunning = new(false, null);

        public GameTarget(Boolean isRunning, String passphrase)
        {
            this.IsRunning = isRunning;
            this.Passphrase = passphrase;
        }

        public Boolean IsRunning { get; }

        // Null when the game hasn't saved a usable passphrase.
        public String Passphrase { get; }

        public override String ToString() => $"running={this.IsRunning}, passphrase={(this.Passphrase == null ? "none" : "found")}";
    }

    // Finds the running game and the telemetry passphrase that it saved in its own profile.
    // The passphrase is read when it's needed. The app never stores or logs it.
    public static class GameLocator
    {
        private const String ProcessName = "StarCitizen";
        private const String PassphraseAttribute = "GameTelemetryPassphrase";
        private const Int32 PassphraseMaxLength = 128;

        private static readonly String[] DefaultRoots =
        {
            @"C:\Program Files\Roberts Space Industries\StarCitizen\LIVE",
            @"C:\Program Files\Roberts Space Industries\StarCitizen\PTU",
            @"C:\Program Files\Roberts Space Industries\StarCitizen\EPTU",
        };

        public static GameTarget Locate()
        {
            var processes = Process.GetProcessesByName(ProcessName);
            try
            {
                if (processes.Length == 0)
                {
                    return GameTarget.NotRunning;
                }

                var root = processes.Select(p => ChannelRoot(ExecutablePath(p.Id))).FirstOrDefault(r => r != null);
                var roots = root != null ? new[] { root } : DefaultRoots;
                return new GameTarget(true, roots.Select(FindPassphrase).FirstOrDefault(p => p != null));
            }
            finally
            {
                foreach (var process in processes)
                {
                    process.Dispose();
                }
            }
        }

        // The first usable passphrase in the profiles under a channel folder such as LIVE, newest profile first.
        public static String FindPassphrase(String root)
        {
            foreach (var file in ProfileFiles(root))
            {
                try
                {
                    using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    var passphrase = ReadPassphrase(stream);
                    if (passphrase != null)
                    {
                        return passphrase;
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or XmlException)
                {
                    // The game may be writing the file. The next poll tries again.
                }
            }

            return null;
        }

        private static IEnumerable<String> ProfileFiles(String root)
        {
            var clients = new DirectoryInfo(Path.Combine(root, "USER", "Client"));
            return !clients.Exists
                ? Array.Empty<String>()
                : clients.GetDirectories()
                    .Select(c => new FileInfo(Path.Combine(c.FullName, "Profiles", "default", "attributes.xml")))
                    .Where(f => f.Exists)
                    .OrderByDescending(f => f.LastWriteTimeUtc)
                    .Select(f => f.FullName)
                    .ToArray();
        }

        private static String ReadPassphrase(Stream stream)
        {
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name == "Attr" && reader.GetAttribute("name") == PassphraseAttribute)
                {
                    return Normalize(reader.GetAttribute("value"));
                }
            }

            return null;
        }

        // The game accepts printable ASCII only.
        private static String Normalize(String value)
        {
            var trimmed = value?.Trim();
            return String.IsNullOrEmpty(trimmed) || trimmed.Length > PassphraseMaxLength || trimmed.Any(c => c < ' ' || c > '~')
                ? null
                : trimmed;
        }

        // LIVE\Bin64\StarCitizen.exe -> LIVE
        private static String ChannelRoot(String executable) =>
            executable == null ? null : Path.GetDirectoryName(Path.GetDirectoryName(executable));

        // Process.MainModule asks for more access than the game's anti-cheat may allow, so this asks for the least.
        private static String ExecutablePath(Int32 processId)
        {
            var handle = OpenProcess(ProcessQueryLimitedInformation, false, processId);
            if (handle == IntPtr.Zero)
            {
                return null;
            }

            try
            {
                var path = new StringBuilder(1024);
                var length = path.Capacity;
                return QueryFullProcessImageName(handle, 0, path, ref length) ? path.ToString() : null;
            }
            finally
            {
                CloseHandle(handle);
            }
        }

        private const UInt32 ProcessQueryLimitedInformation = 0x1000;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(UInt32 access, Boolean inheritHandle, Int32 processId);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern Boolean QueryFullProcessImageName(IntPtr process, UInt32 flags, StringBuilder path, ref Int32 length);

        [DllImport("kernel32.dll")]
        private static extern Boolean CloseHandle(IntPtr handle);
    }
}
