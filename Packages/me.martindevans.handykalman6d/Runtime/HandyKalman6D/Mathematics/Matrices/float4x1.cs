using System;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float4x1
        : IEquatable<float4x1>
    {
        public float4 c0;

        /// <summary>
        ///   <para>float4x1 zero value.</para>
        /// </summary>
        public static readonly float4x1 zero = default;

        public float4x1(float m00, float m10, float m20, float m30)
        {
            c0 = new float4(m00, m10, m20, m30);
        }

        public static float4x1 from_cols(float4 c0)
        {
            float4x1 a = default;
            a.c0 = c0;
            return a;
        }

        public static float4x1 operator -(float4x1 a, float4x1 b)
        {
            return from_cols(a.c0 - b.c0);
        }

        public override string ToString()
        {
            return $"float4x1({c0.x}f,  {c0.y}f,  {c0.z}f,  {c0.w}f)";
        }

        /// <summary>
        ///   <para>True if all four elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return math.all(math.isfinite(c0));
        }

        #region equality
        public bool Equals(float4x1 other)
        {
            return c0.Equals(other.c0);
        }

        public override bool Equals(object obj)
        {
            return obj is float4x1 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return c0.GetHashCode();
        }
        #endregion
    }
}
