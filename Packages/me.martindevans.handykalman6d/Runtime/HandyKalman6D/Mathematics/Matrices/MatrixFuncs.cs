using System.Runtime.CompilerServices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace HandyKalman6D.Mathematics.Matrices
{
    public static class MatrixFuncs
    {
        

        

        

        #region csum
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float csum(float6 value)
        {
            return math.csum(value.xyz + value.wuv);
        }
        #endregion

        #region norm
        /// <summary>
        /// Frobenius norm
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public static float frobenius_norm(in float6x6 m)
        {
            var sumSqr = csum(m.c0 * m.c0
                            + m.c1 * m.c1
                            + m.c2 * m.c2
                            + m.c3 * m.c3
                            + m.c4 * m.c4
                            + m.c5 * m.c5);

            return sqrt(sumSqr);
        }
        #endregion

        #region symmetrize
        public static float6x6 symmetrize(in float6x6 m)
        {
            float6x6 s;

            s.c0 = new float6(
                m.c0[0],
                (m.c1[0] + m.c0[1]) * 0.5f,
                (m.c2[0] + m.c0[2]) * 0.5f,
                (m.c3[0] + m.c0[3]) * 0.5f,
                (m.c4[0] + m.c0[4]) * 0.5f,
                (m.c5[0] + m.c0[5]) * 0.5f
            );

            s.c1 = new float6(
                (m.c0[1] + m.c1[0]) * 0.5f,
                m.c1[1],
                (m.c2[1] + m.c1[2]) * 0.5f,
                (m.c3[1] + m.c1[3]) * 0.5f,
                (m.c4[1] + m.c1[4]) * 0.5f,
                (m.c5[1] + m.c1[5]) * 0.5f
            );

            s.c2 = new float6(
                (m.c0[2] + m.c2[0]) * 0.5f,
                (m.c1[2] + m.c2[1]) * 0.5f,
                m.c2[2],
                (m.c3[2] + m.c2[3]) * 0.5f,
                (m.c4[2] + m.c2[4]) * 0.5f,
                (m.c5[2] + m.c2[5]) * 0.5f
            );

            s.c3 = new float6(
                (m.c0[3] + m.c3[0]) * 0.5f,
                (m.c1[3] + m.c3[1]) * 0.5f,
                (m.c2[3] + m.c3[2]) * 0.5f,
                m.c3[3],
                (m.c4[3] + m.c3[4]) * 0.5f,
                (m.c5[3] + m.c3[5]) * 0.5f
            );

            s.c4 = new float6(
                (m.c0[4] + m.c4[0]) * 0.5f,
                (m.c1[4] + m.c4[1]) * 0.5f,
                (m.c2[4] + m.c4[2]) * 0.5f,
                (m.c3[4] + m.c4[3]) * 0.5f,
                m.c4[4],
                (m.c5[4] + m.c4[5]) * 0.5f
            );

            s.c5 = new float6(
                (m.c0[5] + m.c5[0]) * 0.5f,
                (m.c1[5] + m.c5[1]) * 0.5f,
                (m.c2[5] + m.c5[2]) * 0.5f,
                (m.c3[5] + m.c5[3]) * 0.5f,
                (m.c4[5] + m.c5[4]) * 0.5f,
                m.c5[5]
            );

            return s;
        }
        #endregion

        
    }
}
