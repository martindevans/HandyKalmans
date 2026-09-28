using System.Runtime.CompilerServices;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Burst;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics
{
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 matmul_abat(in double6x6 a, in doubleSymmetric6x6 b)
        {
            matmul_abat(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in double6x6 a, in doubleSymmetric6x6 b, out doubleSymmetric6x6 c)
        {
            var c0 = mul_col(a, new double6(b.s00, b.s10, b.s20, b.s30, b.s40, b.s50));
            var c1 = mul_col(a, new double6(b.s10, b.s11, b.s21, b.s31, b.s41, b.s51));
            var c2 = mul_col(a, new double6(b.s20, b.s21, b.s22, b.s32, b.s42, b.s52));
            var c3 = mul_col(a, new double6(b.s30, b.s31, b.s32, b.s33, b.s43, b.s53));
            var c4 = mul_col(a, new double6(b.s40, b.s41, b.s42, b.s43, b.s44, b.s54));
            var c5 = mul_col(a, new double6(b.s50, b.s51, b.s52, b.s53, b.s54, b.s55));

            var r0 = new double6(c0.x, c1.x, c2.x, c3.x, c4.x, c5.x);
            var r1 = new double6(c0.y, c1.y, c2.y, c3.y, c4.y, c5.y);
            var r2 = new double6(c0.z, c1.z, c2.z, c3.z, c4.z, c5.z);
            var r3 = new double6(c0.w, c1.w, c2.w, c3.w, c4.w, c5.w);
            var r4 = new double6(c0.u, c1.u, c2.u, c3.u, c4.u, c5.u);
            var r5 = new double6(c0.v, c1.v, c2.v, c3.v, c4.v, c5.v);

            var a0 = new double6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x);
            var a1 = new double6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y);
            var a2 = new double6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z);
            var a3 = new double6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w);
            var a4 = new double6(a.c0.u, a.c1.u, a.c2.u, a.c3.u, a.c4.u, a.c5.u);
            var a5 = new double6(a.c0.v, a.c1.v, a.c2.v, a.c3.v, a.c4.v, a.c5.v);

            c = new doubleSymmetric6x6(
                csum(r0 * a0),
                csum(r1 * a0), csum(r1 * a1),
                csum(r2 * a0), csum(r2 * a1), csum(r2 * a2),
                csum(r3 * a0), csum(r3 * a1), csum(r3 * a2), csum(r3 * a3),
                csum(r4 * a0), csum(r4 * a1), csum(r4 * a2), csum(r4 * a3), csum(r4 * a4),
                csum(r5 * a0), csum(r5 * a1), csum(r5 * a2), csum(r5 * a3), csum(r5 * a4), csum(r5 * a5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x6 a, double6 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                r = mad(a.c3, col.w, r);
                r = mad(a.c4, col.u, r);
                r = mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul_abat(in double6x6 a, in double6x6 b)
        {
            matmul_abat(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in double6x6 a, in double6x6 b, out double6x6 c)
        {
            // C = A * B
            var C = default(double6x6);
            C.c0 = mul_col(a, b.c0);
            C.c1 = mul_col(a, b.c1);
            C.c2 = mul_col(a, b.c2);
            C.c3 = mul_col(a, b.c3);
            C.c4 = mul_col(a, b.c4);
            C.c5 = mul_col(a, b.c5);

            // Rows of A (each a double6)
            var a0 = new double6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x);
            var a1 = new double6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y);
            var a2 = new double6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z);
            var a3 = new double6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w);
            var a4 = new double6(a.c0.u, a.c1.u, a.c2.u, a.c3.u, a.c4.u, a.c5.u);
            var a5 = new double6(a.c0.v, a.c1.v, a.c2.v, a.c3.v, a.c4.v, a.c5.v);

            // Columns of C * transpose(A)
            c = default;
            c.c0 = mul_col(C, a0);
            c.c1 = mul_col(C, a1);
            c.c2 = mul_col(C, a2);
            c.c3 = mul_col(C, a3);
            c.c4 = mul_col(C, a4);
            c.c5 = mul_col(C, a5);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x6 a, double6 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                r = mad(a.c3, col.w, r);
                r = mad(a.c4, col.u, r);
                r = mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul_abat(in double6x3 a, in double3x3 b)
        {
            matmul_abat(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in double6x3 a, in double3x3 b, out double6x6 c)
        {
            // C = A * B   (6x3)
            var c0 = mul_col(a, b.c0);
            var c1 = mul_col(a, b.c1);
            var c2 = mul_col(a, b.c2);

            var C = default(double6x3);
            C.c0 = c0;
            C.c1 = c1;
            C.c2 = c2;

            // Rows of A (each a double3)
            var a0 = new double3(a.c0.x, a.c1.x, a.c2.x);
            var a1 = new double3(a.c0.y, a.c1.y, a.c2.y);
            var a2 = new double3(a.c0.z, a.c1.z, a.c2.z);
            var a3 = new double3(a.c0.w, a.c1.w, a.c2.w);
            var a4 = new double3(a.c0.u, a.c1.u, a.c2.u);
            var a5 = new double3(a.c0.v, a.c1.v, a.c2.v);

            // Result = C * transpose(A).  Its columns are C * transpose(rows of A).
            var r0 = mul_col(C, a0);
            var r1 = mul_col(C, a1);
            var r2 = mul_col(C, a2);
            var r3 = mul_col(C, a3);
            var r4 = mul_col(C, a4);
            var r5 = mul_col(C, a5);

            c = default;
            c.c0 = r0;
            c.c1 = r1;
            c.c2 = r2;
            c.c3 = r3;
            c.c4 = r4;
            c.c5 = r5;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x3 a, double3 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 matmul_abat(in double6x3 a, in doubleSymmetric3x3 b)
        {
            matmul_abat(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in double6x3 a, in doubleSymmetric3x3 b, out doubleSymmetric6x6 c)
        {
            // C = A * B   (6x3)
            var c0 = mul_col(a, new double3(b.s00, b.s10, b.s20));
            var c1 = mul_col(a, new double3(b.s10, b.s11, b.s21));
            var c2 = mul_col(a, new double3(b.s20, b.s21, b.s22));

            // Rows of C (each a double3)
            var r0 = new double3(c0.x, c1.x, c2.x);
            var r1 = new double3(c0.y, c1.y, c2.y);
            var r2 = new double3(c0.z, c1.z, c2.z);
            var r3 = new double3(c0.w, c1.w, c2.w);
            var r4 = new double3(c0.u, c1.u, c2.u);
            var r5 = new double3(c0.v, c1.v, c2.v);

            // Rows of A (each a double3)
            var a0 = new double3(a.c0.x, a.c1.x, a.c2.x);
            var a1 = new double3(a.c0.y, a.c1.y, a.c2.y);
            var a2 = new double3(a.c0.z, a.c1.z, a.c2.z);
            var a3 = new double3(a.c0.w, a.c1.w, a.c2.w);
            var a4 = new double3(a.c0.u, a.c1.u, a.c2.u);
            var a5 = new double3(a.c0.v, a.c1.v, a.c2.v);

            // Result = C * transpose(A); symmetric because B is.
            c = new doubleSymmetric6x6(
                math.csum(r0 * a0),
                math.csum(r1 * a0), math.csum(r1 * a1),
                math.csum(r2 * a0), math.csum(r2 * a1), math.csum(r2 * a2),
                math.csum(r3 * a0), math.csum(r3 * a1), math.csum(r3 * a2), math.csum(r3 * a3),
                math.csum(r4 * a0), math.csum(r4 * a1), math.csum(r4 * a2), math.csum(r4 * a3), math.csum(r4 * a4),
                math.csum(r5 * a0), math.csum(r5 * a1), math.csum(r5 * a2), math.csum(r5 * a3), math.csum(r5 * a4), math.csum(r5 * a5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x3 a, double3 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul_abat(in double6x4 a, in double4x4 b)
        {
            matmul_abat(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in double6x4 a, in double4x4 b, out double6x6 c)
        {
            // C = A * B   (6x4)
            var C = default(double6x4);
            C.c0 = mul_col(a, b.c0);
            C.c1 = mul_col(a, b.c1);
            C.c2 = mul_col(a, b.c2);
            C.c3 = mul_col(a, b.c3);

            // Rows of A (each a double4)
            var a0 = new double4(a.c0.x, a.c1.x, a.c2.x, a.c3.x);
            var a1 = new double4(a.c0.y, a.c1.y, a.c2.y, a.c3.y);
            var a2 = new double4(a.c0.z, a.c1.z, a.c2.z, a.c3.z);
            var a3 = new double4(a.c0.w, a.c1.w, a.c2.w, a.c3.w);
            var a4 = new double4(a.c0.u, a.c1.u, a.c2.u, a.c3.u);
            var a5 = new double4(a.c0.v, a.c1.v, a.c2.v, a.c3.v);

            // Columns of C * transpose(A)
            c = default;
            c.c0 = mul_col(C, a0);
            c.c1 = mul_col(C, a1);
            c.c2 = mul_col(C, a2);
            c.c3 = mul_col(C, a3);
            c.c4 = mul_col(C, a4);
            c.c5 = mul_col(C, a5);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x4 a, double4 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                r = mad(a.c3, col.w, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric3x3 matmul_abat(in SpecialMatrixH h, in doubleSymmetric6x6 b)
        {
            matmul_abat(in h, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in SpecialMatrixH _, in doubleSymmetric6x6 b, out doubleSymmetric3x3 c)
        {
            // H  = [ I_3  0 ]   (3x6)
            // HT = [ I_3 ]      (6x3)
            //      [  0  ]
            //
            // H * B * HT is exactly the upper-left 3x3 block of B,
            // and since B is symmetric, so is that block.
            //
            //   result = [ s00  s10  s20 ]
            //            [ s10  s11  s21 ]
            //            [ s20  s21  s22 ]

            c = new doubleSymmetric3x3(
                b.s00,
                b.s10, b.s11,
                b.s20, b.s21, b.s22);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 matmul_abat(in SpecialMatrixFConstantVelocity a, in doubleSymmetric6x6 b)
        {
            matmul_abat(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul_abat(in SpecialMatrixFConstantVelocity a, in doubleSymmetric6x6 b, out doubleSymmetric6x6 c)
        {
            // F  = [ I   dt*I ]
            //      [ 0   I    ]
            //
            // F * B * FT, partitioning B into (position, velocity) blocks:
            //
            //   Cpp = Bpp + dt*(Bpv + Bpv^T) + dt^2*Bvv
            //   Cpv = Bpv + dt*Bvv
            //   Cvv = Bvv
            //
            // The result is symmetric because B is symmetric.

            var dt = a.dt;
            var dt2 = dt * dt;

            c = new doubleSymmetric6x6(
                b.s00 + dt * (b.s30 + b.s30) + dt2 * b.s33,
                b.s10 + dt * (b.s40 + b.s31) + dt2 * b.s43, b.s11 + dt * (b.s41 + b.s41) + dt2 * b.s44,
                b.s20 + dt * (b.s50 + b.s32) + dt2 * b.s53, b.s21 + dt * (b.s51 + b.s42) + dt2 * b.s54, b.s22 + dt * (b.s52 + b.s52) + dt2 * b.s55,
                b.s30 + dt * b.s33,                         b.s31 + dt * b.s43,                         b.s32 + dt * b.s53,                         b.s33,
                b.s40 + dt * b.s43,                         b.s41 + dt * b.s44,                         b.s42 + dt * b.s54,                         b.s43, b.s44,
                b.s50 + dt * b.s53,                         b.s51 + dt * b.s54,                         b.s52 + dt * b.s55,                         b.s53, b.s54, b.s55
            );
        }
    }
}
