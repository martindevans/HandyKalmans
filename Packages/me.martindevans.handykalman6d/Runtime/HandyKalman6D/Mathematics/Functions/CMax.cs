using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        public static double cmax(double6 value)
        {
            return math.max(
                math.cmax(value.xyz),
                math.cmax(value.wuv)
            );
        }
    }
}
