using System;
using System.Net.Http;
using SimOverlay.Core;

namespace SimOverlay.Updater
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length == 0 || IsHelp(args[0]))
            {
                PrintUsage();
                return args.Length == 0 ? 1 : 0;
            }

            try
            {
                var command = args[0].Trim().ToLowerInvariant();
                switch (command)
                {
                    case "verify":
                        return Verify(args);
                    case "stage":
                        return Stage(args);
                    case "apply":
                        return Apply(args);
                    case "rollback":
                        return Rollback(args);
                    case "apply-package":
                        return ApplyPackage(args);
                    case "check":
                        return CheckManifest(args);
                    default:
                        Console.Error.WriteLine("Unknown command: " + args[0]);
                        PrintUsage();
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("ERROR: " + ex.Message);
                return 1;
            }
        }

        private static int Verify(string[] args)
        {
            var package = GetOption(args, "--package");
            var sha = GetOption(args, "--sha256");
            Require(package, "--package");
            Require(sha, "--sha256");

            if (Integrity.VerifySha256(package, sha))
            {
                Console.WriteLine("OK: SHA-256 matches.");
                return 0;
            }

            Console.Error.WriteLine("FAIL: SHA-256 mismatch. Actual=" + Integrity.ComputeSha256Hex(package));
            return 2;
        }

        private static int Stage(string[] args)
        {
            var paths = CreatePaths(args);
            var package = GetOption(args, "--package");
            var sha = GetOption(args, "--sha256");
            var version = GetOption(args, "--version");
            Require(package, "--package");
            Require(sha, "--sha256");
            Require(version, "--version");

            var result = new UpdateApplier(paths).StagePackage(package, sha, version);
            return WriteResult(result);
        }

        private static int Apply(string[] args)
        {
            var paths = CreatePaths(args);
            var version = GetOption(args, "--version");
            Require(version, "--version");
            var ignoreGuard = HasFlag(args, "--force");

            var result = new UpdateApplier(paths).ApplyStaged(version, ignoreGuard);
            return WriteResult(result);
        }

        private static int Rollback(string[] args)
        {
            var paths = CreatePaths(args);
            var result = new UpdateApplier(paths).Rollback();
            return WriteResult(result);
        }

        private static int ApplyPackage(string[] args)
        {
            var paths = CreatePaths(args);
            var package = GetOption(args, "--package");
            var sha = GetOption(args, "--sha256");
            var version = GetOption(args, "--version");
            Require(package, "--package");
            Require(sha, "--sha256");
            Require(version, "--version");
            var ignoreGuard = HasFlag(args, "--force");

            var result = new UpdateApplier(paths).VerifyAndApplyPackage(package, sha, version, ignoreGuard);
            return WriteResult(result);
        }

        private static int CheckManifest(string[] args)
        {
            var url = GetOption(args, "--manifest-url");
            if (string.IsNullOrWhiteSpace(url))
            {
                Console.WriteLine("No --manifest-url configured. Update check skipped (safe no-op).");
                Console.WriteLine("Configure a public HTTPS latest.json URL before enabling automatic updates.");
                return 0;
            }

            if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine("Manifest URL must use HTTPS.");
                return 1;
            }

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                var json = client.GetStringAsync(url).GetAwaiter().GetResult();
                var manifest = UpdateManifest.ParseJson(json);
                Console.WriteLine("Manifest OK: version=" + manifest.Version + " channel=" + (manifest.Channel ?? "n/a"));
                Console.WriteLine("Package URL: " + manifest.Url);
                Console.WriteLine("SHA-256: " + manifest.Sha256);

                var currentText = GetOption(args, "--current");
                if (!string.IsNullOrWhiteSpace(currentText))
                {
                    var current = AppVersion.Parse(currentText);
                    if (manifest.ParsedVersion > current)
                    {
                        Console.WriteLine("Update available: " + current + " -> " + manifest.ParsedVersion);
                        return 10;
                    }

                    Console.WriteLine("Already up to date (" + current + ").");
                }
            }

            return 0;
        }

        private static AppPaths CreatePaths(string[] args)
        {
            var install = GetOption(args, "--install-dir");
            var userData = GetOption(args, "--user-data");
            return new AppPaths(install, userData);
        }

        private static int WriteResult(UpdateResult result)
        {
            if (result.Success)
            {
                Console.WriteLine("OK: " + result.Message);
                return 0;
            }

            Console.Error.WriteLine("FAIL: " + result.Message);
            return 2;
        }

        private static void Require(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Missing required option " + name);
            }
        }

        private static string GetOption(string[] args, string name)
        {
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            return null;
        }

        private static bool HasFlag(string[] args, string name)
        {
            for (var i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsHelp(string value)
        {
            return value == "-h" || value == "--help" || value == "/?" || value == "help";
        }

        private static void PrintUsage()
        {
            Console.WriteLine("SimOverlay.Updater " + AppVersion.FromExecutingAssembly());
            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("  verify        --package <zip> --sha256 <hex>");
            Console.WriteLine("  stage         --package <zip> --sha256 <hex> --version <semver> [--install-dir <path>] [--user-data <path>]");
            Console.WriteLine("  apply         --version <semver> [--install-dir <path>] [--user-data <path>] [--force]");
            Console.WriteLine("  apply-package --package <zip> --sha256 <hex> --version <semver> [--install-dir <path>] [--user-data <path>] [--force]");
            Console.WriteLine("  rollback      [--install-dir <path>] [--user-data <path>]");
            Console.WriteLine("  check         [--manifest-url <https://.../latest.json>] [--current <semver>]");
            Console.WriteLine();
            Console.WriteLine("Notes:");
            Console.WriteLine("  --force bypasses simulator process detection (use only in tests).");
            Console.WriteLine("  check without --manifest-url is a safe no-op.");
        }
    }
}
