using System.Runtime.CompilerServices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double lengthsq(double6 value)
        {
            return csum(value * value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double length(double6 value)
        {
            return math.sqrt(lengthsq(value));
        }
    }
}
