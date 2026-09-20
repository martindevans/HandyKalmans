using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class IsFiniteTests
    {
        [Test]
        public void IsFiniteFloat6TrueWhenAllFinite()
        {
            Assert.IsTrue(isfinite(new float6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void IsFiniteFloat6FalseWhenNaN()
        {
            var v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NaN;
            Assert.IsFalse(isfinite(v));

            v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.NaN;
            Assert.IsFalse(isfinite(v));
        }

        [Test]
        public void IsFiniteFloat6FalseWhenInfinite()
        {
            var v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.v = float.PositiveInfinity;
            Assert.IsFalse(isfinite(v));

            v = new float6(1f, 2f, 3f, 4f, 5f, 6f);
            v.x = float.NegativeInfinity;
            Assert.IsFalse(isfinite(v));
        }

        [Test]
        public void IsFiniteFloat3x3TrueWhenAllFinite()
        {
            var m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            Assert.IsTrue(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat3x3FalseWhenNaN()
        {
            var m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c0.x = float.NaN;
            Assert.IsFalse(isfinite(m));

            m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c2.z = float.NaN;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat3x3FalseWhenInfinite()
        {
            var m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c2.z = float.PositiveInfinity;
            Assert.IsFalse(isfinite(m));

            m = new float3x3(
                new float3(1f, 2f, 3f),
                new float3(4f, 5f, 6f),
                new float3(7f, 8f, 9f)
            );
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat1x6TrueWhenAllFinite()
        {
            Assert.IsTrue(isfinite(new float1x6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void IsFiniteFloat1x6FalseWhenNaN()
        {
            var m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NaN;
            Assert.IsFalse(isfinite(m));

            m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.NaN;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat1x6FalseWhenInfinite()
        {
            var m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.v = float.PositiveInfinity;
            Assert.IsFalse(isfinite(m));

            m = new float1x6(1f, 2f, 3f, 4f, 5f, 6f);
            m.r0.x = float.NegativeInfinity;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x1TrueWhenAllFinite()
        {
            Assert.IsTrue(isfinite(new float6x1(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void IsFiniteFloat6x1FalseWhenNaN()
        {
            var m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.x = float.NaN;
            Assert.IsFalse(isfinite(m));

            m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.v = float.NaN;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x1FalseWhenInfinite()
        {
            var m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.v = float.PositiveInfinity;
            Assert.IsFalse(isfinite(m));

            m = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x6TrueWhenAllFinite()
        {
            var m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            Assert.IsTrue(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x6FalseWhenNaN()
        {
            var m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c0.x = float.NaN;
            Assert.IsFalse(isfinite(m));

            m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c5.v = float.NaN;
            Assert.IsFalse(isfinite(m));
        }

        [Test]
        public void IsFiniteFloat6x6FalseWhenInfinite()
        {
            var m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c5.v = float.PositiveInfinity;
            Assert.IsFalse(isfinite(m));

            m = new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
            m.c0.x = float.NegativeInfinity;
            Assert.IsFalse(isfinite(m));
        }
    }
}
