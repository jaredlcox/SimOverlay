using System.Collections.Generic;
using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class WindowBoundsHelperTests
    {
        [Test]
        public void ClampToWorkingAreas_VisibleBounds_StayPut()
        {
            var areas = new List<ScreenRect>
            {
                new ScreenRect(0, 0, 1920, 1040)
            };

            var result = WindowBoundsHelper.ClampToWorkingAreas(new ScreenRect(100, 120, 800, 600), areas);
            Assert.That(result.X, Is.EqualTo(100));
            Assert.That(result.Y, Is.EqualTo(120));
            Assert.That(result.Width, Is.EqualTo(800));
            Assert.That(result.Height, Is.EqualTo(600));
        }

        [Test]
        public void ClampToWorkingAreas_Offscreen_RecentersOnPrimary()
        {
            var areas = new List<ScreenRect>
            {
                new ScreenRect(0, 0, 1920, 1080),
                new ScreenRect(1920, 0, 1920, 1080)
            };

            var result = WindowBoundsHelper.ClampToWorkingAreas(new ScreenRect(-5000, -4000, 960, 540), areas);
            Assert.That(result.X, Is.GreaterThanOrEqualTo(0));
            Assert.That(result.Y, Is.GreaterThanOrEqualTo(0));
            Assert.That(result.Right, Is.LessThanOrEqualTo(1920));
            Assert.That(result.Bottom, Is.LessThanOrEqualTo(1080));
        }

        [Test]
        public void ClampToWorkingAreas_SecondaryMonitor_PreservesWhenVisible()
        {
            var areas = new List<ScreenRect>
            {
                new ScreenRect(0, 0, 1920, 1080),
                new ScreenRect(1920, 0, 1920, 1080)
            };

            var result = WindowBoundsHelper.ClampToWorkingAreas(new ScreenRect(2100, 100, 800, 600), areas);
            Assert.That(result.X, Is.EqualTo(2100));
            Assert.That(result.Y, Is.EqualTo(100));
        }
    }
}
