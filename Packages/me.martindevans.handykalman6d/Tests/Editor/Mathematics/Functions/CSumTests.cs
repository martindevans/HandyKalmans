using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;

namespace Tests.Editor.Mathematics.Functions
{
    public class CSumTests
    {
        [Test]
        public void Csumdouble6()
        {
            Assert.AreEqual(21f, csum(new double6(1f, 2f, 3f, 4f, 5f, 6f)));
        }

        [Test]
        public void Csumdouble6MixedSigns()
        {
            Assert.AreEqual(-3f, csum(new double6(1f, -2f, 3f, -4f, 5f, -6f)));
        }
    }
}
