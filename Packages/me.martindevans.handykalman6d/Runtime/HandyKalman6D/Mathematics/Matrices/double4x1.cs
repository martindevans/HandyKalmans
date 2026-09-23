using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 1 col, 4 rows
    /// </summary>
    public struct double4x1
        : IEquatable<double4x1>
    {
        public double4 c0;

        /// <summary>
        ///   <para>double4x1 zero value.</para>
        /// </summary>
        public static readonly double4x1 zero = default;

        public double4x1(double m00, double m10, double m20, double m30)
        {
            c0 = new double4(m00, m10, m20, m30);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double4x1 from_cols(in double4 c0)
        {
            double4x1 a = default;
            a.c0 = c0;
            return a;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x1 operator -(in double4x1 a, in double4x1 b)
        {
            return from_cols(a.c0 - b.c0);
        }

        public override string ToString()
        {
            return $"double4x1({c0.x}f,  {c0.y}f,  {c0.z}f,  {c0.w}f)";
        }

        /// <summary>
        ///   <para>True if all four elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return math.all(math.isfinite(c0));
        }

        #region equality
        public bool Equals(double4x1 other)
        {
            return c0.Equals(other.c0);
        }

        public override bool Equals(object obj)
        {
            return obj is double4x1 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return c0.GetHashCode();
        }
        #endregion
    }
}
