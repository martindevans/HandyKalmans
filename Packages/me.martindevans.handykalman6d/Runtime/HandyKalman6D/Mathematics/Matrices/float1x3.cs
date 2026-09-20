using System;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float1x3
        : IEquatable<float1x3>
    {
        public float3 r0;

        /// <summary>
        ///   <para>float1x3 zero value.</para>
        /// </summary>
        public static readonly float1x3 zero = default;

        public float1x3(float m00, float m01, float m02)
        {
            r0 = new float3(m00, m01, m02);
        }

        public static float1x3 from_rows(float3 r0)
        {
            float1x3 a = default;
            a.r0 = r0;
            return a;
        }

        public override string ToString()
        {
            return $"float1x3({r0.x}f, {r0.y}f, {r0.z}f)";
        }

        /// <summary>
        ///   <para>True if all three elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return math.all(math.isfinite(r0));
        }

        #region equality
        public bool Equals(float1x3 other)
        {
            return r0.Equals(other.r0);
        }

        public override bool Equals(object obj)
        {
            return obj is float1x3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return r0.GetHashCode();
        }
        #endregion
    }
}
