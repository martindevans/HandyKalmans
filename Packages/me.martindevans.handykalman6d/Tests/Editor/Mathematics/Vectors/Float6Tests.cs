using System;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;

namespace Tests.Editor.Mathematics.Vectors
{
    [TestFixture]
    public class Float6Tests
    {
        [Test]
        public void Float3PairCtor()
        {
            float6 v = new float6(new float3(1f, 2f, 3f), new float3(4f, 5f, 6f));
            Assert.AreEqual(new float6(1f, 2f, 3f, 4f, 5f, 6f), v);
        }

        [Test]
        public void ScalarCtor()
        {
            float6 v = new float6(2f);
            Assert.AreEqual(new float6(2f, 2f, 2f, 2f, 2f, 2f), v);
        }

        [Test]
        public void OperatorPlus()
        {
            float6 a = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            float6 b = new float6(10f, 20f, 30f, 40f, 50f, 60f);
            Assert.AreEqual(new float6(11f, 22f, 33f, 44f, 55f, 66f), a + b);
        }

        [Test]
        public void OperatorMinus()
        {
            float6 a = new float6(11f, 22f, 33f, 44f, 55f, 66f);
            float6 b = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new float6(10f, 20f, 30f, 40f, 50f, 60f), a - b);
        }

        [Test]
        public void MulByScalar()
        {
            float6 a = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new float6(2f, 4f, 6f, 8f, 10f, 12f), a * 2f);
        }

        [Test]
        public void ScalarMulByVector()
        {
            float6 a = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(new float6(2f, 4f, 6f, 8f, 10f, 12f), 2f * a);
        }

        [Test]
        public void OperatorMul()
        {
            float6 a = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            float6 b = new float6(2f, 3f, 4f, 5f, 6f, 7f);
            Assert.AreEqual(new float6(2f, 6f, 12f, 20f, 30f, 42f), a * b);
        }

        [Test]
        public void IndexerGet()
        {
            float6 v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            for (int i = 0; i < 6; i++)
                Assert.AreEqual(i + 1f, v[i]);
        }

        [Test]
        public void IndexerSet()
        {
            float6 v = default;
            v[0] = 1f;
            v[1] = 2f;
            v[2] = 3f;
            v[3] = 4f;
            v[4] = 5f;
            v[5] = 6f;
            Assert.AreEqual(new float6(1f, 2f, 3f, 4f, 5f, 6f), v);
        }

        [Test]
        public void IndexerGetOutOfRangeThrows()
        {
            float6 v = default;
            Assert.Throws<ArgumentException>(() => { var _ = v[6]; });
        }

        [Test]
        public void IndexerSetOutOfRangeThrows()
        {
            float6 v = default;
            Assert.Throws<ArgumentException>(() => { v[6] = 1f; });
        }

        [Test]
        public void Equality()
        {
            MatrixTestHelpers.AutoTestEquality(
                new float6(1f, 2f, 3f, 4f, 5f, 6f),
                new float6(6f, 5f, 4f, 3f, 2f, 1f)
            );
        }

        [Test]
        public void ToStringTest()
        {
            float6 v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual("float6(1f, 2f, 3f, 4f, 5f, 6f)", v.ToString());
        }

        [Test]
        public void IsFiniteTrueWhenAllFinite()
        {
            Assert.IsTrue(new float6(1f, 2f, 3f, 4f, 5f, 6f).IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenNaN()
        {
            float6 v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NaN;
            Assert.IsFalse(v.IsFinite());

            v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.NaN;
            Assert.IsFalse(v.IsFinite());
        }

        [Test]
        public void IsFiniteFalseWhenInfinite()
        {
            float6 v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.PositiveInfinity;
            Assert.IsFalse(v.IsFinite());

            v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NegativeInfinity;
            Assert.IsFalse(v.IsFinite());
        }
    }
}
