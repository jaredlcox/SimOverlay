using System;
using System.IO;

namespace SimOverlay.Core
{
    /// <summary>
    /// Resolves install and per-user data locations. User data lives under LocalAppData
    /// so application updates do not wipe settings or browser sessions.
    /// </summary>
    public sealed class AppPaths
    {
        public const string AppFolderName = "SimOverlay";

        public AppPaths(string installDirectory = null, string localAppDataRoot = null)
        {
            InstallDirectory = string.IsNullOrWhiteSpace(installDirectory)
                ? AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                : Path.GetFullPath(installDirectory);

            var localRoot = string.IsNullOrWhiteSpace(localAppDataRoot)
                ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                : localAppDataRoot;

            UserDataDirectory = Path.Combine(localRoot, AppFolderName);
            SettingsPath = Path.Combine(UserDataDirectory, "settings.json");
            BookmarksPath = Path.Combine(UserDataDirectory, "bookmarks.json");
            BrowserProfileDirectory = Path.Combine(UserDataDirectory, "browser-profile");
            UpdatesDirectory = Path.Combine(UserDataDirectory, "updates");
            UpdateCacheDirectory = Path.Combine(UpdatesDirectory, "cache");
            UpdateStagingDirectory = Path.Combine(UpdatesDirectory, "staging");
            PreviousInstallDirectory = Path.Combine(InstallDirectory, "previous");
            VersionFilePath = Path.Combine(InstallDirectory, "VERSION");
        }

        public string InstallDirectory { get; }
        public string UserDataDirectory { get; }
        public string SettingsPath { get; }
        public string BookmarksPath { get; }
        public string BrowserProfileDirectory { get; }
        public string UpdatesDirectory { get; }
        public string UpdateCacheDirectory { get; }
        public string UpdateStagingDirectory { get; }
        public string PreviousInstallDirectory { get; }
        public string VersionFilePath { get; }

        public void EnsureUserDirectories()
        {
            Directory.CreateDirectory(UserDataDirectory);
            Directory.CreateDirectory(BrowserProfileDirectory);
            Directory.CreateDirectory(UpdateCacheDirectory);
            Directory.CreateDirectory(UpdateStagingDirectory);
        }
    }
}
