using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double6x3Tests
    {
        static double6x3 MakeA()
        {
            return new double6x3(
                1f, 2f, 3f,
                4f, 5f, 6f,
                7f, 8f, 9f,
                10f, 11f, 12f,
                13f, 14f, 15f,
                16f, 17f, 18f
            );
        }

        [Test]
        public void FromCols()
        {
            double6x3 m = from_cols(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                new double6(7f, 8f, 9f, 10f, 11f, 12f),
                new double6(13f, 14f, 15f, 16f, 17f, 18f)
            );
            Assert.AreEqual(new double6(1f, 2f, 3f, 4f, 5f, 6f), m.c0);
            Assert.AreEqual(new double6(7f, 8f, 9f, 10f, 11f, 12f), m.c1);
            Assert.AreEqual(new double6(13f, 14f, 15f, 16f, 17f, 18f), m.c2);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x3.zero.c0);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x3.zero.c1);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x3.zero.c2);
        }

        [Test]
        public void FromRows()
        {
            double6x3 m = from_rows(
                new double3(1f, 2f, 3f),
                new double3(4f, 5f, 6f),
                new double3(7f, 8f, 9f),
                new double3(10f, 11f, 12f),
                new double3(13f, 14f, 15f),
                new double3(16f, 17f, 18f)
            );
            Assert.AreEqual(new double6(1f, 4f, 7f, 10f, 13f, 16f), m.c0);
            Assert.AreEqual(new double6(3f, 6f, 9f, 12f, 15f, 18f), m.c2);
            Assert.AreEqual(MakeA(), m);
        }

        [Test]
        public void MulBy3x3()
        {
            double6x3 a = MakeA();
            double3x3 b = new double3x3(
                new double3(1f, 0f, 0f),
                new double3(2f, 1f, 0f),
                new double3(3f, 2f, 1f)
            );
            double6x3 expected = new double6x3(
                1f, 4f, 10f,
                4f, 13f, 28f,
                7f, 22f, 46f,
                10f, 31f, 64f,
                13f, 40f, 82f,
                16f, 49f, 100f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MulBy3x6()
        {
            double6x3 a = MakeA();
            double3x6 b = new double3x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f
            );
            double6x6 expected = new double6x6(
                1f, 4f, 10f, 16f, 22f, 28f,
                4f, 13f, 28f, 43f, 58f, 73f,
                7f, 22f, 46f, 70f, 94f, 118f,
                10f, 31f, 64f, 97f, 130f, 163f,
                13f, 40f, 82f, 124f, 166f, 208f,
                16f, 49f, 100f, 151f, 202f, 253f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new double6x3(
                    18f, 17f, 16f,
                    15f, 14f, 13f,
                    12f, 11f, 10f,
                    9f, 8f, 7f,
                    6f, 5f, 4f,
                    3f, 2f, 1f
                )
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "double6x3(1f, 2f, 3f,  4f, 5f, 6f,  7f, 8f, 9f,  10f, 11f, 12f,  13f, 14f, 15f,  16f, 17f, 18f)",
                MakeA().ToString()
            );
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(MakeA().IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            double6x3 m = MakeA();
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c2.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double6x3 m = MakeA();
            m.c2.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
