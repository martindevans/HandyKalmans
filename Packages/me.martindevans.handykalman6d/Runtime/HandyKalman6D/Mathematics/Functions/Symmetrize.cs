using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 symmetrize(in double6x6 m)
        {
            double6x6 s;

            s.c0 = new double6(
                m.c0.x,
                (m.c1.x + m.c0.y) * 0.5f,
                (m.c2.x + m.c0.z) * 0.5f,
                (m.c3.x + m.c0.w) * 0.5f,
                (m.c4.x + m.c0.u) * 0.5f,
                (m.c5.x + m.c0.v) * 0.5f
            );

            s.c1 = new double6(
                (m.c0.y + m.c1.x) * 0.5f,
                m.c1.y,
                (m.c2.y + m.c1.z) * 0.5f,
                (m.c3.y + m.c1.w) * 0.5f,
                (m.c4.y + m.c1.u) * 0.5f,
                (m.c5.y + m.c1.v) * 0.5f
            );

            s.c2 = new double6(
                (m.c0.z + m.c2.x) * 0.5f,
                (m.c1.z + m.c2.y) * 0.5f,
                m.c2.z,
                (m.c3.z + m.c2.w) * 0.5f,
                (m.c4.z + m.c2.u) * 0.5f,
                (m.c5.z + m.c2.v) * 0.5f
            );

            s.c3 = new double6(
                (m.c0.w + m.c3.x) * 0.5f,
                (m.c1.w + m.c3.y) * 0.5f,
                (m.c2.w + m.c3.z) * 0.5f,
                m.c3.w,
                (m.c4.w + m.c3.u) * 0.5f,
                (m.c5.w + m.c3.v) * 0.5f
            );

            s.c4 = new double6(
                (m.c0.u + m.c4.x) * 0.5f,
                (m.c1.u + m.c4.y) * 0.5f,
                (m.c2.u + m.c4.z) * 0.5f,
                (m.c3.u + m.c4.w) * 0.5f,
                m.c4.u,
                (m.c5.u + m.c4.v) * 0.5f
            );

            s.c5 = new double6(
                (m.c0.v + m.c5.x) * 0.5f,
                (m.c1.v + m.c5.y) * 0.5f,
                (m.c2.v + m.c5.z) * 0.5f,
                (m.c3.v + m.c5.w) * 0.5f,
                (m.c4.v + m.c5.u) * 0.5f,
                m.c5.v
            );

            return s;
        }
    }
}
