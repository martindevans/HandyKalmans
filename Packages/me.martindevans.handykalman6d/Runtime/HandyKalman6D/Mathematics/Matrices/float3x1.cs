using System;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float3x1
        : IEquatable<float3x1>
    {
        public float3 c0;

        /// <summary>
        ///   <para>float3x1 zero value.</para>
        /// </summary>
        public static readonly float3x1 zero = default;

        public float3x1(float3 c0)
        {
            this.c0 = c0;
        }

        public float3x1(float m00, float m10, float m20)
        {
            c0 = new float3(m00, m10, m20);
        }

        public static float3x1 from_cols(float3 c0)
        {
            float3x1 a = default;
            a.c0 = c0;
            return a;
        }

        public static float3x1 operator -(float3x1 a, float3x1 b)
        {
            return from_cols(
                a.c0 - b.c0
            );
        }

        public override string ToString()
        {
            return $"float3x1({c0.x}f,  {c0.y}f,  {c0.z}f)";
        }

        /// <summary>
        ///   <para>True if all three elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return math.all(math.isfinite(c0));
        }

        #region equality
        public bool Equals(float3x1 other)
        {
            return c0.Equals(other.c0);
        }

        public override bool Equals(object obj)
        {
            return obj is float3x1 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return c0.GetHashCode();
        }
        #endregion
    }
}
