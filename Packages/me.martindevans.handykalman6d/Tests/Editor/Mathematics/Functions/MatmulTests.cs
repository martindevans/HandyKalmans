using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;
using Random = System.Random;

namespace Tests.Editor.Mathematics.Functions
{
    public class MatmulTests
    {
        [Test]
        public void MatMuldouble1x6double6x1()
        {
            var a = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            var b = from_cols(new double6(2f, 4f, 6f, 8f, 10f, 12f));
            Assert.AreEqual(182f, matmul(a, b));
        }

        [Test]
        public void MatMuldouble1x6double6x6()
        {
            var a = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            var b = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f,
                0f, 0f, 0f, 0f, 1f, 2f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
            var expected = new double1x6(1f, 4f, 10f, 20f, 35f, 56f);
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MatMuldouble6x1double1x6()
        {
            var x = from_cols(new double6(1f, 2f, 3f, 4f, 5f, 6f));
            var y = new double1x6(10f, 20f, 30f, 40f, 50f, 60f);
            var expected = new double6x6(
                10f, 20f, 30f, 40f, 50f, 60f,
                20f, 40f, 60f, 80f, 100f, 120f,
                30f, 60f, 90f, 120f, 150f, 180f,
                40f, 80f, 120f, 160f, 200f, 240f,
                50f, 100f, 150f, 200f, 250f, 300f,
                60f, 120f, 180f, 240f, 300f, 360f
            );
            Assert.AreEqual(expected, matmul(x, y));
        }

        [Test]
        public void MatMuldouble6x6double6x4()
        {
            var a = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            var b = new double6x4(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f,
                17f, 18f, 19f, 20f,
                21f, 22f, 23f, 24f
            );
            var expected = new double6x4(
                301f, 322f, 343f, 364f,
                697f, 754f, 811f, 868f,
                1093f, 1186f, 1279f, 1372f,
                1489f, 1618f, 1747f, 1876f,
                1885f, 2050f, 2215f, 2380f,
                2281f, 2482f, 2683f, 2884f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MatMuldoubleSymmetric6x6double6x3()
        {
            var a = new doubleSymmetric6x6(
                1,
                2, 8,
                3, 10, 18,
                4, 12, 24, 34,
                5, 14, 30, 44, 60,
                6, 16, 36, 54, 76, 100
            );
            var b = new double6x3(
                1, 1, 1,
                1, 2, 4,
                1, 3, 9,
                1, 4, 16,
                1, 5, 25,
                1, 6, 36
            );

            var expected = matmul((double6x6)a, b);
            var actual = matmul(a, b);

            MatrixTestHelpers.CloseToMatrix(
                expected,
                actual,
                tolerance:1E-10
            );
        }

        [Test]
        public void MatMuldoubleSymmetric6x6double6x4()
        {
            var a = new doubleSymmetric6x6(
                1,
                2, 8,
                3, 10, 18,
                4, 12, 24, 34,
                5, 14, 30, 44, 60,
                6, 16, 36, 54, 76, 100
            );
            var b = new double6x4(
                1, 1, 1, 7,
                1, 2, 4, 8,
                1, 3, 9, 9,
                1, 4, 16, 10,
                1, 5, 25, 11, 
                1, 6, 36, 12
            );

            var expected = matmul((double6x6)a, b);
            var actual = matmul(a, b);

            MatrixTestHelpers.CloseToMatrix(
                expected,
                actual,
                tolerance: 1E-10
            );
        }

        [Test]
        public void MatMuldoubleSymmetric3x3double3x1()
        {
            var a = new doubleSymmetric3x3(
                1,
                2, 8,
                3, 10, 18
            );
            var b = new double3x1(1, 2, 3);

            var expected = matmul((double3x3)a, b);
            var actual = matmul(a, b);

            MatrixTestHelpers.CloseToVec(
                expected.c0,
                actual.c0,
                "matmul(symmetric3x3, 3x1)",
                tolerance: 1E-10
            );
        }

        [Test]
        public void MatMuldoubleSymmetric3x3double3x1Random_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                MatMuldoubleSymmetric3x3double3x1Random_FuzzOne(i);
        }

        private static void MatMuldoubleSymmetric3x3double3x1Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 271207));

