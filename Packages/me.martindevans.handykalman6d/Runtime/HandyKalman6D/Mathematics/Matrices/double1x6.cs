using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 6 cols, 1 row
    /// </summary>
    public struct double1x6
        : IEquatable<double1x6>
    {
        public double6 r0;

        /// <summary>
        ///   <para>double1x6 zero value.</para>
        /// </summary>
        public static readonly double1x6 zero = default;

        public double1x6(double m00, double m01, double m02, double m03, double m04, double m05)
        {
            r0 = new double6(m00, m01, m02, m03, m04, m05);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double1x6 from_rows(in double6 r0)
        {
            double1x6 a = default;
            a.r0 = r0;
            return a;
        }

        public override string ToString()
        {
            return $"double1x6({r0.x}f, {r0.y}f, {r0.z}f, {r0.w}f, {r0.u}f, {r0.v}f)";
        }

        /// <summary>
        ///   <para>True if all six elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return r0.IsFinite();
        }

        #region equality
        public bool Equals(double1x6 other)
        {
            return r0.Equals(other.r0);
        }

        public override bool Equals(object obj)
        {
            return obj is double1x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return r0.GetHashCode();
        }
        #endregion
    }
}
