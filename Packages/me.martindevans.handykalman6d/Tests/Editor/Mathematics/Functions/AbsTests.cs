using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class AbsTests
    {
        [Test]
        public void AbsDouble6AllPositive()
        {
            Assert.AreEqual(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                abs(new double6(1f, 2f, 3f, 4f, 5f, 6f))
            );
        }

        [Test]
        public void AbsDouble6AllNegative()
        {
            Assert.AreEqual(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                abs(new double6(-1f, -2f, -3f, -4f, -5f, -6f))
            );
        }

        [Test]
        public void AbsDouble6MixedSigns()
        {
            Assert.AreEqual(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                abs(new double6(1f, -2f, 3f, -4f, 5f, -6f))
            );
        }

        [Test]
        public void AbsDouble6Zero()
        {
            Assert.AreEqual(
                new double6(0f, 0f, 0f, 0f, 0f, 0f),
                abs(new double6(0f, 0f, 0f, 0f, 0f, 0f))
            );
        }

        [Test]
        public void AbsDouble6NegativeZero()
        {
            Assert.AreEqual(
                new double6(0f, 0f, 0f, 0f, 0f, 0f),
                abs(new double6(-0f, -0f, -0f, -0f, -0f, -0f))
            );
        }
    }
}
