using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        public static float6 abs(float6 value)
        {
            return new float6(
                math.abs(value.xyz),
                math.abs(value.wuv)
            );
        }
    }
}
