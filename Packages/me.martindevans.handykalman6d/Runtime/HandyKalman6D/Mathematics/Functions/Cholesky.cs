using HandyKalman6D.Mathematics.Matrices;
using Unity.Burst;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        /// Cholesky factorization with pivot clamping. Never fails for finite input.
        /// The returned L satisfies L·Lᵀ = Σ + E, where E is a small perturbation
        /// concentrated on the diagonals (zero if Σ was already PD).
        /// Only the lower triangle of a is used.
        /// </summary>
        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static double6x6 cholesky(in double6x6 a, double relFloor = 1e-12)
        {
            // Scale-relative floor, so the clamp is unit-agnostic.
            var tr = a.c0.x + a.c1.y + a.c2.z + a.c3.w + a.c4.u + a.c5.v;
            var delta = relFloor * math.max(math.abs(tr), 1.0) / 6.0;

            // Column 0
            var p0 = math.max(a.c0.x, delta);
            var L0 = a.c0 * math.rsqrt(p0);
            L0.x = math.sqrt(p0);           // force the diagonal exactly, in case we clamped

            // Column 1
            var col = a.c1;
            col.xyzw -= L0.xyzw * L0.y;
            col.uv -= L0.uv * L0.y;
            col.x = 0.0;
            var p1 = math.max(col.y, delta);
            col.y = p1;
            var L1 = col * math.rsqrt(p1);

            // Column 2
            col = a.c2;
            col.xyzw -= L0.xyzw * L0.z;
            col.uv -= L0.uv * L0.z;
            col.xyzw -= L1.xyzw * L1.z;
            col.uv -= L1.uv * L1.z;
            col.x = 0.0;
            col.y = 0.0;
            var p2 = math.max(col.z, delta);
            col.z = p2;
            var L2 = col * math.rsqrt(p2);

            // Column 3
            col = a.c3;
            col.wuv -= L0.wuv * L0.w;
            col.wuv -= L1.wuv * L1.w;
            col.wuv -= L2.wuv * L2.w;
            col.xyz = double3.zero;
            var p3 = math.max(col.w, delta);
            col.w = p3;
            var L3 = col * math.rsqrt(p3);

            // Column 4
            col = a.c4;
            col.wuv -= L0.wuv * L0.u;
            col.wuv -= L1.wuv * L1.u;
            col.wuv -= L2.wuv * L2.u;
            col.wuv -= L3.wuv * L3.u;
            col.xyzw = double4.zero;
            var p4 = math.max(col.u, delta);
            col.u = p4;
            var L4 = col * math.rsqrt(p4);

            // Column 5
            col = a.c5;
            col.v -= L0.v * L0.v;
            col.v -= L1.v * L1.v;
            col.v -= L2.v * L2.v;
            col.v -= L3.v * L3.v;
            col.v -= L4.v * L4.v;
            col.xyz = double3.zero;
            col.w = 0.0;
            col.u = 0.0;
            var p5 = math.max(col.v, delta);
            col.v = p5;
            var L5 = col * math.rsqrt(p5);

            return double6x6.from_cols(L0, L1, L2, L3, L4, L5);
        }
    }
}
