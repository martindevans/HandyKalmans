using System;
using HandyKalman6D.Mathematics.Vectors;

namespace HandyKalman6D.Mathematics.Matrices
{
    public struct float1x6
        : IEquatable<float1x6>
    {
        public float6 r0;

        /// <summary>
        ///   <para>float1x6 zero value.</para>
        /// </summary>
        public static readonly float1x6 zero = default;

        public float1x6(float m00, float m01, float m02, float m03, float m04, float m05)
        {
            r0 = new float6(m00, m01, m02, m03, m04, m05);
        }

        public static float1x6 from_rows(float6 r0)
        {
            float1x6 a = default;
            a.r0 = r0;
            return a;
        }

        public override string ToString()
        {
            return $"float1x6({r0.x}f, {r0.y}f, {r0.z}f, {r0.w}f, {r0.u}f, {r0.v}f)";
        }

        /// <summary>
        ///   <para>True if all six elements are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return r0.IsFinite();
        }

        #region equality
        public bool Equals(float1x6 other)
        {
            return r0.Equals(other.r0);
        }

        public override bool Equals(object obj)
        {
            return obj is float1x6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return r0.GetHashCode();
        }
        #endregion
    }
}
