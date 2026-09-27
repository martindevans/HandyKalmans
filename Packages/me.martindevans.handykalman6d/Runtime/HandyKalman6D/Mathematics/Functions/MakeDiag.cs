using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleDiagonal3x3 make_diag(double a, double b, double c)
        {
            return new doubleDiagonal3x3(a, b, c);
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
        public static doubleDiagonal6x6 make_diag(double a, double b, double c, double d, double e, double f)
        {
            return new doubleDiagonal6x6(a, b, c, d, e, f);
        }
    }
}
