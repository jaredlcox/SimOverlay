using System.IO;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class AppPathsTests
    {
        [Test]
        public void Constructor_CustomRoots_BuildsExpectedChildren()
        {
            var install = Path.Combine(Path.GetTempPath(), "SimOverlayInstallTest");
            var local = Path.Combine(Path.GetTempPath(), "SimOverlayLocalTest");
            var paths = new AppPaths(install, local);

            Assert.That(paths.InstallDirectory, Is.EqualTo(Path.GetFullPath(install)));
            Assert.That(paths.UserDataDirectory, Is.EqualTo(Path.Combine(local, "SimOverlay")));
            Assert.That(paths.BrowserProfileDirectory, Does.EndWith(Path.Combine("SimOverlay", "browser-profile")));
            Assert.That(paths.UpdateCacheDirectory, Does.EndWith(Path.Combine("updates", "cache")));
            Assert.That(paths.PreviousInstallDirectory, Is.EqualTo(Path.Combine(Path.GetFullPath(install), "previous")));
            Assert.That(paths.VersionFilePath, Is.EqualTo(Path.Combine(Path.GetFullPath(install), "VERSION")));
        }

        [Test]
        public void EnsureUserDirectories_CreatesFolders()
        {
            var root = Path.Combine(Path.GetTempPath(), "SimOverlayPaths-" + Path.GetRandomFileName());
            try
            {
                var paths = new AppPaths(Path.Combine(root, "install"), root);
                paths.EnsureUserDirectories();

                Assert.That(Directory.Exists(paths.UserDataDirectory), Is.True);
                Assert.That(Directory.Exists(paths.BrowserProfileDirectory), Is.True);
                Assert.That(Directory.Exists(paths.UpdateCacheDirectory), Is.True);
                Assert.That(Directory.Exists(paths.UpdateStagingDirectory), Is.True);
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
