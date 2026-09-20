using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        public static double6 abs(double6 value)
        {
            return new double6(
                math.abs(value.xyz),
                math.abs(value.wuv)
            );
        }
    }
}
