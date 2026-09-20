using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Float1x6Tests
    {
        [Test]
        public void ColumnCtor()
        {
            float1x6 m = from_rows(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            Assert.AreEqual(new float6(1f, 2f, 3f, 4f, 5f, 6f), m.r0);
        }

        [Test]
        public void ElementCtor()
        {
            float1x6 m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new float6(1f, 2f, 3f, 4f, 5f, 6f), m.r0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new float6(0f, 0f, 0f, 0f, 0f, 0f), float1x6.zero.r0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new float1x6(1f, 2f, 3f, 4f, 5f, 6f),
                new float1x6(6f, 5f, 4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            float1x6 m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual("float1x6(1f, 2f, 3f, 4f, 5f, 6f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new float1x6(1f, 2f, 3f, 4f, 5f, 6f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            float1x6 m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float1x6 m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
