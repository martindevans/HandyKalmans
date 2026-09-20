using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Float3x1Tests
    {
        [Test]
        public void ElementCtor()
        {
            float3x1 m = new float3x1(1f, 2f, 3f);
            Assert.AreEqual(new float3(1f, 2f, 3f), m.c0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(new float3(0f, 0f, 0f), float3x1.zero.c0);
        }

        [Test]
        public void FromCols()
        {
            float3x1 m = from_cols(new float3(1f, 2f, 3f));
            Assert.AreEqual(new float3(1f, 2f, 3f), m.c0);
        }

        [Test]
        public void OperatorMinus()
        {
            float3x1 a = new float3x1(new float3(11f, 22f, 33f));
            float3x1 b = new float3x1(new float3(1f, 2f, 3f));
            Assert.AreEqual(new float3(10f, 20f, 30f), (a - b).c0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new float3x1(1f, 2f, 3f),
                new float3x1(3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            float3x1 m = new float3x1(1f, 2f, 3f);
            Assert.AreEqual("float3x1(1f,  2f,  3f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new float3x1(1f, 2f, 3f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            float3x1 m = new float3x1(1f, 2f, 3f);
            m.c0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new float3x1(1f, 2f, 3f);
            m.c0.z = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float3x1 m = new float3x1(1f, 2f, 3f);
            m.c0.z = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new float3x1(1f, 2f, 3f);
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
