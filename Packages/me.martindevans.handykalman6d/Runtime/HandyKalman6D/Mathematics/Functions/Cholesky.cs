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
            var a00 = a.c0.x;
            if (!(a00 > 0.0))
                return false;
            var l00 = math.sqrt(a00);
            var L0 = a.c0 / l00;

            // Column 1
            var col = a.c1;
            col -= L0 * L0.y;   // L[1,0] = L0.y
            col.x = 0.0;
            var d11 = col.y;
            if (!(d11 > 0.0))
                return false;
            var l11 = math.sqrt(d11);
            var L1 = col / l11;

            // Column 2
            col = a.c2;
            col -= L0 * L0.z;   // L[2,0] = L0.z
            col -= L1 * L1.z;   // L[2,1] = L1.z
            col.x = 0.0;
            col.y = 0.0;
            var d22 = col.z;
            if (!(d22 > 0.0))
                return false;
            var l22 = math.sqrt(d22);
            var L2 = col / l22;

            // Column 3
            col = a.c3;
            col -= L0 * L0.w;   // L[3,0] = L0.w
            col -= L1 * L1.w;   // L[3,1] = L1.w
            col -= L2 * L2.w;   // L[3,2] = L2.w
            col.x = 0.0;
            col.y = 0.0;
            col.z = 0.0;
            var d33 = col.w;
            if (!(d33 > 0.0)) return false;
            var l33 = math.sqrt(d33);
            var L3 = col / l33;

            // Column 4
            col = a.c4;
            col -= L0 * L0.u;   // L[4,0] = L0.u
            col -= L1 * L1.u;   // L[4,1] = L1.u
            col -= L2 * L2.u;   // L[4,2] = L2.u
            col -= L3 * L3.u;   // L[4,3] = L3.u
            col.x = 0.0;
            col.y = 0.0;
            col.z = 0.0;
            col.w = 0.0;
            var d44 = col.u;
            if (!(d44 > 0.0))
                return false;
            var l44 = math.sqrt(d44);
            var L4 = col / l44;

            // Column 5
            col = a.c5;
            col -= L0 * L0.v;   // L[5,0] = L0.v
            col -= L1 * L1.v;   // L[5,1] = L1.v
            col -= L2 * L2.v;   // L[5,2] = L2.v
            col -= L3 * L3.v;   // L[5,3] = L3.v
            col -= L4 * L4.v;   // L[5,4] = L4.v
            col.x = 0.0;
            col.y = 0.0;
            col.z = 0.0;
            col.w = 0.0;
            col.u = 0.0;
            var d55 = col.v;
            if (!(d55 > 0.0))
                return false;
            var l55 = math.sqrt(d55);
            var L5 = col / l55;

            l = double6x6.from_cols(L0, L1, L2, L3, L4, L5);
            return true;
        }
    }
}
