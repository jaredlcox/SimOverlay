using System.IO;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class UpdateManifestTests
    {
        [Test]
        public void ParseJson_ValidManifest_Succeeds()
        {
            var json = "{"
                       + "\"version\":\"0.1.0\","
                       + "\"channel\":\"stable\","
                       + "\"publishedAt\":\"2026-03-08T00:00:00Z\","
                       + "\"url\":\"https://example.com/SimOverlay-0.1.0-win-anycpu.zip\","
                       + "\"sha256\":\"0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef\","
                       + "\"minAppVersion\":\"0.1.0\","
                       + "\"releaseNotesUrl\":\"https://example.com/notes\""
                       + "}";

            var manifest = UpdateManifest.ParseJson(json);
            Assert.That(manifest.Version, Is.EqualTo("0.1.0"));
            Assert.That(manifest.Url, Does.StartWith("https://"));
            Assert.That(manifest.ParsedVersion.ToString(), Is.EqualTo("0.1.0"));
        }

        [Test]
        public void ParseJson_HttpUrl_Throws()
        {
            var json = "{"
                       + "\"version\":\"0.1.0\","
                       + "\"url\":\"http://insecure.example/package.zip\","
                       + "\"sha256\":\"0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef\""
                       + "}";

            Assert.That(() => UpdateManifest.ParseJson(json), Throws.TypeOf<InvalidDataException>());
        }
    }
}
