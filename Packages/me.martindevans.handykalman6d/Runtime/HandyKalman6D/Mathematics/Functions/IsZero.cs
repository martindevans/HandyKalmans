using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        public static bool iszero(float6 v)
        {
            return math.all((v.xyz == float3.zero) & (v.wuv == float3.zero));
        }

        public static bool iszero(float6x6 m)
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
