using System.Collections.Generic;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class StartupRegistrationTests
    {
        [Test]
        public void FormatCommand_QuotesPath()
        {
            Assert.That(
                StartupRegistration.FormatCommand(@"C:\Apps\SimOverlay\SimOverlay.exe"),
                Is.EqualTo("\"C:\\Apps\\SimOverlay\\SimOverlay.exe\""));
        }

        [Test]
        public void SetEnabled_WritesAndClearsStore()
        {
            var store = new MemoryStartupRunStore();
            var startup = new StartupRegistration(store);

            Assert.That(startup.IsEnabled(), Is.False);

            startup.SetEnabled(true, @"C:\Portable\SimOverlay.exe");
            Assert.That(startup.IsEnabled(), Is.True);
            Assert.That(startup.GetRegisteredCommand(), Is.EqualTo("\"C:\\Portable\\SimOverlay.exe\""));

            startup.SetEnabled(false, null);
            Assert.That(startup.IsEnabled(), Is.False);
            Assert.That(startup.GetRegisteredCommand(), Is.Null);
        }

        [Test]
        public void SetEnabled_TrueWithoutPath_Throws()
        {
            var startup = new StartupRegistration(new MemoryStartupRunStore());
            Assert.That(() => startup.SetEnabled(true, " "), Throws.ArgumentException);
        }

        private sealed class MemoryStartupRunStore : IStartupRunStore
        {
            private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

            public string GetValue(string name)
            {
                string value;
                return _values.TryGetValue(name, out value) ? value : null;
            }

            public void SetValue(string name, string value)
            {
                _values[name] = value;
            }

            public void DeleteValue(string name)
            {
                _values.Remove(name);
            }
        }
    }
}
