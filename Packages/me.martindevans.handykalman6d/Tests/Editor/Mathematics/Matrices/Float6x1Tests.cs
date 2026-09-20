using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Float6x1Tests
    {
        [Test]
        public void ElementCtor()
        {
            float6x1 m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new float6(1f, 2f, 3f, 4f, 5f, 6f), m.c0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new float6(0f, 0f, 0f, 0f, 0f, 0f), float6x1.zero.c0);
        }

        [Test]
        public void OperatorPlus()
        {
            float6x1 a = from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            float6x1 b = from_cols(new float6(10f, 20f, 30f, 40f, 50f, 60f));
            Assert.AreEqual(new float6(11f, 22f, 33f, 44f, 55f, 66f), (a + b).c0);
        }

        [Test]
        public void OperatorMinus()
        {
            float6x1 a = from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            float6x1 b = from_cols(new float6(10f, 20f, 30f, 40f, 50f, 60f));
            Assert.AreEqual(new float6(-9f, -18f, -27f, -36f, -45f, -54f), (a - b).c0);
        }

        [Test]
        public void Transpose()
        {
            float6x1 a = from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            Assert.AreEqual(new float1x6(1f, 2f, 3f, 4f, 5f, 6f), transpose(a));
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new float6x1(1f, 2f, 3f, 4f, 5f, 6f),
                new float6x1(6f, 5f, 4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            float6x1 m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual("float6x1(1f,  2f,  3f,  4f,  5f,  6f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new float6x1(1f, 2f, 3f, 4f, 5f, 6f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            float6x1 m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float6x1 m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
