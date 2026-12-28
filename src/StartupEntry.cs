namespace IerOverlay
{
    using System;

    using Microsoft.Win32;

    // "Start with Windows", for the current user only. Windows keeps the choice, so it isn't in the settings file.
    public sealed class StartupEntry
    {
        public const String RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const String Name = "IER Overlay";

        private readonly String _key;
        private readonly String _command;

        public StartupEntry(String key, String program)
        {
            this._key = key;
            this._command = $"\"{program}\"";
        }

        public Boolean Enabled
        {
            get
            {
                using var key = Registry.CurrentUser.OpenSubKey(this._key);
                return key?.GetValue(Name) != null;
            }

            set
            {
                using var key = Registry.CurrentUser.CreateSubKey(this._key);
                if (value)
                {
                    key.SetValue(Name, this._command);
                }
                else
                {
                    key.DeleteValue(Name, false);
                }
            }
        }

        // Each version has its own folder, so the entry has to follow the version that was started last.
        public void PointToThisVersion()
        {
            if (this.Enabled)
            {
                this.Enabled = true;
            }
        }
    }
}
