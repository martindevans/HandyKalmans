using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 from_rows(double6 r0, double6 r1, double6 r2, double6 r3, double6 r4, double6 r5)
        {
            return double6x6.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 from_rows(double4 r0, double4 r1, double4 r2, double4 r3, double4 r4, double4 r5)
        {
            return double6x4.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 from_rows(double3 r0, double3 r1, double3 r2, double3 r3, double3 r4, double3 r5)
        {
            return double6x3.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 from_rows(double6 r0, double6 r1, double6 r2, double6 r3)
        {
            return double4x6.from_rows(r0, r1, r2, r3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 from_rows(double6 r0, double6 r1, double6 r2)
        {
            return double3x6.from_rows(r0, r1, r2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double1x3 from_rows(double3 r0)
        {
            return double1x3.from_rows(r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double1x6 from_rows(double6 r0)
        {
            return double1x6.from_rows(r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 from_rows(double r0, double r1, double r2, double r3, double r4, double r5)
        {
            return double6x1.from_rows(r0, r1, r2, r3, r4, r5);
        }
    }
}
