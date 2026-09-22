using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class IsZeroTests
    {
        [Test]
        public void IsZeroDouble6AllZero()
        {
            Assert.IsTrue(iszero(new double6(0, 0, 0, 0, 0, 0)));
        }

        [Test]
        public void IsZeroDouble6SingleNonZero()
        {
            Assert.IsFalse(iszero(new double6(1, 0, 0, 0, 0, 0)));
            Assert.IsFalse(iszero(new double6(0, 1, 0, 0, 0, 0)));
            Assert.IsFalse(iszero(new double6(0, 0, 1, 0, 0, 0)));
            Assert.IsFalse(iszero(new double6(0, 0, 0, 1, 0, 0)));
            Assert.IsFalse(iszero(new double6(0, 0, 0, 0, 1, 0)));
            Assert.IsFalse(iszero(new double6(0, 0, 0, 0, 0, 1)));
        }

        [Test]
        public void IsZeroDouble6Negative()
        {
            Assert.IsFalse(iszero(new double6(-1, 0, 0, 0, 0, 0)));
        }

        [Test]
        public void IsZeroDouble6NaN()
        {
            Assert.IsFalse(iszero(new double6(double.NaN, 0, 0, 0, 0, 0)));
        }

        [Test]
        public void IsZeroDouble6PositiveInfinity()
        {
            Assert.IsFalse(iszero(new double6(double.PositiveInfinity, 0, 0, 0, 0, 0)));
        }

        [Test]
        public void IsZeroDouble6NegativeInfinity()
        {
            Assert.IsFalse(iszero(new double6(double.NegativeInfinity, 0, 0, 0, 0, 0)));
        }

        [Test]
        public void IsZeroDouble6x6AllZero()
        {
            Assert.IsTrue(iszero(double6x6.zero));
        }

        [Test]
        public void IsZeroDouble6x6SingleNonZero()
        {
            var input = double6x6.from_rows(
                new double6(1, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0)
            );
            Assert.IsFalse(iszero(input));

            input = double6x6.from_rows(
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 1)
            );
            Assert.IsFalse(iszero(input));
        }

        [Test]
        public void IsZeroDouble6x6NaN()
        {
            var input = double6x6.from_rows(
                new double6(double.NaN, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0)
            );
            Assert.IsFalse(iszero(input));
        }

        [Test]
        public void IsZeroDouble6x6PositiveInfinity()
        {
            var input = double6x6.from_rows(
                new double6(double.PositiveInfinity, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0)
            );
            Assert.IsFalse(iszero(input));
        }

        [Test]
        public void IsZeroDouble6x6NegativeInfinity()
        {
            var input = double6x6.from_rows(
                new double6(double.NegativeInfinity, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0),
                new double6(0, 0, 0, 0, 0, 0)
            );
            Assert.IsFalse(iszero(input));
        }
    }
}
