using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 6 cols, 3 rows
    /// </summary>
    public struct double3x6
        : IEquatable<double3x6>
    {
        public double3 c0;
        public double3 c1;
        public double3 c2;
        public double3 c3;
        public double3 c4;
        public double3 c5;

        /// <summary>
        ///   <para>double3x6 zero value.</para>
        /// </summary>
        public static readonly double3x6 zero = default;

        public double3x6(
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
            double m25)
        {
            c0 = new double3(m00, m10, m20);
            c1 = new double3(m01, m11, m21);
            c2 = new double3(m02, m12, m22);
            c3 = new double3(m03, m13, m23);
            c4 = new double3(m04, m14, m24);
            c5 = new double3(m05, m15, m25);
        }

        /// <summary>
        ///   <para>Creates a double3x6 from 6 column vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double3x6 from_cols(in double3 c0, in double3 c1, in double3 c2, in double3 c3, in double3 c4, in double3 c5)
        {
            double3x6 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            m.c4 = c4;
            m.c5 = c5;
            return m;
        }

        /// <summary>
        ///   <para>Creates a double3x6 from 3 row vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 from_rows(in double6 r0, in double6 r1, in double6 r2)
        {
            return from_cols(
                new double3(r0.x, r1.x, r2.x),
                new double3(r0.y, r1.y, r2.y),
                new double3(r0.z, r1.z, r2.z),
                new double3(r0.w, r1.w, r2.w),
                new double3(r0.u, r1.u, r2.u),
                new double3(r0.v, r1.v, r2.v)
            );
        }

        public override string ToString()
        {
            return $"double3x6({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f, {c4.x}f, {c5.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f, {c4.y}f, {c5.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f, {c4.z}f, {c5.z}f)";
        }

        /// <summary>
        ///   <para>True if all 18 elements are finite (not NaN or ±∞).</para>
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
        public bool Equals(double3x6 other)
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
            return obj is double3x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode(), c4.GetHashCode(), c5.GetHashCode());
        }
        #endregion
    }
}
