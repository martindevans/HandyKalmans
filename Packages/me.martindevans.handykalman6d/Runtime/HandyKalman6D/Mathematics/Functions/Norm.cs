using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        /// Frobenius norm
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double frobenius_norm(in double6x6 m)
        {
            var sumSqr = csum(m.c0 * m.c0
                            + m.c1 * m.c1
                            + m.c2 * m.c2
                            + m.c3 * m.c3
                            + m.c4 * m.c4
                            + m.c5 * m.c5);

            return math.sqrt(sumSqr);
        }
    }
}
