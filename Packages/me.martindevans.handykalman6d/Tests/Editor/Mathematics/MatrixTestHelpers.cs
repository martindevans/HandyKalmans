using System;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;

namespace Tests.Editor.Mathematics
{
    public static class MatrixTestHelpers
    {
        public static void AutoTestEquality<T>(T a, T b)
            where T : IEquatable<T>
        {
            // ReSharper disable EqualExpressionComparison
            Assert.IsTrue(a.Equals(a));
            Assert.IsTrue(b.Equals(b));
            // ReSharper restore EqualExpressionComparison

            Assert.IsTrue(a.Equals((object)a));
            Assert.IsTrue(b.Equals((object)b));

            Assert.IsFalse(a.Equals(b));
            Assert.IsFalse(b.Equals(a));

            Assert.AreEqual(a.GetHashCode(), a.GetHashCode());
            Assert.AreEqual(b.GetHashCode(), b.GetHashCode());
            Assert.AreNotEqual(a.GetHashCode(), b.GetHashCode());
        }

        public static double6 RandomCol6(System.Random rng)
        {
            return new double6(
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5,
                rng.NextDouble() - 0.5
            );
        }

        public static double6x6 Random6x6(System.Random rng)
        {
            return double6x6.from_cols(RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng));
        }

        public static double6x3 Random6x3(System.Random rng)
        {
            return double6x3.from_cols(RandomCol6(rng), RandomCol6(rng), RandomCol6(rng));
        }

        public static double6x4 Random6x4(System.Random rng)
        {
            return double6x4.from_cols(RandomCol6(rng), RandomCol6(rng), RandomCol6(rng), RandomCol6(rng));
        }

