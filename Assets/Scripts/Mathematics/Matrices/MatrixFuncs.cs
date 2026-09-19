using System.Runtime.CompilerServices;
using Mathematics.Vectors;
using Unity.Mathematics;

using static Unity.Mathematics.math;

namespace Mathematics.Matrices
{
    public static class MatrixFuncs
    {
        #region matmul
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 matmul(float6x6 a, float6x1 b)
        {
            return float6x1.from_cols(
                a.c0 * b.c0.x
              + a.c1 * b.c0.y
              + a.c2 * b.c0.z
              + a.c3 * b.c0.w
              + a.c4 * b.c0.u
              + a.c5 * b.c0.v
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 matmul(float6x6 a, float6x6 b)
        {
            return from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z + a.c3 * b.c3.w + a.c4 * b.c3.u + a.c5 * b.c3.v,
                a.c0 * b.c4.x + a.c1 * b.c4.y + a.c2 * b.c4.z + a.c3 * b.c4.w + a.c4 * b.c4.u + a.c5 * b.c4.v,
                a.c0 * b.c5.x + a.c1 * b.c5.y + a.c2 * b.c5.z + a.c3 * b.c5.w + a.c4 * b.c5.u + a.c5 * b.c5.v
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x1 matmul(float3x6 a, float6x1 b)
        {
            return new float3x1(new float3(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v
            ));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x1 matmul(SpecialMatrixH a, float6x1 b)
        {
            return new float3x1(new float3(b.c0.x, b.c0.y, b.c0.z));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 matmul(SpecialMatrixH a, float6x6 b)
        {
            return float3x6.from_cols(
                new float3(b.c0.x, b.c0.y, b.c0.z),
                new float3(b.c1.x, b.c1.y, b.c1.z),
                new float3(b.c2.x, b.c2.y, b.c2.z),
                new float3(b.c3.x, b.c3.y, b.c3.z),
                new float3(b.c4.x, b.c4.y, b.c4.z),
                new float3(b.c5.x, b.c5.y, b.c5.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 matmul(float6x6 a, SpecialMatrixHTranspose b)
        {
            return float6x3.from_cols(a.c0, a.c1, a.c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 matmul(float3x6 a, SpecialMatrixHTranspose b)
        {
            return new float3x3(a.c0, a.c1, a.c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 matmul(SpecialMatrixH a, float6x3 b)
        {
            return new float3x3(
                new float3(b.c0.x, b.c0.y, b.c0.z),
                new float3(b.c1.x, b.c1.y, b.c1.z),
                new float3(b.c2.x, b.c2.y, b.c2.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 matmul(float6x3 a, SpecialMatrixH b)
        {
            return from_cols(a.c0, a.c1, a.c2, default, default, default);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 matmul(float3x6 a, float6x6 b)
        {
            return float3x6.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z + a.c3 * b.c3.w + a.c4 * b.c3.u + a.c5 * b.c3.v,
                a.c0 * b.c4.x + a.c1 * b.c4.y + a.c2 * b.c4.z + a.c3 * b.c4.w + a.c4 * b.c4.u + a.c5 * b.c4.v,
                a.c0 * b.c5.x + a.c1 * b.c5.y + a.c2 * b.c5.z + a.c3 * b.c5.w + a.c4 * b.c5.u + a.c5 * b.c5.v
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 matmul(float3x6 a, float6x3 b)
        {
            return new float3x3(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 matmul(float6x6 a, float6x3 b)
        {
            return float6x3.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w + a.c4 * b.c0.u + a.c5 * b.c0.v,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w + a.c4 * b.c1.u + a.c5 * b.c1.v,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w + a.c4 * b.c2.u + a.c5 * b.c2.v
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 matmul(float6x3 a, float3x6 b)
        {
            return from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z,
                a.c0 * b.c4.x + a.c1 * b.c4.y + a.c2 * b.c4.z,
                a.c0 * b.c5.x + a.c1 * b.c5.y + a.c2 * b.c5.z
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 matmul(float6x3 a, float3x1 b)
        {
            return float6x1.from_cols(new float6(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z,
                a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z,
                a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z,
                a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z
            ));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 matmul(float6x3 a, float3x3 b)
        {
            return float6x3.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float matmul(float1x6 a, float6x1 b)
        {
            return a.r0.x * b.c0.x
                 + a.r0.y * b.c0.y
                 + a.r0.z * b.c0.z
                 + a.r0.w * b.c0.w
                 + a.r0.u * b.c0.u
                 + a.r0.v * b.c0.v;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x6 matmul(float1x6 a, float6x6 b)
        {
            // (a·b)ᵀ = bᵀ·aᵀ, reusing the existing 6x6/6x1 paths.
            return transpose(matmul(transpose(b), float6x1.from_cols(a.r0)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 matmul(float6x1 a, float1x6 b)
        {
            return from_cols(
                a.c0 * b.r0.x,
                a.c0 * b.r0.y,
                a.c0 * b.r0.z,
                a.c0 * b.r0.w,
                a.c0 * b.r0.u,
                a.c0 * b.r0.v
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x1 matmul(float4x6 a, float6x1 b)
        {
            return float4x1.from_cols(new float4(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v
            ));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 matmul(float4x6 a, float6x6 b)
        {
            return float4x6.from_cols(
                new float4(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v
                ),
                new float4(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w + a.c4.x * b.c1.u + a.c5.x * b.c1.v,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w + a.c4.y * b.c1.u + a.c5.y * b.c1.v,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w + a.c4.z * b.c1.u + a.c5.z * b.c1.v,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w + a.c4.w * b.c1.u + a.c5.w * b.c1.v
                ),
                new float4(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w + a.c4.x * b.c2.u + a.c5.x * b.c2.v,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w + a.c4.y * b.c2.u + a.c5.y * b.c2.v,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w + a.c4.z * b.c2.u + a.c5.z * b.c2.v,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w + a.c4.w * b.c2.u + a.c5.w * b.c2.v
                ),
                new float4(
                    a.c0.x * b.c3.x + a.c1.x * b.c3.y + a.c2.x * b.c3.z + a.c3.x * b.c3.w + a.c4.x * b.c3.u + a.c5.x * b.c3.v,
                    a.c0.y * b.c3.x + a.c1.y * b.c3.y + a.c2.y * b.c3.z + a.c3.y * b.c3.w + a.c4.y * b.c3.u + a.c5.y * b.c3.v,
                    a.c0.z * b.c3.x + a.c1.z * b.c3.y + a.c2.z * b.c3.z + a.c3.z * b.c3.w + a.c4.z * b.c3.u + a.c5.z * b.c3.v,
                    a.c0.w * b.c3.x + a.c1.w * b.c3.y + a.c2.w * b.c3.z + a.c3.w * b.c3.w + a.c4.w * b.c3.u + a.c5.w * b.c3.v
                ),
                new float4(
                    a.c0.x * b.c4.x + a.c1.x * b.c4.y + a.c2.x * b.c4.z + a.c3.x * b.c4.w + a.c4.x * b.c4.u + a.c5.x * b.c4.v,
                    a.c0.y * b.c4.x + a.c1.y * b.c4.y + a.c2.y * b.c4.z + a.c3.y * b.c4.w + a.c4.y * b.c4.u + a.c5.y * b.c4.v,
                    a.c0.z * b.c4.x + a.c1.z * b.c4.y + a.c2.z * b.c4.z + a.c3.z * b.c4.w + a.c4.z * b.c4.u + a.c5.z * b.c4.v,
                    a.c0.w * b.c4.x + a.c1.w * b.c4.y + a.c2.w * b.c4.z + a.c3.w * b.c4.w + a.c4.w * b.c4.u + a.c5.w * b.c4.v
                ),
                new float4(
                    a.c0.x * b.c5.x + a.c1.x * b.c5.y + a.c2.x * b.c5.z + a.c3.x * b.c5.w + a.c4.x * b.c5.u + a.c5.x * b.c5.v,
                    a.c0.y * b.c5.x + a.c1.y * b.c5.y + a.c2.y * b.c5.z + a.c3.y * b.c5.w + a.c4.y * b.c5.u + a.c5.y * b.c5.v,
                    a.c0.z * b.c5.x + a.c1.z * b.c5.y + a.c2.z * b.c5.z + a.c3.z * b.c5.w + a.c4.z * b.c5.u + a.c5.z * b.c5.v,
                    a.c0.w * b.c5.x + a.c1.w * b.c5.y + a.c2.w * b.c5.z + a.c3.w * b.c5.w + a.c4.w * b.c5.u + a.c5.w * b.c5.v
                )
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x4 matmul(float4x6 a, float6x4 b)
        {
            return new float4x4(
                new float4(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v
                ),
                new float4(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w + a.c4.x * b.c1.u + a.c5.x * b.c1.v,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w + a.c4.y * b.c1.u + a.c5.y * b.c1.v,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w + a.c4.z * b.c1.u + a.c5.z * b.c1.v,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w + a.c4.w * b.c1.u + a.c5.w * b.c1.v
                ),
                new float4(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w + a.c4.x * b.c2.u + a.c5.x * b.c2.v,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w + a.c4.y * b.c2.u + a.c5.y * b.c2.v,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w + a.c4.z * b.c2.u + a.c5.z * b.c2.v,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w + a.c4.w * b.c2.u + a.c5.w * b.c2.v
                ),
                new float4(
                    a.c0.x * b.c3.x + a.c1.x * b.c3.y + a.c2.x * b.c3.z + a.c3.x * b.c3.w + a.c4.x * b.c3.u + a.c5.x * b.c3.v,
                    a.c0.y * b.c3.x + a.c1.y * b.c3.y + a.c2.y * b.c3.z + a.c3.y * b.c3.w + a.c4.y * b.c3.u + a.c5.y * b.c3.v,
                    a.c0.z * b.c3.x + a.c1.z * b.c3.y + a.c2.z * b.c3.z + a.c3.z * b.c3.w + a.c4.z * b.c3.u + a.c5.z * b.c3.v,
                    a.c0.w * b.c3.x + a.c1.w * b.c3.y + a.c2.w * b.c3.z + a.c3.w * b.c3.w + a.c4.w * b.c3.u + a.c5.w * b.c3.v
                )
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 matmul(float6x6 a, float6x4 b)
        {
            return from_cols(
                new float6(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w + a.c4.x * b.c0.u + a.c5.x * b.c0.v,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w + a.c4.y * b.c0.u + a.c5.y * b.c0.v,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w + a.c4.z * b.c0.u + a.c5.z * b.c0.v,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w + a.c4.w * b.c0.u + a.c5.w * b.c0.v,
                    a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z + a.c3.u * b.c0.w + a.c4.u * b.c0.u + a.c5.u * b.c0.v,
                    a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z + a.c3.v * b.c0.w + a.c4.v * b.c0.u + a.c5.v * b.c0.v
                ),
                new float6(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w + a.c4.x * b.c1.u + a.c5.x * b.c1.v,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w + a.c4.y * b.c1.u + a.c5.y * b.c1.v,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w + a.c4.z * b.c1.u + a.c5.z * b.c1.v,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w + a.c4.w * b.c1.u + a.c5.w * b.c1.v,
                    a.c0.u * b.c1.x + a.c1.u * b.c1.y + a.c2.u * b.c1.z + a.c3.u * b.c1.w + a.c4.u * b.c1.u + a.c5.u * b.c1.v,
                    a.c0.v * b.c1.x + a.c1.v * b.c1.y + a.c2.v * b.c1.z + a.c3.v * b.c1.w + a.c4.v * b.c1.u + a.c5.v * b.c1.v
                ),
                new float6(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w + a.c4.x * b.c2.u + a.c5.x * b.c2.v,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w + a.c4.y * b.c2.u + a.c5.y * b.c2.v,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w + a.c4.z * b.c2.u + a.c5.z * b.c2.v,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w + a.c4.w * b.c2.u + a.c5.w * b.c2.v,
                    a.c0.u * b.c2.x + a.c1.u * b.c2.y + a.c2.u * b.c2.z + a.c3.u * b.c2.w + a.c4.u * b.c2.u + a.c5.u * b.c2.v,
                    a.c0.v * b.c2.x + a.c1.v * b.c2.y + a.c2.v * b.c2.z + a.c3.v * b.c2.w + a.c4.v * b.c2.u + a.c5.v * b.c2.v
                ),
                new float6(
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
        public static float6x1 matmul(float6x4 a, float4x1 b)
        {
            return float6x1.from_cols(new float6(
                a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w,
                a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w,
                a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w,
                a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w,
                a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z + a.c3.u * b.c0.w,
                a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z + a.c3.v * b.c0.w
            ));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 matmul(float6x4 a, float4x4 b)
        {
            return float6x4.from_cols(
                a.c0 * b.c0.x + a.c1 * b.c0.y + a.c2 * b.c0.z + a.c3 * b.c0.w,
                a.c0 * b.c1.x + a.c1 * b.c1.y + a.c2 * b.c1.z + a.c3 * b.c1.w,
                a.c0 * b.c2.x + a.c1 * b.c2.y + a.c2 * b.c2.z + a.c3 * b.c2.w,
                a.c0 * b.c3.x + a.c1 * b.c3.y + a.c2 * b.c3.z + a.c3 * b.c3.w
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 matmul(float6x4 a, float4x6 b)
        {
            return from_cols(
                new float6(
                    a.c0.x * b.c0.x + a.c1.x * b.c0.y + a.c2.x * b.c0.z + a.c3.x * b.c0.w,
                    a.c0.y * b.c0.x + a.c1.y * b.c0.y + a.c2.y * b.c0.z + a.c3.y * b.c0.w,
                    a.c0.z * b.c0.x + a.c1.z * b.c0.y + a.c2.z * b.c0.z + a.c3.z * b.c0.w,
                    a.c0.w * b.c0.x + a.c1.w * b.c0.y + a.c2.w * b.c0.z + a.c3.w * b.c0.w,
                    a.c0.u * b.c0.x + a.c1.u * b.c0.y + a.c2.u * b.c0.z + a.c3.u * b.c0.w,
                    a.c0.v * b.c0.x + a.c1.v * b.c0.y + a.c2.v * b.c0.z + a.c3.v * b.c0.w
                ),
                new float6(
                    a.c0.x * b.c1.x + a.c1.x * b.c1.y + a.c2.x * b.c1.z + a.c3.x * b.c1.w,
                    a.c0.y * b.c1.x + a.c1.y * b.c1.y + a.c2.y * b.c1.z + a.c3.y * b.c1.w,
                    a.c0.z * b.c1.x + a.c1.z * b.c1.y + a.c2.z * b.c1.z + a.c3.z * b.c1.w,
                    a.c0.w * b.c1.x + a.c1.w * b.c1.y + a.c2.w * b.c1.z + a.c3.w * b.c1.w,
                    a.c0.u * b.c1.x + a.c1.u * b.c1.y + a.c2.u * b.c1.z + a.c3.u * b.c1.w,
                    a.c0.v * b.c1.x + a.c1.v * b.c1.y + a.c2.v * b.c1.z + a.c3.v * b.c1.w
                ),
                new float6(
                    a.c0.x * b.c2.x + a.c1.x * b.c2.y + a.c2.x * b.c2.z + a.c3.x * b.c2.w,
                    a.c0.y * b.c2.x + a.c1.y * b.c2.y + a.c2.y * b.c2.z + a.c3.y * b.c2.w,
                    a.c0.z * b.c2.x + a.c1.z * b.c2.y + a.c2.z * b.c2.z + a.c3.z * b.c2.w,
                    a.c0.w * b.c2.x + a.c1.w * b.c2.y + a.c2.w * b.c2.z + a.c3.w * b.c2.w,
                    a.c0.u * b.c2.x + a.c1.u * b.c2.y + a.c2.u * b.c2.z + a.c3.u * b.c2.w,
                    a.c0.v * b.c2.x + a.c1.v * b.c2.y + a.c2.v * b.c2.z + a.c3.v * b.c2.w
                ),
                new float6(
                    a.c0.x * b.c3.x + a.c1.x * b.c3.y + a.c2.x * b.c3.z + a.c3.x * b.c3.w,
                    a.c0.y * b.c3.x + a.c1.y * b.c3.y + a.c2.y * b.c3.z + a.c3.y * b.c3.w,
                    a.c0.z * b.c3.x + a.c1.z * b.c3.y + a.c2.z * b.c3.z + a.c3.z * b.c3.w,
                    a.c0.w * b.c3.x + a.c1.w * b.c3.y + a.c2.w * b.c3.z + a.c3.w * b.c3.w,
                    a.c0.u * b.c3.x + a.c1.u * b.c3.y + a.c2.u * b.c3.z + a.c3.u * b.c3.w,
                    a.c0.v * b.c3.x + a.c1.v * b.c3.y + a.c2.v * b.c3.z + a.c3.v * b.c3.w
                ),
                new float6(
                    a.c0.x * b.c4.x + a.c1.x * b.c4.y + a.c2.x * b.c4.z + a.c3.x * b.c4.w,
                    a.c0.y * b.c4.x + a.c1.y * b.c4.y + a.c2.y * b.c4.z + a.c3.y * b.c4.w,
                    a.c0.z * b.c4.x + a.c1.z * b.c4.y + a.c2.z * b.c4.z + a.c3.z * b.c4.w,
                    a.c0.w * b.c4.x + a.c1.w * b.c4.y + a.c2.w * b.c4.z + a.c3.w * b.c4.w,
                    a.c0.u * b.c4.x + a.c1.u * b.c4.y + a.c2.u * b.c4.z + a.c3.u * b.c4.w,
                    a.c0.v * b.c4.x + a.c1.v * b.c4.y + a.c2.v * b.c4.z + a.c3.v * b.c4.w
                ),
                new float6(
                    a.c0.x * b.c5.x + a.c1.x * b.c5.y + a.c2.x * b.c5.z + a.c3.x * b.c5.w,
                    a.c0.y * b.c5.x + a.c1.y * b.c5.y + a.c2.y * b.c5.z + a.c3.y * b.c5.w,
                    a.c0.z * b.c5.x + a.c1.z * b.c5.y + a.c2.z * b.c5.z + a.c3.z * b.c5.w,
                    a.c0.w * b.c5.x + a.c1.w * b.c5.y + a.c2.w * b.c5.z + a.c3.w * b.c5.w,
                    a.c0.u * b.c5.x + a.c1.u * b.c5.y + a.c2.u * b.c5.z + a.c3.u * b.c5.w,
                    a.c0.v * b.c5.x + a.c1.v * b.c5.y + a.c2.v * b.c5.z + a.c3.v * b.c5.w
                )
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x1 matmul(float3x3 a, float3x1 b)
        {
            return new float3x1(mul(a, b.c0));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 matmul(float3x3 a, float3x3 b)
        {
            return mul(a, b);
        }
        #endregion

        #region trace
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float trace(float6x6 matrix)
        {
            return matrix.c0.x + matrix.c1.y + matrix.c2.z + matrix.c3.w + matrix.c4.u + matrix.c5.v;
        }
        #endregion

        #region transpose
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 transpose(float6x6 a)
        {
            return from_cols(
                new float6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new float6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new float6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z),
                new float6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w),
                new float6(a.c0.u, a.c1.u, a.c2.u, a.c3.u, a.c4.u, a.c5.u),
                new float6(a.c0.v, a.c1.v, a.c2.v, a.c3.v, a.c4.v, a.c5.v)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x6 transpose(float6x1 a)
        {
            return float1x6.from_rows(a.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 transpose(float1x6 a)
        {
            return float6x1.from_cols(a.r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 transpose(float4x6 a)
        {
            return from_cols(
                new float6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new float6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new float6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z),
                new float6(a.c0.w, a.c1.w, a.c2.w, a.c3.w, a.c4.w, a.c5.w)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 transpose(float6x4 a)
        {
            return float4x6.from_cols(
                new float4(a.c0.x, a.c1.x, a.c2.x, a.c3.x),
                new float4(a.c0.y, a.c1.y, a.c2.y, a.c3.y),
                new float4(a.c0.z, a.c1.z, a.c2.z, a.c3.z),
                new float4(a.c0.w, a.c1.w, a.c2.w, a.c3.w),
                new float4(a.c0.u, a.c1.u, a.c2.u, a.c3.u),
                new float4(a.c0.v, a.c1.v, a.c2.v, a.c3.v)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SpecialMatrixHTranspose transpose(SpecialMatrixH a)
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SpecialMatrixH transpose(SpecialMatrixHTranspose a)
        {
            return default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 transpose(float3x6 a)
        {
            return float6x3.from_cols(
                new float6(a.c0.x, a.c1.x, a.c2.x, a.c3.x, a.c4.x, a.c5.x),
                new float6(a.c0.y, a.c1.y, a.c2.y, a.c3.y, a.c4.y, a.c5.y),
                new float6(a.c0.z, a.c1.z, a.c2.z, a.c3.z, a.c4.z, a.c5.z)
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 transpose(float6x3 a)
        {
            return float3x6.from_cols(
                new float3(a.c0.x, a.c1.x, a.c2.x),
                new float3(a.c0.y, a.c1.y, a.c2.y),
                new float3(a.c0.z, a.c1.z, a.c2.z),
                new float3(a.c0.w, a.c1.w, a.c2.w),
                new float3(a.c0.u, a.c1.u, a.c2.u),
                new float3(a.c0.v, a.c1.v, a.c2.v)
            );
        }
        #endregion

        #region add/sub
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 add(float6x6 a, float6x6 b)
        {
            return from_cols(a.c0 + b.c0, a.c1 + b.c1, a.c2 + b.c2, a.c3 + b.c3, a.c4 + b.c4, a.c5 + b.c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 sub(float6x6 a, float6x6 b)
        {
            return from_cols(a.c0 - b.c0, a.c1 - b.c1, a.c2 - b.c2, a.c3 - b.c3, a.c4 - b.c4, a.c5 - b.c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 add(float3x3 a, float3x3 b)
        {
            return new float3x3(a.c0 + b.c0, a.c1 + b.c1, a.c2 + b.c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 add(float6x1 a, float6x1 b)
        {
            return float6x1.from_cols(a.c0 + b.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x1 sub(float3x1 a, float3x1 b)
        {
            return new float3x1(a.c0 - b.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 sub(float6x1 a, float6x1 b)
        {
            return float6x1.from_cols(a.c0 - b.c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x1 sub(float4x1 a, float4x1 b)
        {
            return float4x1.from_cols(a.c0 - b.c0);
        }
        #endregion

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 scale(float6x6 a, float s)
        {
            return from_cols(a.c0 * s, a.c1 * s, a.c2 * s, a.c3 * s, a.c4 * s, a.c5 * s);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 scale(float6x1 a, float s)
        {
            return float6x1.from_cols(a.c0 * s);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 make_diag(float a, float b, float c)
        {
            return new float3x3(a, 0f, 0f, 0f, b, 0f, 0f, 0f, c);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x4 make_diag(float a, float b, float c, float d)
        {
            return new float4x4(a, 0f, 0f, 0f, 0f, b, 0f, 0f, 0f, 0f, c, 0f, 0f, 0f, 0f, d);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 make_diag(float a, float b, float c, float d, float e, float f)
        {
            return new float6x6(
                a, 0f, 0f, 0f, 0f, 0f,
                0f, b, 0f, 0f, 0f, 0f,
                0f, 0f, c, 0f, 0f, 0f,
                0f, 0f, 0f, d, 0f, 0f,
                0f, 0f, 0f, 0f, e, 0f,
                0f, 0f, 0f, 0f, 0f, f
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 inverse(float6x6 a)
        {
            // Split a into 3x3 blocks:
            //   a = [ a11 a12 ]
            //       [ a21 a22 ]
            // and invert via the Schur complement, so only 3x3 inverses are needed.
            // Requires a11 to be invertible, which holds for positive-definite
            // matrices (e.g. innovation covariances S = H·P·Hᵀ + R with
            // positive-definite R).
            float3x3 a11 = new float3x3(
                new float3(a.c0.x, a.c0.y, a.c0.z),
                new float3(a.c1.x, a.c1.y, a.c1.z),
                new float3(a.c2.x, a.c2.y, a.c2.z)
            );
            float3x3 a12 = new float3x3(
                new float3(a.c3.x, a.c3.y, a.c3.z),
                new float3(a.c4.x, a.c4.y, a.c4.z),
                new float3(a.c5.x, a.c5.y, a.c5.z)
            );
            float3x3 a21 = new float3x3(
                new float3(a.c0.w, a.c0.u, a.c0.v),
                new float3(a.c1.w, a.c1.u, a.c1.v),
                new float3(a.c2.w, a.c2.u, a.c2.v)
            );
            float3x3 a22 = new float3x3(
                new float3(a.c3.w, a.c3.u, a.c3.v),
                new float3(a.c4.w, a.c4.u, a.c4.v),
                new float3(a.c5.w, a.c5.u, a.c5.v)
            );

            float3x3 a11inv = math.inverse(a11);

            var s = a22 - mul(a21, mul(a11inv, a12));
            var sinv = math.inverse(s);
            var t = mul(mul(a11inv, a12), sinv);

            var top_left = a11inv + mul(t, mul(a21, a11inv));
            var top_right = -t;
            var bottom_left = -mul(sinv, mul(a21, a11inv));
            var bottom_right = sinv;

            return from_cols(
                new float6(top_left.c0.x, top_left.c0.y, top_left.c0.z, bottom_left.c0.x, bottom_left.c0.y, bottom_left.c0.z),
                new float6(top_left.c1.x, top_left.c1.y, top_left.c1.z, bottom_left.c1.x, bottom_left.c1.y, bottom_left.c1.z),
                new float6(top_left.c2.x, top_left.c2.y, top_left.c2.z, bottom_left.c2.x, bottom_left.c2.y, bottom_left.c2.z),
                new float6(top_right.c0.x, top_right.c0.y, top_right.c0.z, bottom_right.c0.x, bottom_right.c0.y, bottom_right.c0.z),
                new float6(top_right.c1.x, top_right.c1.y, top_right.c1.z, bottom_right.c1.x, bottom_right.c1.y, bottom_right.c1.z),
                new float6(top_right.c2.x, top_right.c2.y, top_right.c2.z, bottom_right.c2.x, bottom_right.c2.y, bottom_right.c2.z)
            );
        }

        #region from_cols/from_rows
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x3 from_cols(float3 c0, float3 c1, float3 c2)
        {
            return new float3x3
            {
                c0 = c0,
                c1 = c1,
                c2 = c2,
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 from_cols(float6 c0, float6 c1, float6 c2, float6 c3, float6 c4, float6 c5)
        {
            return float6x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x6 from_rows(float6 r0, float6 r1, float6 r2, float6 r3, float6 r4, float6 r5)
        {
            return float6x6.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 from_cols(float6 c0, float6 c1, float6 c2, float6 c3)
        {
            return float6x4.from_cols(c0, c1, c2, c3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x4 from_rows(float4 r0, float4 r1, float4 r2, float4 r3, float4 r4, float4 r5)
        {
            return float6x4.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 from_cols(float6 c0, float6 c1, float6 c2)
        {
            return float6x3.from_cols(c0, c1, c2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x3 from_rows(float3 r0, float3 r1, float3 r2, float3 r3, float3 r4, float3 r5)
        {
            return float6x3.from_rows(r0, r1, r2, r3, r4, r5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 from_cols(float4 c0, float4 c1, float4 c2, float4 c3, float4 c4, float4 c5)
        {
            return float4x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x6 from_rows(float6 r0, float6 r1, float6 r2, float6 r3)
        {
            return float4x6.from_rows(r0, r1, r2, r3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 from_cols(float3 c0, float3 c1, float3 c2, float3 c3, float3 c4, float3 c5)
        {
            return float3x6.from_cols(c0, c1, c2, c3, c4, c5);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x6 from_rows(float6 r0, float6 r1, float6 r2)
        {
            return float3x6.from_rows(r0, r1, r2);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x3 from_rows(float3 r0)
        {
            return float1x3.from_rows(r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float1x6 from_rows(float6 r0)
        {
            return float1x6.from_rows(r0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float3x1 from_cols(float3 c0)
        {
            return float3x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float4x1 from_cols(float4 c0)
        {
            return float4x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 from_cols(float6 c0)
        {
            return float6x1.from_cols(c0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float6x1 from_rows(float r0, float r1, float r2, float r3, float r4, float r5)
        {
            return float6x1.from_rows(r0, r1, r2, r3, r4, r5);
        }
        #endregion

        #region is finite
        public static bool isfinite(float6 v)
        {
            return math.isfinite(v.x) && math.isfinite(v.y) && math.isfinite(v.z)
                && math.isfinite(v.w) && math.isfinite(v.u) && math.isfinite(v.v);
        }

        public static bool isfinite(float3x3 m)
        {
            return all(math.isfinite(m.c0) & math.isfinite(m.c1) & math.isfinite(m.c2));
        }

        public static bool isfinite(float1x6 m)
        {
            return isfinite(m.r0);
        }

        public static bool isfinite(float6x1 v)
        {
            return isfinite(v.c0);
        }

        public static bool isfinite(float6x6 m)
        {
            return isfinite(m.c0) && isfinite(m.c1) && isfinite(m.c2)
                && isfinite(m.c3) && isfinite(m.c4) && isfinite(m.c5);
        }

        public static bool isPositiveFinite(float value)
        {
            return float.IsFinite(value) && value > 0;
        }
        #endregion

        #region csum
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float csum(float6 value)
        {
            return math.csum(value.xyz + value.wuv);
        }
        #endregion

        #region norm
        /// <summary>
        /// Frobenius norm
        /// </summary>
        /// <param name="m"></param>
        /// <returns></returns>
        public static float frobenius_norm(in float6x6 m)
        {
            var sumSqr = csum(m.c0 * m.c0
                            + m.c1 * m.c1
                            + m.c2 * m.c2
                            + m.c3 * m.c3
                            + m.c4 * m.c4
                            + m.c5 * m.c5);

            return sqrt(sumSqr);
        }
        #endregion

        #region symmetrize
        public static float6x6 symmetrize(in float6x6 m)
        {
            float6x6 s;

            s.c0 = new float6(
                m.c0[0],
                (m.c1[0] + m.c0[1]) * 0.5f,
                (m.c2[0] + m.c0[2]) * 0.5f,
                (m.c3[0] + m.c0[3]) * 0.5f,
                (m.c4[0] + m.c0[4]) * 0.5f,
                (m.c5[0] + m.c0[5]) * 0.5f
            );

            s.c1 = new float6(
                (m.c0[1] + m.c1[0]) * 0.5f,
                m.c1[1],
                (m.c2[1] + m.c1[2]) * 0.5f,
                (m.c3[1] + m.c1[3]) * 0.5f,
                (m.c4[1] + m.c1[4]) * 0.5f,
                (m.c5[1] + m.c1[5]) * 0.5f
            );

            s.c2 = new float6(
                (m.c0[2] + m.c2[0]) * 0.5f,
                (m.c1[2] + m.c2[1]) * 0.5f,
                m.c2[2],
                (m.c3[2] + m.c2[3]) * 0.5f,
                (m.c4[2] + m.c2[4]) * 0.5f,
                (m.c5[2] + m.c2[5]) * 0.5f
            );

            s.c3 = new float6(
                (m.c0[3] + m.c3[0]) * 0.5f,
                (m.c1[3] + m.c3[1]) * 0.5f,
                (m.c2[3] + m.c3[2]) * 0.5f,
                m.c3[3],
                (m.c4[3] + m.c3[4]) * 0.5f,
                (m.c5[3] + m.c3[5]) * 0.5f
            );

            s.c4 = new float6(
                (m.c0[4] + m.c4[0]) * 0.5f,
                (m.c1[4] + m.c4[1]) * 0.5f,
                (m.c2[4] + m.c4[2]) * 0.5f,
                (m.c3[4] + m.c4[3]) * 0.5f,
                m.c4[4],
                (m.c5[4] + m.c4[5]) * 0.5f
            );

            s.c5 = new float6(
                (m.c0[5] + m.c5[0]) * 0.5f,
                (m.c1[5] + m.c5[1]) * 0.5f,
                (m.c2[5] + m.c5[2]) * 0.5f,
                (m.c3[5] + m.c5[3]) * 0.5f,
                (m.c4[5] + m.c5[4]) * 0.5f,
                m.c5[5]
            );

            return s;
        }
        #endregion

        #region abs
        public static float6 abs(float6 value)
        {
            return new float6(
                math.abs(value.xyz),
                math.abs(value.wuv)
            );
        }
        #endregion
    }
}
