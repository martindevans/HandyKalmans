using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 1 col, 3 rows
    /// </summary>
    public struct double3x1
        : IEquatable<double3x1>
    {
        public double3 c0;

        /// <summary>
        ///   <para>double3x1 zero value.</para>
        /// </summary>
        public static readonly double3x1 zero = default;

        public double3x1(double3 c0)
        {
            this.c0 = c0;
        }

        public double3x1(double m00, double m10, double m20)
        {
            c0 = new double3(m00, m10, m20);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double3x1 from_cols(in double3 c0)
        {
            double3x1 a = default;
            a.c0 = c0;
            return a;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 operator -(in double3x1 a, in double3x1 b)
        {
            return from_cols(
                a.c0 - b.c0
            );
        }

        public override string ToString()
        {
            return $"double3x1({c0.x}f,  {c0.y}f,  {c0.z}f)";
        }

        /// <summary>
        ///   <para>True if all three elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return math.all(math.isfinite(c0));
        }

        #region equality
        public bool Equals(double3x1 other)
        {
            return c0.Equals(other.c0);
        }

        public override bool Equals(object obj)
        {
            return obj is double3x1 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return c0.GetHashCode();
        }
        #endregion
    }
}
