using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class DoubleDiagonal6x6Tests
    {
        static doubleDiagonal6x6 MakeA()
        {
            return new doubleDiagonal6x6(1f, 2f, 3f, 4f, 5f, 6f);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                MakeA(),
                new doubleDiagonal6x6(6f, 5f, 4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            Assert.AreEqual(
                "doubleDiagonal6x6(1f, 2f, 3f, 4f, 5f, 6f)",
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
            doubleDiagonal6x6 m = MakeA();
            m.d00 = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.d55 = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            doubleDiagonal6x6 m = MakeA();
            m.d55 = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = MakeA();
            m.d00 = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
