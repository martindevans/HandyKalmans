using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double4x6Tests
    {
        static double4x6 MakeA()
        {
            return from_rows(
                new(1f, 2f, 3f, 4f, 5f, 6f),
                new(7f, 8f, 9f, 10f, 11f, 12f),
                new(13f, 14f, 15f, 16f, 17f, 18f),
                new(19f, 20f, 21f, 22f, 23f, 24f)
            );
        }

        [Test]
        public void FromCols()
        {
            double4x6 m = from_cols(
                new double4(1f, 2f, 3f, 4f),
                new double4(5f, 6f, 7f, 8f),
                new double4(9f, 10f, 11f, 12f),
                new double4(13f, 14f, 15f, 16f),
                new double4(17f, 18f, 19f, 20f),
                new double4(21f, 22f, 23f, 24f)
            );
            Assert.AreEqual(new double4(1f, 2f, 3f, 4f), m.c0);
            Assert.AreEqual(new double4(5f, 6f, 7f, 8f), m.c1);
            Assert.AreEqual(new double4(9f, 10f, 11f, 12f), m.c2);
            Assert.AreEqual(new double4(13f, 14f, 15f, 16f), m.c3);
            Assert.AreEqual(new double4(17f, 18f, 19f, 20f), m.c4);
            Assert.AreEqual(new double4(21f, 22f, 23f, 24f), m.c5);
        }

        [Test]
        public void FromRows()
        {
            double4x6 m = from_rows(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                new double6(7f, 8f, 9f, 10f, 11f, 12f),
                new double6(13f, 14f, 15f, 16f, 17f, 18f),
                new double6(19f, 20f, 21f, 22f, 23f, 24f)
            );
            Assert.AreEqual(new double4(1f, 7f, 13f, 19f), m.c0);
            Assert.AreEqual(new double4(6f, 12f, 18f, 24f), m.c5);
            Assert.AreEqual(MakeA(), m);
        }

        [Test]
        public void ElementCtor()
        {
            double4x6 m = MakeA();
            Assert.AreEqual(new double4(1f, 7f, 13f, 19f), m.c0);
            Assert.AreEqual(new double4(6f, 12f, 18f, 24f), m.c5);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(double4.zero, double4x6.zero.c0);
            Assert.AreEqual(double4.zero, double4x6.zero.c1);
            Assert.AreEqual(double4.zero, double4x6.zero.c2);
            Assert.AreEqual(double4.zero, double4x6.zero.c3);
            Assert.AreEqual(double4.zero, double4x6.zero.c4);
            Assert.AreEqual(double4.zero, double4x6.zero.c5);
        }

        [Test]
        public void MulBy6x6()
        {
            double4x6 a = MakeA();
            double6x6 b = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f,
                0f, 0f, 0f, 0f, 1f, 2f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
            double4x6 expected = new double4x6(
                1f, 4f, 10f, 20f, 35f, 56f,
                7f, 22f, 46f, 80f, 125f, 182f,
                13f, 40f, 82f, 140f, 215f, 308f,
                19f, 58f, 118f, 200f, 305f, 434f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MulBy6x4()
        {
            double4x6 a = MakeA();
            double6x4 b = new double6x4(
                1f, 2f, 3f, 0f,
                2f, 3f, 4f, 0f,
                3f, 4f, 5f, 0f,
                4f, 5f, 6f, 0f,
                5f, 6f, 7f, 0f,
                6f, 7f, 8f, 0f
            );
            double4x4 expected = new double4x4(
                91f, 112f, 133f, 0f,
                217f, 274f, 331f, 0f,
                343f, 436f, 529f, 0f,
                469f, 598f, 727f, 0f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MulBy6x1()
        {
            double4x6 a = MakeA();
            double6x1 b = from_cols(new double6(1f, 2f, 3f, 4f, 5f, 6f));
            double4x1 expected = from_cols(new double4(91f, 217f, 343f, 469f));
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new double4x6(
                    24f, 23f, 22f, 21f, 20f, 19f,
                    18f, 17f, 16f, 15f, 14f, 13f,
                    12f, 11f, 10f, 9f, 8f, 7f,
                    6f, 5f, 4f, 3f, 2f, 1f
                )
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "double4x6(1f, 2f, 3f, 4f, 5f, 6f,  7f, 8f, 9f, 10f, 11f, 12f,  13f, 14f, 15f, 16f, 17f, 18f,  19f, 20f, 21f, 22f, 23f, 24f)",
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
            double4x6 m = MakeA();
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c5.w = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double4x6 m = MakeA();
            m.c5.w = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}

