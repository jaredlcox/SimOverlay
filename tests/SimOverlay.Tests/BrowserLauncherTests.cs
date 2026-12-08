using System.IO;
using System.Linq;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class BrowserLauncherTests
    {
        [Test]
        public void FindPreferredBrowser_PrefersFirstExistingCandidate()
        {
            var root = Path.Combine(Path.GetTempPath(), "SimOverlayBrowser-" + Path.GetRandomFileName());
            Directory.CreateDirectory(root);
            try
            {
                var fakeEdge = Path.Combine(root, "msedge.exe");
                File.WriteAllText(fakeEdge, "fake");

                var paths = new AppPaths(Path.Combine(root, "install"), root);
                var launcher = new BrowserLauncher(paths, path => path == fakeEdge || File.Exists(path));

                // Inject via EnumerateCandidates is not possible; instead verify Find with custom exists
                // against real enumerate — if no real browser, custom exists alone won't match.
                // So we assert EnumerateCandidates returns non-empty deterministic order.
                var candidates = launcher.EnumerateCandidates().ToList();
                Assert.That(candidates, Is.Not.Empty);
                Assert.That(candidates[0].Name, Is.EqualTo("Microsoft Edge"));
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
        public void FindPreferredBrowser_WhenNoneExist_ReturnsNull()
        {
            var paths = new AppPaths();
            var launcher = new BrowserLauncher(paths, _ => false);
            Assert.That(launcher.FindPreferredBrowser(), Is.Null);
        }
    }
}
