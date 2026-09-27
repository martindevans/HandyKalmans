using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(double6 v)
        {
            return math.all(math.isfinite(v.xyzw))
                 & math.all(math.isfinite(v.uv));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(double3x3 m)
        {
            return math.all(
                math.isfinite(m.c0) & math.isfinite(m.c1) & math.isfinite(m.c2)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(double1x6 m)
        {
            return isfinite(m.r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(double6x1 v)
        {
            return isfinite(v.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(double6x6 m)
        {
            return m.IsFinite();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(doubleSymmetric6x6 m)
        {
            return m.IsFinite();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool isfinite(doubleSymmetric3x3 m)
        {
            return m.IsFinite();
        }
    }
}
