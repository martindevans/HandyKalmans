using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class DoubleSymmetric3x3Tests
    {
        static doubleSymmetric3x3 MakeA()
        {
            return new doubleSymmetric3x3(
                1f,
                2f, 3f,
                4f, 5f, 6f
            );
        }

        static doubleSymmetric3x3 MakeB()
        {
            return new doubleSymmetric3x3(
                6f,
                5f, 4f,
                3f, 2f, 1f
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "doubleSymmetric3x3(1f,  2f, 3f,  4f, 5f, 6f)",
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
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                MakeB()
            );
        }

        [Test]
        public void Identity()
        {
            Assert.AreEqual(
                double3x3.identity,
                (double3x3)doubleSymmetric3x3.identity
            );
        }

        [Test]
        public void Zero()
        {
            Assert.AreEqual(
                double3x3.zero,
                (double3x3)doubleSymmetric3x3.zero
            );
        }

        [Test]
        public void Add()
        {
            var a = MakeA();
            var b = MakeB();

            MatrixTestHelpers.CloseToMatrix(
                (double3x3)a + (double3x3)b,
                (double3x3)(a + b),
                "Add"
            );
        }

        [Test]
        public void ScalarMultiply()
        {
            var a = MakeA();
            const double s = 2.5;

            MatrixTestHelpers.CloseToMatrix(
                (double3x3)a * s,
                (double3x3)(a * s),
                "a * s"
            );

            MatrixTestHelpers.CloseToMatrix(
                s * (double3x3)a,
                (double3x3)(s * a),
                "s * a"
            );
        }
    }
}
