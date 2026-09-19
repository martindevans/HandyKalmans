using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Mathematics.Vectors
{
    [StructLayout(LayoutKind.Explicit)]
    public struct float6 : IEquatable<float6>
    {
        [FieldOffset(00)] public float x;
        [FieldOffset(04)] public float y;
        [FieldOffset(08)] public float z;
        [FieldOffset(12)] public float w;
        [FieldOffset(16)] public float u;
        [FieldOffset(20)] public float v;

        [FieldOffset(00)] public float3 xyz;
        [FieldOffset(12)] public float3 wuv;

        public float6(float value)
        {
            xyz = default;
            wuv = default;

            x = value;
            y = value;
            z = value;
            w = value;
            u = value;
            v = value;
        }

        public float6(float x, float y, float z, float w, float u, float v)
        {
            xyz = default;
            wuv = default;

            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
            this.u = u;
            this.v = v;
        }

        public float6(float3 xyz, float3 wuv)
        {
            this.xyz = default;
            this.wuv = default;

            x = xyz.x;
            y = xyz.y;
            z = xyz.z;
            w = wuv.x;
            u = wuv.y;
            v = wuv.z;
        }

        public static float6 operator +(float6 a, float6 b)
        {
            return new float6(
                a.xyz + b.xyz,
                a.wuv + b.wuv
            );
        }

        public static float6 operator -(float6 a, float6 b)
        {
            return new float6(
                a.xyz - b.xyz,
                a.wuv - b.wuv
            );
        }

        public static float6 operator *(float6 a, float b)
        {
            return new float6(
                a.xyz * b,
                a.wuv * b
            );
        }

        public static float6 operator *(float a, float6 b)
        {
            return new float6(
                a * b.xyz,
                a * b.wuv
            );
        }

        public static float6 operator *(float6 a, float6 b)
        {
            var xyz = a.xyz * b.xyz;
            var wuv = a.wuv * b.wuv;

            return new float6(
                xyz, wuv
            );
        }

        public unsafe float this[int index]
        {
            get
            {
                if ((uint)index >= 6U)
                    throw new ArgumentException("index must be between[0...5]");
                fixed (float6* float6Ptr = &this)
                {
                    return ((float*)float6Ptr)[index];
                }
            }
            set
            {
                if ((uint)index >= 6U)
                    throw new ArgumentException("index must be between[0...5]");
                fixed (float* numPtr = &x)
                    numPtr[index] = value;
            }
        }

        public override string ToString()
        {
            return $"float6({x}f, {y}f, {z}f, {w}f, {u}f, {v}f)";
        }

        /// <summary>
        ///   <para>True if all six components are finite (not NaN or ±∞).</para>
        /// </summary>
        public bool IsFinite()
        {
            return math.all(math.isfinite(xyz))
                && math.all(math.isfinite(wuv));
        }

        #region equality
        public bool Equals(float6 other)
        {
            var xyz1 = new float3(x, y, z);
            var wuv1 = new float3(w, u, v);

            var xyz2 = new float3(other.x, other.y, other.z);
            var wuv2 = new float3(other.w, other.u, other.v);

            return xyz1.Equals(xyz2)
                && wuv1.Equals(wuv2);
        }

        public override bool Equals(object obj)
        {
            return obj is float6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(x, y, z, w, u, v);
        }
        #endregion
    }
}
