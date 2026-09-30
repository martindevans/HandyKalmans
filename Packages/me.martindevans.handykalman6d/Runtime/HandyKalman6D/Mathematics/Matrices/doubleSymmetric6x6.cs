using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Symmetric 6x6 matrix, stored as the diagonal plus the lower-left
    /// triangle: 21 values, row-major over the lower triangle.
    /// </summary>
    public struct doubleSymmetric6x6
        : IEquatable<doubleSymmetric6x6>
    {
        public double s00;
        public double s10;
        public double s11;
        public double s20;
        public double s21;
        public double s22;
        public double s30;
        public double s31;
        public double s32;
        public double s33;
        public double s40;
        public double s41;
        public double s42;
        public double s43;
        public double s44;
        public double s50;
        public double s51;
        public double s52;
        public double s53;
        public double s54;
        public double s55;

        /// <summary>
        ///   <para>doubleSymmetric6x6 identity transform.</para>
        /// </summary>
        public static readonly doubleSymmetric6x6 identity = new doubleSymmetric6x6(
            1,
            0, 1,
            0, 0, 1,
            0, 0, 0, 1,
            0, 0, 0, 0, 1,
            0, 0, 0, 0, 0, 1
        );

        /// <summary>
        ///   <para>doubleSymmetric6x6 zero value.</para>
        /// </summary>
        public static readonly doubleSymmetric6x6 zero = default;

        public doubleSymmetric6x6(
            double s00,
            double s10,
            double s11,
            double s20,
            double s21,
            double s22,
            double s30,
            double s31,
            double s32,
            double s33,
            double s40,
            double s41,
            double s42,
            double s43,
            double s44,
            double s50,
            double s51,
            double s52,
            double s53,
            double s54,
            double s55)
        {
            this.s00 = s00;
            this.s10 = s10;
            this.s11 = s11;
            this.s20 = s20;
            this.s21 = s21;
            this.s22 = s22;
            this.s30 = s30;
            this.s31 = s31;
            this.s32 = s32;
            this.s33 = s33;
            this.s40 = s40;
            this.s41 = s41;
            this.s42 = s42;
            this.s43 = s43;
            this.s44 = s44;
            this.s50 = s50;
            this.s51 = s51;
            this.s52 = s52;
            this.s53 = s53;
            this.s54 = s54;
            this.s55 = s55;
        }

        /// <summary>
        ///   <para>Expands the stored diagonal and lower triangle into a full symmetric double6x6.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator double6x6(doubleSymmetric6x6 s)
        {
            return new double6x6(
                s.s00, s.s10, s.s20, s.s30, s.s40, s.s50,
                s.s10, s.s11, s.s21, s.s31, s.s41, s.s51,
                s.s20, s.s21, s.s22, s.s32, s.s42, s.s52,
                s.s30, s.s31, s.s32, s.s33, s.s43, s.s53,
                s.s40, s.s41, s.s42, s.s43, s.s44, s.s54,
                s.s50, s.s51, s.s52, s.s53, s.s54, s.s55
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 operator +(doubleSymmetric6x6 a, doubleSymmetric6x6 b)
        {
            return new doubleSymmetric6x6(
                a.s00 + b.s00, a.s10 + b.s10, a.s11 + b.s11, a.s20 + b.s20, a.s21 + b.s21, a.s22 + b.s22,
                a.s30 + b.s30, a.s31 + b.s31, a.s32 + b.s32, a.s33 + b.s33, a.s40 + b.s40, a.s41 + b.s41,
                a.s42 + b.s42, a.s43 + b.s43, a.s44 + b.s44, a.s50 + b.s50, a.s51 + b.s51, a.s52 + b.s52,
                a.s53 + b.s53, a.s54 + b.s54, a.s55 + b.s55
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 operator +(doubleSymmetric6x6 a, SpecialMatrixQConstantVelocity b)
        {
            var dt2 = b.dt * b.dt;
            var dt3 = dt2 * b.dt;
            var dt4 = dt2 * dt2;

            dt3 *= 0.5;
            dt4 *= 0.25;

            return new doubleSymmetric6x6(
                a.s00 + b.q.x * dt4,
                a.s10,               a.s11 + b.q.y * dt4,
                a.s20,               a.s21,               a.s22 + b.q.z * dt4,
                a.s30 + b.q.x * dt3, a.s31,               a.s32,               a.s33 + b.q.x * dt2,
                a.s40,               a.s41 + b.q.y * dt3, a.s42,               a.s43,               a.s44 + b.q.y * dt2,
                a.s50,               a.s51,               a.s52 + b.q.z * dt3, a.s53,               a.s54,               a.s55 + b.q.z * dt2
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 operator *(doubleSymmetric6x6 a, double b)
        {
            return new doubleSymmetric6x6(
                a.s00 * b, a.s10 * b, a.s11 * b, a.s20 * b, a.s21 * b, a.s22 * b,
                a.s30 * b, a.s31 * b, a.s32 * b, a.s33 * b, a.s40 * b, a.s41 * b,
                a.s42 * b, a.s43 * b, a.s44 * b, a.s50 * b, a.s51 * b, a.s52 * b,
                a.s53 * b, a.s54 * b, a.s55 * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 operator *(double b, doubleSymmetric6x6 a)
        {
            return a * b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 operator /(doubleSymmetric6x6 a, double b)
        {
            return a * math.rcp(b);
        }

        public readonly override string ToString()
        {
            return $"doubleSymmetric6x6({s00}f,  {s10}f, {s11}f,  {s20}f, {s21}f, {s22}f,  {s30}f, {s31}f, {s32}f, {s33}f,  {s40}f, {s41}f, {s42}f, {s43}f, {s44}f,  {s50}f, {s51}f, {s52}f, {s53}f, {s54}f, {s55}f)";
        }

        /// <summary>
        ///   <para>True if all 21 stored elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool IsFinite()
        {
            return double.IsFinite(s00) && double.IsFinite(s10) && double.IsFinite(s11)
                && double.IsFinite(s20) && double.IsFinite(s21) && double.IsFinite(s22)
                && double.IsFinite(s30) && double.IsFinite(s31) && double.IsFinite(s32) && double.IsFinite(s33)
                && double.IsFinite(s40) && double.IsFinite(s41) && double.IsFinite(s42) && double.IsFinite(s43) && double.IsFinite(s44)
                && double.IsFinite(s50) && double.IsFinite(s51) && double.IsFinite(s52) && double.IsFinite(s53) && double.IsFinite(s54) && double.IsFinite(s55);
        }

        #region equality
        public readonly bool Equals(doubleSymmetric6x6 other)
        {
            // ReSharper disable CompareOfFloatsByEqualityOperator
            return s00 == other.s00
                && s10 == other.s10
                && s11 == other.s11
                && s20 == other.s20
                && s21 == other.s21
                && s22 == other.s22
                && s30 == other.s30
                && s31 == other.s31
                && s32 == other.s32
                && s33 == other.s33
                && s40 == other.s40
                && s41 == other.s41
                && s42 == other.s42
                && s43 == other.s43
                && s44 == other.s44
                && s50 == other.s50
                && s51 == other.s51
                && s52 == other.s52
                && s53 == other.s53
                && s54 == other.s54
                && s55 == other.s55;
            // ReSharper restore CompareOfFloatsByEqualityOperator
        }

        public override bool Equals(object obj)
        {
            return obj is doubleSymmetric6x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            var hash1 = HashCode.Combine(s00, s10, s11, s20, s21, s22, s30);
            var hash2 = HashCode.Combine(s31, s32, s33, s40, s41, s42, s43);
            var hash3 = HashCode.Combine(s44, s50, s51, s52, s53, s54, s55);

            return HashCode.Combine(hash1, hash2, hash3);
        }
        #endregion
    }
}
