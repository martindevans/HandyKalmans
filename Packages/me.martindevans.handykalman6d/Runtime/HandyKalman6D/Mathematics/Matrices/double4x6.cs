using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 6 cols, 4 rows
    /// </summary>
    public struct double4x6
        : IEquatable<double4x6>
    {
        public double4 c0;
        public double4 c1;
        public double4 c2;
        public double4 c3;
        public double4 c4;
        public double4 c5;

        /// <summary>
        ///   <para>double4x6 zero value.</para>
        /// </summary>
        public static readonly double4x6 zero = default;

        public double4x6(
            double m00,
            double m01,
            double m02,
            double m03,
            double m04,
            double m05,
            double m10,
            double m11,
            double m12,
            double m13,
            double m14,
            double m15,
            double m20,
            double m21,
            double m22,
            double m23,
            double m24,
            double m25,
            double m30,
            double m31,
            double m32,
            double m33,
            double m34,
            double m35)
        {
            c0 = new double4(m00, m10, m20, m30);
            c1 = new double4(m01, m11, m21, m31);
            c2 = new double4(m02, m12, m22, m32);
            c3 = new double4(m03, m13, m23, m33);
            c4 = new double4(m04, m14, m24, m34);
            c5 = new double4(m05, m15, m25, m35);
        }

        /// <summary>
        ///   <para>Creates a double4x6 from 6 column vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double4x6 from_cols(in double4 c0, in double4 c1, in double4 c2, in double4 c3, in double4 c4, in double4 c5)
        {
            double4x6 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            m.c4 = c4;
            m.c5 = c5;
            return m;
        }

        /// <summary>
        ///   <para>Creates a double4x6 from 4 row vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 from_rows(in double6 r0, in double6 r1, in double6 r2, in double6 r3)
        {
            return from_cols(
                new double4(r0.x, r1.x, r2.x, r3.x),
                new double4(r0.y, r1.y, r2.y, r3.y),
                new double4(r0.z, r1.z, r2.z, r3.z),
                new double4(r0.w, r1.w, r2.w, r3.w),
                new double4(r0.u, r1.u, r2.u, r3.u),
                new double4(r0.v, r1.v, r2.v, r3.v)
            );
        }

        public override string ToString()
        {
            return $"double4x6({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f, {c4.x}f, {c5.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f, {c4.y}f, {c5.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f, {c4.z}f, {c5.z}f,  {c0.w}f, {c1.w}f, {c2.w}f, {c3.w}f, {c4.w}f, {c5.w}f)";
        }

        /// <summary>
        ///   <para>True if all 24 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return math.all(math.isfinite(c0))
                && math.all(math.isfinite(c1))
                && math.all(math.isfinite(c2))
                && math.all(math.isfinite(c3))
                && math.all(math.isfinite(c4))
                && math.all(math.isfinite(c5));
        }

        #region equality
        public bool Equals(double4x6 other)
        {
            return c0.Equals(other.c0)
                && c1.Equals(other.c1)
                && c2.Equals(other.c2)
                && c3.Equals(other.c3)
                && c4.Equals(other.c4)
                && c5.Equals(other.c5);
        }

        public override bool Equals(object obj)
        {
            return obj is double4x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode(), c4.GetHashCode(), c5.GetHashCode());
        }
        #endregion
    }
}
