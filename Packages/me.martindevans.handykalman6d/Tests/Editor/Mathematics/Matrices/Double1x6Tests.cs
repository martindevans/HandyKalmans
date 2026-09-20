using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double1x6Tests
    {
        [Test]
        public void ColumnCtor()
        {
            double1x6 m = from_rows(new double6(1f, 2f, 3f, 4f, 5f, 6f));
            Assert.AreEqual(new double6(1f, 2f, 3f, 4f, 5f, 6f), m.r0);
        }

        [Test]
        public void ElementCtor()
        {
            double1x6 m = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new double6(1f, 2f, 3f, 4f, 5f, 6f), m.r0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double1x6.zero.r0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new double1x6(1f, 2f, 3f, 4f, 5f, 6f),
                new double1x6(6f, 5f, 4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            double1x6 m = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual("double1x6(1f, 2f, 3f, 4f, 5f, 6f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new double1x6(1f, 2f, 3f, 4f, 5f, 6f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            double1x6 m = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double1x6 m = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
