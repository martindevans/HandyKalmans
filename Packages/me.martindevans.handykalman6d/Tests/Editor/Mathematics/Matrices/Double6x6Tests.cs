using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Double6x6Tests
    {
        static double6x6 MakeA()
        {
            return new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
        }

        static double6x6 MakeB()
        {
            return new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f,
                0f, 0f, 0f, 0f, 1f, 2f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
        }

        [Test]
        public void IdentityIsOnesOnDiagonal()
        {
            Assert.AreEqual(new double6(1f, 0f, 0f, 0f, 0f, 0f), double6x6.identity.c0);
            Assert.AreEqual(new double6(0f, 1f, 0f, 0f, 0f, 0f), double6x6.identity.c1);
            Assert.AreEqual(new double6(0f, 0f, 1f, 0f, 0f, 0f), double6x6.identity.c2);
            Assert.AreEqual(new double6(0f, 0f, 0f, 1f, 0f, 0f), double6x6.identity.c3);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 1f, 0f), double6x6.identity.c4);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 1f), double6x6.identity.c5);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x6.zero.c0);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x6.zero.c1);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x6.zero.c2);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x6.zero.c3);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x6.zero.c4);
            Assert.AreEqual(new double6(0f, 0f, 0f, 0f, 0f, 0f), double6x6.zero.c5);
        }

        [Test]
        public void OperatorPlus()
        {
            double6x6 a = MakeA();
            double6x6 b = MakeB();
            double6x6 expected = new double6x6(
                2f, 4f, 6f, 8f, 10f, 12f,
                7f, 9f, 11f, 13f, 15f, 17f,
                13f, 14f, 16f, 18f, 20f, 22f,
                19f, 20f, 21f, 23f, 25f, 27f,
                25f, 26f, 27f, 28f, 30f, 32f,
                31f, 32f, 33f, 34f, 35f, 37f
            );
            Assert.AreEqual(expected, a + b);
        }

        [Test]
        public void OperatorMinus()
        {
            double6x6 a = MakeA();
            double6x6 b = MakeB();
            double6x6 expected = new double6x6(
                0f, 0f, 0f, 0f, 0f, 0f,
                7f, 7f, 7f, 7f, 7f, 7f,
                13f, 14f, 14f, 14f, 14f, 14f,
                19f, 20f, 21f, 21f, 21f, 21f,
                25f, 26f, 27f, 28f, 28f, 28f,
                31f, 32f, 33f, 34f, 35f, 35f
            );
            Assert.AreEqual(expected, a - b);
        }

        [Test]
        public void MulBy6x1()
        {
            double6x6 a = MakeA();
            double6x1 b = from_cols(new double6(1f, 2f, 3f, 4f, 5f, 6f));
            double6x1 expected = from_cols(new double6(91f, 217f, 343f, 469f, 595f, 721f));
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void OperatorMul()
        {
            double6x6 a = MakeA();
            double6x6 b = MakeB();
            double6x6 expected = new double6x6(
                1f, 4f, 10f, 20f, 35f, 56f,
                7f, 22f, 46f, 80f, 125f, 182f,
                13f, 40f, 82f, 140f, 215f, 308f,
                19f, 58f, 118f, 200f, 305f, 434f,
                25f, 76f, 154f, 260f, 395f, 560f,
                31f, 94f, 190f, 320f, 485f, 686f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void Transpose()
        {
            double6x6 a = MakeA();
            double6x6 expected = new double6x6(
                1f, 7f, 13f, 19f, 25f, 31f,
                2f, 8f, 14f, 20f, 26f, 32f,
                3f, 9f, 15f, 21f, 27f, 33f,
                4f, 10f, 16f, 22f, 28f, 34f,
                5f, 11f, 17f, 23f, 29f, 35f,
                6f, 12f, 18f, 24f, 30f, 36f
            );
            Assert.AreEqual(expected, transpose(a));
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new double6x6(
                    36f, 35f, 34f, 33f, 32f, 31f,
                    30f, 29f, 28f, 27f, 26f, 25f,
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
                "double6x6(1f, 2f, 3f, 4f, 5f, 6f,  7f, 8f, 9f, 10f, 11f, 12f,  13f, 14f, 15f, 16f, 17f, 18f,  19f, 20f, 21f, 22f, 23f, 24f,  25f, 26f, 27f, 28f, 29f, 30f,  31f, 32f, 33f, 34f, 35f, 36f)",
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
            double6x6 m = MakeA();
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c5.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double6x6 m = MakeA();
            m.c5.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void Scale6x6()
        {
            var a = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            var expected = new double6x6(
                2f, 4f, 6f, 8f, 10f, 12f,
                14f, 16f, 18f, 20f, 22f, 24f,
                26f, 28f, 30f, 32f, 34f, 36f,
                38f, 40f, 42f, 44f, 46f, 48f,
                50f, 52f, 54f, 56f, 58f, 60f,
                62f, 64f, 66f, 68f, 70f, 72f
            );
            Assert.AreEqual(expected, a * 2f);
        }

        [Test]
        public void Scale6x6ByZeroIsZero()
        {
            var a = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.AreEqual(double6x6.zero, a * 0f);
        }

        [Test]
        public void Scale6x6ByOneIsUnchanged()
        {
            Assert.AreEqual(double6x6.identity, double6x6.identity * 1f);
        }
    }
}
