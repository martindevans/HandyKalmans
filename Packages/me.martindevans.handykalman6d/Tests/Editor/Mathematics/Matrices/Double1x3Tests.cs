using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double1x3Tests
    {
        [Test]
        public void ColumnCtor()
        {
            double1x3 m = from_rows(new double3(1f, 2f, 3f));
            Assert.AreEqual(new double3(1f, 2f, 3f), m.r0);
        }

        [Test]
        public void ElementCtor()
        {
            double1x3 m = new double1x3(1f, 2f, 3f);
            Assert.AreEqual(new double3(1f, 2f, 3f), m.r0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(double3.zero, double1x3.zero.r0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new double1x3(1f, 2f, 3f),
                new double1x3(3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            double1x3 m = new double1x3(1f, 2f, 3f);
            Assert.AreEqual("double1x3(1f, 2f, 3f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new double1x3(1f, 2f, 3f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            double1x3 m = new double1x3(1f, 2f, 3f);
            m.r0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new double1x3(1f, 2f, 3f);
            m.r0.z = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double1x3 m = new double1x3(1f, 2f, 3f);
            m.r0.z = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new double1x3(1f, 2f, 3f);
            m.r0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
