using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double6x4Tests
    {
        static double6x4 MakeA()
        {
            return new double6x4(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f,
                17f, 18f, 19f, 20f,
                21f, 22f, 23f, 24f
            );
        }

        [Test]
        public void ElementCtor()
        {
            double6x4 m = MakeA();
            Assert.AreEqual(new double6(1f, 5f, 9f, 13f, 17f, 21f), m.c0);
            Assert.AreEqual(new double6(4f, 8f, 12f, 16f, 20f, 24f), m.c3);
        }

        [Test]
        public void FromCols()
        {
            double6x4 m = from_cols(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                new double6(7f, 8f, 9f, 10f, 11f, 12f),
                new double6(13f, 14f, 15f, 16f, 17f, 18f),
                new double6(19f, 20f, 21f, 22f, 23f, 24f)
            );
            Assert.AreEqual(new double6(1f, 2f, 3f, 4f, 5f, 6f), m.c0);
            Assert.AreEqual(new double6(7f, 8f, 9f, 10f, 11f, 12f), m.c1);
            Assert.AreEqual(new double6(13f, 14f, 15f, 16f, 17f, 18f), m.c2);
            Assert.AreEqual(new double6(19f, 20f, 21f, 22f, 23f, 24f), m.c3);
        }

        [Test]
        public void FromRows()
        {
            double6x4 m = from_rows(
                new double4(1f, 2f, 3f, 4f),
                new double4(5f, 6f, 7f, 8f),
                new double4(9f, 10f, 11f, 12f),
                new double4(13f, 14f, 15f, 16f),
                new double4(17f, 18f, 19f, 20f),
                new double4(21f, 22f, 23f, 24f)
            );
            Assert.AreEqual(new double6(1f, 5f, 9f, 13f, 17f, 21f), m.c0);
            Assert.AreEqual(new double6(4f, 8f, 12f, 16f, 20f, 24f), m.c3);
            Assert.AreEqual(MakeA(), m);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x4.zero.c0);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x4.zero.c1);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x4.zero.c2);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x4.zero.c3);
        }

        [Test]
        public void MulBy4x4()
        {
            double6x4 a = MakeA();
            double4x4 b = new double4x4(
                1f, 1f, 1f, 1f,
                0f, 1f, 1f, 1f,
                0f, 0f, 1f, 1f,
                0f, 0f, 0f, 1f
            );
            double6x4 expected = new double6x4(
                1f, 3f, 6f, 10f,
                5f, 11f, 18f, 26f,
                9f, 19f, 30f, 42f,
                13f, 27f, 42f, 58f,
                17f, 35f, 54f, 74f,
                21f, 43f, 66f, 90f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MulBy4x1()
        {
            double6x4 a = MakeA();
            double4x1 b = new double4x1(1f, 2f, 3f, 4f);
            double6x1 expected = from_cols(new double6(30f, 70f, 110f, 150f, 190f, 230f));
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MulBy4x6()
        {
            double6x4 a = MakeA();
            double4x6 b = new double4x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f
            );
            double6x6 expected = new double6x6(
                1f, 4f, 10f, 20f, 30f, 40f,
                5f, 16f, 34f, 60f, 86f, 112f,
                9f, 28f, 58f, 100f, 142f, 184f,
                13f, 40f, 82f, 140f, 198f, 256f,
                17f, 52f, 106f, 180f, 254f, 328f,
                21f, 64f, 130f, 220f, 310f, 400f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new double6x4(
                    24f, 23f, 22f, 21f,
                    20f, 19f, 18f, 17f,
                    16f, 15f, 14f, 13f,
                    12f, 11f, 10f, 9f,
                    8f, 7f, 6f, 5f,
                    4f, 3f, 2f, 1f
                )
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "double6x4(1f, 2f, 3f, 4f,  5f, 6f, 7f, 8f,  9f, 10f, 11f, 12f,  13f, 14f, 15f, 16f,  17f, 18f, 19f, 20f,  21f, 22f, 23f, 24f)",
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
            double6x4 m = MakeA();
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c3.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double6x4 m = MakeA();
            m.c3.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
