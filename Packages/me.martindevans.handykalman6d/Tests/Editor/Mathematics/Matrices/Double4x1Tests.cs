using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double4x1Tests
    {
        [Test]
        public void ElementCtor()
        {
            double4x1 m = new double4x1(1f, 2f, 3f, 4f);
            Assert.AreEqual(new double4(1f, 2f, 3f, 4f), m.c0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new double4(0f, 0f, 0f, 0f), double4x1.zero.c0);
        }

        [Test]
        public void OperatorMinus()
        {
            double4x1 a = from_cols(new double4(11f, 22f, 33f, 44f));
            double4x1 b = from_cols(new double4(1f, 2f, 3f, 4f));
            Assert.AreEqual(new double4(10f, 20f, 30f, 40f), (a - b).c0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new double4x1(1f, 2f, 3f, 4f),
                new double4x1(4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            double4x1 m = new double4x1(1f, 2f, 3f, 4f);
            Assert.AreEqual("double4x1(1f,  2f,  3f,  4f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new double4x1(1f, 2f, 3f, 4f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            double4x1 m = new double4x1(1f, 2f, 3f, 4f);
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new double4x1(1f, 2f, 3f, 4f);
            m.c0.w = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double4x1 m = new double4x1(1f, 2f, 3f, 4f);
            m.c0.w = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new double4x1(1f, 2f, 3f, 4f);
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
