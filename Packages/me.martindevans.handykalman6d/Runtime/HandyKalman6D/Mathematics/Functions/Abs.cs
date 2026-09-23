using System.Runtime.CompilerServices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 abs(double6 value)
        {
            return new double6
            {
                xyzw = math.abs(value.xyzw),
                uv = math.abs(value.uv)
            };
        }
    }
}