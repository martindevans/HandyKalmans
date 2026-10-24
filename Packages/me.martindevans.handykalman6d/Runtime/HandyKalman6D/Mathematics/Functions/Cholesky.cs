using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        /// Cholesky factorization of a symmetric matrix, with pivot clamping.
        /// Never fails for finite input. The returned L satisfies L·Lᵀ = Σ + E,
        /// where E is a small perturbation concentrated on the diagonals
        /// (zero if Σ was already PD).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 cholesky(in doubleSymmetric6x6 a, double relFloor = 1e-12)
        {
            cholesky(a, out var result, relFloor);
            return result;
        }

        /// <summary>
        /// Cholesky factorization of a symmetric matrix, with pivot clamping.
        /// Never fails for finite input. The returned L satisfies L·Lᵀ = Σ + E,
        /// where E is a small perturbation concentrated on the diagonals
        /// (zero if Σ was already PD).
        /// </summary>
        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void cholesky(in doubleSymmetric6x6 a, out double6x6 result, double relFloor = 1e-12)
        {
            // Scale-relative floor, so the clamp is unit-agnostic.
            var tr = a.s00 + a.s11 + a.s22 + a.s33 + a.s44 + a.s55;
            var delta = relFloor * math.max(math.abs(tr), 1.0) / 6.0;

            // Column 0
            var c0 = new double6(a.s00, a.s10, a.s20, a.s30, a.s40, a.s50);
            var p0 = math.max(c0.x, delta);
            var L0 = c0 * math.rsqrt(p0);
            L0.x = math.sqrt(p0);

            // Column 1
            var c1 = new double6(a.s10, a.s11, a.s21, a.s31, a.s41, a.s51);
            c1.xyzw -= L0.xyzw * L0.y;
            c1.uv -= L0.uv * L0.y;
            c1.x = 0.0;
            var p1 = math.max(c1.y, delta);
            c1.y = p1;
            var L1 = c1 * math.rsqrt(p1);

            // Column 2
            var c2 = new double6(a.s20, a.s21, a.s22, a.s32, a.s42, a.s52);
            c2.xyzw -= L0.xyzw * L0.z;
            c2.uv -= L0.uv * L0.z;
            c2.xyzw -= L1.xyzw * L1.z;
            c2.uv -= L1.uv * L1.z;
            c2.x = 0.0;
            c2.y = 0.0;
            var p2 = math.max(c2.z, delta);
            c2.z = p2;
            var L2 = c2 * math.rsqrt(p2);

            // Column 3
            var c3 = new double6(a.s30, a.s31, a.s32, a.s33, a.s43, a.s53);
            c3.wuv -= L0.wuv * L0.w;
            c3.wuv -= L1.wuv * L1.w;
            c3.wuv -= L2.wuv * L2.w;
            c3.xyz = double3.zero;
            var p3 = math.max(c3.w, delta);
            c3.w = p3;
            var L3 = c3 * math.rsqrt(p3);

            // Column 4
            var c4 = new double6(a.s40, a.s41, a.s42, a.s43, a.s44, a.s54);
            c4.wuv -= L0.wuv * L0.u;
            c4.wuv -= L1.wuv * L1.u;
            c4.wuv -= L2.wuv * L2.u;
            c4.wuv -= L3.wuv * L3.u;
            c4.xyzw = double4.zero;
            var p4 = math.max(c4.u, delta);
            c4.u = p4;
            var L4 = c4 * math.rsqrt(p4);

            // Column 5
            var c5 = new double6(a.s50, a.s51, a.s52, a.s53, a.s54, a.s55);
            c5.v -= L0.v * L0.v;
            c5.v -= L1.v * L1.v;
            c5.v -= L2.v * L2.v;
            c5.v -= L3.v * L3.v;
            c5.v -= L4.v * L4.v;
            c5.xyz = double3.zero;
            c5.w = 0.0;
            c5.u = 0.0;
            var p5 = math.max(c5.v, delta);
            c5.v = p5;
            var L5 = c5 * math.rsqrt(p5);

            result = double6x6.from_cols(L0, L1, L2, L3, L4, L5);
        }

        /// <summary>
        /// Full-matrix overload. Only the lower triangle of <paramref name="a"/> is
        /// read; the upper triangle is ignored.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 cholesky(in double6x6 a, double relFloor = 1e-12)
        {
            cholesky(a, out var result, relFloor);
            return result;
        }

        /// <summary>
        /// Full-matrix overload. Only the lower triangle of <paramref name="a"/> is
        /// read; the upper triangle is ignored.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void cholesky(in double6x6 a, out double6x6 result, double relFloor = 1e-12)
        {
            cholesky(
                new doubleSymmetric6x6(
                    a.c0.x,
                    a.c0.y, a.c1.y,
                    a.c0.z, a.c1.z, a.c2.z,
                    a.c0.w, a.c1.w, a.c2.w, a.c3.w,
                    a.c0.u, a.c1.u, a.c2.u, a.c3.u, a.c4.u,
                    a.c0.v, a.c1.v, a.c2.v, a.c3.v, a.c4.v, a.c5.v
                ),
                out result,
                relFloor
            );
        }
    }
}
