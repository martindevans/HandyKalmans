using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(double6x6 matrix)
        {
            return matrix.c0.x + matrix.c1.y + matrix.c2.z + matrix.c3.w + matrix.c4.u + matrix.c5.v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(double3x3 matrix)
        {
            return matrix.c0.x + matrix.c1.y + matrix.c2.z;
        }
    }
}
