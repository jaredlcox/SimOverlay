using System;
using System.IO;
using System.IO.Compression;

namespace SimOverlay.Core
{
    public sealed class UpdateResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string AppliedVersion { get; set; }
    }

    /// <summary>
    /// Stages, applies, and rolls back portable update packages without touching user data.
    /// </summary>
    public sealed class UpdateApplier
    {
        private readonly AppPaths _paths;
        private readonly SimulatorGuard _guard;

        public UpdateApplier(AppPaths paths, SimulatorGuard guard = null)
        {
            _paths = paths ?? throw new ArgumentNullException(nameof(paths));
            _guard = guard ?? new SimulatorGuard();
        }

        public UpdateResult StagePackage(string packageZipPath, string expectedSha256, string version)
        {
            if (!File.Exists(packageZipPath))
            {
                return Fail("Package file not found: " + packageZipPath);
            }

            if (!Integrity.VerifySha256(packageZipPath, expectedSha256))
            {
                return Fail("Package SHA-256 verification failed.");
            }

            AppVersion parsed;
            if (!AppVersion.TryParse(version, out parsed))
            {
                return Fail("Invalid version: " + version);
            }

            _paths.EnsureUserDirectories();
            var stagingRoot = Path.Combine(_paths.UpdateStagingDirectory, parsed.ToString());
            if (Directory.Exists(stagingRoot))
            {
                Directory.Delete(stagingRoot, true);
            }

            Directory.CreateDirectory(stagingRoot);
            ZipFile.ExtractToDirectory(packageZipPath, stagingRoot);

            // Support zips that contain a single top-level folder.
            stagingRoot = UnwrapSingleDirectory(stagingRoot);

            if (!File.Exists(Path.Combine(stagingRoot, "SimOverlay.exe")) &&
                !File.Exists(Path.Combine(stagingRoot, "VERSION")))
            {
                return Fail("Staged package does not look like a SimOverlay portable build.");
            }

            WriteVersionFile(Path.Combine(stagingRoot, "VERSION"), parsed.ToString());
            return new UpdateResult
            {
                Success = true,
                Message = "Staged version " + parsed,
                AppliedVersion = parsed.ToString()
            };
        }

        public UpdateResult ApplyStaged(string version, bool ignoreSimulatorGuard = false)
        {
            AppVersion parsed;
            if (!AppVersion.TryParse(version, out parsed))
            {
                return Fail("Invalid version: " + version);
            }

            if (!ignoreSimulatorGuard && _guard.IsSimulatorRunning())
            {
                var names = string.Join(", ", _guard.GetRunningSimulatorProcessNames());
                return Fail("Simulator process(es) running; refusing to apply update: " + names);
            }

            var stagingRoot = UnwrapSingleDirectory(Path.Combine(_paths.UpdateStagingDirectory, parsed.ToString()));
            if (!Directory.Exists(stagingRoot))
            {
                return Fail("Staging directory not found for version " + parsed);
            }

            try
            {
                SnapshotCurrentInstall();
                CopyInstallFiles(stagingRoot, _paths.InstallDirectory);
                WriteVersionFile(_paths.VersionFilePath, parsed.ToString());

                if (!File.Exists(Path.Combine(_paths.InstallDirectory, "SimOverlay.exe")) &&
                    !File.Exists(_paths.VersionFilePath))
                {
                    Rollback();
                    return Fail("Health check failed after apply; rolled back.");
                }

                return new UpdateResult
                {
                    Success = true,
                    Message = "Applied version " + parsed,
                    AppliedVersion = parsed.ToString()
                };
            }
            catch (Exception ex)
            {
                try
                {
                    Rollback();
                }
                catch
                {
                    // Preserve original failure.
                }

                return Fail("Apply failed: " + ex.Message);
            }
        }

        public UpdateResult Rollback()
        {
            if (!Directory.Exists(_paths.PreviousInstallDirectory))
            {
                return Fail("No previous install snapshot is available to roll back.");
            }

            CopyInstallFiles(_paths.PreviousInstallDirectory, _paths.InstallDirectory);
            return new UpdateResult
            {
                Success = true,
                Message = "Rolled back to previous install snapshot."
            };
        }

        public UpdateResult VerifyAndApplyPackage(string packageZipPath, string expectedSha256, string version, bool ignoreSimulatorGuard = false)
        {
            var staged = StagePackage(packageZipPath, expectedSha256, version);
            if (!staged.Success)
            {
                return staged;
            }

            return ApplyStaged(version, ignoreSimulatorGuard);
        }

        private void SnapshotCurrentInstall()
        {
            if (Directory.Exists(_paths.PreviousInstallDirectory))
            {
                Directory.Delete(_paths.PreviousInstallDirectory, true);
            }

            Directory.CreateDirectory(_paths.PreviousInstallDirectory);
            CopyInstallFiles(_paths.InstallDirectory, _paths.PreviousInstallDirectory, skipPreviousFolder: true);
        }

        private static void CopyInstallFiles(string sourceDir, string destDir, bool skipPreviousFolder = false)
        {
            Directory.CreateDirectory(destDir);
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                var name = Path.GetFileName(file);
                File.Copy(file, Path.Combine(destDir, name), true);
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                var name = Path.GetFileName(dir);
                if (skipPreviousFolder && name.Equals("previous", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var target = Path.Combine(destDir, name);
                if (Directory.Exists(target))
                {
                    Directory.Delete(target, true);
                }

                CopyDirectoryRecursive(dir, target);
            }
        }

        private static void CopyDirectoryRecursive(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            }

            foreach (var dir in Directory.GetDirectories(sourceDir))
            {
                CopyDirectoryRecursive(dir, Path.Combine(destDir, Path.GetFileName(dir)));
            }
        }

        private static string UnwrapSingleDirectory(string root)
        {
            if (!Directory.Exists(root))
            {
                return root;
            }

            var entries = Directory.GetFileSystemEntries(root);
            if (entries.Length == 1 && Directory.Exists(entries[0]))
            {
                var name = Path.GetFileName(entries[0]);
                if (!name.Equals("previous", StringComparison.OrdinalIgnoreCase))
                {
                    return entries[0];
                }
            }

            return root;
        }

        private static void WriteVersionFile(string path, string version)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            File.WriteAllText(path, version.Trim() + Environment.NewLine);
        }

        private static UpdateResult Fail(string message)
        {
            return new UpdateResult { Success = false, Message = message };
        }
    }
}
