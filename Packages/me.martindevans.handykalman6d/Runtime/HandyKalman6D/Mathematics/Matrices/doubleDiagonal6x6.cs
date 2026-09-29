using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Diagonal 6x6 matrix, stored as its six diagonal elements.
    /// </summary>
    public struct doubleDiagonal6x6
        : IEquatable<doubleDiagonal6x6>
    {
        public double d00;
        public double d11;
        public double d22;
        public double d33;
        public double d44;
        public double d55;

        /// <summary>
        ///   <para>doubleDiagonal6x6 zero value.</para>
        /// </summary>
        public static readonly doubleDiagonal6x6 zero = default;

        public doubleDiagonal6x6(
            double d00,
            double d11,
            double d22,
            double d33,
            double d44,
            double d55)
        {
            this.d00 = d00;
            this.d11 = d11;
            this.d22 = d22;
            this.d33 = d33;
            this.d44 = d44;
            this.d55 = d55;
        }

        public doubleDiagonal6x6(
            double4 d0123, double2 d45)
        {
            d00 = d0123.x;
            d11 = d0123.y;
            d22 = d0123.z;
            d33 = d0123.w;
            d44 = d45.x;
            d55 = d45.y;
        }

        /// <summary>
        ///   <para>Expands the stored diagonal into a full double6x6 (off-diagonal elements are zero).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator double6x6(doubleDiagonal6x6 d)
        {
            return new double6x6(
                d.d00, 0.0, 0.0, 0.0, 0.0, 0.0,
                0.0, d.d11, 0.0, 0.0, 0.0, 0.0,
                0.0, 0.0, d.d22, 0.0, 0.0, 0.0,
                0.0, 0.0, 0.0, d.d33, 0.0, 0.0,
                0.0, 0.0, 0.0, 0.0, d.d44, 0.0,
                0.0, 0.0, 0.0, 0.0, 0.0, d.d55
            );
        }

        /// <summary>
        ///   <para>Expands the stored diagonal into a doubleSymmetric6x6 (off-diagonal elements are zero).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator doubleSymmetric6x6(doubleDiagonal6x6 d)
        {
            return new doubleSymmetric6x6(
                d.d00,
                0.0, d.d11,
                0.0, 0.0, d.d22,
                0.0, 0.0, 0.0, d.d33,
                0.0, 0.0, 0.0, 0.0, d.d44,
                0.0, 0.0, 0.0, 0.0, 0.0, d.d55
            );
        }

        public override string ToString()
        {
            return $"doubleDiagonal6x6({d00}f, {d11}f, {d22}f, {d33}f, {d44}f, {d55}f)";
        }

        /// <summary>
        ///   <para>True if all six stored elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return double.IsFinite(d00) && double.IsFinite(d11) && double.IsFinite(d22)
                && double.IsFinite(d33) && double.IsFinite(d44) && double.IsFinite(d55);
        }

        #region equality
        public bool Equals(doubleDiagonal6x6 other)
        {
            // ReSharper disable CompareOfFloatsByEqualityOperator
            return d00 == other.d00
                && d11 == other.d11
                && d22 == other.d22
                && d33 == other.d33
                && d44 == other.d44
                && d55 == other.d55;
            // ReSharper restore CompareOfFloatsByEqualityOperator
        }

        public override bool Equals(object obj)
        {
            return obj is doubleDiagonal6x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(d00, d11, d22, d33, d44, d55);
        }
        #endregion
    }
}
