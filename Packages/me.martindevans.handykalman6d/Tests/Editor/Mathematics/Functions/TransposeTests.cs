using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class TransposeTests
    {
        [Test]
        public void Transposedouble1x6()
        {
            var a = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(from_cols(new double6(1f, 2f, 3f, 4f, 5f, 6f)), transpose(a));
        }

        [Test]
        public void Transposedouble4x6()
        {
            var a = new double4x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f
            );
            var expected = new double6x4(
                1f, 7f, 13f, 19f,
                2f, 8f, 14f, 20f,
                3f, 9f, 15f, 21f,
                4f, 10f, 16f, 22f,
                5f, 11f, 17f, 23f,
                6f, 12f, 18f, 24f
            );
            Assert.AreEqual(expected, transpose(a));
        }

        [Test]
        public void Transposedouble6x4()
        {
            var a = new double6x4(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f,
                17f, 18f, 19f, 20f,
                21f, 22f, 23f, 24f
            );
            var expected = new double4x6(
                1f, 5f, 9f, 13f, 17f, 21f,
                2f, 6f, 10f, 14f, 18f, 22f,
                3f, 7f, 11f, 15f, 19f, 23f,
                4f, 8f, 12f, 16f, 20f, 24f
            );
            Assert.AreEqual(expected, transpose(a));
        }
    }
}
