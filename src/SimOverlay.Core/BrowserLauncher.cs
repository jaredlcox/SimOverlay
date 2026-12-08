using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace SimOverlay.Core
{
    public sealed class BrowserInfo
    {
        public BrowserInfo(string name, string executablePath)
        {
            Name = name;
            ExecutablePath = executablePath;
        }

        public string Name { get; }
        public string ExecutablePath { get; }
    }

    /// <summary>
    /// Discovers installed Chromium browsers and launches them in application mode
    /// with a SimOverlay-owned user data directory for session persistence.
    /// </summary>
    public sealed class BrowserLauncher
    {
        private readonly AppPaths _paths;
        private readonly Func<string, bool> _fileExists;

        public BrowserLauncher(AppPaths paths, Func<string, bool> fileExists = null)
        {
            _paths = paths ?? throw new ArgumentNullException(nameof(paths));
            _fileExists = fileExists ?? File.Exists;
        }

        public BrowserInfo FindPreferredBrowser()
        {
            foreach (var candidate in EnumerateCandidates())
            {
                if (_fileExists(candidate.ExecutablePath))
                {
                    return candidate;
                }
            }

            return null;
        }

        public IEnumerable<BrowserInfo> EnumerateCandidates()
        {
            var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            yield return new BrowserInfo(
                "Microsoft Edge",
                Path.Combine(programFilesX86, "Microsoft", "Edge", "Application", "msedge.exe"));
            yield return new BrowserInfo(
                "Microsoft Edge",
                Path.Combine(programFiles, "Microsoft", "Edge", "Application", "msedge.exe"));
            yield return new BrowserInfo(
                "Google Chrome",
                Path.Combine(programFiles, "Google", "Chrome", "Application", "chrome.exe"));
            yield return new BrowserInfo(
                "Google Chrome",
                Path.Combine(programFilesX86, "Google", "Chrome", "Application", "chrome.exe"));
            yield return new BrowserInfo(
                "Google Chrome",
                Path.Combine(localAppData, "Google", "Chrome", "Application", "chrome.exe"));
        }

        public Process StartAppMode(string url, BrowserInfo browser = null)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("url is required.", nameof(url));
            }

            var selected = browser ?? FindPreferredBrowser();
            if (selected == null)
            {
                throw new InvalidOperationException(
                    "No supported Chromium browser was found. Install Microsoft Edge or Google Chrome.");
            }

            _paths.EnsureUserDirectories();

            var args = string.Format(
                CultureInvariant("--user-data-dir=\"{0}\" --app={1} --no-first-run --disable-features=TranslateUI"),
                _paths.BrowserProfileDirectory,
                url);

            var startInfo = new ProcessStartInfo
            {
                FileName = selected.ExecutablePath,
                Arguments = args,
                UseShellExecute = false
            };

            return Process.Start(startInfo);
        }

        private static string CultureInvariant(string format, params object[] args)
        {
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, format, args);
        }
    }
}
