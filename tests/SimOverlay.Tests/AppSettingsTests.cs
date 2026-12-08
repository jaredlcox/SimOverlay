using System.IO;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class AppSettingsTests
    {
        [Test]
        public void SaveLoad_RoundTrip_PreservesBounds()
        {
            var path = Path.Combine(Path.GetTempPath(), "SimOverlaySettings-" + Path.GetRandomFileName() + ".json");
            try
            {
                var settings = AppSettings.CreateDefault();
                settings.WindowX = 120;
                settings.WindowY = 140;
                settings.WindowWidth = 1000;
                settings.WindowHeight = 700;
                settings.AlwaysOnTop = false;
                settings.LastUrl = "https://example.org/live";
                settings.MonitorDeviceName = @"\\.\DISPLAY2";
                settings.MinimizeToTray = false;
                settings.CloseToTray = false;
                settings.StartWithWindows = true;
                settings.OpacityPercent = 70;
                settings.ClickThrough = true;
                settings.Borderless = true;
                settings.HotkeysEnabled = false;
                settings.Save(path);

                var loaded = AppSettings.Load(path);
                Assert.That(loaded.WindowX, Is.EqualTo(120));
                Assert.That(loaded.WindowY, Is.EqualTo(140));
                Assert.That(loaded.WindowWidth, Is.EqualTo(1000));
                Assert.That(loaded.WindowHeight, Is.EqualTo(700));
                Assert.That(loaded.AlwaysOnTop, Is.False);
                Assert.That(loaded.LastUrl, Is.EqualTo("https://example.org/live"));
                Assert.That(loaded.MonitorDeviceName, Is.EqualTo(@"\\.\DISPLAY2"));
                Assert.That(loaded.MinimizeToTray, Is.False);
                Assert.That(loaded.CloseToTray, Is.False);
                Assert.That(loaded.StartWithWindows, Is.True);
                Assert.That(loaded.OpacityPercent, Is.EqualTo(70));
                Assert.That(loaded.ClickThrough, Is.True);
                Assert.That(loaded.Borderless, Is.True);
                Assert.That(loaded.HotkeysEnabled, Is.False);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        [Test]
        public void Load_MissingOrCorrupt_ReturnsDefaults()
        {
            var missing = AppSettings.Load(Path.Combine(Path.GetTempPath(), "does-not-exist-" + Path.GetRandomFileName() + ".json"));
            Assert.That(missing.WindowWidth, Is.EqualTo(AppSettings.DefaultWidth));
            Assert.That(missing.AlwaysOnTop, Is.True);

            var corruptPath = Path.Combine(Path.GetTempPath(), "SimOverlayCorrupt-" + Path.GetRandomFileName() + ".json");
            try
            {
                File.WriteAllText(corruptPath, "{ not valid json");
                var loaded = AppSettings.Load(corruptPath);
                Assert.That(loaded.LastUrl, Is.EqualTo(AppSettings.DefaultUrl));
            }
            finally
            {
                if (File.Exists(corruptPath))
                {
                    File.Delete(corruptPath);
                }
            }
        }
    }
}
