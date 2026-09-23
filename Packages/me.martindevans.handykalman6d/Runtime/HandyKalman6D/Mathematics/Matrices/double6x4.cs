using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 4 cols, 6 rows
    /// </summary>
    public struct double6x4
        : IEquatable<double6x4>
    {
        public double6 c0;
        public double6 c1;
        public double6 c2;
        public double6 c3;

        /// <summary>
        ///   <para>double6x4 zero value.</para>
        /// </summary>
        public static readonly double6x4 zero = default;

        public double6x4(
            double m00,
            double m01,
            double m02,
            double m03,
            double m10,
            double m11,
            double m12,
            double m13,
            double m20,
            double m21,
            double m22,
            double m23,
            double m30,
            double m31,
            double m32,
            double m33,
            double m40,
            double m41,
            double m42,
            double m43,
            double m50,
            double m51,
            double m52,
            double m53)
        {
            c0 = new double6(m00, m10, m20, m30, m40, m50);
            c1 = new double6(m01, m11, m21, m31, m41, m51);
            c2 = new double6(m02, m12, m22, m32, m42, m52);
            c3 = new double6(m03, m13, m23, m33, m43, m53);
        }

        /// <summary>
        ///   <para>Creates a double6x4 from 4 column vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6x4 from_cols(double6 c0, double6 c1, double6 c2, double6 c3)
        {
            double6x4 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            return m;
        }

        /// <summary>
        ///   <para>Creates a double6x4 from 4 row vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6x4 from_rows(double4 r0, double4 r1, double4 r2, double4 r3, double4 r4, double4 r5)
        {
            return from_cols(
                new double6(r0.x, r1.x, r2.x, r3.x, r4.x, r5.x),
                new double6(r0.y, r1.y, r2.y, r3.y, r4.y, r5.y),
                new double6(r0.z, r1.z, r2.z, r3.z, r4.z, r5.z),
                new double6(r0.w, r1.w, r2.w, r3.w, r4.w, r5.w)
            );
        }

        public override string ToString()
        {
            return $"double6x4({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f,  {c0.w}f, {c1.w}f, {c2.w}f, {c3.w}f,  {c0.u}f, {c1.u}f, {c2.u}f, {c3.u}f,  {c0.v}f, {c1.v}f, {c2.v}f, {c3.v}f)";
        }

        /// <summary>
        ///   <para>True if all 24 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return c0.IsFinite()
                && c1.IsFinite()
                && c2.IsFinite()
                && c3.IsFinite();
        }

        #region equality
        public bool Equals(double6x4 other)
        {
            return c0.Equals(other.c0)
                && c1.Equals(other.c1)
                && c2.Equals(other.c2)
                && c3.Equals(other.c3);
        }

        public override bool Equals(object obj)
        {
            return obj is double6x4 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode());
        }
        #endregion
    }
}
