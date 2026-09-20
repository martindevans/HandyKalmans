using HandyKalman6D.Mathematics.Matrices;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class NormTests
    {
        [Test]
        public void FrobeniusNormDiag()
        {
            var m = make_diag(1f, 2f, 3f, 4f, 5f, 6f);
            Assert.AreEqual(9.5393920f, frobenius_norm(m), 1e-5f);
        }

        [Test]
        public void FrobeniusNormIdentity()
        {
            Assert.AreEqual(2.4494897f, frobenius_norm(double6x6.identity), 1e-5f);
        }

        [Test]
        public void FrobeniusNormZeroIsZero()
        {
            Assert.AreEqual(0f, frobenius_norm(double6x6.zero));
        }
    }
}
