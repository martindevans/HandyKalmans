using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class DoubleDiagonal3x3Tests
    {
        static doubleDiagonal3x3 MakeA()
        {
            return new doubleDiagonal3x3(1f, 2f, 3f);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new doubleDiagonal3x3(3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "doubleDiagonal3x3(1f, 2f, 3f)",
                MakeA().ToString()
            );
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(MakeA().IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            doubleDiagonal3x3 m = MakeA();
            m.d00 = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.d22 = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            doubleDiagonal3x3 m = MakeA();
            m.d22 = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.d00 = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
