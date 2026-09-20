using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 make_diag(float a, float b, float c)
        {
            return new float3x3(a, 0f, 0f, 0f, b, 0f, 0f, 0f, c);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x4 make_diag(float a, float b, float c, float d)
        {
            return new float4x4(
                a, 0f, 0f, 0f,
                0f, b, 0f, 0f,
                0f, 0f, c, 0f,
                0f, 0f, 0f, d);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 make_diag(float a, float b, float c, float d, float e, float f)
        {
            return new float6x6(
                a, 0f, 0f, 0f, 0f, 0f,
                0f, b, 0f, 0f, 0f, 0f,
                0f, 0f, c, 0f, 0f, 0f,
                0f, 0f, 0f, d, 0f, 0f,
                0f, 0f, 0f, 0f, e, 0f,
                0f, 0f, 0f, 0f, 0f, f
            );
        }
    }
}
