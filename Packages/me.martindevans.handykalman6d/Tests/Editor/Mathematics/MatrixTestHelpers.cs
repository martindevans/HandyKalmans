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

        public static void CloseToVec(float3 expected, float3 actual, string what)
        {
            Assert.True(
                math.all(math.abs(expected - actual) < 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static void CloseToVec(float6x1 expected, float6x1 actual, string what, float tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
        }

        public static void CloseToVec(float6 expected, float6 actual, string what, float tolerance = 1e-4f)
        {
            var xyz = math.all(math.abs(expected.xyz - actual.xyz) < tolerance);
            var wuv = math.all(math.abs(expected.wuv - actual.wuv) < tolerance);

            Assert.True(xyz & wuv, $"{what}: expected {expected}, got {actual}");
        }

        public static void CloseToMatrix(float3x3 expected, float3x3 actual, string what)
        {
            Assert.True(
                math.all(math.abs(expected.c0 - actual.c0) < 1e-4f)
             && math.all(math.abs(expected.c1 - actual.c1) < 1e-4f)
             && math.all(math.abs(expected.c2 - actual.c2) < 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        public static void CloseToMatrix(float6x6 expected, float6x6 actual, string what, float tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
            CloseToVec(expected.c1, actual.c1, what, tolerance);
            CloseToVec(expected.c2, actual.c2, what, tolerance);
            CloseToVec(expected.c3, actual.c3, what, tolerance);
            CloseToVec(expected.c4, actual.c4, what, tolerance);
            CloseToVec(expected.c5, actual.c5, what, tolerance);
        }

        public static void CloseTo(float expected, float actual, string what, float tolerance = 1e-4f)
        {
            Assert.True(
                math.abs(actual - expected) < tolerance,
                $"{what}: expected {expected}, got {actual}"
            );
        }
    }
}
