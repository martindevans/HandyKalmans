using System;
using HandyKalman6D.Mathematics.Vectors;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float6x1
        : IEquatable<float6x1>
    {
        public float6 c0;

        /// <summary>
        ///   <para>float6x1 zero value.</para>
        /// </summary>
        public static readonly float6x1 zero = default;

        public float6x1(float m00, float m10, float m20, float m30, float m40, float m50)
        {
            c0 = new float6(m00, m10, m20, m30, m40, m50);
        }

        public static float6x1 from_cols(float6 c0)
        {
            float6x1 a = default;
            a.c0 = c0;
            return a;
        }

        public static float6x1 from_rows(float r0, float r1, float r2, float r3, float r4, float r5)
        {
            float6x1 a = default;
            a.c0 = new float6(r0, r1, r2, r3, r4, r5);
            return a;
        }

        public static float6x1 operator +(float6x1 a, float6x1 b)
        {
            return from_cols(a.c0 + b.c0);
        }

        public static float6x1 operator -(float6x1 a, float6x1 b)
        {
            return from_cols(a.c0 - b.c0);
        }

        public override string ToString()
        {
            return $"float6x1({c0.x}f,  {c0.y}f,  {c0.z}f,  {c0.w}f,  {c0.u}f,  {c0.v}f)";
        }

        /// <summary>
        ///   <para>True if all six elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return c0.IsFinite();
        }

        #region equality
        public bool Equals(float6x1 other)
        {
            return c0.Equals(other.c0);
        }

        public override bool Equals(object obj)
        {
            return obj is float6x1 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return c0.GetHashCode();
        }
        #endregion
    }
}
