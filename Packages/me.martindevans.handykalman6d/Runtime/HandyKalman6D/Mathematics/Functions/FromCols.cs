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
        public static float3x1 from_cols(float3 c0)
        {
            return float3x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x1 from_cols(float4 c0)
        {
            return float4x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 from_cols(float6 c0)
        {
            return float6x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 from_cols(float3 c0, float3 c1, float3 c2)
        {
            return new float3x3
            {
                c0 = c0,
                c1 = c1,
                c2 = c2,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 from_cols(float6 c0, float6 c1, float6 c2)
        {
            return float6x3.from_cols(c0, c1, c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 from_cols(float6 c0, float6 c1, float6 c2, float6 c3)
        {
            return float6x4.from_cols(c0, c1, c2, c3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 from_cols(float3 c0, float3 c1, float3 c2, float3 c3, float3 c4, float3 c5)
        {
            return float3x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 from_cols(float4 c0, float4 c1, float4 c2, float4 c3, float4 c4, float4 c5)
        {
            return float4x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 from_cols(float6 c0, float6 c1, float6 c2, float6 c3, float6 c4, float6 c5)
        {
            return float6x6.from_cols(c0, c1, c2, c3, c4, c5);
        }
        #endregion
    }
}
