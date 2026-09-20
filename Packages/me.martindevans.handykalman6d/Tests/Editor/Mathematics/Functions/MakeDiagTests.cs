using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class MakeDiagTests
    {
        [Test]
        public void MakeDiag3x3()
        {
            var m = make_diag(1f, 2f, 3f);
            var expected = new float3x3(
                new float3(1f, 0f, 0f),
                new float3(0f, 2f, 0f),
                new float3(0f, 0f, 3f)
            );
            Assert.AreEqual(expected, m);
        }

        [Test]
        public void MakeDiag4x4()
        {
            var m = make_diag(1f, 2f, 3f, 4f);
            var expected = new float4x4(
                new float4(1f, 0f, 0f, 0f),
                new float4(0f, 2f, 0f, 0f),
                new float4(0f, 0f, 3f, 0f),
                new float4(0f, 0f, 0f, 4f)
            );
            Assert.AreEqual(expected, m);
        }

        [Test]
        public void MakeDiag6x6()
        {
            var m = make_diag(1f, 2f, 3f, 4f, 5f, 6f);
            var expected = float6x6.from_cols(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 2f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 3f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, 4f, 0f, 0f),
                new float6(0f, 0f, 0f, 0f, 5f, 0f),
                new float6(0f, 0f, 0f, 0f, 0f, 6f)
            );
            Assert.AreEqual(expected, m);
        }
    }
}
