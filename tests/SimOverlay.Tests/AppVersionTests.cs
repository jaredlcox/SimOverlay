using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class AppVersionTests
    {
        [Test]
        public void TryParse_ValidSemVer_Succeeds()
        {
            AppVersion version;
            Assert.That(AppVersion.TryParse("1.2.3", out version), Is.True);
            Assert.That(version.ToString(), Is.EqualTo("1.2.3"));
        }

        [Test]
        public void TryParse_Invalid_ReturnsFalse()
        {
            AppVersion version;
            Assert.That(AppVersion.TryParse("not-a-version", out version), Is.False);
            Assert.That(version, Is.Null);
        }

        [Test]
        public void CompareTo_OrdersByMajorMinorPatch()
        {
            Assert.That(AppVersion.Parse("0.2.0") > AppVersion.Parse("0.1.9"), Is.True);
            Assert.That(AppVersion.Parse("1.0.0") >= AppVersion.Parse("1.0.0"), Is.True);
            Assert.That(AppVersion.Parse("0.1.0") < AppVersion.Parse("0.1.1"), Is.True);
        }
    }
}
