using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

using static Unity.Mathematics.math;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 schur_inverse(float6x6 a)
        {
            // Split a into 3x3 blocks:
            //   a = [ a11 a12 ]
            //       [ a21 a22 ]
            // and invert via the Schur complement, so only 3x3 inverses are needed.
            // Requires a11 to be invertible, which holds for positive-definite
            // matrices (e.g. innovation covariances S = H·P·Hᵀ + R with
            // positive-definite R).
            var a11 = new float3x3(
                a.c0.xyz,
                a.c1.xyz,
                a.c2.xyz
            );
            var a12 = new float3x3(
                a.c3.xyz,
                a.c4.xyz,
                a.c5.xyz
            );
            var a21 = new float3x3(
                a.c0.wuv,
                a.c1.wuv,
                a.c2.wuv
            );
            var a22 = new float3x3(
                a.c3.wuv,
                a.c4.wuv,
                a.c5.wuv
            );

            var a11inv = math.inverse(a11);

            var s = a22 - mul(a21, mul(a11inv, a12));
            var sinv = math.inverse(s);
            var t = mul(mul(a11inv, a12), sinv);

            var top_left = a11inv + mul(t, mul(a21, a11inv));
            var top_right = -t;
            var bottom_left = -mul(sinv, mul(a21, a11inv));
            var bottom_right = sinv;

            return from_cols(
                new float6(top_left.c0.xyz, bottom_left.c0.xyz),
                new float6(top_left.c1.xyz, bottom_left.c1.xyz),
                new float6(top_left.c2.xyz, bottom_left.c2.xyz),
                new float6(top_right.c0.xyz, bottom_right.c0.xyz),
                new float6(top_right.c1.xyz, bottom_right.c1.xyz),
                new float6(top_right.c2.xyz, bottom_right.c2.xyz)
            );
        }

        // Pivot / column magnitude below which we treat the matrix as singular.
        // 1e-12f is safe for float32 inputs; bump to ~1e-6f if your matrix
        // contains accumulated noise and you want tolerance.
        private const float kInverseEpsilon = 1e-12f;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe float6x6 inverse(float6x6 m)
        {
            var mPtr = (float*)&m;

            var inv = float6x6.identity;
            var invPtr = (float*)&inv;

            for (var i = 0; i < 6; i++)
            {
                // Get pointer to column i
                var coliPtr = mPtr + i * 6;

                // Partial pivoting: largest |a[r][i]| for r >= i.
                var pivot = i;
                var best = math.abs(coliPtr[i]);

                if (best <= kInverseEpsilon)
                    return default;

                for (var r = i + 1; r < 6; r++)
                {
                    var v = math.abs(coliPtr[r]);
                    if (v > best)
                    {
                        best = v;
                        pivot = r;
                    }
                }

                if (pivot != i)
                {
                    SwapRows(mPtr, i, pivot);
                    SwapRows(invPtr, i, pivot);
                }

                // Normalize the pivot row so a[i][i] == 1.
                var invPivot = 1f / coliPtr[i];
                ScaleRow(mPtr, i, invPivot);
                ScaleRow(invPtr, i, invPivot);

                // Eliminate column i from every other row.
                for (var r = 0; r < 6; r++)
                {
                    if (r == i)
                        continue;

                    var f = coliPtr[r];
                    if (f == 0f)
                        continue;

                    AXPYRow(mPtr, r, i, -f);
                    AXPYRow(invPtr, r, i, -f);
                }
            }

            return inv;
        }

        // ---- Raw row operations -----------------------------------------------------
        // Storage is column-major: element (row, col) is at m[col * 6 + row].
        // A "row" operation therefore walks across all 6 columns at stride 6.

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void SwapRows(float* m, int r0, int r1)
        {
            if (r0 == r1)
                return;

            for (var c = 0; c < 6; c++)
            {
                var col = m + c * 6;
                (col[r0], col[r1]) = (col[r1], col[r0]);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void ScaleRow(float* m, int r, float s)
        {
            for (var c = 0; c < 6; c++)
                m[c * 6 + r] *= s;
        }

        // row[dst] += f * row[src]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void AXPYRow(float* m, int dst, int src, float f)
        {
            for (var c = 0; c < 6; c++)
            {
                var col = m + c * 6;
                col[dst] += f * col[src];
            }
        }
    }
}