using HandyKalman6D.Mathematics.Kalman;
using NUnit.Framework;

namespace Tests.Editor.Mathematics.Kalman
{
    public class InformationMatrixTests
    {
        [Test]
        public void CheckToString()
        {
            var info = new InformationMatrix(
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
                info.Value.ToString(),
                info.ToString()
            );
        }
    }
}
