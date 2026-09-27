using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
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

            MatrixTestHelpers.CloseToMatrix(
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

            MatrixTestHelpers.CloseToMatrix(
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

            MatrixTestHelpers.CloseToMatrix(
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

            MatrixTestHelpers.CloseToMatrix(
                expected,
                matmul_abat(a, b),
                $"matmul_abat(6x4, 4x4) - seed:{seed}"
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

        private static double6x4 Random6x4(Random rng)
        {
            return double6x4.from_cols(RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng));
        }

        private static double3x3 Random3x3(Random rng)
        {
            return new double3x3(
                new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5));
        }

        private static double4x4 Random4x4(Random rng)
        {
            return new double4x4(
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5));
        }

        private static doubleSymmetric6x6 RandomSymmetric6x6(Random rng)
        {
            return symmetrize(Random6x6(rng));
        }
    }
}
