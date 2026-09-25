using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;

namespace Tests.Editor.Mathematics.Vectors
{
    [TestFixture]
    public class double6Tests
    {
        [Test]
        public void double3PairCtor()
        {
            double6 v = new double6(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f));
            Assert.AreEqual(new double6(1f, 2f, 3f, 4f, 5f, 6f), v);
        }

        [Test]
        public void ScalarCtor()
        {
            double6 v = new double6(2f);
            Assert.AreEqual(new double6(2f, 2f, 2f, 2f, 2f, 2f), v);
        }

        [Test]
        public void OperatorPlus()
        {
            double6 a = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            double6 b = new double6(10f, 20f, 30f, 40f, 50f, 60f);
            Assert.AreEqual(new double6(11f, 22f, 33f, 44f, 55f, 66f), a + b);
        }

        [Test]
        public void OperatorMinus()
        {
            double6 a = new double6(11f, 22f, 33f, 44f, 55f, 66f);
            double6 b = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new double6(10f, 20f, 30f, 40f, 50f, 60f), a - b);
        }

        [Test]
        public void MulByScalar()
        {
            double6 a = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new double6(2f, 4f, 6f, 8f, 10f, 12f), a * 2f);
        }

        [Test]
        public void ScalarMulByVector()
        {
            double6 a = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new double6(2f, 4f, 6f, 8f, 10f, 12f), 2f * a);
        }

        [Test]
        public void DivideByScalar()
        {
            double6 a = new double6(2f, 4f, 6f, 8f, 10f, 12f);
            Assert.AreEqual(new double6(1f, 2f, 3f, 4f, 5f, 6f), a / 2f);
        }

        [Test]
        public void OperatorMul()
        {
            double6 a = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            double6 b = new double6(2f, 3f, 4f, 5f, 6f, 7f);
            Assert.AreEqual(new double6(2f, 6f, 12f, 20f, 30f, 42f), a * b);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new double6(1f, 2f, 3f, 4f, 5f, 6f),
                new double6(6f, 5f, 4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            double6 v = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual("double6(1f, 2f, 3f, 4f, 5f, 6f)", v.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new double6(1f, 2f, 3f, 4f, 5f, 6f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            double6 v = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NaN;
            Assert.IsFalse(v.IsFinite());

            v = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.NaN;
            Assert.IsFalse(v.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            double6 v = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.PositiveInfinity;
            Assert.IsFalse(v.IsFinite());

            v = new double6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NegativeInfinity;
            Assert.IsFalse(v.IsFinite());
        }
    }
}
