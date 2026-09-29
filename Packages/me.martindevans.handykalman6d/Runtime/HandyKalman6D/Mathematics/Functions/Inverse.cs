using HandyKalman6D.Mathematics.Matrices;
using System.Runtime.CompilerServices;
using Unity.Burst;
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
        /// <param name="input"></param>
        /// <param name="inv"></param>
        /// <returns></returns>
        public static void inverse(in double6x6 input, out double6x6 inv)
        {
            var work = input;

            unsafe
            {
                var workPtr = &work;
                var workDblPtr = (double*)workPtr;

                inv = double6x6.identity;
                fixed (double6x6* invMatPtr = &inv)
                {
                    var invPtr = (double*)invMatPtr;

                    for (var i = 0; i < 6; i++)
                    {
                        // Get pointer to column i
                        var coliPtr = workDblPtr + i * 6;

                        // Partial pivoting: largest |a[r][i]| for r >= i.
                        var pivot = i;
                        var best = math.abs(coliPtr[i]);
                        for (var r = i + 1; r < 6; r++)
                        {
                            var v = math.abs(coliPtr[r]);
                            if (v > best)
                            {
                                best = v;
                                pivot = r;
                            }
                        }

                        if (best <= kInverseEpsilon)
                        {
                            inv = default;
                            return;
                        }

                        if (pivot != i)
                        {
                            SwapRows(workDblPtr, i, pivot);
                            SwapRows(invPtr, i, pivot);
                        }

                        // Normalize the pivot row so a[i][i] == 1.
                        var invPivot = 1f / coliPtr[i];
                        ScaleRow(workDblPtr, i, invPivot);
                        ScaleRow(invPtr, i, invPivot);

                        // Eliminate column i from every other row.
                        for (var r = 0; r < 6; r++)
                        {
                            if (r == i)
                                continue;

                            var f = coliPtr[r];
                            if (f == 0f)
                                continue;

                            AXPYRow(workDblPtr, r, i, -f);
                            AXPYRow(invPtr, r, i, -f);
                        }
                    }
                }
            }
        }

        #region helpers
        // ---- Raw row operations -----------------------------------------------------
        // Storage is column-major: element (row, col) is at m[col * 6 + row].
        // A "row" operation therefore walks across all 6 columns at stride 6.

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void SwapRows(double* m, int r0, int r1)
        {
            if (r0 != r1)
            {
                for (var c = 0; c < 6; c++)
                {
                    var col = m + c * 6;
                    (col[r0], col[r1]) = (col[r1], col[r0]);
                }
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
        #endregion


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric3x3 inverse(in doubleSymmetric3x3 m)
        {
            inverse(in m, out var r);
            return r;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void inverse(in doubleSymmetric3x3 m, out doubleSymmetric3x3 r)
        {
            // m = [ a b c ]
            //     [ b d e ]
            //     [ c e f ]
            var a = m.s00;
            var b = m.s10;
            var c = m.s20;
            var d = m.s11;
            var e = m.s21;
            var f = m.s22;

            // 2x2 cofactors
            var c00 = d * f - e * e;
            var c01 = c * e - b * f;
            var c02 = b * e - c * d;
            var c11 = a * f - c * c;
            var c12 = b * c - a * e;
            var c22 = a * d - b * b;

            // det = a*C00 + b*C01 + c*C02   (first-row expansion)
            var det = a * c00 + b * c01 + c * c02;
            var invDet = 1.0 / det;

            r = new doubleSymmetric3x3(
                c00 * invDet,
                c01 * invDet,
                c11 * invDet,
                c02 * invDet,
                c12 * invDet,
                c22 * invDet
            );
        }


        /// <summary>
        /// Returns the inverse of this diagonal matrix, i.e. a diagonal matrix
        /// whose entries are the reciprocals of this one's entries.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleDiagonal6x6 inverse(doubleDiagonal6x6 m)
        {
            return new doubleDiagonal6x6(
                math.rcp(new double4(
                    m.d00,
                    m.d11,
                    m.d22,
                    m.d33
                )),
                math.rcp(new double2(
                    m.d44,
                    m.d55
                ))
            );
        }
    }
}