using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class MatmulTests
    {
        [Test]
        public void MatMuldouble1x6double6x1()
        {
            var a = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            var b = from_cols(new double6(2f, 4f, 6f, 8f, 10f, 12f));
            Assert.AreEqual(182f, matmul(a, b));
        }

        [Test]
        public void MatMuldouble1x6double6x6()
        {
            var a = new double1x6(1f, 2f, 3f, 4f, 5f, 6f);
            var b = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                0f, 1f, 2f, 3f, 4f, 5f,
                0f, 0f, 1f, 2f, 3f, 4f,
                0f, 0f, 0f, 1f, 2f, 3f,
                0f, 0f, 0f, 0f, 1f, 2f,
                0f, 0f, 0f, 0f, 0f, 1f
            );
            var expected = new double1x6(1f, 4f, 10f, 20f, 35f, 56f);
            Assert.AreEqual(expected, matmul(a, b));
        }

        [Test]
        public void MatMuldouble6x1double1x6()
        {
            var x = from_cols(new double6(1f, 2f, 3f, 4f, 5f, 6f));
            var y = new double1x6(10f, 20f, 30f, 40f, 50f, 60f);
            var expected = new double6x6(
                10f, 20f, 30f, 40f, 50f, 60f,
                20f, 40f, 60f, 80f, 100f, 120f,
                30f, 60f, 90f, 120f, 150f, 180f,
                40f, 80f, 120f, 160f, 200f, 240f,
                50f, 100f, 150f, 200f, 250f, 300f,
                60f, 120f, 180f, 240f, 300f, 360f
            );
            Assert.AreEqual(expected, matmul(x, y));
        }

        [Test]
        public void MatMuldouble6x6double6x4()
        {
            var a = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            var b = new double6x4(
                1f, 2f, 3f, 4f,
                5f, 6f, 7f, 8f,
                9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f,
                17f, 18f, 19f, 20f,
                21f, 22f, 23f, 24f
            );
            var expected = new double6x4(
                301f, 322f, 343f, 364f,
                697f, 754f, 811f, 868f,
                1093f, 1186f, 1279f, 1372f,
                1489f, 1618f, 1747f, 1876f,
                1885f, 2050f, 2215f, 2380f,
                2281f, 2482f, 2683f, 2884f
            );
            Assert.AreEqual(expected, matmul(a, b));
        }
    }
}
