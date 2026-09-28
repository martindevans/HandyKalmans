using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 transpose(double6x6 a)
        {
            return from_cols(
                new double6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new double6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new double6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z),
                new double6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w),
                new double6(a.c0.u, a.c1.u, a.c2.u, a.c3.u, a.c4.u, a.c5.u),
                new double6(a.c0.v, a.c1.v, a.c2.v, a.c3.v, a.c4.v, a.c5.v)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double1x6 transpose(double6x1 a)
        {
            return double1x6.from_rows(a.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 transpose(double1x6 a)
        {
            return double6x1.from_cols(a.r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 transpose(double4x6 a)
        {
            return from_cols(
                new double6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new double6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new double6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z),
                new double6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 transpose(double6x4 a)
        {
            return double4x6.from_cols(
                new double4(a.c0.x, a.c1.x, a.c2.x, a.c3.x),
                new double4(a.c0.y, a.c1.y, a.c2.y, a.c3.y),
                new double4(a.c0.z, a.c1.z, a.c2.z, a.c3.z),
                new double4(a.c0.w, a.c1.w, a.c2.w, a.c3.w),
                new double4(a.c0.u, a.c1.u, a.c2.u, a.c3.u),
                new double4(a.c0.v, a.c1.v, a.c2.v, a.c3.v)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SpecialMatrixHTranspose transpose(SpecialMatrixHPosition a)
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SpecialMatrixHPosition transpose(SpecialMatrixHTranspose a)
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 transpose(double3x6 a)
        {
            return double6x3.from_cols(
                new double6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new double6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new double6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 transpose(double6x3 a)
        {
            return double3x6.from_cols(
                new double3(a.c0.x, a.c1.x, a.c2.x),
                new double3(a.c0.y, a.c1.y, a.c2.y),
                new double3(a.c0.z, a.c1.z, a.c2.z),
                new double3(a.c0.w, a.c1.w, a.c2.w),
                new double3(a.c0.u, a.c1.u, a.c2.u),
                new double3(a.c0.v, a.c1.v, a.c2.v)
            );
        }
    }
}
