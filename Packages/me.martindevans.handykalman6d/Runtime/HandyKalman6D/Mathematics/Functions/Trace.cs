using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(double6x6 matrix)
        {
            return matrix.c0.x + matrix.c1.y + matrix.c2.z + matrix.c3.w + matrix.c4.u + matrix.c5.v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(doubleSymmetric6x6 matrix)
        {
            return matrix.s00 + matrix.s11 + matrix.s22 + matrix.s33 + matrix.s44 + matrix.s55;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(doubleDiagonal6x6 matrix)
        {
            return matrix.d00 + matrix.d11 + matrix.d22 + matrix.d33 + matrix.d44 + matrix.d55;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(double3x3 matrix)
        {
            return matrix.c0.x + matrix.c1.y + matrix.c2.z;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(doubleSymmetric3x3 matrix)
        {
            return matrix.s00 + matrix.s11 + matrix.s22;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double trace(double2x2 matrix)
        {
            return matrix.c0.x + matrix.c1.y;
        }
    }
}
