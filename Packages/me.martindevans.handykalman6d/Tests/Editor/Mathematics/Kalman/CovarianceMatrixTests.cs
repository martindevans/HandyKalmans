using HandyKalman6D.Mathematics.Kalman;
using NUnit.Framework;
using Unity.Mathematics;

namespace Tests.Editor.Mathematics.Kalman
{
    public class CovarianceMatrixTests
    {
        [Test]
        public void PositionCovarianceSubMatrix()
        {
            var cov = new CovarianceMatrix(
                new HandyKalman6D.Mathematics.Matrices.doubleSymmetric6x6(
                    1,
                    2,  3,
                    4,  5,  6,
                    7,  8,  9,  10,
                    11, 12, 13, 14, 15,
                    16, 17, 18, 19, 20, 21
                )
            );

            var pos_cov = cov.PositionVariance;
            Assert.AreEqual(1, pos_cov.x);
            Assert.AreEqual(3, pos_cov.y);
            Assert.AreEqual(6, pos_cov.z);

            var pos_mat = cov.PositionCovariance;

            var expected = new double3x3(
                1, 2, 4,
                2, 3, 5,
                4, 5, 6
            );
            Assert.AreEqual(expected, (double3x3)pos_mat);
        }

        [Test]
        public void CheckToString()
        {
            var cov = new CovarianceMatrix(
                new HandyKalman6D.Mathematics.Matrices.doubleSymmetric6x6(
                    1,
                    2, 3,
                    4, 5, 6,
                    7, 8, 9, 10,
                    11, 12, 13, 14, 15,
                    16, 17, 18, 19, 20, 21
                )
            );

            Assert.AreEqual(
                cov.Value.ToString(),
                cov.ToString()
            );
        }
    }
}
