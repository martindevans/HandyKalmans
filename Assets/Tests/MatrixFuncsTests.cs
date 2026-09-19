using NUnit.Framework;
using Unity.Mathematics;
using Mathematics.Matrices;
using Mathematics.Vectors;

namespace Tests
{
    [TestFixture]
    public class MatrixFuncsTests
    {
        [Test]
        public void Add3x3()
        {
            float3x3 a = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            float3x3 b = new float3x3(
                new float3(10f, 20f, 30f),
                new float3(40f, 50f, 60f),
                new float3(70f, 80f, 90f)
            );
            float3x3 expected = new float3x3(
                new float3(11f, 22f, 33f),
                new float3(44f, 55f, 66f),
                new float3(77f, 88f, 99f)
            );
            Assert.AreEqual(expected, MatrixFuncs.add(a, b));
        }

        [Test]
        public void MakeDiag3x3()
        {
            float3x3 m = MatrixFuncs.make_diag(1f, 2f, 3f);
            float3x3 expected = new float3x3(
                new float3(1f, 0f, 0f),
                new float3(0f, 2f, 0f),
                new float3(0f, 0f, 3f)
            );
            Assert.AreEqual(expected, m);
        }

        [Test]
        public void MakeDiag4x4()
        {
            float4x4 m = MatrixFuncs.make_diag(1f, 2f, 3f, 4f);
            float4x4 expected = new float4x4(
                new float4(1f, 0f, 0f, 0f),
                new float4(0f, 2f, 0f, 0f),
                new float4(0f, 0f, 3f, 0f),
                new float4(0f, 0f, 0f, 4f)
            );
            Assert.AreEqual(expected, m);
        }

        [Test]
        public void MakeDiag6x6()
        {
            float6x6 m = MatrixFuncs.make_diag(1f, 2f, 3f, 4f, 5f, 6f);
            float6x6 expected = float6x6.from_cols(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 2f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 3f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, 4f, 0f, 0f),
                new float6(0f, 0f, 0f, 0f, 5f, 0f),
                new float6(0f, 0f, 0f, 0f, 0f, 6f)
            );
            Assert.AreEqual(expected, m);
        }

        [Test]
        public void MatMulFloat1x6Float6x1()
        {
            float1x6 a = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            float6x1 b = MatrixFuncs.from_cols(new float6(2f, 4f, 6f, 8f, 10f, 12f));
            Assert.AreEqual(182f, MatrixFuncs.matmul(a, b));
        }

        [Test]
        public void MatMulFloat1x6Float6x6()
        {
            float1x6 a = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            float6x6 b = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f,
                0f, 0f, 0f, 0f, 1f, 2f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
            float1x6 expected = new float1x6(1f, 4f, 10f, 20f, 35f, 56f);
            Assert.AreEqual(expected, MatrixFuncs.matmul(a, b));
        }

        [Test]
        public void MatMulFloat6x1Float1x6()
        {
            float6x1 x = MatrixFuncs.from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            float1x6 y = new float1x6(10f, 20f, 30f, 40f, 50f, 60f);
            float6x6 expected = new float6x6(
                10f, 20f, 30f, 40f, 50f, 60f,
                20f, 40f, 60f, 80f, 100f, 120f,
                30f, 60f, 90f, 120f, 150f, 180f,
                40f, 80f, 120f, 160f, 200f, 240f,
                50f, 100f, 150f, 200f, 250f, 300f,
                60f, 120f, 180f, 240f, 300f, 360f
            );
            Assert.AreEqual(expected, MatrixFuncs.matmul(x, y));
        }

        [Test]
        public void MatMulFloat6x6Float6x4()
        {
            float6x6 a = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            float6x4 b = new float6x4(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f,
                17f, 18f, 19f, 20f,
                21f, 22f, 23f, 24f
            );
            float6x4 expected = new float6x4(
                301f, 322f, 343f, 364f,
                697f, 754f, 811f, 868f,
                1093f, 1186f, 1279f, 1372f,
                1489f, 1618f, 1747f, 1876f,
                1885f, 2050f, 2215f, 2380f,
                2281f, 2482f, 2683f, 2884f
            );
            Assert.AreEqual(expected, MatrixFuncs.matmul(a, b));
        }

