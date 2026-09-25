using System;
using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;
using static Tests.Editor.Mathematics.MatrixTestHelpers;

namespace Tests.Editor.Mathematics.Functions
{
    public class InverseTests
    {
        [Test]
        public void double3PairCtor()
        {
            var a = new double6x6(
                2.500000000e-01f, 3.000000000e-02f, -1.000000000e-02f, 1.000000000e-01f, 2.000000000e-02f, 0.000000000e+00f,
                3.000000000e-02f, 2.000000000e-01f, 2.000000000e-02f, -1.000000000e-02f, 8.000000000e-02f, 1.000000000e-02f,
                -1.000000000e-02f, 2.000000000e-02f, 3.600000000e-01f, 0.000000000e+00f, -1.000000000e-02f, 1.200000000e-01f,
                1.000000000e-01f, -1.000000000e-02f, 0.000000000e+00f, 9.000000000e-02f, 1.000000000e-02f, 0.000000000e+00f,
                2.000000000e-02f, 8.000000000e-02f, -1.000000000e-02f, 1.000000000e-02f, 1.100000000e-01f, 2.000000000e-02f,
                0.000000000e+00f, 1.000000000e-02f, 1.200000000e-01f, 0.000000000e+00f, 2.000000000e-02f, 1.400000000e-01f
            );

            // Reference answer, generated with numpy
            var expected = new double6x6(
                7.778282200e+00f, -2.051907679e+00f, 5.011637253e-01f, -8.983661390e+00f, 1.018222828e+00f, -4.284644771e-01f,
                -2.051907679e+00f, 7.990365010e+00f, -1.079776244e+00f, 3.846507862e+00f, -6.109128956e+00f, 1.227514845e+00f,
                5.011637253e-01f, -1.079776244e+00f, 4.149716076e+00f, -8.803473339e-01f, 1.831712508e+00f, -3.741445834e+00f,
                -8.983661390e+00f, 3.846507862e+00f, -8.803473339e-01f, 2.189932246e+01f, -3.410780394e+00f, 9.670872095e-01f,
                1.018222828e+00f, -6.109128956e+00f, 1.831712508e+00f, -3.410780394e+00f, 1.440566631e+01f, -3.191625268e+00f,
                -4.284644771e-01f, 1.227514845e+00f, -3.741445834e+00f, 9.670872095e-01f, -3.191625268e+00f, 1.071807755e+01f
            );

            var actual = inverse(a);

            CloseToMatrix(expected, actual, "inverse");
        }

        [Test]
        public void FuzzSelfConsistency()
        {
            for (var i = 0; i < 4096; i++)
                FuzzOne(i);
        }

        private static void FuzzOne(int seed)
        {
            var rng = new Random(unchecked(seed * 1362234));

            var input = RandomInvertible6x6(rng);
            var invert = inverse(input);

            var product = matmul(input, invert);

            CloseToMatrix(double6x6.identity, product, $"mat * inv(mat) == ID. Seed:{seed}", tolerance:1E-10);
        }

        [Test]
        public void InvertZero()
        {
            var input = double6x6.zero;
            var invert = inverse(input);

            CloseToMatrix(double6x6.zero, invert);
        }
    }
}
