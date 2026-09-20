using System;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float4x6
        : IEquatable<float4x6>
    {
        public float4 c0;
        public float4 c1;
        public float4 c2;
        public float4 c3;
        public float4 c4;
        public float4 c5;

        /// <summary>
        ///   <para>float4x6 zero value.</para>
        /// </summary>
        public static readonly float4x6 zero = default;

        public float4x6(
            float m00,
            float m01,
            float m02,
            float m03,
            float m04,
            float m05,
            float m10,
            float m11,
            float m12,
            float m13,
            float m14,
            float m15,
            float m20,
            float m21,
            float m22,
            float m23,
            float m24,
            float m25,
            float m30,
            float m31,
            float m32,
            float m33,
            float m34,
            float m35)
        {
            c0 = new float4(m00, m10, m20, m30);
            c1 = new float4(m01, m11, m21, m31);
            c2 = new float4(m02, m12, m22, m32);
            c3 = new float4(m03, m13, m23, m33);
            c4 = new float4(m04, m14, m24, m34);
            c5 = new float4(m05, m15, m25, m35);
        }

        /// <summary>
        ///   <para>Creates a float4x6 from 6 column vectors.</para>
        /// </summary>
        public static float4x6 from_cols(float4 c0, float4 c1, float4 c2, float4 c3, float4 c4, float4 c5)
        {
            float4x6 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            m.c4 = c4;
            m.c5 = c5;
            return m;
        }

        /// <summary>
        ///   <para>Creates a float4x6 from 4 row vectors.</para>
        /// </summary>
        public static float4x6 from_rows(float6 r0, float6 r1, float6 r2, float6 r3)
        {
            return from_cols(
                new float4(r0.x, r1.x, r2.x, r3.x),
                new float4(r0.y, r1.y, r2.y, r3.y),
                new float4(r0.z, r1.z, r2.z, r3.z),
                new float4(r0.w, r1.w, r2.w, r3.w),
                new float4(r0.u, r1.u, r2.u, r3.u),
                new float4(r0.v, r1.v, r2.v, r3.v)
            );
        }

        public override string ToString()
        {
            return $"float4x6({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f, {c4.x}f, {c5.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f, {c4.y}f, {c5.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f, {c4.z}f, {c5.z}f,  {c0.w}f, {c1.w}f, {c2.w}f, {c3.w}f, {c4.w}f, {c5.w}f)";
        }

        /// <summary>
        ///   <para>True if all 24 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return math.all(math.isfinite(c0))
                && math.all(math.isfinite(c1))
                && math.all(math.isfinite(c2))
                && math.all(math.isfinite(c3))
                && math.all(math.isfinite(c4))
                && math.all(math.isfinite(c5));
        }

        #region equality
        public bool Equals(float4x6 other)
        {
            return c0.Equals(other.c0)
                && c1.Equals(other.c1)
                && c2.Equals(other.c2)
                && c3.Equals(other.c3)
                && c4.Equals(other.c4)
                && c5.Equals(other.c5);
        }

        public override bool Equals(object obj)
        {
            return obj is float4x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode(), c4.GetHashCode(), c5.GetHashCode());
        }
        #endregion
    }
}
