using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Matrix: 3 cols, 6 rows
    /// </summary>
    public struct double6x3
        : IEquatable<double6x3>
    {
        public double6 c0;
        public double6 c1;
        public double6 c2;

        /// <summary>
        ///   <para>double6x3 zero value.</para>
        /// </summary>
        public static readonly double6x3 zero = default;

        public double6x3(
            double m00,
            double m01,
            double m02,
            double m10,
            double m11,
            double m12,
            double m20,
            double m21,
            double m22,
            double m30,
            double m31,
            double m32,
            double m40,
            double m41,
            double m42,
            double m50,
            double m51,
            double m52)
        {
            c0 = new double6(m00, m10, m20, m30, m40, m50);
            c1 = new double6(m01, m11, m21, m31, m41, m51);
            c2 = new double6(m02, m12, m22, m32, m42, m52);
        }

        /// <summary>
        ///   <para>Creates a double6x3 from 3 column vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6x3 from_cols(in double6 c0, in double6 c1, in double6 c2)
        {
            double6x3 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            return m;
        }

        /// <summary>
        ///   <para>Creates a double6x3 from 6 row vectors.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 from_rows(in double3 r0, in double3 r1, in double3 r2, in double3 r3, in double3 r4, in double3 r5)
        {
            return from_cols(
                new double6(r0.x, r1.x, r2.x, r3.x, r4.x, r5.x),
                new double6(r0.y, r1.y, r2.y, r3.y, r4.y, r5.y),
                new double6(r0.z, r1.z, r2.z, r3.z, r4.z, r5.z)
            );
        }

        public override string ToString()
        {
            return $"double6x3({c0.x}f, {c1.x}f, {c2.x}f,  {c0.y}f, {c1.y}f, {c2.y}f,  {c0.z}f, {c1.z}f, {c2.z}f,  {c0.w}f, {c1.w}f, {c2.w}f,  {c0.u}f, {c1.u}f, {c2.u}f,  {c0.v}f, {c1.v}f, {c2.v}f)";
        }

        /// <summary>
        ///   <para>True if all 18 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return c0.IsFinite()
                && c1.IsFinite()
                && c2.IsFinite();
        }

        #region equality
        public bool Equals(double6x3 other)
        {
            return c0.Equals(other.c0)
                && c1.Equals(other.c1)
                && c2.Equals(other.c2);
        }

        public override bool Equals(object obj)
        {
            return obj is double6x3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode());
        }
        #endregion
    }
}
