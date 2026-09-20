using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class Float1x3Tests
    {
        [Test]
        public void ColumnCtor()
        {
            float1x3 m = from_rows(new float3(1f, 2f, 3f));
            Assert.AreEqual(new float3(1f, 2f, 3f), m.r0);
        }

        [Test]
        public void ElementCtor()
        {
            float1x3 m = new float1x3(1f, 2f, 3f);
            Assert.AreEqual(new float3(1f, 2f, 3f), m.r0);
        }

        [Test]
        public void ZeroIsAllZeros()
        {
            Assert.AreEqual(float3.zero, float1x3.zero.r0);
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new float1x3(1f, 2f, 3f),
                new float1x3(3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            float1x3 m = new float1x3(1f, 2f, 3f);
            Assert.AreEqual("float1x3(1f, 2f, 3f)", m.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new float1x3(1f, 2f, 3f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            float1x3 m = new float1x3(1f, 2f, 3f);
            m.r0.x = float.NaN;
            Assert.IsFalse(m.IsFinite());

            m = new float1x3(1f, 2f, 3f);
            m.r0.z = float.NaN;
            Assert.IsFalse(m.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float1x3 m = new float1x3(1f, 2f, 3f);
            m.r0.z = float.PositiveInfinity;
            Assert.IsFalse(m.IsFinite());

            m = new float1x3(1f, 2f, 3f);
            m.r0.x = float.NegativeInfinity;
            Assert.IsFalse(m.IsFinite());
        }
    }
}
