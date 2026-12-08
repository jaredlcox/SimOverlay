using NUnit.Framework;
using SimOverlay.Core;

namespace SimOverlay.Tests
{
    [TestFixture]
    public class WindowStyleHelperTests
    {
        [Test]
        public void ClampOpacity_BoundsValues()
        {
            Assert.That(WindowStyleHelper.ClampOpacity(5), Is.EqualTo(20));
            Assert.That(WindowStyleHelper.ClampOpacity(150), Is.EqualTo(100));
            Assert.That(WindowStyleHelper.ClampOpacity(75), Is.EqualTo(75));
        }
    }
}
