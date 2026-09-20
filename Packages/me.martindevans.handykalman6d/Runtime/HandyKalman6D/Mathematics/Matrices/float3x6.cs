using System;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float3x6
        : IEquatable<float3x6>
    {
        public float3 c0;
        public float3 c1;
        public float3 c2;
        public float3 c3;
        public float3 c4;
        public float3 c5;

        /// <summary>
        ///   <para>float3x6 zero value.</para>
        /// </summary>
        public static readonly float3x6 zero = default;

        public float3x6(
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
            float m25)
        {
            c0 = new float3(m00, m10, m20);
            c1 = new float3(m01, m11, m21);
            c2 = new float3(m02, m12, m22);
            c3 = new float3(m03, m13, m23);
            c4 = new float3(m04, m14, m24);
            c5 = new float3(m05, m15, m25);
        }

        /// <summary>
        ///   <para>Creates a float3x6 from 6 column vectors.</para>
        /// </summary>
        public static float3x6 from_cols(float3 c0, float3 c1, float3 c2, float3 c3, float3 c4, float3 c5)
        {
            float3x6 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            m.c4 = c4;
            m.c5 = c5;
            return m;
        }

        /// <summary>
        ///   <para>Creates a float3x6 from 3 row vectors.</para>
        /// </summary>
        public static float3x6 from_rows(float6 r0, float6 r1, float6 r2)
        {
            return from_cols(
                new float3(r0.x, r1.x, r2.x),
                new float3(r0.y, r1.y, r2.y),
                new float3(r0.z, r1.z, r2.z),
                new float3(r0.w, r1.w, r2.w),
                new float3(r0.u, r1.u, r2.u),
                new float3(r0.v, r1.v, r2.v)
            );
        }

        public override string ToString()
        {
            return $"float3x6({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f, {c4.x}f, {c5.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f, {c4.y}f, {c5.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f, {c4.z}f, {c5.z}f)";
        }

        /// <summary>
        ///   <para>True if all 18 elements are finite (not NaN or ±∞).</para>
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
        public bool Equals(float3x6 other)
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
            return obj is float3x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode(), c4.GetHashCode(), c5.GetHashCode());
        }
        #endregion
    }
}
