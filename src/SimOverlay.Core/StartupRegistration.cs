using System;
using Microsoft.Win32;

namespace SimOverlay.Core
{
    public interface IStartupRunStore
    {
        string GetValue(string name);
        void SetValue(string name, string value);
        void DeleteValue(string name);
    }

    /// <summary>
    /// Per-user "Start with Windows" via HKCU Run. No elevation and no Group Policy changes.
    /// </summary>
    public sealed class StartupRegistration
    {
        public const string ValueName = "SimOverlay";
        public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

        private readonly IStartupRunStore _store;

        public StartupRegistration(IStartupRunStore store = null)
        {
            _store = store ?? new RegistryStartupRunStore();
        }

        public bool IsEnabled()
        {
            return !string.IsNullOrWhiteSpace(GetRegisteredCommand());
        }

        public string GetRegisteredCommand()
        {
            return _store.GetValue(ValueName);
        }

        public void SetEnabled(bool enabled, string executablePath)
        {
            if (enabled)
            {
                if (string.IsNullOrWhiteSpace(executablePath))
                {
                    throw new ArgumentException("executablePath is required when enabling startup.", nameof(executablePath));
                }

                _store.SetValue(ValueName, FormatCommand(executablePath));
            }
            else
            {
                _store.DeleteValue(ValueName);
            }
        }

        public static string FormatCommand(string executablePath)
        {
            var trimmed = executablePath.Trim();
            if (trimmed.StartsWith("\"", StringComparison.Ordinal))
            {
                return trimmed;
            }

            return "\"" + trimmed + "\"";
        }

        private sealed class RegistryStartupRunStore : IStartupRunStore
        {
            public string GetValue(string name)
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false))
                {
                    if (key == null)
                    {
                        return null;
                    }

                    return key.GetValue(name) as string;
                }
            }

            public void SetValue(string name, string value)
            {
                using (var key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
                {
                    if (key == null)
                    {
                        throw new InvalidOperationException("Unable to open HKCU Run key for writing.");
                    }

                    key.SetValue(name, value);
                }
            }

            public void DeleteValue(string name)
            {
                using (var key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
                {
                    if (key == null)
                    {
                        return;
                    }

                    key.DeleteValue(name, throwOnMissingValue: false);
                }
            }
        }
    }
}
