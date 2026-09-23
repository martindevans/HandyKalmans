using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iszero(double6 v)
        {
            return math.all(v.xyzw == double4.zero)
                 & math.all(v.uv == double2.zero);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool iszero(double6x6 m)
        {
            return iszero(m.c0)
                 & iszero(m.c1)
                 & iszero(m.c2)
                 & iszero(m.c3)
                 & iszero(m.c4)
                 & iszero(m.c5);
        }
    }
}
