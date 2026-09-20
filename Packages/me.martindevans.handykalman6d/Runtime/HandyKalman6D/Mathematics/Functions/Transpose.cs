using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 transpose(float6x6 a)
        {
            return from_cols(
                new float6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new float6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new float6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z),
                new float6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w),
                new float6(a.c0.u, a.c1.u, a.c2.u, a.c3.u, a.c4.u, a.c5.u),
                new float6(a.c0.v, a.c1.v, a.c2.v, a.c3.v, a.c4.v, a.c5.v)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x6 transpose(float6x1 a)
        {
            return float1x6.from_rows(a.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 transpose(float1x6 a)
        {
            return float6x1.from_cols(a.r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 transpose(float4x6 a)
        {
            return from_cols(
                new float6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new float6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new float6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z),
                new float6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 transpose(float6x4 a)
        {
            return float4x6.from_cols(
                new float4(a.c0.x, a.c1.x, a.c2.x, a.c3.x),
                new float4(a.c0.y, a.c1.y, a.c2.y, a.c3.y),
                new float4(a.c0.z, a.c1.z, a.c2.z, a.c3.z),
                new float4(a.c0.w, a.c1.w, a.c2.w, a.c3.w),
                new float4(a.c0.u, a.c1.u, a.c2.u, a.c3.u),
                new float4(a.c0.v, a.c1.v, a.c2.v, a.c3.v)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SpecialMatrixHTranspose transpose(SpecialMatrixH a)
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SpecialMatrixH transpose(SpecialMatrixHTranspose a)
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 transpose(float3x6 a)
        {
            return float6x3.from_cols(
                new float6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new float6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new float6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 transpose(float6x3 a)
        {
            return float3x6.from_cols(
                new float3(a.c0.x, a.c1.x, a.c2.x),
                new float3(a.c0.y, a.c1.y, a.c2.y),
                new float3(a.c0.z, a.c1.z, a.c2.z),
                new float3(a.c0.w, a.c1.w, a.c2.w),
                new float3(a.c0.u, a.c1.u, a.c2.u),
                new float3(a.c0.v, a.c1.v, a.c2.v)
            );
        }
    }
}
