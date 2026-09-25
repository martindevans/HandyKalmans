using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class SymmetrizeTests
    {
        [Test]
        public void SymmetrizeGeneral()
        {
            var m = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            var expected = new double6x6(
                1f, 4.5f, 8f, 11.5f, 15f, 18.5f,
                4.5f, 8f, 11.5f, 15f, 18.5f, 22f,
                8f, 11.5f, 15f, 18.5f, 22f, 25.5f,
                11.5f, 15f, 18.5f, 22f, 25.5f, 29f,
                15f, 18.5f, 22f, 25.5f, 29f, 32.5f,
                18.5f, 22f, 25.5f, 29f, 32.5f, 36f
            );
            Assert.AreEqual(expected, (double6x6)symmetrize(m));
        }

        [Test]
        public void SymmetrizeSymmetricUnchanged()
        {
            var m = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                2f, 8f, 9f, 10f, 11f, 12f,
                3f, 9f, 15f, 16f, 17f, 18f,
                4f, 10f, 16f, 22f, 23f, 24f,
                5f, 11f, 17f, 23f, 29f, 30f,
                6f, 12f, 18f, 24f, 30f, 36f
            );
            Assert.AreEqual(m, (double6x6)symmetrize(m));
        }
    }
}
