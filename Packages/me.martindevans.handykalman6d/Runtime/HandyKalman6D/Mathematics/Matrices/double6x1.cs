using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 1 col, 6 rows
    /// </summary>
    public struct double6x1
        : IEquatable<double6x1>
    {
        public double6 c0;

        /// <summary>
        ///   <para>double6x1 zero value.</para>
        /// </summary>
        public static readonly double6x1 zero = default;

        public double6x1(double m00, double m10, double m20, double m30, double m40, double m50)
        {
            c0 = new double6(m00, m10, m20, m30, m40, m50);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6x1 from_cols(in double6 c0)
        {
            double6x1 a = default;
            a.c0 = c0;
            return a;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6x1 from_rows(double r0, double r1, double r2, double r3, double r4, double r5)
        {
            double6x1 a = default;
            a.c0 = new double6(r0, r1, r2, r3, r4, r5);
            return a;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 operator -(in double6x1 a)
        {
            return from_cols(
                -a.c0
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 operator +(double6x1 a, double6x1 b)
        {
            return from_cols(a.c0 + b.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 operator -(double6x1 a, double6x1 b)
        {
            return from_cols(a.c0 - b.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 operator *(double6x1 a, double b)
        {
            return from_cols(a.c0 * b);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 operator *(double a, double6x1 b)
        {
            return from_cols(a * b.c0);
        }

        public override string ToString()
        {
            return $"double6x1({c0.x}f,  {c0.y}f,  {c0.z}f,  {c0.w}f,  {c0.u}f,  {c0.v}f)";
        }

        /// <summary>
        ///   <para>True if all six elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return c0.IsFinite();
        }

        #region equality
        public bool Equals(double6x1 other)
        {
            return c0.Equals(other.c0);
        }

        public override bool Equals(object obj)
        {
            return obj is double6x1 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return c0.GetHashCode();
        }
        #endregion
    }
}
