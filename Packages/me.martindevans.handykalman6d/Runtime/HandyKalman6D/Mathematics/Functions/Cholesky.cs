using HandyKalman6D.Mathematics.Matrices;
using Unity.Burst;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        /// <summary>
        /// Attempts Cholesky decomposition A = L * L^T.
        /// L is lower triangular. Returns false if A is not positive-definite.
        /// Only the lower triangle of A is used.
        /// </summary>
        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static bool cholesky(in double6x6 a, out double6x6 l)
        {
            l = double6x6.zero;

            if (!a.IsFinite())
                return false;

            // Column 0
            if (a.c0.x <= 0.0)
                return false;
            var L0 = a.c0 * math.rsqrt(a.c0.x);

            // Column 1
            var col = a.c1;
            col.xyzw -= L0.xyzw * L0.y;
            col.uv -= L0.uv * L0.y;
            col.x = 0.0;
            if (col.y <= 0.0)
                return false;
            var L1 = col / math.sqrt(col.y);

            // Column 2
            col = a.c2;

            col.xyzw -= L0.xyzw * L0.z;
            col.uv -= L0.uv * L0.z;

            col.xyzw -= L1.xyzw * L1.z;
            col.uv -= L1.uv * L1.z;

            col.x = 0.0;
            col.y = 0.0;
            if (col.z <= 0.0)
                return false;
            var L2 = col * math.rsqrt(col.z);

            // Column 3
            col = a.c3;

            col.wuv -= L0.wuv * L0.w;
            col.wuv -= L1.wuv * L1.w;
            col.wuv -= L2.wuv * L2.w;
            col.xyz = double3.zero;
            if (col.w <= 0.0)
                return false;
            var L3 = col * math.rsqrt(col.w);

            // Column 4
            col = a.c4;
            col.wuv -= L0.wuv * L0.u;
            col.wuv -= L1.wuv * L1.u;
            col.wuv -= L2.wuv * L2.u;
            col.wuv -= L3.wuv * L3.u;
            col.xyzw = double4.zero;
            if (col.u <= 0.0)
                return false;
            var L4 = col * math.rsqrt(col.u);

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
            if (col.v <= 0.0)
                return false;
            var L5 = col * math.rsqrt(col.v);

            l = double6x6.from_cols(L0, L1, L2, L3, L4, L5);
            return true;
        }
    }
}
