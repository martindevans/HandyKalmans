using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 3 cols, 1 row
    /// </summary>
    public struct double1x3
        : IEquatable<double1x3>
    {
        public double3 r0;

        /// <summary>
        ///   <para>double1x3 zero value.</para>
        /// </summary>
        public static readonly double1x3 zero = default;

        public double1x3(double m00, double m01, double m02)
        {
            r0 = new double3(m00, m01, m02);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double1x3 from_rows(in double3 r0)
        {
            double1x3 a = default;
            a.r0 = r0;
            return a;
        }

        public override string ToString()
        {
            return $"double1x3({r0.x}f, {r0.y}f, {r0.z}f)";
        }

        /// <summary>
        ///   <para>True if all three elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return math.all(math.isfinite(r0));
        }

        #region equality
        public bool Equals(double1x3 other)
        {
            return r0.Equals(other.r0);
        }

        public override bool Equals(object obj)
        {
            return obj is double1x3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return r0.GetHashCode();
        }
        #endregion
    }
}
