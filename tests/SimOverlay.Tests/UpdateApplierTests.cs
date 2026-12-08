using System.IO;
using System.IO.Compression;
using System.Text;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class UpdateApplierTests
    {
        [Test]
        public void VerifyStageApplyRollback_WorksOnTempInstall()
        {
            var root = Path.Combine(Path.GetTempPath(), "SimOverlayUpdate-" + Path.GetRandomFileName());
            var install = Path.Combine(root, "install");
            var user = Path.Combine(root, "user");
            Directory.CreateDirectory(install);

            try
            {
                File.WriteAllText(Path.Combine(install, "SimOverlay.exe"), "old-binary");
                File.WriteAllText(Path.Combine(install, "VERSION"), "0.1.0" + System.Environment.NewLine);

                var packageDir = Path.Combine(root, "pkg");
                Directory.CreateDirectory(packageDir);
                File.WriteAllText(Path.Combine(packageDir, "SimOverlay.exe"), "new-binary");
                File.WriteAllText(Path.Combine(packageDir, "SimOverlay.Updater.exe"), "updater");
                File.WriteAllText(Path.Combine(packageDir, "VERSION"), "0.1.1" + System.Environment.NewLine);

                var zipPath = Path.Combine(root, "SimOverlay-0.1.1-win-anycpu.zip");
                ZipFile.CreateFromDirectory(packageDir, zipPath);
                var sha = Integrity.ComputeSha256Hex(zipPath);

                var paths = new AppPaths(install, user);
                var guard = new SimulatorGuard(new[] { "aboutGOLF" }, () => new string[0]);
                var applier = new UpdateApplier(paths, guard);

                var apply = applier.VerifyAndApplyPackage(zipPath, sha, "0.1.1");
                Assert.That(apply.Success, Is.True, apply.Message);
                Assert.That(File.ReadAllText(Path.Combine(install, "SimOverlay.exe")), Is.EqualTo("new-binary"));
                Assert.That(File.ReadAllText(paths.VersionFilePath).Trim(), Is.EqualTo("0.1.1"));
                Assert.That(File.Exists(Path.Combine(paths.PreviousInstallDirectory, "SimOverlay.exe")), Is.True);

                var rollback = applier.Rollback();
                Assert.That(rollback.Success, Is.True, rollback.Message);
                Assert.That(File.ReadAllText(Path.Combine(install, "SimOverlay.exe")), Is.EqualTo("old-binary"));
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }

        [Test]
        public void ApplyStaged_WhenSimulatorRunning_Refuses()
        {
            var root = Path.Combine(Path.GetTempPath(), "SimOverlayUpdateGuard-" + Path.GetRandomFileName());
            var install = Path.Combine(root, "install");
            var user = Path.Combine(root, "user");
            Directory.CreateDirectory(install);
            File.WriteAllText(Path.Combine(install, "SimOverlay.exe"), "old");

            try
            {
                var packageDir = Path.Combine(root, "pkg");
                Directory.CreateDirectory(packageDir);
                File.WriteAllText(Path.Combine(packageDir, "SimOverlay.exe"), "new");
                var zipPath = Path.Combine(root, "pkg.zip");
                ZipFile.CreateFromDirectory(packageDir, zipPath);
                var sha = Integrity.ComputeSha256Hex(zipPath);

                var paths = new AppPaths(install, user);
                var guard = new SimulatorGuard(new[] { "aboutGOLF" }, () => new[] { "aboutGOLF" });
                var applier = new UpdateApplier(paths, guard);

                Assert.That(applier.StagePackage(zipPath, sha, "0.1.2").Success, Is.True);
                var apply = applier.ApplyStaged("0.1.2");
                Assert.That(apply.Success, Is.False);
                Assert.That(apply.Message, Does.Contain("Simulator"));
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }

        [Test]
        public void StagePackage_BadHash_Fails()
        {
            var root = Path.Combine(Path.GetTempPath(), "SimOverlayBadHash-" + Path.GetRandomFileName());
            Directory.CreateDirectory(root);
            try
            {
                var zipPath = Path.Combine(root, "x.zip");
                File.WriteAllBytes(zipPath, Encoding.UTF8.GetBytes("not-really-a-zip-but-hashed"));
                var paths = new AppPaths(Path.Combine(root, "install"), root);
                var result = new UpdateApplier(paths).StagePackage(zipPath, new string('a', 64), "0.1.0");
                Assert.That(result.Success, Is.False);
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, true);
                }
            }
        }
    }
}
