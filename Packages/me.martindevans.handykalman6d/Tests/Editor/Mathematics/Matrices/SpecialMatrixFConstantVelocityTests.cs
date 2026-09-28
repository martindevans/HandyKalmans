using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class SpecialMatrixFConstantVelocityTests
    {
        const double Dt = 0.25;

        static SpecialMatrixFConstantVelocity F()
        {
            return new SpecialMatrixFConstantVelocity(Dt);
        }

        static SpecialMatrixFConstantVelocityTranspose FT()
        {
            return new SpecialMatrixFConstantVelocityTranspose(Dt);
        }

        static double6x6 ExpectedF()
        {
            return double6x6.from_cols(
                new double6(1, 0, 0, 0, 0, 0),
                new double6(0, 1, 0, 0, 0, 0),
                new double6(0, 0, 1, 0, 0, 0),
                new double6(Dt, 0, 0, 1, 0, 0),
                new double6(0, Dt, 0, 0, 1, 0),
                new double6(0, 0, Dt, 0, 0, 1)
            );
        }

        [Test]
        public void Convert_F()
        {
            var actual = (double6x6)F();
            MatrixTestHelpers.CloseToMatrix(ExpectedF(), actual, "F");
        }

        [Test]
        public void Transpose_F()
        {
            var expected = transpose(ExpectedF());
            var actual = (double6x6)FT();
            MatrixTestHelpers.CloseToMatrix(expected, actual, "F^T == transpose(F)");
        }
    }
}
