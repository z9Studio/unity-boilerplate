using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Game.Tests
{
    public class SafeAreaTests
    {
        [Test]
        public void NotchedPortraitScreen_MapsToNormalizedAnchors()
        {
            var (min, max) = SafeArea.ToAnchors(new Rect(0, 100, 1080, 1820), new Vector2(1080, 2000));

            Assert.That(min, Is.EqualTo(new Vector2(0f, 0.05f)).Using(Vector2EqualityComparer.Instance));
            Assert.That(max, Is.EqualTo(new Vector2(1f, 0.96f)).Using(Vector2EqualityComparer.Instance));
        }

        [Test]
        public void FullScreen_MapsToZeroOne()
        {
            var (min, max) = SafeArea.ToAnchors(new Rect(0, 0, 1920, 1080), new Vector2(1920, 1080));

            Assert.That(min, Is.EqualTo(Vector2.zero));
            Assert.That(max, Is.EqualTo(Vector2.one));
        }
    }
}
