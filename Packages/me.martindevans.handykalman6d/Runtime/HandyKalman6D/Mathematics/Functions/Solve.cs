using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        /// Solves the 2x2 linear system <c>a·x = b</c> for <c>x</c> using
        /// Cramer's rule. The result is <c>a⁻¹·b</c>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double2 solve(in double2x2 a, in double2 b)
        {
            solve(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void solve(in double2x2 a, in double2 b, out double2 c)
        {
            // a = [ a00 a01 ]
            //     [ a10 a11 ], stored column-major: a.c0 = (a00, a10), a.c1 = (a01, a11)
            var det = a.c0.x * a.c1.y - a.c1.x * a.c0.y;
            var invDet = math.rcp(det);

            c = new double2(
                (a.c1.y * b.x - a.c1.x * b.y) * invDet,
                (a.c0.x * b.y - a.c0.y * b.x) * invDet
            );
        }
    }
}
