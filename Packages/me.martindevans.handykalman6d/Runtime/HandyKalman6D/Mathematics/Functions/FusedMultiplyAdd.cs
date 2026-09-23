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
        public static double6 mad(double6 mulA, double mulB, double6 addC)
        {
            // Instead of 2x3-lane operations, do a 4-lane and 2-lane op. That fits better into available SIMD
            // vector sizes (128 and 256)

            double6 result = new()
            {
                xyzw = math.mad(mulA.xyzw, new double4(mulB), addC.xyzw),
                uv = math.mad(mulA.uv, new double2(mulB), addC.uv)
            };
            return result;
        }
    }
}
