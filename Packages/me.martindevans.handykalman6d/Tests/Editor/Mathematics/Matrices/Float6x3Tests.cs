using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Float6x3Tests
    {
        static float6x3 MakeA()
        {
            return new float6x3(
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
            float6x3 m = from_cols(
                new float6(1f, 2f, 3f, 4f, 5f, 6f),
                new float6(7f, 8f, 9f, 10f, 11f, 12f),
                new float6(13f, 14f, 15f, 16f, 17f, 18f)
            );
            Assert.AreEqual(new float6(1f, 2f, 3f, 4f, 5f, 6f), m.c0);
            Assert.AreEqual(new float6(7f, 8f, 9f, 10f, 11f, 12f), m.c1);
            Assert.AreEqual(new float6(13f, 14f, 15f, 16f, 17f, 18f), m.c2);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new float6(0f, 0f, 0f, 0f, 0f, 0f), float6x3.zero.c0);
            Assert.AreEqual(new float6(0f, 0f, 0f, 0f, 0f, 0f), float6x3.zero.c1);
            Assert.AreEqual(new float6(0f, 0f, 0f, 0f, 0f, 0f), float6x3.zero.c2);
        }

        [Test]
        public void FromRows()
        {
            float6x3 m = from_rows(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f),
                new float3(10f, 11f, 12f),
                new float3(13f, 14f, 15f),
                new float3(16f, 17f, 18f)
            );
            Assert.AreEqual(new float6(1f, 4f, 7f, 10f, 13f, 16f), m.c0);
            Assert.AreEqual(new float6(3f, 6f, 9f, 12f, 15f, 18f), m.c2);
            Assert.AreEqual(MakeA(), m);
        }

        [Test]
        public void MulBy3x3()
        {
            float6x3 a = MakeA();
            float3x3 b = new float3x3(
                new float3(1f, 0f, 0f),
                new float3(2f, 1f, 0f),
                new float3(3f, 2f, 1f)
            );
            float6x3 expected = new float6x3(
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
            float6x3 a = MakeA();
            float3x6 b = new float3x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f
            );
            float6x6 expected = new float6x6(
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
                new float6x3(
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
                "float6x3(1f, 2f, 3f,  4f, 5f, 6f,  7f, 8f, 9f,  10f, 11f, 12f,  13f, 14f, 15f,  16f, 17f, 18f)",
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
            float6x3 m = MakeA();
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c2.v = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float6x3 m = MakeA();
            m.c2.v = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
