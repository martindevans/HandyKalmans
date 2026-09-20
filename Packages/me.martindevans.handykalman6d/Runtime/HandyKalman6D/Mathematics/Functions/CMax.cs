using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        ///   <para>Returns the maximum component of a double6 vector.</para>
        /// </summary>
        /// <param name="value">The vector to use when computing the maximum component.</param>
        /// <returns>
        ///   <para>The value of the maximum component of the vector.</para>
        /// </returns>
        public static double cmax(double6 value)
        {
            return math.max(
                math.cmax(value.xyz),
                math.cmax(value.wuv)
            );
        }
    }
}
