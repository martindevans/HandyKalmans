using System;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float6x3
        : IEquatable<float6x3>
    {
        public float6 c0;
        public float6 c1;
        public float6 c2;

        /// <summary>
        ///   <para>float6x3 zero value.</para>
        /// </summary>
        public static readonly float6x3 zero = default;

        public float6x3(
            float m00,
            float m01,
            float m02,
            float m10,
            float m11,
            float m12,
            float m20,
            float m21,
            float m22,
            float m30,
            float m31,
            float m32,
            float m40,
            float m41,
            float m42,
            float m50,
            float m51,
            float m52)
        {
            c0 = new float6(m00, m10, m20, m30, m40, m50);
            c1 = new float6(m01, m11, m21, m31, m41, m51);
            c2 = new float6(m02, m12, m22, m32, m42, m52);
        }

        /// <summary>
        ///   <para>Creates a float6x3 from 3 column vectors.</para>
        /// </summary>
        public static float6x3 from_cols(float6 c0, float6 c1, float6 c2)
        {
            float6x3 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            return m;
        }

        /// <summary>
        ///   <para>Creates a float6x3 from 6 row vectors.</para>
        /// </summary>
        public static float6x3 from_rows(float3 r0, float3 r1, float3 r2, float3 r3, float3 r4, float3 r5)
        {
            return from_cols(
                new float6(r0.x, r1.x, r2.x, r3.x, r4.x, r5.x),
                new float6(r0.y, r1.y, r2.y, r3.y, r4.y, r5.y),
                new float6(r0.z, r1.z, r2.z, r3.z, r4.z, r5.z)
            );
        }

        public override string ToString()
        {
            return $"float6x3({c0.x}f, {c1.x}f, {c2.x}f,  {c0.y}f, {c1.y}f, {c2.y}f,  {c0.z}f, {c1.z}f, {c2.z}f,  {c0.w}f, {c1.w}f, {c2.w}f,  {c0.u}f, {c1.u}f, {c2.u}f,  {c0.v}f, {c1.v}f, {c2.v}f)";
        }

        /// <summary>
        ///   <para>True if all 18 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return c0.IsFinite()
                && c1.IsFinite()
                && c2.IsFinite();
        }

        #region equality
        public bool Equals(float6x3 other)
        {
            return c0.Equals(other.c0)
                && c1.Equals(other.c1)
                && c2.Equals(other.c2);
        }

        public override bool Equals(object obj)
        {
            return obj is float6x3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode());
        }
        #endregion
    }
}
