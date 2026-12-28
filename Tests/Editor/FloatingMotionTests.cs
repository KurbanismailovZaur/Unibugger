using NUnit.Framework;
using UnityEngine;

namespace Unibugger.Tests
{
    internal sealed class FloatingMotionTests
    {
        private static FloatingMotion Create()
        {
            var motion = new FloatingMotion(new Vector2(48, 48), Vector2.zero, Vector2.zero);
            motion.Resize(new Vector2(390, 844));
            return motion;
        }

        [Test]
        public void QuickReleaseGlidesTheSameDistanceAtDifferentFrameRates()
        {
            var slow = Create();
            var fast = Create();
            foreach (var motion in new[] { slow, fast })
            {
                motion.Drag(new Vector2(60, 30), 0.06f);
                motion.Release(0);
                Assert.That(motion.Moving, Is.True);
            }

            for (int i = 0; i < 12; i++)
            {
                slow.Advance(1f / 30);
                for (int j = 0; j < 4; j++)
                    fast.Advance(1f / 120);
            }
            Assert.That(slow.Position.x, Is.GreaterThan(60));
            Assert.That(slow.Position.y, Is.GreaterThan(30));
            Assert.That((slow.Position - fast.Position).magnitude, Is.LessThan(0.01f));
            fast.Advance(2);
            Assert.That(fast.Moving, Is.False);
        }

        [Test]
        public void SlowDragOrPauseBeforeReleaseDoesNotLaunch()
        {
            var motion = Create();
            motion.Drag(new Vector2(10, 0), 0.2f);
            motion.Release(0);
            Assert.That(motion.Moving, Is.False);
            motion.Drag(new Vector2(80, 90), 0.03f);
            motion.Release(0.2f);
            Assert.That(motion.Moving, Is.False);
        }

        [Test]
        public void EdgeStopsOneAxisAndRotationKeepsBothInside()
        {
            var motion = Create();
            motion.Drag(new Vector2(800, 200), 0.12f);
            Assert.That(motion.Bounds.xMax, Is.EqualTo(390));
            motion.Release(0);
            motion.Advance(0.1f);
            Assert.That(motion.Bounds.xMax, Is.EqualTo(390));
            Assert.That(motion.Position.y, Is.GreaterThan(200));
            motion.Resize(new Vector2(844, 390));
            Assert.That(motion.Moving, Is.False);
            Assert.That(motion.Bounds.xMax, Is.EqualTo(844));
            Assert.That(motion.Bounds.yMax, Is.LessThanOrEqualTo(390));
            motion.Drag(new Vector2(-200, -50), 0.1f);
            motion.Release(0);
            motion.Advance(0.1f);
            Assert.That(motion.Position, Is.EqualTo(Vector2.zero));
            Assert.That(motion.Moving, Is.False);
        }

        [Test]
        public void OverlappingControlsSeparateInsideTheSafeArea()
        {
            var motion = Create();
            var fps = new Rect(310, 808, 80, 36);
            motion.Drag(fps.position, 0.2f);
            motion.Release(0.2f);
            motion.Separate(fps);
            Assert.That(motion.Bounds.Overlaps(fps), Is.False);
            Assert.That(motion.Bounds.xMax, Is.LessThanOrEqualTo(390));
            Assert.That(motion.Bounds.yMax, Is.LessThanOrEqualTo(844));
        }
    }
}
