using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Burst.CompilerServices;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 6 cols, 6 rows
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct double6x6
        : IEquatable<double6x6>
    {
        public double6 c0;
        public double6 c1;
        public double6 c2;
        public double6 c3;
        public double6 c4;
        public double6 c5;

        /// <summary>
        ///   <para>double6x6 identity transform.</para>
        /// </summary>
        public static readonly double6x6 identity = new double6x6(
            1f, 0f, 0f, 0f, 0f, 0f,
            0f, 1f, 0f, 0f, 0f, 0f,
            0f, 0f, 1f, 0f, 0f, 0f,
            0f, 0f, 0f, 1f, 0f, 0f,
            0f, 0f, 0f, 0f, 1f, 0f,
            0f, 0f, 0f, 0f, 0f, 1f
        );

        /// <summary>
        ///   <para>double6x6 zero value.</para>
        /// </summary>
        public static readonly double6x6 zero = default;

        public double6x6(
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
            double m35,
            double m40,
            double m41,
            double m42,
            double m43,
            double m44,
            double m45,
            double m50,
            double m51,
            double m52,
            double m53,
            double m54,
            double m55)
        {
            c0 = new double6(m00, m10, m20, m30, m40, m50);
            c1 = new double6(m01, m11, m21, m31, m41, m51);
            c2 = new double6(m02, m12, m22, m32, m42, m52);
            c3 = new double6(m03, m13, m23, m33, m43, m53);
            c4 = new double6(m04, m14, m24, m34, m44, m54);
            c5 = new double6(m05, m15, m25, m35, m45, m55);
        }

        /// <summary>
        ///   <para>Creates a double6x6 from 6 column vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6x6 from_cols(double6 c0, double6 c1, double6 c2, double6 c3, double6 c4, double6 c5)
        {
            double6x6 m;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            m.c4 = c4;
            m.c5 = c5;
            return m;
        }

        /// <summary>
        ///   <para>Creates a double6x6 from 6 row vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 from_rows(double6 r0, double6 r1, double6 r2, double6 r3, double6 r4, double6 r5)
        {
            double6x6 m = default;

            m.c0.xyzw = new(r0.x, r1.x, r2.x, r3.x);
            m.c0.uv = new(r4.x, r5.x);

            m.c1.xyzw = new(r0.y, r1.y, r2.y, r3.y);
            m.c1.uv = new(r4.y, r5.y);

            m.c2.xyzw = new(r0.z, r1.z, r2.z, r3.z);
            m.c2.uv = new(r4.z, r5.z);

            m.c3.xyzw = new(r0.w, r1.w, r2.w, r3.w);
            m.c3.uv = new(r4.w, r5.w);

            m.c4.xyzw = new(r0.u, r1.u, r2.u, r3.u);
            m.c4.uv = new(r4.u, r5.u);

            m.c5.xyzw = new(r0.v, r1.v, r2.v, r3.v);
            m.c5.uv = new(r4.v, r5.v);

            return m;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 operator +(double6x6 a, double6x6 b)
        {
            return from_cols(
                a.c0 + b.c0,
                a.c1 + b.c1,
                a.c2 + b.c2,
                a.c3 + b.c3,
                a.c4 + b.c4,
                a.c5 + b.c5
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 operator -(double6x6 a, double6x6 b)
        {
            return from_cols(
                a.c0 - b.c0,
                a.c1 - b.c1,
                a.c2 - b.c2,
                a.c3 - b.c3,
                a.c4 - b.c4,
                a.c5 - b.c5
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 operator *(double6x6 a, double b)
        {
            return from_cols(
                a.c0 * b,
                a.c1 * b,
                a.c2 * b,
                a.c3 * b,
                a.c4 * b,
                a.c5 * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 operator *(double b, double6x6 a)
        {
            return from_cols(
                a.c0 * b,
                a.c1 * b,
                a.c2 * b,
                a.c3 * b,
                a.c4 * b,
                a.c5 * b
            );
        }

        public override string ToString()
        {
            return $"double6x6({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f, {c4.x}f, {c5.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f, {c4.y}f, {c5.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f, {c4.z}f, {c5.z}f,  {c0.w}f, {c1.w}f, {c2.w}f, {c3.w}f, {c4.w}f, {c5.w}f,  {c0.u}f, {c1.u}f, {c2.u}f, {c3.u}f, {c4.u}f, {c5.u}f,  {c0.v}f, {c1.v}f, {c2.v}f, {c3.v}f, {c4.v}f, {c5.v}f)";
        }

        /// <summary>
        ///   <para>True if all 36 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool IsFinite()
        {
            return c0.IsFinite()
                && c1.IsFinite()
                && c2.IsFinite()
                && c3.IsFinite()
                && c4.IsFinite()
                && c5.IsFinite();
        }

        #region equality
        public bool Equals(double6x6 other)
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
            return obj is double6x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode(), c4.GetHashCode(), c5.GetHashCode());
        }
        #endregion
    }
}