        [Test]
        public void TransposeFloat1x6()
        {
            float1x6 a = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(MatrixFuncs.from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f)), MatrixFuncs.transpose(a));
        }

        [Test]
        public void TransposeFloat4x6()
        {
            float4x6 a = new float4x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f
            );
            float6x4 expected = new float6x4(
                1f, 7f, 13f, 19f,
                2f, 8f, 14f, 20f,
                3f, 9f, 15f, 21f,
                4f, 10f, 16f, 22f,
                5f, 11f, 17f, 23f,
                6f, 12f, 18f, 24f
            );
            Assert.AreEqual(expected, MatrixFuncs.transpose(a));
        }

        [Test]
        public void TransposeFloat6x4()
        {
            float6x4 a = new float6x4(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f,
                17f, 18f, 19f, 20f,
                21f, 22f, 23f, 24f
            );
            float4x6 expected = new float4x6(
                1f, 5f, 9f, 13f, 17f, 21f,
                2f, 6f, 10f, 14f, 18f, 22f,
                3f, 7f, 11f, 15f, 19f, 23f,
                4f, 8f, 12f, 16f, 20f, 24f
            );
            Assert.AreEqual(expected, MatrixFuncs.transpose(a));
        }

        [Test]
        public void Invert6x6()
        {
            float6x6 a = new float6x6(
                1f, 1f, 1f, 1f, 1f, 1f,
                0f, 1f, 1f, 1f, 1f, 1f,
                0f, 0f, 1f, 1f, 1f, 1f,
                0f, 0f, 0f, 1f, 1f, 1f,
                0f, 0f, 0f, 0f, 1f, 1f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
            float6x6 expected = new float6x6(
                1f, -1f, 0f, 0f, 0f, 0f,
                0f, 1f, -1f, 0f, 0f, 0f,
                0f, 0f, 1f, -1f, 0f, 0f,
                0f, 0f, 0f, 1f, -1f, 0f,
                0f, 0f, 0f, 0f, 1f, -1f,
                0f, 0f, 0f, 0f, 0f, 1f
            );

            var inv = MatrixFuncs.inverse(a);

            Assert.AreEqual(expected, inv);
        }

        [Test]
        public void Scale6x6()
        {
            float6x6 a = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            float6x6 expected = new float6x6(
                2f, 4f, 6f, 8f, 10f, 12f,
                14f, 16f, 18f, 20f, 22f, 24f,
                26f, 28f, 30f, 32f, 34f, 36f,
                38f, 40f, 42f, 44f, 46f, 48f,
                50f, 52f, 54f, 56f, 58f, 60f,
                62f, 64f, 66f, 68f, 70f, 72f
            );
            Assert.AreEqual(expected, MatrixFuncs.scale(a, 2f));
        }

        [Test]
        public void Scale6x6ByZeroIsZero()
        {
            float6x6 a = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.AreEqual(float6x6.zero, MatrixFuncs.scale(a, 0f));
        }

        [Test]
        public void Scale6x6ByOneIsUnchanged()
        {
            Assert.AreEqual(float6x6.identity, MatrixFuncs.scale(float6x6.identity, 1f));
        }

        [Test]
        public void TraceDiag6x6()
        {
            float6x6 m = MatrixFuncs.make_diag(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(21f, MatrixFuncs.trace(m));
        }

        [Test]
        public void TraceIdentityIs6()
        {
            Assert.AreEqual(6f, MatrixFuncs.trace(float6x6.identity));
        }

        [Test]
        public void TraceZeroIs0()
        {
            Assert.AreEqual(0f, MatrixFuncs.trace(float6x6.zero));
        }

        [Test]
        public void TraceGeneral6x6()
        {
            float6x6 m = new float6x6(
                1f,   2f, 3f,   4f,  5f,  6f,
                7f,   8f, 9f,  10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.AreEqual(111f, MatrixFuncs.trace(m));
        }

        [Test]
        public void TraceIgnoresOffDiagonal()
        {
            float6x6 offDiag = new float6x6(
                0f, 7f, 7f, 7f, 7f, 7f,
                7f, 0f, 7f, 7f, 7f, 7f,
                7f, 7f, 0f, 7f, 7f, 7f,
                7f, 7f, 7f, 0f, 7f, 7f,
                7f, 7f, 7f, 7f, 0f, 7f,
                7f, 7f, 7f, 7f, 7f, 0f
            );
            float6x6 m = MatrixFuncs.add(MatrixFuncs.make_diag(1f, 2f, 3f, 4f, 5f, 6f), offDiag);
            Assert.AreEqual(21f, MatrixFuncs.trace(m));
        }

        [Test]
        public void TraceInvariantUnderTranspose()
        {
            float6x6 m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.AreEqual(MatrixFuncs.trace(m), MatrixFuncs.trace(MatrixFuncs.transpose(m)));
        }

        [Test]
        public void IsFiniteFloat6TrueWhenAllFinite()
        {
            Assert.IsTrue(MatrixFuncs.isfinite(new float6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void IsFiniteFloat6FalseWhenNaN()
        {
            float6 v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(v));

            v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(v));
        }

        [Test]
        public void IsFiniteFloat6FalseWhenInfinite()
        {
            float6 v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.PositiveInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(v));

            v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NegativeInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(v));
        }

        [Test]
        public void IsFiniteFloat3x3TrueWhenAllFinite()
        {
            float3x3 m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            Assert.IsTrue(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat3x3FalseWhenNaN()
        {
            float3x3 m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c0.x = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c2.z = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat3x3FalseWhenInfinite()
        {
            float3x3 m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c2.z = float.PositiveInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat1x6TrueWhenAllFinite()
        {
            Assert.IsTrue(MatrixFuncs.isfinite(new float1x6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void IsFiniteFloat1x6FalseWhenNaN()
        {
            float1x6 m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat1x6FalseWhenInfinite()
        {
            float1x6 m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.PositiveInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NegativeInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x1TrueWhenAllFinite()
        {
            Assert.IsTrue(MatrixFuncs.isfinite(new float6x1(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void IsFiniteFloat6x1FalseWhenNaN()
        {
            float6x1 m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.x = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.v = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x1FalseWhenInfinite()
        {
            float6x1 m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.v = float.PositiveInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x6TrueWhenAllFinite()
        {
            float6x6 m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.IsTrue(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x6FalseWhenNaN()
        {
            float6x6 m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c0.x = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c5.v = float.NaN;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x6FalseWhenInfinite()
        {
            float6x6 m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c5.v = float.PositiveInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));

            m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(MatrixFuncs.isfinite(m));
        }

        [Test]
        public void Scale6x1()
        {
            float6x1 a = MatrixFuncs.from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            float6x1 expected = MatrixFuncs.from_cols(new float6(2f, 4f, 6f, 8f, 10f, 12f));
            Assert.AreEqual(expected, MatrixFuncs.scale(a, 2f));
        }

        [Test]
        public void Scale6x1ByZeroIsZero()
        {
            float6x1 a = MatrixFuncs.from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
            Assert.AreEqual(float6x1.zero, MatrixFuncs.scale(a, 0f));
        }

        [Test]
        public void IsPositiveFiniteTrueWhenPositiveFinite()
        {
            Assert.IsTrue(MatrixFuncs.isPositiveFinite(1f));
            Assert.IsTrue(MatrixFuncs.isPositiveFinite(0.5f));
        }

        [Test]
        public void IsPositiveFiniteFalseWhenZero()
        {
            Assert.IsFalse(MatrixFuncs.isPositiveFinite(0f));
        }

        [Test]
        public void IsPositiveFiniteFalseWhenNegative()
        {
            Assert.IsFalse(MatrixFuncs.isPositiveFinite(-1f));
        }

        [Test]
        public void IsPositiveFiniteFalseWhenNaN()
        {
            Assert.IsFalse(MatrixFuncs.isPositiveFinite(float.NaN));
        }

        [Test]
        public void IsPositiveFiniteFalseWhenInfinite()
        {
            Assert.IsFalse(MatrixFuncs.isPositiveFinite(float.PositiveInfinity));
            Assert.IsFalse(MatrixFuncs.isPositiveFinite(float.NegativeInfinity));
        }

        [Test]
        public void CsumFloat6()
        {
            Assert.AreEqual(21f, MatrixFuncs.csum(new float6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void CsumFloat6MixedSigns()
        {
            Assert.AreEqual(-3f, MatrixFuncs.csum(new float6(1f, -2f, 3f, -4f, 5f, -6f)));
        }

        [Test]
        public void FrobeniusNormDiag()
        {
            float6x6 m = MatrixFuncs.make_diag(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(9.5393920f, MatrixFuncs.frobenius_norm(m), 1e-5f);
        }

        [Test]
        public void FrobeniusNormIdentity()
        {
            Assert.AreEqual(2.4494897f, MatrixFuncs.frobenius_norm(float6x6.identity), 1e-5f);
        }

        [Test]
        public void FrobeniusNormZeroIsZero()
        {
            Assert.AreEqual(0f, MatrixFuncs.frobenius_norm(float6x6.zero));
        }

        [Test]
        public void SymmetrizeGeneral()
        {
            float6x6 m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            float6x6 expected = new float6x6(
                1f, 4.5f, 8f, 11.5f, 15f, 18.5f,
                4.5f, 8f, 11.5f, 15f, 18.5f, 22f,
                8f, 11.5f, 15f, 18.5f, 22f, 25.5f,
                11.5f, 15f, 18.5f, 22f, 25.5f, 29f,
                15f, 18.5f, 22f, 25.5f, 29f, 32.5f,
                18.5f, 22f, 25.5f, 29f, 32.5f, 36f
            );
            Assert.AreEqual(expected, MatrixFuncs.symmetrize(m));
        }

        [Test]
        public void SymmetrizeSymmetricUnchanged()
        {
            float6x6 m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                2f, 8f, 9f, 10f, 11f, 12f,
                3f, 9f, 15f, 16f, 17f, 18f,
                4f, 10f, 16f, 22f, 23f, 24f,
                5f, 11f, 17f, 23f, 29f, 30f,
                6f, 12f, 18f, 24f, 30f, 36f
            );
            Assert.AreEqual(m, MatrixFuncs.symmetrize(m));
        }
    }
}
