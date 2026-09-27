using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class MakeDiagTests
    {
        [Test]
        public void MakeDiag3x3()
        {
            var m = make_diag(1f, 2f, 3f);
            var expected = new double3x3(
                new double3(1f, 0f, 0f),
                new double3(0f, 2f, 0f),
                new double3(0f, 0f, 3f)
            );
            Assert.AreEqual(expected, (double3x3)m);
        }

        [Test]
        public void MakeDiag4x4()
        {
            var m = make_diag(1f, 2f, 3f, 4f);
            var expected = new double4x4(
                new double4(1f, 0f, 0f, 0f),
                new double4(0f, 2f, 0f, 0f),
                new double4(0f, 0f, 3f, 0f),
                new double4(0f, 0f, 0f, 4f)
            );
            Assert.AreEqual(expected, m);
        }

        [Test]
        public void MakeDiag6x6()
        {
            var m = (double6x6)make_diag(1f, 2f, 3f, 4f, 5f, 6f);

            var expected = double6x6.from_cols(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 2f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 3f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, 4f, 0f, 0f),
                new double6(0f, 0f, 0f, 0f, 5f, 0f),
                new double6(0f, 0f, 0f, 0f, 0f, 6f)
            );
            Assert.AreEqual(expected, m);
        }
    }
}
