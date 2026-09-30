using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Symmetric 3x3 matrix, stored as the diagonal plus the lower-left
    /// triangle: 6 values, row-major over the lower triangle.
    /// </summary>
    public struct doubleSymmetric3x3
        : IEquatable<doubleSymmetric3x3>
    {
        public double s00;
        public double s10;
        public double s11;
        public double s20;
        public double s21;
        public double s22;

        /// <summary>
        ///   <para>doubleSymmetric3x3 identity transform.</para>
        /// </summary>
        public static readonly doubleSymmetric3x3 identity = new doubleSymmetric3x3(
            1,
            0, 1,
            0, 0, 1
        );

        /// <summary>
        ///   <para>doubleSymmetric3x3 zero value.</para>
        /// </summary>
        public static readonly doubleSymmetric3x3 zero = default;

        public doubleSymmetric3x3(
            double s00,
            double s10,
            double s11,
            double s20,
            double s21,
            double s22)
        {
            this.s00 = s00;
            this.s10 = s10;
            this.s11 = s11;
            this.s20 = s20;
            this.s21 = s21;
            this.s22 = s22;
        }

        /// <summary>
        ///   <para>Expands the stored diagonal and lower triangle into a full symmetric double3x3.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator double3x3(doubleSymmetric3x3 s)
        {
            return new double3x3(
                s.s00, s.s10, s.s20,
                s.s10, s.s11, s.s21,
                s.s20, s.s21, s.s22
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric3x3 operator +(doubleSymmetric3x3 a, doubleSymmetric3x3 b)
        {
            return new doubleSymmetric3x3(
                a.s00 + b.s00,
                a.s10 + b.s10, a.s11 + b.s11,
                a.s20 + b.s20, a.s21 + b.s21, a.s22 + b.s22
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric3x3 operator *(doubleSymmetric3x3 a, double b)
        {
            return new doubleSymmetric3x3(
                a.s00 * b,
                a.s10 * b, a.s11 * b,
                a.s20 * b, a.s21 * b, a.s22 * b
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric3x3 operator *(double b, doubleSymmetric3x3 a)
        {
            return a * b;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric3x3 operator /(doubleSymmetric3x3 a, double b)
        {
            return a * math.rcp(b);
        }

        public readonly override string ToString()
        {
            return $"doubleSymmetric3x3({s00}f,  {s10}f, {s11}f,  {s20}f, {s21}f, {s22}f)";
        }

        /// <summary>
        ///   <para>True if all 6 stored elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool IsFinite()
        {
            return double.IsFinite(s00) && double.IsFinite(s10) && double.IsFinite(s11)
                && double.IsFinite(s20) && double.IsFinite(s21) && double.IsFinite(s22);
        }

        #region equality
        public readonly bool Equals(doubleSymmetric3x3 other)
        {
            // ReSharper disable CompareOfFloatsByEqualityOperator
            return s00 == other.s00
                && s10 == other.s10
                && s11 == other.s11
                && s20 == other.s20
                && s21 == other.s21
                && s22 == other.s22;
            // ReSharper restore CompareOfFloatsByEqualityOperator
        }

        public override bool Equals(object obj)
        {
            return obj is doubleSymmetric3x3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(s00, s10, s11, s20, s21, s22);
        }
        #endregion
    }
}
