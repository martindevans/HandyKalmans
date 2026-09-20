using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 from_rows(float6 r0, float6 r1, float6 r2, float6 r3, float6 r4, float6 r5)
        {
            return float6x6.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 from_rows(float4 r0, float4 r1, float4 r2, float4 r3, float4 r4, float4 r5)
        {
            return float6x4.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 from_rows(float3 r0, float3 r1, float3 r2, float3 r3, float3 r4, float3 r5)
        {
            return float6x3.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 from_rows(float6 r0, float6 r1, float6 r2, float6 r3)
        {
            return float4x6.from_rows(r0, r1, r2, r3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 from_rows(float6 r0, float6 r1, float6 r2)
        {
            return float3x6.from_rows(r0, r1, r2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x3 from_rows(float3 r0)
        {
            return float1x3.from_rows(r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x6 from_rows(float6 r0)
        {
            return float1x6.from_rows(r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 from_rows(float r0, float r1, float r2, float r3, float r4, float r5)
        {
            return float6x1.from_rows(r0, r1, r2, r3, r4, r5);
        }
    }
}
