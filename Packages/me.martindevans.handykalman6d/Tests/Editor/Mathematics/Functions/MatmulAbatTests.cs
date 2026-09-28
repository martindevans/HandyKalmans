using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using static Tests.Editor.Mathematics.MatrixTestHelpers;
using static HandyKalman6D.Mathematics.Mathematics;
using Random = System.Random;

namespace Tests.Editor.Mathematics.Functions
{
    public class MatmulAbatTests
    {
        [Test]
        public void MatMulAbatdouble6x6doubleSymmetric6x6Random_Fuzz()
        {
            for (var i = 0; i < 1000; i++)
                MatMulAbatdouble6x6doubleSymmetric6x6Random_FuzzOne(i);
        }

        private static void MatMulAbatdouble6x6doubleSymmetric6x6Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 269023));

            var a = Random6x6(rng);
            var b = RandomSymmetric6x6(rng);

            var expected = matmul(matmul(a, b), transpose(a));

            CloseToMatrix(
                expected,
                matmul_abat(a, b),
                $"matmul_abat(6x6, symmetric6x6) - seed:{seed}"
            );
        }


        [Test]
        public void MatMulAbatdouble6x6double6x6Random_Fuzz()
        {
            for (var i = 0; i < 1000; i++)
                MatMulAbatdouble6x6double6x6Random_FuzzOne(i);
        }

        private static void MatMulAbatdouble6x6double6x6Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 25970));

            var a = Random6x6(rng);
            var b = Random6x6(rng);

            var expected = matmul(matmul(a, b), transpose(a));

            CloseToMatrix(
                expected,
                matmul_abat(a, b),
                $"matmul_abat(6x6, 6x6) - seed:{seed}"
            );
        }


        [Test]
        public void MatMulAbatdouble6x3double3x3Random_Fuzz()
        {
            for (var i = 0; i < 1000; i++)
                MatMulAbatdouble6x3double3x3Random_FuzzOne(i);
        }

        private static void MatMulAbatdouble6x3double3x3Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 23523));

            var a = Random6x3(rng);
            var b = Random3x3(rng);

            var expected = matmul(matmul(a, b), transpose(a));

            CloseToMatrix(
                expected,
                matmul_abat(a, b),
                $"matmul_abat(6x3, 3x3) - seed:{seed}"
            );
        }


        [Test]
        public void MatMulAbatdouble6x4double4x4Random_Fuzz()
        {
            for (var i = 0; i < 1000; i++)
                MatMulAbatdouble6x4double4x4Random_FuzzOne(i);
        }

        private static void MatMulAbatdouble6x4double4x4Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 459087));

            var a = Random6x4(rng);
            var b = Random4x4(rng);

            var expected = matmul(matmul(a, b), transpose(a));

            CloseToMatrix(
                expected,
                matmul_abat(a, b),
                $"matmul_abat(6x4, 4x4) - seed:{seed}"
            );
        }


        [Test]
        public void MatMulAbatSpecialMatrixFConstantVelocitydoubleSymmetric6x6Random_Fuzz()
        {
            for (var i = 0; i < 1000; i++)
                MatMulAbatSpecialMatrixFConstantVelocitydoubleSymmetric6x6Random_FuzzOne(i);
        }

        private static void MatMulAbatSpecialMatrixFConstantVelocitydoubleSymmetric6x6Random_FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 733195));

            var a = new SpecialMatrixFConstantVelocity(rng.NextDouble() * 100);
            var b = RandomSymmetric6x6(rng);

            var expected = matmul(matmul((double6x6)a, b), transpose((double6x6)a));

            CloseToMatrix(
                expected,
                matmul_abat(a, b),
                $"matmul_abat(Fcv, symmetric6x6) - seed:{seed}"
            );
        }
    }
}
