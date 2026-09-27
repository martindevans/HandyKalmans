using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class DoubleSymmetric6x6Tests
    {
        static doubleSymmetric6x6 MakeA()
        {
            return new doubleSymmetric6x6(
                1f,
                2f, 3f,
                4f, 5f, 6f,
                7f, 8f, 9f, 10f,
                11f, 12f, 13f, 14f, 15f,
                16f, 17f, 18f, 19f, 20f, 21f
            );
        }

        static doubleSymmetric6x6 MakeB()
        {
            return new doubleSymmetric6x6(
                21f,
                20f, 19f,
                18f, 17f, 16f,
                15f, 14f, 13f, 12f,
                11f, 10f, 9f, 8f, 7f,
                6f, 5f, 4f, 3f, 2f, 1f
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "doubleSymmetric6x6(1f,  2f, 3f,  4f, 5f, 6f,  7f, 8f, 9f, 10f,  11f, 12f, 13f, 14f, 15f,  16f, 17f, 18f, 19f, 20f, 21f)",
                MakeA().ToString()
            );
        }

        [Test]
        public void GetHashCodeTest()
        {
            var a = MakeA();
            var aCopy = MakeA();
            var b = MakeB();

            Assert.AreEqual(a.GetHashCode(), a.GetHashCode());
            Assert.AreEqual(a.GetHashCode(), aCopy.GetHashCode());
            Assert.AreNotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Test]
        public void Identity()
        {
            Assert.AreEqual(
                double6x6.identity,
                (double6x6)doubleSymmetric6x6.identity
            );
        }

        [Test]
        public void Zero()
        {
            Assert.AreEqual(
                double6x6.zero,
                (double6x6)doubleSymmetric6x6.zero
            );
        }
    }
}
