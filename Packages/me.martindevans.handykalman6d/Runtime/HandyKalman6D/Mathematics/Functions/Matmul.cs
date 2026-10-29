using System.Runtime.CompilerServices;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Burst;
using Unity.Mathematics;

using static Unity.Mathematics.math;

namespace HandyKalman6D.Mathematics
{
    [BurstCompile]
    public static partial class Mathematics
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 matmul(in double6x6 a, in double6x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x6 a, in double6x1 b, out double6x1 c)
        {
            var r = a.c0 * b.c0.x;
            r = mad(a.c1, b.c0.y, r);
            r = mad(a.c2, b.c0.z, r);
            r = mad(a.c3, b.c0.w, r);
            r = mad(a.c4, b.c0.u, r);
            r = mad(a.c5, b.c0.v, r);
            c = double6x1.from_cols(r);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 matmul(in doubleSymmetric6x6 a, in double6x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in doubleSymmetric6x6 a, in double6x1 b, out double6x1 c)
        {
            var r = new double6(a.s00, a.s10, a.s20, a.s30, a.s40, a.s50) * b.c0.x;
            r = mad(new double6(a.s10, a.s11, a.s21, a.s31, a.s41, a.s51), b.c0.y, r);
            r = mad(new double6(a.s20, a.s21, a.s22, a.s32, a.s42, a.s52), b.c0.z, r);
            r = mad(new double6(a.s30, a.s31, a.s32, a.s33, a.s43, a.s53), b.c0.w, r);
            r = mad(new double6(a.s40, a.s41, a.s42, a.s43, a.s44, a.s54), b.c0.u, r);
            r = mad(new double6(a.s50, a.s51, a.s52, a.s53, a.s54, a.s55), b.c0.v, r);
            c = double6x1.from_cols(r);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x6 a, in double6x6 b, out double6x6 c)
        {
            c = from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3),
                mul_col(a, b.c4),
                mul_col(a, b.c5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x6 a, double6 col)
            {
                // var r = a.c0 * col.x;
                var xyzw = a.c0.xyzw * col.x;
                var uv = a.c0.uv * col.x;

                // r = mad(a.c1, col.y, r);
                xyzw = math.mad(a.c1.xyzw, col.y, xyzw);
                uv = math.mad(a.c1.uv, col.y, uv);

                //r = mad(a.c2, col.z, r);
                xyzw = math.mad(a.c2.xyzw, col.z, xyzw);
                uv = math.mad(a.c2.uv, col.z, uv);

                //r = mad(a.c3, col.w, r);
                xyzw = math.mad(a.c3.xyzw, col.w, xyzw);
                uv = math.mad(a.c3.uv, col.w, uv);

                //r = mad(a.c4, col.u, r);
                xyzw = math.mad(a.c4.xyzw, col.u, xyzw);
                uv = math.mad(a.c4.uv, col.u, uv);

                //r = mad(a.c5, col.v, r);
                xyzw = math.mad(a.c5.xyzw, col.v, xyzw);
                uv = math.mad(a.c5.uv, col.v, uv);

                return new()
                {
                    xyzw = xyzw,
                    uv = uv
                };
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x6 a, in doubleSymmetric6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x6 a, in doubleSymmetric6x6 b, out double6x6 c)
        {
            c = from_cols(
                mul_col(a, new double6(b.s00, b.s10, b.s20, b.s30, b.s40, b.s50)),
                mul_col(a, new double6(b.s10, b.s11, b.s21, b.s31, b.s41, b.s51)),
                mul_col(a, new double6(b.s20, b.s21, b.s22, b.s32, b.s42, b.s52)),
                mul_col(a, new double6(b.s30, b.s31, b.s32, b.s33, b.s43, b.s53)),
                mul_col(a, new double6(b.s40, b.s41, b.s42, b.s43, b.s44, b.s54)),
                mul_col(a, new double6(b.s50, b.s51, b.s52, b.s53, b.s54, b.s55))
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(double6x6 a, double6 col)
            {
                var xyzw = a.c0.xyzw * col.x;
                var uv = a.c0.uv * col.x;

                xyzw = math.mad(a.c1.xyzw, col.y, xyzw);
                uv = math.mad(a.c1.uv, col.y, uv);

                xyzw = math.mad(a.c2.xyzw, col.z, xyzw);
                uv = math.mad(a.c2.uv, col.z, uv);

                xyzw = math.mad(a.c3.xyzw, col.w, xyzw);
                uv = math.mad(a.c3.uv, col.w, uv);

                xyzw = math.mad(a.c4.xyzw, col.u, xyzw);
                uv = math.mad(a.c4.uv, col.u, uv);

                xyzw = math.mad(a.c5.xyzw, col.v, xyzw);
                uv = math.mad(a.c5.uv, col.v, uv);

                return new()
                {
                    xyzw = xyzw,
                    uv = uv
                };
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in double3x6 a, in double6x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double3x6 a, in double6x1 b, out double3x1 c)
        {
            var r = a.c0 * b.c0.x;
            r = math.mad(a.c1, b.c0.y, r);
            r = math.mad(a.c2, b.c0.z, r);
            r = math.mad(a.c3, b.c0.w, r);
            r = math.mad(a.c4, b.c0.u, r);
            r = math.mad(a.c5, b.c0.v, r);
            c = new double3x1(r);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in SpecialMatrixHPosition a, in double6x1 b)
        {
            return new double3x1(new double3(b.c0.x, b.c0.y, b.c0.z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 matmul(in SpecialMatrixHPosition a, in double6x6 b)
        {
            return double3x6.from_cols(
                new double3(b.c0.x, b.c0.y, b.c0.z),
                new double3(b.c1.x, b.c1.y, b.c1.z),
                new double3(b.c2.x, b.c2.y, b.c2.z),
                new double3(b.c3.x, b.c3.y, b.c3.z),
                new double3(b.c4.x, b.c4.y, b.c4.z),
                new double3(b.c5.x, b.c5.y, b.c5.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 matmul(in SpecialMatrixHPosition a, in doubleSymmetric6x6 b)
        {
            return double3x6.from_cols(
                new double3(b.s00, b.s10, b.s20),
                new double3(b.s10, b.s11, b.s21),
                new double3(b.s20, b.s21, b.s22),
                new double3(b.s30, b.s31, b.s32),
                new double3(b.s40, b.s41, b.s42),
                new double3(b.s50, b.s51, b.s52)
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in double6x6 a, in SpecialMatrixHTranspose b)
        {
            return double6x3.from_cols(a.c0, a.c1, a.c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in doubleSymmetric6x6 a, in SpecialMatrixHTranspose b)
        {
            return double6x3.from_cols(
                new double6(a.s00, a.s10, a.s20, a.s30, a.s40, a.s50),
                new double6(a.s10, a.s11, a.s21, a.s31, a.s41, a.s51),
                new double6(a.s20, a.s21, a.s22, a.s32, a.s42, a.s52)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in double3x6 a, in SpecialMatrixHTranspose b)
        {
            return new double3x3(a.c0, a.c1, a.c2);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in SpecialMatrixHPosition a, in double6x3 b)
        {
            return new double3x3
            {
                c0 = b.c0.xyz,
                c1 = b.c1.xyz,
                c2 = b.c2.xyz,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x3 a, in SpecialMatrixHPosition b)
        {
            return from_cols(a.c0, a.c1, a.c2, default, default, default);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 matmul(in SpecialMatrixFConstantVelocity a, in double6x1 b)
        {
            var mad = math.mad(b.c0.wuv, a.dt, b.c0.xyz);

            // F * (p, v) == (p + v * dt, v)
            return double6x1.from_cols(new double6(
                mad.x,
                mad.y,
                mad.z,
                b.c0.w,
                b.c0.u,
                b.c0.v
            ));
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 matmul(in double3x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double3x6 a, in double6x6 b, out double3x6 c)
        {
            c = double3x6.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3),
                mul_col(a, b.c4),
                mul_col(a, b.c5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double3 mul_col(in double3x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 matmul(in double3x6 a, in doubleSymmetric6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double3x6 a, in doubleSymmetric6x6 b, out double3x6 c)
        {
            c = double3x6.from_cols(
                mul_col(a, new double6(b.s00, b.s10, b.s20, b.s30, b.s40, b.s50)),
                mul_col(a, new double6(b.s10, b.s11, b.s21, b.s31, b.s41, b.s51)),
                mul_col(a, new double6(b.s20, b.s21, b.s22, b.s32, b.s42, b.s52)),
                mul_col(a, new double6(b.s30, b.s31, b.s32, b.s33, b.s43, b.s53)),
                mul_col(a, new double6(b.s40, b.s41, b.s42, b.s43, b.s44, b.s54)),
                mul_col(a, new double6(b.s50, b.s51, b.s52, b.s53, b.s54, b.s55))
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double3 mul_col(in double3x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 matmul(in double4x6 a, in doubleSymmetric6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double4x6 a, in doubleSymmetric6x6 b, out double4x6 c)
        {
            c = double4x6.from_cols(
                mul_col(a, new double6(b.s00, b.s10, b.s20, b.s30, b.s40, b.s50)),
                mul_col(a, new double6(b.s10, b.s11, b.s21, b.s31, b.s41, b.s51)),
                mul_col(a, new double6(b.s20, b.s21, b.s22, b.s32, b.s42, b.s52)),
                mul_col(a, new double6(b.s30, b.s31, b.s32, b.s33, b.s43, b.s53)),
                mul_col(a, new double6(b.s40, b.s41, b.s42, b.s43, b.s44, b.s54)),
                mul_col(a, new double6(b.s50, b.s51, b.s52, b.s53, b.s54, b.s55))
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double4 mul_col(in double4x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in double3x6 a, in double6x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double3x6 a, in double6x3 b, out double3x3 c)
        {
            c = new double3x3(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double3 mul_col(in double3x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in double6x6 a, in double6x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x6 a, in double6x3 b, out double6x3 c)
        {
            c = double6x3.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x6 a, in double6 col)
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
        public static double6x3 matmul(in doubleSymmetric6x6 a, in double6x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in doubleSymmetric6x6 a, in double6x3 b, out double6x3 c)
        {
            c = double6x3.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in doubleSymmetric6x6 a, in double6 col)
            {
                var r = new double6(a.s00, a.s10, a.s20, a.s30, a.s40, a.s50) * col.x;
                r = mad(new double6(a.s10, a.s11, a.s21, a.s31, a.s41, a.s51), col.y, r);
                r = mad(new double6(a.s20, a.s21, a.s22, a.s32, a.s42, a.s52), col.z, r);
                r = mad(new double6(a.s30, a.s31, a.s32, a.s33, a.s43, a.s53), col.w, r);
                r = mad(new double6(a.s40, a.s41, a.s42, a.s43, a.s44, a.s54), col.u, r);
                r = mad(new double6(a.s50, a.s51, a.s52, a.s53, a.s54, a.s55), col.v, r);
                return r;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 matmul(in doubleSymmetric6x6 a, in double6x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in doubleSymmetric6x6 a, in double6x4 b, out double6x4 c)
        {
            c = double6x4.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in doubleSymmetric6x6 a, in double6 col)
            {
                var r = new double6(a.s00, a.s10, a.s20, a.s30, a.s40, a.s50) * col.x;
                r = mad(new double6(a.s10, a.s11, a.s21, a.s31, a.s41, a.s51), col.y, r);
                r = mad(new double6(a.s20, a.s21, a.s22, a.s32, a.s42, a.s52), col.z, r);
                r = mad(new double6(a.s30, a.s31, a.s32, a.s33, a.s43, a.s53), col.w, r);
                r = mad(new double6(a.s40, a.s41, a.s42, a.s43, a.s44, a.s54), col.u, r);
                r = mad(new double6(a.s50, a.s51, a.s52, a.s53, a.s54, a.s55), col.v, r);
                return r;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in doubleSymmetric6x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in doubleSymmetric6x6 a, in double6x6 b, out double6x6 c)
        {
            c = double6x6.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3),
                mul_col(a, b.c4),
                mul_col(a, b.c5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in doubleSymmetric6x6 a, in double6 col)
            {
                var r = new double6(a.s00, a.s10, a.s20, a.s30, a.s40, a.s50) * col.x;
                r = mad(new double6(a.s10, a.s11, a.s21, a.s31, a.s41, a.s51), col.y, r);
                r = mad(new double6(a.s20, a.s21, a.s22, a.s32, a.s42, a.s52), col.z, r);
                r = mad(new double6(a.s30, a.s31, a.s32, a.s33, a.s43, a.s53), col.w, r);
                r = mad(new double6(a.s40, a.s41, a.s42, a.s43, a.s44, a.s54), col.u, r);
                r = mad(new double6(a.s50, a.s51, a.s52, a.s53, a.s54, a.s55), col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x3 a, in double3x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x3 a, in double3x6 b, out double6x6 c)
        {
            c = from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3),
                mul_col(a, b.c4),
                mul_col(a, b.c5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x3 a, in double3 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 matmul(in double6x3 a, in double3x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x3 a, in double3x1 b, out double6x1 c)
        {
            c = new double6x1
            {
                c0 = mul_col(a, b.c0)
            };

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x3 a, in double3 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in double6x3 a, in double3x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x3 a, in double3x3 b, out double6x3 c)
        {
            c = double6x3.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x3 a, in double3 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                return r;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in double6x3 a, in doubleSymmetric3x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x3 a, in doubleSymmetric3x3 b, out double6x3 c)
        {
            c = double6x3.from_cols(
                mul_col(a, new double3(b.s00, b.s10, b.s20)),
                mul_col(a, new double3(b.s10, b.s11, b.s21)),
                mul_col(a, new double3(b.s20, b.s21, b.s22))
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x3 a, in double3 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                return r;
            }
        }


        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static double matmul(in double1x6 a, in double6x1 b)
        {
            return csum(a.r0 * b.c0);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double1x6 matmul(in double1x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double1x6 a, in double6x6 b, out double1x6 c)
        {
            // (a·b)ᵀ = bᵀ·aᵀ, reusing the existing 6x6/6x1 paths.
            c = transpose(matmul(transpose(b), double6x1.from_cols(a.r0)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double1x6 matmul(in double1x6 a, in doubleSymmetric6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double1x6 a, in doubleSymmetric6x6 b, out double1x6 c)
        {
            var v = a.r0;
            c.r0 = new double6(
                csum(v * new double6(b.s00, b.s10, b.s20, b.s30, b.s40, b.s50)),
                csum(v * new double6(b.s10, b.s11, b.s21, b.s31, b.s41, b.s51)),
                csum(v * new double6(b.s20, b.s21, b.s22, b.s32, b.s42, b.s52)),
                csum(v * new double6(b.s30, b.s31, b.s32, b.s33, b.s43, b.s53)),
                csum(v * new double6(b.s40, b.s41, b.s42, b.s43, b.s44, b.s54)),
                csum(v * new double6(b.s50, b.s51, b.s52, b.s53, b.s54, b.s55))
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x1 a, in double1x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x1 a, in double1x6 b, out double6x6 c)
        {
            c = from_cols(
                a.c0 * b.r0.x,
                a.c0 * b.r0.y,
                a.c0 * b.r0.z,
                a.c0 * b.r0.w,
                a.c0 * b.r0.u,
                a.c0 * b.r0.v
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x1 matmul(in double4x6 a, in double6x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double4x6 a, in double6x1 b, out double4x1 c)
        {
            c = double4x1.from_cols(mul_col(a, b.c0));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double4 mul_col(in double4x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 matmul(in double4x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double4x6 a, in double6x6 b, out double4x6 c)
        {
            c = double4x6.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3),
                mul_col(a, b.c4),
                mul_col(a, b.c5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double4 mul_col(in double4x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x4 matmul(in double4x6 a, in double6x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double4x6 a, in double6x4 b, out double4x4 c)
        {
            c = new double4x4(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double4 mul_col(in double4x6 a, in double6 col)
            {
                var r = a.c0 * col.x;
                r = math.mad(a.c1, col.y, r);
                r = math.mad(a.c2, col.z, r);
                r = math.mad(a.c3, col.w, r);
                r = math.mad(a.c4, col.u, r);
                r = math.mad(a.c5, col.v, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 matmul(in double6x6 a, in double6x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x6 a, in double6x4 b, out double6x4 c)
        {
            c = from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x6 a, in double6 col)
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
        public static double6x1 matmul(in double6x4 a, in double4x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x4 a, in double4x1 b, out double6x1 c)
        {
            c = new double6x1 { c0 = mul_col(a, b.c0) };

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x4 a, in double4 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                r = mad(a.c3, col.w, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 matmul(in double6x4 a, in double4x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x4 a, in double4x4 b, out double6x4 c)
        {
            c = double6x4.from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x4 a, in double4 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                r = mad(a.c3, col.w, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x4 a, in double4x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in double6x4 a, in double4x6 b, out double6x6 c)
        {
            c = from_cols(
                mul_col(a, b.c0),
                mul_col(a, b.c1),
                mul_col(a, b.c2),
                mul_col(a, b.c3),
                mul_col(a, b.c4),
                mul_col(a, b.c5)
            );

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static double6 mul_col(in double6x4 a, in double4 col)
            {
                var r = a.c0 * col.x;
                r = mad(a.c1, col.y, r);
                r = mad(a.c2, col.z, r);
                r = mad(a.c3, col.w, r);
                return r;
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in double3x3 a, in double3x1 b)
        {
            return new double3x1(mul(a, b.c0));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in doubleSymmetric3x3 a, in double3x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in doubleSymmetric3x3 a, in double3x1 b, out double3x1 c)
        {
            var r = new double3(a.s00, a.s10, a.s20) * b.c0.x;
            r = math.mad(new double3(a.s10, a.s11, a.s21), b.c0.y, r);
            r = math.mad(new double3(a.s20, a.s21, a.s22), b.c0.z, r);
            c = new double3x1(r);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3 matmul(in doubleSymmetric3x3 a, in double3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
        public static void matmul(in doubleSymmetric3x3 a, in double3 b, out double3 c)
        {
            var r = new double3(a.s00, a.s10, a.s20) * b.x;
            r = math.mad(new double3(a.s10, a.s11, a.s21), b.y, r);
            r = math.mad(new double3(a.s20, a.s21, a.s22), b.z, r);
            c = r;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in double3x3 a, in double3x3 b)
        {
            return mul(a, b);
        }
    }
}

