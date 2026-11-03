using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class TraceTests
    {
        [Test]
        public void TraceDiag6x6()
        {
            var m = make_diag(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(21f, trace(m));
        }

        [Test]
        public void TraceIdentityIs6()
        {
            Assert.AreEqual(6f, trace(double6x6.identity));
        }

        [Test]
        public void TraceZeroIs0()
        {
            Assert.AreEqual(0f, trace(double6x6.zero));
        }

        [Test]
        public void TraceGeneral6x6()
        {
            var m = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.AreEqual(111f, trace(m));
        }

        [Test]
        public void TraceIgnoresOffDiagonal()
        {
            var offDiag = new double6x6(
                0f, 7f, 7f, 7f, 7f, 7f,
                7f, 0f, 7f, 7f, 7f, 7f,
                7f, 7f, 0f, 7f, 7f, 7f,
                7f, 7f, 7f, 0f, 7f, 7f,
                7f, 7f, 7f, 7f, 0f, 7f,
                7f, 7f, 7f, 7f, 7f, 0f
            );
            var m = make_diag(1f, 2f, 3f, 4f, 5f, 6f) + offDiag;
            Assert.AreEqual(21f, trace(m));
        }

        [Test]
        public void TraceInvariantUnderTranspose()
        {
            var m = new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.AreEqual(trace(m), trace(transpose(m)));
        }

        [Test]
        public void TraceSymmetric3x3()
        {
            var m = new doubleSymmetric3x3(
                1f,
                2f, 8f,
                3f, 10f, 18f
            );
            Assert.AreEqual(27f, trace(m));
        }

        [Test]
        public void TraceDiag2x2()
        {
            var m = new double2x2(
                new double2(1f, 0f),
                new double2(0f, 2f)
            );
            Assert.AreEqual(3f, trace(m));
        }

        [Test]
        public void TraceIdentityIs2()
        {
            Assert.AreEqual(2f, trace(double2x2.identity));
        }

        [Test]
        public void TraceGeneral2x2()
        {
            var m = new double2x2(
                new double2(1f, 3f),
                new double2(2f, 4f)
            );
            Assert.AreEqual(5f, trace(m));
        }

        [Test]
        public void TraceIgnoresOffDiagonal2x2()
        {
            var offDiag = new double2x2(
                new double2(0f, 7f),
                new double2(7f, 0f)
            );
            var m = new double2x2(
                new double2(1f, 0f),
                new double2(0f, 2f)
            ) + offDiag;
            Assert.AreEqual(3f, trace(m));
        }
    }
}
