using System;
using System.Runtime.InteropServices;
using HandyKalman6D.Mathematics.Vectors;

namespace HandyKalman6D.Mathematics.Matrices
{
    [StructLayout(LayoutKind.Sequential)]
    public struct float6x6
        : IEquatable<float6x6>
    {
        public float6 c0;
        public float6 c1;
        public float6 c2;
        public float6 c3;
        public float6 c4;
        public float6 c5;

        /// <summary>
        ///   <para>float6x6 identity transform.</para>
        /// </summary>
        public static readonly float6x6 identity = new float6x6(
            1f, 0f, 0f, 0f, 0f, 0f,
            0f, 1f, 0f, 0f, 0f, 0f,
            0f, 0f, 1f, 0f, 0f, 0f,
            0f, 0f, 0f, 1f, 0f, 0f,
            0f, 0f, 0f, 0f, 1f, 0f,
            0f, 0f, 0f, 0f, 0f, 1f
        );

        /// <summary>
        ///   <para>float6x6 zero value.</para>
        /// </summary>
        public static readonly float6x6 zero = default;

        public float6x6(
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
            float m35,
            float m40,
            float m41,
            float m42,
            float m43,
            float m44,
            float m45,
            float m50,
            float m51,
            float m52,
            float m53,
            float m54,
            float m55)
        {
            c0 = new float6(m00, m10, m20, m30, m40, m50);
            c1 = new float6(m01, m11, m21, m31, m41, m51);
            c2 = new float6(m02, m12, m22, m32, m42, m52);
            c3 = new float6(m03, m13, m23, m33, m43, m53);
            c4 = new float6(m04, m14, m24, m34, m44, m54);
            c5 = new float6(m05, m15, m25, m35, m45, m55);
        }

        public ref float6 Column(int index)
        {
            if ((uint)index >= 6U)
                throw new ArgumentException("index must be between[0...5]");

            unsafe
            {
                fixed (float6x6* float6x6Ptr = &this)
                {
                    return ref ((float6*)float6x6Ptr)[index];
                }
            }
        }

        /// <summary>
        ///   <para>Creates a float6x6 from 6 column vectors.</para>
        /// </summary>
        public static float6x6 from_cols(float6 c0, float6 c1, float6 c2, float6 c3, float6 c4, float6 c5)
        {
            float6x6 m = default;
            m.c0 = c0;
            m.c1 = c1;
            m.c2 = c2;
            m.c3 = c3;
            m.c4 = c4;
            m.c5 = c5;
            return m;
        }

        /// <summary>
        ///   <para>Creates a float6x6 from 6 row vectors.</para>
        /// </summary>
        public static float6x6 from_rows(float6 r0, float6 r1, float6 r2, float6 r3, float6 r4, float6 r5)
        {
            return from_cols(
                new float6(r0.x, r1.x, r2.x, r3.x, r4.x, r5.x),
                new float6(r0.y, r1.y, r2.y, r3.y, r4.y, r5.y),
                new float6(r0.z, r1.z, r2.z, r3.z, r4.z, r5.z),
                new float6(r0.w, r1.w, r2.w, r3.w, r4.w, r5.w),
                new float6(r0.u, r1.u, r2.u, r3.u, r4.u, r5.u),
                new float6(r0.v, r1.v, r2.v, r3.v, r4.v, r5.v)
            );
        }

        public static float6x6 operator +(float6x6 a, float6x6 b)
        {
            return from_cols(
                a.c0 + b.c0,
                a.c1 + b.c1,
                a.c2 + b.c2,
                a.c3 + b.c3,
                a.c4 + b.c4,
                a.c5 + b.c5
            );
        }

        public static float6x6 operator -(float6x6 a, float6x6 b)
        {
            return from_cols(
                a.c0 - b.c0,
                a.c1 - b.c1,
                a.c2 - b.c2,
                a.c3 - b.c3,
                a.c4 - b.c4,
                a.c5 - b.c5
            );
        }

        public static float6x6 operator *(float6x6 a, float b)
        {
            return from_cols(
                a.c0 * b,
                a.c1 * b,
                a.c2 * b,
                a.c3 * b,
                a.c4 * b,
                a.c5 * b
            );
        }

        public override string ToString()
        {
            return $"float6x6({c0.x}f, {c1.x}f, {c2.x}f, {c3.x}f, {c4.x}f, {c5.x}f,  {c0.y}f, {c1.y}f, {c2.y}f, {c3.y}f, {c4.y}f, {c5.y}f,  {c0.z}f, {c1.z}f, {c2.z}f, {c3.z}f, {c4.z}f, {c5.z}f,  {c0.w}f, {c1.w}f, {c2.w}f, {c3.w}f, {c4.w}f, {c5.w}f,  {c0.u}f, {c1.u}f, {c2.u}f, {c3.u}f, {c4.u}f, {c5.u}f,  {c0.v}f, {c1.v}f, {c2.v}f, {c3.v}f, {c4.v}f, {c5.v}f)";
        }

        /// <summary>
        ///   <para>True if all 36 elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return c0.IsFinite()
                && c1.IsFinite()
                && c2.IsFinite()
                && c3.IsFinite()
                && c4.IsFinite()
                && c5.IsFinite();
        }

        #region equality
        public bool Equals(float6x6 other)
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
            return obj is float6x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(c0.GetHashCode(), c1.GetHashCode(), c2.GetHashCode(), c3.GetHashCode(), c4.GetHashCode(), c5.GetHashCode());
        }
        #endregion
    }
}
