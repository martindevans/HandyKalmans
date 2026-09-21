using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        // Pivot / column magnitude below which we treat the matrix as singular.
        // 1e-12f is safe for double32 inputs; bump to ~1e-6f if your matrix
        // contains accumulated noise and you want tolerance.
        private const float kInverseEpsilon = 1e-12f;

        /// <summary>
        /// General purpose 6x6 inverse
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 inverse(in double6x6 m)
        {
            inverse(in m, out var i);
            return i;
        }

        /// <summary>
        /// General purpose 6x6 inverse
        /// </summary>
        /// <param name="m"></param>
        /// <param name="inv"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void inverse(in double6x6 m, out double6x6 inv)
        {
            unsafe
            {
                fixed (double6x6* mmPtr = &m)
                {
                    var mPtr = (double*)mmPtr;

                    inv = double6x6.identity;
                    fixed (double6x6* invMatPtr = &inv)
                    {
                        var invPtr = (double*)invMatPtr;

                        for (var i = 0; i < 6; i++)
                        {
                            // Get pointer to column i
                            var coliPtr = mPtr + i * 6;

                            // Partial pivoting: largest |a[r][i]| for r >= i.
                            var pivot = i;
                            var best = math.abs(coliPtr[i]);

                            if (best <= kInverseEpsilon)
                            {
                                inv = default;
                                return;
                            }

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
                    }
                }
            }
        }

        // ---- Raw row operations -----------------------------------------------------
        // Storage is column-major: element (row, col) is at m[col * 6 + row].
        // A "row" operation therefore walks across all 6 columns at stride 6.

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void SwapRows(double* m, int r0, int r1)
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
        private static unsafe void ScaleRow(double* m, int r, double s)
        {
            for (var c = 0; c < 6; c++)
                m[c * 6 + r] *= s;
        }

        // row[dst] += f * row[src]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void AXPYRow(double* m, int dst, int src, double f)
        {
            for (var c = 0; c < 6; c++)
            {
                var col = m + c * 6;
                col[dst] += f * col[src];
            }
        }
    }
}