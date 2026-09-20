using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        // Pivot / column magnitude below which we treat the matrix as singular.
        // 1e-12f is safe for float32 inputs; bump to ~1e-6f if your matrix
        // contains accumulated noise and you want tolerance.
        private const float kInverseEpsilon = 1e-12f;

        /// <summary>
        /// General purpose 6x6 inverse
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static unsafe float6x6 inverse(in float6x6 m)
        {
            fixed (float6x6* mmPtr = &m)
            {
                var mPtr = (float*)mmPtr;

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