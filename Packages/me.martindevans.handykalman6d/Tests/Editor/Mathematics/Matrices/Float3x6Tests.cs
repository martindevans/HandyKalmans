using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Float3x6Tests
    {
        static float3x6 MakeA()
        {
            return from_rows(
                new( 1,  2,  3,  4,  5,  6),
                new( 7,  8,  9, 10, 11, 12),
                new(13, 14, 15, 16, 17, 18)
            );
        }

        [Test]
        public void FromCols()
        {
            float3x6 m = float3x6.from_cols(
                new float3(1f, 7f, 13f),
                new float3(2f, 8f, 14f),
                new float3(3f, 9f, 15f),
                new float3(4f, 10f, 16f),
                new float3(5f, 11f, 17f),
                new float3(6f, 12f, 18f)
            );
            Assert.AreEqual(new float3(1f, 7f, 13f), m.c0);
            Assert.AreEqual(new float3(2f, 8f, 14f), m.c1);
            Assert.AreEqual(new float3(3f, 9f, 15f), m.c2);
            Assert.AreEqual(new float3(4f, 10f, 16f), m.c3);
            Assert.AreEqual(new float3(5f, 11f, 17f), m.c4);
            Assert.AreEqual(new float3(6f, 12f, 18f), m.c5);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(float3.zero, float3x6.zero.c0);
            Assert.AreEqual(float3.zero, float3x6.zero.c1);
            Assert.AreEqual(float3.zero, float3x6.zero.c2);
            Assert.AreEqual(float3.zero, float3x6.zero.c3);
            Assert.AreEqual(float3.zero, float3x6.zero.c4);
            Assert.AreEqual(float3.zero, float3x6.zero.c5);
        }

        [Test]
        public void FromRows()
        {
            float3x6 m = from_rows(
                new float6(1f, 2f, 3f, 4f, 5f, 6f),
                new float6(7f, 8f, 9f, 10f, 11f, 12f),
                new float6(13f, 14f, 15f, 16f, 17f, 18f)
            );
            Assert.AreEqual(new float3(1f, 7f, 13f), m.c0);
            Assert.AreEqual(new float3(6f, 12f, 18f), m.c5);
            Assert.AreEqual(MakeA(), m);
        }

        [Test]
        public void MulBy6x6()
        {
            float3x6 a = MakeA();
            float6x6 b = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f,
                0f, 0f, 0f, 0f, 1f, 2f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
            float3x6 expected = new float3x6(
                1f, 4f, 10f, 20f, 35f, 56f,
                7f, 22f, 46f, 80f, 125f, 182f,
                13f, 40f, 82f, 140f, 215f, 308f
            );
            Assert.AreEqual(expected, matmul(a,  b));
        }

        [Test]
        public void MulBy6x3()
        {
            float3x6 a = MakeA();
            float6x3 b = new float6x3(
                1f, 2f, 0f,
                2f, 3f, 0f,
                3f, 4f, 0f,
                4f, 5f, 0f,
                5f, 6f, 0f,
                6f, 7f, 0f
            );
            float3x3 expected = new float3x3(
                new float3(91f, 217f, 343f),
                new float3(112f, 274f, 436f),
                float3.zero
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MulBy6x1()
        {
            float3x6 a = MakeA();
            float6x1 b = from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            float3x1 expected = new float3x1(new float3(91f, 217f, 343f));
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new float3x6(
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
                "float3x6(1f, 2f, 3f, 4f, 5f, 6f,  7f, 8f, 9f, 10f, 11f, 12f,  13f, 14f, 15f, 16f, 17f, 18f)",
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
            float3x6 m = MakeA();
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c5.z = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float3x6 m = MakeA();
            m.c5.z = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
