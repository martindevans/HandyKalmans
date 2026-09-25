using HandyKalman6D.Mathematics.Matrices;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        public static doubleSymmetric6x6 symmetrize(in double6x6 m)
        {
            return new doubleSymmetric6x6(
                (m.c0.x),
                (m.c0.y + m.c1.x) * 0.5, m.c1.y,
                (m.c0.z + m.c2.x) * 0.5, (m.c1.z + m.c2.y) * 0.5, m.c2.z,
                (m.c0.w + m.c3.x) * 0.5, (m.c1.w + m.c3.y) * 0.5, (m.c2.w + m.c3.z) * 0.5, m.c3.w,
                (m.c0.u + m.c4.x) * 0.5, (m.c1.u + m.c4.y) * 0.5, (m.c2.u + m.c4.z) * 0.5, (m.c3.u + m.c4.w) * 0.5, m.c4.u,
                (m.c0.v + m.c5.x) * 0.5, (m.c1.v + m.c5.y) * 0.5, (m.c2.v + m.c5.z) * 0.5, (m.c3.v + m.c5.w) * 0.5, (m.c4.v + m.c5.u) * 0.5, m.c5.v
            );
        }
    }
}
