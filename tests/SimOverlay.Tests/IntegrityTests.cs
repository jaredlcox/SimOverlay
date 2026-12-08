using System.IO;
using System.Text;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class IntegrityTests
    {
        [Test]
        public void ComputeAndVerifySha256_RoundTrip()
        {
            var path = Path.Combine(Path.GetTempPath(), "SimOverlayHash-" + Path.GetRandomFileName() + ".bin");
            try
            {
                File.WriteAllBytes(path, Encoding.UTF8.GetBytes("simoverlay-phase0"));
                var hash = Integrity.ComputeSha256Hex(path);
                Assert.That(hash, Has.Length.EqualTo(64));
                Assert.That(Integrity.VerifySha256(path, hash), Is.True);
                Assert.That(Integrity.VerifySha256(path, new string('0', 64)), Is.False);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
