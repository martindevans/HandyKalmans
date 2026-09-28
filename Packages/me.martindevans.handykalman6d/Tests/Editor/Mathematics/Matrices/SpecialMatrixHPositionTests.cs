using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Matrices
{
    [TestFixture]
    public class SpecialMatrixHPositionTests
    {
        static readonly SpecialMatrixHPosition H = default;
        static readonly SpecialMatrixHTranspose HT = default;

        static double6x1 Vec6()
        {
            return from_cols(new double6(1f, 2f, 3f, 4f, 5f, 6f));
        }

        static double6x6 Mat6x6()
        {
            return new double6x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f,
                19f, 20f, 21f, 22f, 23f, 24f,
                25f, 26f, 27f, 28f, 29f, 30f,
                31f, 32f, 33f, 34f, 35f, 36f
            );
        }

        static double3x6 Mat3x6()
        {
            return new double3x6(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f
            );
        }

        static double6x3 Mat6x3()
        {
            return new double6x3(
                1f, 2f, 3f, 4f, 5f, 6f,
                7f, 8f, 9f, 10f, 11f, 12f,
                13f, 14f, 15f, 16f, 17f, 18f
            );
        }

        [Test]
        public void Matmul_H_Vec6()
        {
            double3x1 special = matmul(H, Vec6());
            double3x1 normal = matmul((double3x6)H, Vec6());
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_H_Mat6x6()
        {
            double3x6 special = matmul(H, Mat6x6());
            double3x6 normal = matmul((double3x6)H, Mat6x6());
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_H_Mat6x3()
        {
            double3x3 special = matmul(H, Mat6x3());
            double3x3 normal = matmul((double3x6)H, Mat6x3());
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_Mat6x6_HT()
        {
            double6x3 special = matmul(Mat6x6(), HT);
            double6x3 normal = matmul(Mat6x6(), (double6x3)HT);
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_Mat3x6_HT()
        {
            double3x3 special = matmul(Mat3x6(), HT);
            double3x3 normal = matmul(Mat3x6(), (double6x3)HT);
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Matmul_Mat6x3_H()
        {
            double6x6 special = matmul(Mat6x3(), H);
            double6x6 normal = matmul(Mat6x3(), (double3x6)H);
            Assert.AreEqual(normal, special);
        }

        [Test]
        public void Transpose_H()
        {
            SpecialMatrixHTranspose special = transpose(H);
            double6x3 normal = transpose((double3x6)H);
            Assert.AreEqual(normal, (double6x3)special);
        }

        [Test]
        public void Transpose_HT()
        {
            SpecialMatrixHPosition special = transpose(HT);
            double3x6 normal = transpose((double6x3)HT);
            Assert.AreEqual(normal, (double3x6)special);
        }
    }
}
