using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    /// Diagonal 3x3 matrix, stored as its three diagonal elements.
    /// </summary>
    public struct doubleDiagonal3x3
        : IEquatable<doubleDiagonal3x3>
    {
        public double d00;
        public double d11;
        public double d22;

        /// <summary>
        ///   <para>doubleDiagonal3x3 zero value.</para>
        /// </summary>
        public static readonly doubleDiagonal3x3 zero = default;

        public doubleDiagonal3x3(
            double d00,
            double d11,
            double d22)
        {
            this.d00 = d00;
            this.d11 = d11;
            this.d22 = d22;
        }

        /// <summary>
        ///   <para>Expands the stored diagonal into a full double3x3 (off-diagonal elements are zero).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator double3x3(doubleDiagonal3x3 d)
        {
            return new double3x3(
                d.d00, 0.0, 0.0,
                0.0, d.d11, 0.0,
                0.0, 0.0, d.d22
            );
        }

        /// <summary>
        ///   <para>Expands the stored diagonal into a doubleSymmetric3x3 (off-diagonal elements are zero).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator doubleSymmetric3x3(doubleDiagonal3x3 d)
        {
            return new doubleSymmetric3x3(
                d.d00,
                0.0, d.d11,
                0.0, 0.0, d.d22
            );
        }

        public override string ToString()
        {
            return $"doubleDiagonal3x3({d00}f, {d11}f, {d22}f)";
        }

        /// <summary>
        ///   <para>True if all three stored elements are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsFinite()
        {
            return double.IsFinite(d00) && double.IsFinite(d11) && double.IsFinite(d22);
        }

        #region equality
        public bool Equals(doubleDiagonal3x3 other)
        {
            // ReSharper disable CompareOfFloatsByEqualityOperator
            return d00 == other.d00
                && d11 == other.d11
                && d22 == other.d22;
            // ReSharper restore CompareOfFloatsByEqualityOperator
        }

        public override bool Equals(object obj)
        {
            return obj is doubleDiagonal3x3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(d00, d11, d22);
        }
        #endregion
    }
}
