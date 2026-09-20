using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        #region from_cols
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 from_cols(double3 c0)
        {
            return double3x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x1 from_cols(double4 c0)
        {
            return double4x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 from_cols(double6 c0)
        {
            return double6x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 from_cols(double3 c0, double3 c1, double3 c2)
        {
            return new double3x3
            {
                c0 = c0,
                c1 = c1,
                c2 = c2,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 from_cols(double6 c0, double6 c1, double6 c2)
        {
            return double6x3.from_cols(c0, c1, c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 from_cols(double6 c0, double6 c1, double6 c2, double6 c3)
        {
            return double6x4.from_cols(c0, c1, c2, c3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 from_cols(double3 c0, double3 c1, double3 c2, double3 c3, double3 c4, double3 c5)
        {
            return double3x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 from_cols(double4 c0, double4 c1, double4 c2, double4 c3, double4 c4, double4 c5)
        {
            return double4x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 from_cols(double6 c0, double6 c1, double6 c2, double6 c3, double6 c4, double6 c5)
        {
            return double6x6.from_cols(c0, c1, c2, c3, c4, c5);
        }
        #endregion
    }
}
