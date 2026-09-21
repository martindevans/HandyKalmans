using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System.Runtime.CompilerServices;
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

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x6 a, in double6x1 b, out double6x1 c)
        {
            c = double6x1.from_cols(
                a.c0 * b.c0.x
              + a.c1 * b.c0.y
              + a.c2 * b.c0.z
              + a.c3 * b.c0.w
              + a.c4 * b.c0.u
              + a.c5 * b.c0.v
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x6 a, in double6x6 b, out double6x6 c)
        {
            c = from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z + a.c3 * b.c3.w + a.c4 * b.c3.u + a.c5 * b.c3.v,
                a.c0 * b.c4.x + a.c1 * b.c4.y + a.c2 * b.c4.z + a.c3 * b.c4.w + a.c4 * b.c4.u + a.c5 * b.c4.v,
                a.c0 * b.c5.x + a.c1 * b.c5.y + a.c2 * b.c5.z + a.c3 * b.c5.w + a.c4 * b.c5.u + a.c5 * b.c5.v
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in double3x6 a, in double6x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double3x6 a, in double6x1 b, out double3x1 c)
        {
            c = new double3x1(new double3(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v
            ));
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in SpecialMatrixH a, in double6x1 b)
        {
            return new double3x1(new double3(b.c0.x, b.c0.y, b.c0.z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 matmul(in SpecialMatrixH a, in double6x6 b)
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
        public static double6x3 matmul(in double6x6 a, in SpecialMatrixHTranspose b)
        {
            return double6x3.from_cols(a.c0, a.c1, a.c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in double3x6 a, in SpecialMatrixHTranspose b)
        {
            return new double3x3(a.c0, a.c1, a.c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in SpecialMatrixH a, in double6x3 b)
        {
            return from_cols(
                b.c0.xyz,
                b.c1.xyz,
                b.c2.xyz
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x3 a, in SpecialMatrixH b)
        {
            return from_cols(a.c0, a.c1, a.c2, default, default, default);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x6 matmul(in double3x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double3x6 a, in double6x6 b, out double3x6 c)
        {
            c = double3x6.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z + a.c3 * b.c3.w + a.c4 * b.c3.u + a.c5 * b.c3.v,
                a.c0 * b.c4.x + a.c1 * b.c4.y + a.c2 * b.c4.z + a.c3 * b.c4.w + a.c4 * b.c4.u + a.c5 * b.c4.v,
                a.c0 * b.c5.x + a.c1 * b.c5.y + a.c2 * b.c5.z + a.c3 * b.c5.w + a.c4 * b.c5.u + a.c5 * b.c5.v
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in double3x6 a, in double6x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double3x6 a, in double6x3 b, out double3x3 c)
        {
            c = new double3x3(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in double6x6 a, in double6x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x6 a, in double6x3 b, out double6x3 c)
        {
            c = double6x3.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x3 a, in double3x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x3 a, in double3x6 b, out double6x6 c)
        {
            c = from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z,
                a.c0 * b.c4.x + a.c1 * b.c4.y + a.c2 * b.c4.z,
                a.c0 * b.c5.x + a.c1 * b.c5.y + a.c2 * b.c5.z
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 matmul(in double6x3 a, in double3x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x3 a, in double3x1 b, out double6x1 c)
        {
            c = double6x1.from_cols(new double6(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z,
                a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z,
                a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z,
                a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z
            ));
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x3 matmul(in double6x3 a, in double3x3 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x3 a, in double3x3 b, out double6x3 c)
        {
            c = double6x3.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z
            );
        }


        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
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

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double1x6 a, in double6x6 b, out double1x6 c)
        {
            // (a·b)ᵀ = bᵀ·aᵀ, reusing the existing 6x6/6x1 paths.
            c = transpose(matmul(transpose(b), double6x1.from_cols(a.r0)));
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x1 a, in double1x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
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

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double4x6 a, in double6x1 b, out double4x1 c)
        {
            c = double4x1.from_cols(new double4(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v
            ));
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x6 matmul(in double4x6 a, in double6x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double4x6 a, in double6x6 b, out double4x6 c)
        {
            c = double4x6.from_cols(
                new double4(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v
                ),
                new double4(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w + a.c4.x * b.c1.u + a.c5.x * b.c1.v,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w + a.c4.y * b.c1.u + a.c5.y * b.c1.v,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w + a.c4.z * b.c1.u + a.c5.z * b.c1.v,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w + a.c4.w * b.c1.u + a.c5.w * b.c1.v
                ),
                new double4(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w + a.c4.x * b.c2.u + a.c5.x * b.c2.v,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w + a.c4.y * b.c2.u + a.c5.y * b.c2.v,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w + a.c4.z * b.c2.u + a.c5.z * b.c2.v,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w + a.c4.w * b.c2.u + a.c5.w * b.c2.v
                ),
                new double4(
                    a.c0.x * b.c3.x + a.c1.x * b.c3.y + a.c2.x * b.c3.z + a.c3.x * b.c3.w + a.c4.x * b.c3.u + a.c5.x * b.c3.v,
                    a.c0.y * b.c3.x + a.c1.y * b.c3.y + a.c2.y * b.c3.z + a.c3.y * b.c3.w + a.c4.y * b.c3.u + a.c5.y * b.c3.v,
                    a.c0.z * b.c3.x + a.c1.z * b.c3.y + a.c2.z * b.c3.z + a.c3.z * b.c3.w + a.c4.z * b.c3.u + a.c5.z * b.c3.v,
                    a.c0.w * b.c3.x + a.c1.w * b.c3.y + a.c2.w * b.c3.z + a.c3.w * b.c3.w + a.c4.w * b.c3.u + a.c5.w * b.c3.v
                ),
                new double4(
                    a.c0.x * b.c4.x + a.c1.x * b.c4.y + a.c2.x * b.c4.z + a.c3.x * b.c4.w + a.c4.x * b.c4.u + a.c5.x * b.c4.v,
                    a.c0.y * b.c4.x + a.c1.y * b.c4.y + a.c2.y * b.c4.z + a.c3.y * b.c4.w + a.c4.y * b.c4.u + a.c5.y * b.c4.v,
                    a.c0.z * b.c4.x + a.c1.z * b.c4.y + a.c2.z * b.c4.z + a.c3.z * b.c4.w + a.c4.z * b.c4.u + a.c5.z * b.c4.v,
                    a.c0.w * b.c4.x + a.c1.w * b.c4.y + a.c2.w * b.c4.z + a.c3.w * b.c4.w + a.c4.w * b.c4.u + a.c5.w * b.c4.v
                ),
                new double4(
                    a.c0.x * b.c5.x + a.c1.x * b.c5.y + a.c2.x * b.c5.z + a.c3.x * b.c5.w + a.c4.x * b.c5.u + a.c5.x * b.c5.v,
                    a.c0.y * b.c5.x + a.c1.y * b.c5.y + a.c2.y * b.c5.z + a.c3.y * b.c5.w + a.c4.y * b.c5.u + a.c5.y * b.c5.v,
                    a.c0.z * b.c5.x + a.c1.z * b.c5.y + a.c2.z * b.c5.z + a.c3.z * b.c5.w + a.c4.z * b.c5.u + a.c5.z * b.c5.v,
                    a.c0.w * b.c5.x + a.c1.w * b.c5.y + a.c2.w * b.c5.z + a.c3.w * b.c5.w + a.c4.w * b.c5.u + a.c5.w * b.c5.v
                )
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double4x4 matmul(in double4x6 a, in double6x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double4x6 a, in double6x4 b, out double4x4 c)
        {
            c = new double4x4(
                new double4(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v
                ),
                new double4(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w + a.c4.x * b.c1.u + a.c5.x * b.c1.v,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w + a.c4.y * b.c1.u + a.c5.y * b.c1.v,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w + a.c4.z * b.c1.u + a.c5.z * b.c1.v,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w + a.c4.w * b.c1.u + a.c5.w * b.c1.v
                ),
                new double4(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w + a.c4.x * b.c2.u + a.c5.x * b.c2.v,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w + a.c4.y * b.c2.u + a.c5.y * b.c2.v,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w + a.c4.z * b.c2.u + a.c5.z * b.c2.v,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w + a.c4.w * b.c2.u + a.c5.w * b.c2.v
                ),
                new double4(
                    a.c0.x * b.c3.x + a.c1.x * b.c3.y + a.c2.x * b.c3.z + a.c3.x * b.c3.w + a.c4.x * b.c3.u + a.c5.x * b.c3.v,
                    a.c0.y * b.c3.x + a.c1.y * b.c3.y + a.c2.y * b.c3.z + a.c3.y * b.c3.w + a.c4.y * b.c3.u + a.c5.y * b.c3.v,
                    a.c0.z * b.c3.x + a.c1.z * b.c3.y + a.c2.z * b.c3.z + a.c3.z * b.c3.w + a.c4.z * b.c3.u + a.c5.z * b.c3.v,
                    a.c0.w * b.c3.x + a.c1.w * b.c3.y + a.c2.w * b.c3.z + a.c3.w * b.c3.w + a.c4.w * b.c3.u + a.c5.w * b.c3.v
                )
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 matmul(in double6x6 a, in double6x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x6 a, in double6x4 b, out double6x4 c)
        {
            c = from_cols(
                new double6(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v,
                    a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z + a.c3.u * b.c0.w + a.c4.u * b.c0.u + a.c5.u * b.c0.v,
                    a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z + a.c3.v * b.c0.w + a.c4.v * b.c0.u + a.c5.v * b.c0.v
                ),
                new double6(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w + a.c4.x * b.c1.u + a.c5.x * b.c1.v,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w + a.c4.y * b.c1.u + a.c5.y * b.c1.v,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w + a.c4.z * b.c1.u + a.c5.z * b.c1.v,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w + a.c4.w * b.c1.u + a.c5.w * b.c1.v,
                    a.c0.u * b.c1.x + a.c1.u * b.c1.y + a.c2.u * b.c1.z + a.c3.u * b.c1.w + a.c4.u * b.c1.u + a.c5.u * b.c1.v,
                    a.c0.v * b.c1.x + a.c1.v * b.c1.y + a.c2.v * b.c1.z + a.c3.v * b.c1.w + a.c4.v * b.c1.u + a.c5.v * b.c1.v
                ),
                new double6(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w + a.c4.x * b.c2.u + a.c5.x * b.c2.v,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w + a.c4.y * b.c2.u + a.c5.y * b.c2.v,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w + a.c4.z * b.c2.u + a.c5.z * b.c2.v,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w + a.c4.w * b.c2.u + a.c5.w * b.c2.v,
                    a.c0.u * b.c2.x + a.c1.u * b.c2.y + a.c2.u * b.c2.z + a.c3.u * b.c2.w + a.c4.u * b.c2.u + a.c5.u * b.c2.v,
                    a.c0.v * b.c2.x + a.c1.v * b.c2.y + a.c2.v * b.c2.z + a.c3.v * b.c2.w + a.c4.v * b.c2.u + a.c5.v * b.c2.v
                ),
                new double6(
                    a.c0.x * b.c3.x + a.c1.x * b.c3.y + a.c2.x * b.c3.z + a.c3.x * b.c3.w + a.c4.x * b.c3.u + a.c5.x * b.c3.v,
                    a.c0.y * b.c3.x + a.c1.y * b.c3.y + a.c2.y * b.c3.z + a.c3.y * b.c3.w + a.c4.y * b.c3.u + a.c5.y * b.c3.v,
                    a.c0.z * b.c3.x + a.c1.z * b.c3.y + a.c2.z * b.c3.z + a.c3.z * b.c3.w + a.c4.z * b.c3.u + a.c5.z * b.c3.v,
                    a.c0.w * b.c3.x + a.c1.w * b.c3.y + a.c2.w * b.c3.z + a.c3.w * b.c3.w + a.c4.w * b.c3.u + a.c5.w * b.c3.v,
                    a.c0.u * b.c3.x + a.c1.u * b.c3.y + a.c2.u * b.c3.z + a.c3.u * b.c3.w + a.c4.u * b.c3.u + a.c5.u * b.c3.v,
                    a.c0.v * b.c3.x + a.c1.v * b.c3.y + a.c2.v * b.c3.z + a.c3.v * b.c3.w + a.c4.v * b.c3.u + a.c5.v * b.c3.v
                )
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x1 matmul(in double6x4 a, in double4x1 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x4 a, in double4x1 b, out double6x1 c)
        {
            c = double6x1.from_rows(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w,
                a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w,
                a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z + a.c3.u * b.c0.w,
                a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z + a.c3.v * b.c0.w
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x4 matmul(in double6x4 a, in double4x4 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x4 a, in double4x4 b, out double6x4 c)
        {
            c = double6x4.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z + a.c3 * b.c3.w
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double6x6 matmul(in double6x4 a, in double4x6 b)
        {
            matmul(in a, in b, out var c);
            return c;
        }

        [BurstCompile(FloatPrecision.Standard, FloatMode.Fast)]
        public static void matmul(in double6x4 a, in double4x6 b, out double6x6 c)
        {
            var ac0_bc0x = a.c0 * b.c0.x;
            var ac0_bc1x = a.c0 * b.c1.x;
            var ac0_bc2x = a.c0 * b.c2.x;
            var ac0_bc3x = a.c0 * b.c3.x;
            var ac0_bc4x = a.c0 * b.c4.x;
            var ac0_bc5x = a.c0 * b.c5.x;

            var ac1_bc0y = a.c1 * b.c0.y;
            var ac1_bc1y = a.c1 * b.c1.y;
            var ac1_bc2y = a.c1 * b.c2.y;
            var ac1_bc3y = a.c1 * b.c3.y;
            var ac1_bc4y = a.c1 * b.c4.y;
            var ac1_bc5y = a.c1 * b.c5.y;

            var ac2_bc0z = a.c2 * b.c0.z;
            var ac2_bc1z = a.c2 * b.c1.z;
            var ac2_bc2z = a.c2 * b.c2.z;
            var ac2_bc3z = a.c2 * b.c3.z;
            var ac2_bc4z = a.c2 * b.c4.z;
            var ac2_bc5z = a.c2 * b.c5.z;

            var ac3_bc0w = a.c3 * b.c0.w;
            var ac3_bc1w = a.c3 * b.c1.w;
            var ac3_bc2w = a.c3 * b.c2.w;
            var ac3_bc3w = a.c3 * b.c3.w;
            var ac3_bc4w = a.c3 * b.c4.w;
            var ac3_bc5w = a.c3 * b.c5.w;

            c = from_cols(
                ac0_bc0x + ac1_bc0y + ac2_bc0z + ac3_bc0w,
                ac0_bc1x + ac1_bc1y + ac2_bc1z + ac3_bc1w,
                ac0_bc2x + ac1_bc2y + ac2_bc2z + ac3_bc2w,
                ac0_bc3x + ac1_bc3y + ac2_bc3z + ac3_bc3w,
                ac0_bc4x + ac1_bc4y + ac2_bc4z + ac3_bc4w,
                ac0_bc5x + ac1_bc5y + ac2_bc5z + ac3_bc5w
            );
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x1 matmul(in double3x3 a, in double3x1 b)
        {
            return new double3x1(mul(a, b.c0));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double3x3 matmul(in double3x3 a, in double3x3 b)
        {
            return mul(a, b);
        }
    }
}

