using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class CMaxTests
    {
        [Test]
        public void CmaxDouble6()
        {
            Assert.AreEqual(6f, cmax(new double6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void CmaxDouble6MaximumInWuv()
        {
            Assert.AreEqual(10f, cmax(new double6(1f, 2f, 3f, 4f, 5f, 10f)));
        }

        [Test]
        public void CmaxDouble6MaximumInMiddle()
        {
            Assert.AreEqual(9f, cmax(new double6(1f, 2f, 3f, 9f, 5f, 6f)));
        }

        [Test]
        public void CmaxDouble6AllEqual()
        {
            Assert.AreEqual(4f, cmax(new double6(4f, 4f, 4f, 4f, 4f, 4f)));
        }

        [Test]
        public void CmaxDouble6AllNegative()
        {
            Assert.AreEqual(-1f, cmax(new double6(-1f, -2f, -3f, -4f, -5f, -6f)));
        }

        [Test]
        public void CmaxDouble6MixedSigns()
        {
            Assert.AreEqual(5f, cmax(new double6(1f, -2f, 3f, -4f, 5f, -6f)));
        }

        [Test]
        public void CmaxDouble6IgnoresNaN()
        {
            Assert.AreEqual(6f, cmax(new double6(1f, double.NaN, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void CmaxDouble6AllNaN()
        {
            Assert.AreEqual(double.NaN, cmax(new double6(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN)));
        }

        [Test]
        public void CmaxDouble6PositiveInfinity()
        {
            Assert.AreEqual(double.PositiveInfinity, cmax(new double6(1f, double.PositiveInfinity, 3f, 4f, 5f, 6f)));
        }
    }
}
