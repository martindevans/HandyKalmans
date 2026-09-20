using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        public static bool iszero(double6 v)
        {
            return math.all((v.xyz == double3.zero) & (v.wuv == double3.zero));
        }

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
