using NUnit.Framework;
using Unity.Mathematics;
using Mathematics.Matrices;
using Mathematics.Vectors;

namespace Tests
{
    [TestFixture]
    public class SpecialMatrixHTests
    {
        static readonly SpecialMatrixH H = default;
        static readonly SpecialMatrixHTranspose HT = default;

        static float6x1 Vec6()
        {
            return MatrixFuncs.from_cols(new float6(1f, 2f, 3f, 4f, 5f, 6f));
        }

        static float6x6 Mat6x6()
        {
            return new float6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
        }

        static float3x6 Mat3x6()
        {
            return new float3x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f
            );
        }

        static float6x3 Mat6x3()
        {
            return new float6x3(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f
            );
        }

        [Test]
        public void Matmul_H_Vec6()
        {
            float3x1 special = MatrixFuncs.matmul(H, Vec6());
            float3x1 normal = MatrixFuncs.matmul((float3x6)H, Vec6());
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_H_Mat6x6()
        {
            float3x6 special = MatrixFuncs.matmul(H, Mat6x6());
            float3x6 normal = MatrixFuncs.matmul((float3x6)H, Mat6x6());
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_H_Mat6x3()
        {
            float3x3 special = MatrixFuncs.matmul(H, Mat6x3());
            float3x3 normal = MatrixFuncs.matmul((float3x6)H, Mat6x3());
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_Mat6x6_HT()
        {
            float6x3 special = MatrixFuncs.matmul(Mat6x6(), HT);
            float6x3 normal = MatrixFuncs.matmul(Mat6x6(), (float6x3)HT);
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_Mat3x6_HT()
        {
            float3x3 special = MatrixFuncs.matmul(Mat3x6(), HT);
            float3x3 normal = MatrixFuncs.matmul(Mat3x6(), (float6x3)HT);
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_Mat6x3_H()
        {
            float6x6 special = MatrixFuncs.matmul(Mat6x3(), H);
            float6x6 normal = MatrixFuncs.matmul(Mat6x3(), (float3x6)H);
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Transpose_H()
        {
            SpecialMatrixHTranspose special = MatrixFuncs.transpose(H);
            float6x3 normal = MatrixFuncs.transpose((float3x6)H);
            Assert.AreEqual(normal, (float6x3)special);
        }

        [Test]
        public void Transpose_HT()
        {
            SpecialMatrixH special = MatrixFuncs.transpose(HT);
            float3x6 normal = MatrixFuncs.transpose((float6x3)HT);
            Assert.AreEqual(normal, (float3x6)special);
        }
    }
}