            var a = RandomSymmetric3x3(rng);
            var b = new double3x1(RandomCol3(rng));

            var expected = matmul((double3x3)a, b);

            MatrixTestHelpers.CloseToVec(
                expected.c0,
                matmul(a, b).c0,
                $"matmul(symmetric3x3, 3x1) - seed:{seed}"
            );
        }

        [Test]
        public void MatMuldoubleSymmetric3x3double3()
        {
            var a = new doubleSymmetric3x3(
                1,
                2, 8,
                3, 10, 18
            );
            var b = new double3(1, 2, 3);

            var expected = matmul((double3x3)a, new double3x1(b));
            var actual = matmul(a, b);

            MatrixTestHelpers.CloseToVec(
                expected.c0,
                actual,
                "matmul(symmetric3x3, double3)",
                tolerance: 1E-10
            );
        }

        [Test]
        public void MatMuldoubleSymmetric3x3double3Random_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                MatMuldoubleSymmetric3x3double3Random_FuzzOne(i);
        }

        private static void MatMuldoubleSymmetric3x3double3Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 271207));

            var a = RandomSymmetric3x3(rng);
            var b = RandomCol3(rng);

            var expected = matmul((double3x3)a, new double3x1(b));

            MatrixTestHelpers.CloseToVec(
                expected.c0,
                matmul(a, b),
                $"matmul(symmetric3x3, double3) - seed:{seed}"
            );
        }

        [Test]
        public void MatMuldoubleSymmetric6x6double6x3Random_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                MatMuldoubleSymmetric6x6double6x3Random_FuzzOne(i);
        }

        private static void MatMuldoubleSymmetric6x6double6x3Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 271207));

            var a = RandomSymmetric6x6(rng);
            var b = Random6x3(rng);

            var expected = matmul((double6x6)a, b);

            MatrixTestHelpers.CloseToMatrix(
                expected,
                matmul(a, b),
                $"matmul(symmetric6x6, 6x3) - seed:{seed}"
            );
        }


        [Test]
        public void MatMulSpecialMatrixHdoubleSymmetric6x6Random_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                MatMulSpecialMatrixHdoubleSymmetric6x6Random_FuzzOne(i);
        }

        private static void MatMulSpecialMatrixHdoubleSymmetric6x6Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 271207));

            var h = default(SpecialMatrixHPosition);
            var b = RandomSymmetric6x6(rng);

            var expected = matmul((double3x6)h, b);

            MatrixTestHelpers.CloseToMatrix(
                expected,
                matmul(h, b),
                $"matmul(specialH, symmetric6x6) - seed:{seed}"
            );
        }


        [Test]
        public void MatMulSpecialMatrixFConstantVelocitydouble6x1Random_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                MatMulSpecialMatrixFConstantVelocitydouble6x1Random_FuzzOne(i);
        }

        private static void MatMulSpecialMatrixFConstantVelocitydouble6x1Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 514277));

            var a = new SpecialMatrixFConstantVelocity(rng.NextDouble() * 0.1);
            var b = from_cols(RandomCol6(rng));

            var expected = matmul((double6x6)a, b);

            MatrixTestHelpers.CloseToVec(
                expected,
                matmul(a, b),
                $"matmul(specialFcv, 6x1) - seed:{seed}"
            );
        }


        private static double6 RandomCol6(Random rng)
        {
            return new double6(
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5);
        }

        private static double6x6 Random6x6(Random rng)
        {
            return double6x6.from_cols(RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng));
        }

        private static double6x3 Random6x3(Random rng)
        {
            return double6x3.from_cols(RandomCol6(rng), RandomCol6(rng), RandomCol6(rng));
        }

        private static doubleSymmetric6x6 RandomSymmetric6x6(Random rng)
        {
            return symmetrize(Random6x6(rng));
        }

        private static double3 RandomCol3(Random rng)
        {
            return new double3(
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5
            );
        }

        private static doubleSymmetric3x3 RandomSymmetric3x3(Random rng)
        {
            return new doubleSymmetric3x3(
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5, rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5
            );
        }
    }
}