        public static double3x3 Random3x3(System.Random rng)
        {
            return new double3x3(
                new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5));
        }

        public static double4x4 Random4x4(System.Random rng)
        {
            return new double4x4(
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                new double4(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5));
        }

        public static doubleSymmetric6x6 RandomSymmetric6x6(System.Random rng)
        {
            return HandyKalman6D.Mathematics.Mathematics.symmetrize(Random6x6(rng));
        }

        public static void CloseToVec(double2 expected, double2 actual, string what, double tolerance = 1e-4f)
        {
            Assert.True(
                math.all(math.abs(expected - actual) <= tolerance),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static void CloseToVec(double3 expected, double3 actual, string what)
        {
            Assert.True(
                math.all(math.abs(expected - actual) < 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static void CloseToVec(double3 expected, double3 actual, string what, double tolerance = 1e-4f)
        {
            Assert.True(
                math.all(math.abs(expected - actual) <= tolerance),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static void CloseToVec(double6x1 expected, double6x1 actual, double tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, "CloseToVec", tolerance);
        }

        public static void CloseToVec(double6x1 expected, double6x1 actual, string what, double tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
        }

        public static void CloseToVec(double6 expected, double6 actual, string what, double tolerance = 1e-4f)
        {
            var xyz = math.all(math.abs(expected.xyz - actual.xyz) <= tolerance);
            var wuv = math.all(math.abs(expected.wuv - actual.wuv) <= tolerance);

            Assert.True(xyz & wuv, $"{what}: expected {expected}, got {actual}");
        }

        public static void CloseToMatrix(double3x3 expected, double3x3 actual, string what)
        {
            Assert.True(
                math.all(math.abs(expected.c0 - actual.c0) <= 1e-4f)
              && math.all(math.abs(expected.c1 - actual.c1) <= 1e-4f)
              && math.all(math.abs(expected.c2 - actual.c2) <= 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static void CloseToMatrix(double3x6 expected, double3x6 actual, double tolerance = 1e-4f)
        {
            CloseToMatrix(expected, actual, "CloseToMatrix", tolerance);
        }

        public static void CloseToMatrix(double3x6 expected, double3x6 actual, string what, double tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
            CloseToVec(expected.c1, actual.c1, what, tolerance);
            CloseToVec(expected.c2, actual.c2, what, tolerance);
            CloseToVec(expected.c3, actual.c3, what, tolerance);
            CloseToVec(expected.c4, actual.c4, what, tolerance);
            CloseToVec(expected.c5, actual.c5, what, tolerance);
        }

        public static void CloseToMatrix(double6x6 expected, double6x6 actual, double tolerance = 1e-4f)
        {
            CloseToMatrix(expected, actual, "CloseToMatrix", tolerance);
        }

        public static void CloseToMatrix(doubleSymmetric6x6 expected, double6x6 actual, string what, double tolerance = 1e-4f)
        {
            CloseToMatrix(
                (double6x6)expected,
                actual,
                what,
                tolerance
            );
        }

        public static void CloseToMatrix(doubleSymmetric6x6 expected, doubleSymmetric6x6 actual, string what, double tolerance = 1e-4f)
        {
            CloseToMatrix(
                (double6x6)expected,
                (double6x6)actual,
                what,
                tolerance
            );
        }

        public static void CloseToMatrix(double6x6 expected, doubleSymmetric6x6 actual, string what, double tolerance = 1e-4f)
        {
            CloseToMatrix(
                expected,
                (double6x6)actual,
                what,
                tolerance
            );
        }

        public static void CloseToMatrix(double6x6 expected, doubleSymmetric6x6 actual, double tolerance = 1e-4f)
        {
            CloseToMatrix(
                expected,
                (double6x6)actual,
                "CloseToMatrix",
                tolerance
            );
        }

        public static void CloseToMatrix(double6x6 expected, double6x6 actual, string what, double tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
            CloseToVec(expected.c1, actual.c1, what, tolerance);
            CloseToVec(expected.c2, actual.c2, what, tolerance);
            CloseToVec(expected.c3, actual.c3, what, tolerance);
            CloseToVec(expected.c4, actual.c4, what, tolerance);
            CloseToVec(expected.c5, actual.c5, what, tolerance);
        }

        public static void CloseToMatrix(double6x3 expected, double6x3 actual, double tolerance = 1e-4f)
        {
            CloseToMatrix(expected, actual, "CloseToMatrix", tolerance);
        }

        public static void CloseToMatrix(double6x3 expected, double6x3 actual, string what, double tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
            CloseToVec(expected.c1, actual.c1, what, tolerance);
            CloseToVec(expected.c2, actual.c2, what, tolerance);
        }

        public static void CloseToMatrix(double6x4 expected, double6x4 actual, double tolerance = 1e-4f)
        {
            CloseToMatrix(expected, actual, "CloseToMatrix", tolerance);
        }

        public static void CloseToMatrix(double6x4 expected, double6x4 actual, string what, double tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
            CloseToVec(expected.c1, actual.c1, what, tolerance);
            CloseToVec(expected.c2, actual.c2, what, tolerance);
            CloseToVec(expected.c3, actual.c3, what, tolerance);
        }

        public static void CloseTo(double expected, double actual, string what, double tolerance = 1e-4f)
        {
            Assert.True(
                math.abs(actual - expected) <= tolerance,
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static double6x6 RandomInvertible6x6(System.Random rng)
        {
            // L: unit lower triangular  (det = 1)
            var L = double6x6.from_cols(
                new double6(1, 0, 0, 0, 0, 0),
                new double6(off(), 1, 0, 0, 0, 0),
                new double6(off(), off(), 1, 0, 0, 0),
                new double6(off(), off(), off(), 1, 0, 0),
                new double6(off(), off(), off(), off(), 1, 0),
                new double6(off(), off(), off(), off(), off(), 1));

            // U: upper triangular with nonzero diagonal  (det ≠ 0)
            var u = new[]
            {
                new double6(diag(), off(),   off(),   off(),   off(),   off()),
                new double6(0,      diag(),  off(),   off(),   off(),   off()),
                new double6(0,      0,       diag(),  off(),   off(),   off()),
                new double6(0,      0,       0,       diag(),  off(),   off()),
                new double6(0,      0,       0,       0,       diag(),  off()),
                new double6(0,      0,       0,       0,       0,       diag()),
            };

            // Shuffle the columns of U (Fisher-Yates).
            for (var i = 5; i > 0; i--)
            {
                var j = rng.Next(i + 1);
                (u[i], u[j]) = (u[j], u[i]);
            }

            var U = double6x6.from_cols(u[0], u[1], u[2], u[3], u[4], u[5]);

            return HandyKalman6D.Mathematics.Mathematics.matmul(L, U);

            double off() => rng.NextDouble() - 0.5;                                              // off-diagonal, |v| < 0.5
            double diag() => (rng.Next(2) == 0 ? -1.0 : 1.0) * (0.75 + 0.5 * rng.NextDouble());  // diag in [0.75, 1.25], either sign
        }
    }
}
