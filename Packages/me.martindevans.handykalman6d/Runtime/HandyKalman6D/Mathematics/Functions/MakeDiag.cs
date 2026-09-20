using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 make_diag(double a, double b, double c)
        {
            return new double3x3(a, 0f, 0f, 0f, b, 0f, 0f, 0f, c);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x4 make_diag(double a, double b, double c, double d)
        {
            return new double4x4(
                a, 0f, 0f, 0f,
                0f, b, 0f, 0f,
                0f, 0f, c, 0f,
                0f, 0f, 0f, d);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 make_diag(double a, double b, double c, double d, double e, double f)
        {
            return new double6x6(
                a, 0f, 0f, 0f, 0f, 0f,
                0f, b, 0f, 0f, 0f, 0f,
                0f, 0f, c, 0f, 0f, 0f,
                0f, 0f, 0f, d, 0f, 0f,
                0f, 0f, 0f, 0f, e, 0f,
                0f, 0f, 0f, 0f, 0f, f
            );
        }
    }
}
