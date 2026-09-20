using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double3x1Tests
    {
        [Test]
        public void ElementCtor()
        {
            double3x1 m = new double3x1(1f, 2f, 3f);
            Assert.AreEqual(new double3(1f, 2f, 3f), m.c0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new double3(0f, 0f, 0f), double3x1.zero.c0);
        }

        [Test]
        public void FromCols()
        {
            double3x1 m = from_cols(new double3(1f, 2f, 3f));
            Assert.AreEqual(new double3(1f, 2f, 3f), m.c0);
        }

        [Test]
        public void OperatorMinus()
        {
            double3x1 a = new double3x1(new double3(11f, 22f, 33f));
            double3x1 b = new double3x1(new double3(1f, 2f, 3f));
            Assert.AreEqual(new double3(10f, 20f, 30f), (a - b).c0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new double3x1(1f, 2f, 3f),
                new double3x1(3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            double3x1 m = new double3x1(1f, 2f, 3f);
            Assert.AreEqual("double3x1(1f,  2f,  3f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new double3x1(1f, 2f, 3f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            double3x1 m = new double3x1(1f, 2f, 3f);
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new double3x1(1f, 2f, 3f);
            m.c0.z = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double3x1 m = new double3x1(1f, 2f, 3f);
            m.c0.z = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new double3x1(1f, 2f, 3f);
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
