using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 outer_product(double6 a, double6 b)
        {
            return double6x6.from_rows(
                a.x * b,
                a.y * b,
                a.z * b,
                a.w * b,
                a.u * b,
                a.v * b
            );
        }
    }
}
