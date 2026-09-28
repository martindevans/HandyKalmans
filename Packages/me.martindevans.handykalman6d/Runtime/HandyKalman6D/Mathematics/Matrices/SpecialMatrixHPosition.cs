using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    /// <summary>
    ///   <para>
    ///     Sentinel type for the constant 3x6 measurement matrix H:
    ///   </para>
    ///   <code>
    ///     [ 1 0 0 | 0 0 0 ]
    ///     [ 0 1 0 | 0 0 0 ]
    ///     [ 0 0 1 | 0 0 0 ]
    ///   </code>
    ///   <para>
    ///     H extracts the first three components of a 6-component vector,
    ///     so H * x == (x0, x1, x2). The matrix is constant in this system
    ///     and never stored; this empty type carries no data and exists so
    ///     operations can special-case it.
    ///   </para>
    /// </summary>
    public struct SpecialMatrixHPosition
    {
        public static explicit operator double3x6(SpecialMatrixHPosition a)
        {
            return double3x6.from_cols(
                new double3(1f, 0f, 0f),
                new double3(0f, 1f, 0f),
                new double3(0f, 0f, 1f),
                double3.zero,
                double3.zero,
                double3.zero
            );
        }
    }

    /// <summary>
    ///   <para>
    ///     Sentinel type for the transpose of the constant 3x6 measurement
    ///     matrix H, a 6x3 matrix:
    ///   </para>
    ///   <code>
    ///     [ 1 0 0 ]
    ///     [ 0 1 0 ]
    ///     [ 0 0 1 ]
    ///     [ 0 0 0 ]
    ///     [ 0 0 0 ]
    ///     [ 0 0 0 ]
    ///   </code>
    ///   <para>
    ///     H^T * y embeds the 3 components of y into the first three
    ///     components of a 6-component vector, zeroing the rest, so
    ///     H^T * y == (y0, y1, y2, 0, 0, 0). The matrix is constant in this
    ///     system and never stored; this empty type carries no data and
    ///     exists so operations can special-case it.
    ///   </para>
    /// </summary>
    public struct SpecialMatrixHTranspose
    {
        public static explicit operator double6x3(SpecialMatrixHTranspose a)
        {
            return double6x3.from_cols(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f)
            );
        }
    }
}
