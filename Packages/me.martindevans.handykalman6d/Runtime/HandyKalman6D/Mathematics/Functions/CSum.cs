using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        ///   <para>Returns the horizontal sum of components of a double6 vector.</para>
        /// </summary>
        /// <param name="value">The vector to use when computing the horizontal sum.</param>
        /// <returns>
        ///   <para>The horizontal sum of of components of the vector.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double csum(double6 value)
        {
            return math.csum(value.xyzw) + math.csum(value.uv);
        }
    }
}
