using System;
using NUnit.Framework;

namespace Tests
{
    public static class MatrixTestHelpers
    {
        public static void AutoTestEquality<T>(T a, T b)
            where T : IEquatable<T>
        {
            // ReSharper disable EqualExpressionComparison
            Assert.IsTrue(a.Equals(a));
            Assert.IsTrue(b.Equals(b));
            // ReSharper restore EqualExpressionComparison

            Assert.IsTrue(a.Equals((object)a));
            Assert.IsTrue(b.Equals((object)b));

            Assert.IsFalse(a.Equals(b));
            Assert.IsFalse(b.Equals(a));

            Assert.AreEqual(a.GetHashCode(), a.GetHashCode());
            Assert.AreEqual(b.GetHashCode(), b.GetHashCode());
            Assert.AreNotEqual(a.GetHashCode(), b.GetHashCode());
        }
    }
}
