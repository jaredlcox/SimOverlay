using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class SimulatorGuardTests
    {
        [Test]
        public void IsSimulatorRunning_WhenMatchingProcess_ReturnsTrue()
        {
            var guard = new SimulatorGuard(
                new[] { "aboutGOLF", "GSPro" },
                () => new[] { "explorer", "aboutGOLF", "notepad" });

            Assert.That(guard.IsSimulatorRunning(), Is.True);
            Assert.That(guard.GetRunningSimulatorProcessNames(), Is.EquivalentTo(new[] { "aboutGOLF" }));
        }

        [Test]
        public void IsSimulatorRunning_WhenNoMatch_ReturnsFalse()
        {
            var guard = new SimulatorGuard(
                new[] { "aboutGOLF" },
                () => new[] { "explorer", "chrome" });

            Assert.That(guard.IsSimulatorRunning(), Is.False);
        }
    }
}
