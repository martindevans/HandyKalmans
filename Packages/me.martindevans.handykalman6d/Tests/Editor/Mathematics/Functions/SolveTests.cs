using System;
using NUnit.Framework;
using Unity.Mathematics;

using static HandyKalman6D.Mathematics.Mathematics;
using static Tests.Editor.Mathematics.MatrixTestHelpers;

namespace Tests.Editor.Mathematics.Functions
{
    public class SolveTests
    {
        [Test]
        public void SolveKnown()
        {
            // a = [ 3 1 ]   b = [ 9 ]   =>   x = [ 2.6 ]
            //     [ 1 2 ]         [ 5 ]            [ 1.2 ]
            var a = new double2x2(
                new double2(3, 1),
                new double2(1, 2)
            );
            var b = new double2(9, 5);
            var expected = new double2(2.6, 1.2);

            var actual = solve(a, b);

            CloseToVec(expected, actual, "solve(2x2, 2)", tolerance: 1E-10);
        }

        [Test]
        public void FuzzSelfConsistency()
        {
            for (var i = 0; i < 4096; i++)
                FuzzOne(i);
        }

        private static void FuzzOne(int seed)
        {
            var rng = new System.Random(unchecked(seed * 1362234));

            var a = RandomInvertible2x2(rng);
            var b = new double2(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5);
            var x = solve(a, b);

            var product = math.mul(a, x);

            CloseToVec(
                b,
                product,
                $"A * solve(A, b) == b. Seed:{seed}",
                tolerance: 1E-10
            );
        }

        [Test]
        public void FuzzAgainstInverseBaseline()
        {
            for (var i = 0; i < 4096; i++)
                FuzzAgainstInverseBaselineOne(i);
        }

        private static void FuzzAgainstInverseBaselineOne(int seed)
        {
            var rng = new System.Random(unchecked(seed * 1362234));

            var a = RandomInvertible2x2(rng);
            var b = new double2(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5);

            var baseline = math.mul(math.inverse(a), b);
            var actual = solve(a, b);

            CloseToVec(
                baseline,
                actual,
                $"solve(A, b) == inv(A) * b. Seed:{seed}",
                tolerance: 1E-10
            );
        }

        private static double2x2 RandomInvertible2x2(System.Random rng)
        {
            // L: unit lower triangular (det = 1), U: upper triangular with
            // nonzero diagonal (det != 0), so L*U is invertible.
            double off() => rng.NextDouble() - 0.5;
            double diag() => (rng.Next(2) == 0 ? -1.0 : 1.0) * (0.75 + 0.5 * rng.NextDouble());

            var L = new double2x2(
                new double2(1, 0),
                new double2(off(), 1)
            );

            var U = new double2x2(
                new double2(diag(), off()),
                new double2(0, diag())
            );

            return math.mul(L, U);
        }
    }
}
