using System;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Vectors
{
    public struct double6
        : IEquatable<double6>
    {
        public double x
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => xyzw.x;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => xyzw.x = value;
        }
        public double y
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => xyzw.y;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => xyzw.y = value;
        }
        public double z
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => xyzw.z;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => xyzw.z = value;
        }
        public double w
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => xyzw.w;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => xyzw.w = value;
        }
        public double u
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => uv.x;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => uv.x = value;
        }
        public double v
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => uv.y;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => uv.y = value;
        }

        public double3 xyz
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => xyzw.xyz;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => xyzw.xyz = value;
        }
        public double3 wuv
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(xyzw.w, uv);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                xyzw.w = value.x;
                uv = value.yz;
            }
        }

        public double4 xyzw;
        public double2 uv;

        public double6(double value)
        {
            xyzw = value;
            uv = value;
        }

        public double6(double x, double y, double z, double w, double u, double v)
        {
            xyzw = new double4(x, y, z, w);
            uv = new double2(u, v);
        }

        public double6(double3 xyz, double3 wuv)
        {
            xyzw = new double4(xyz, wuv.x);
            uv = wuv.yz;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator -(double6 a)
        {
            return new double6
            {
                xyzw = -a.xyzw,
                uv = -a.uv
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator +(double6 a, double6 b)
        {
            return new double6
            {
                xyzw = a.xyzw + b.xyzw,
                uv = a.uv + b.uv
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator -(double6 a, double6 b)
        {
            return new double6
            {
                xyzw = a.xyzw - b.xyzw,
                uv = a.uv - b.uv
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator *(double6 a, double b)
        {
            return new double6
            {
                xyzw = a.xyzw * b,
                uv = a.uv * b
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator *(double a, double6 b)
        {
            return new double6
            {
                xyzw = a * b.xyzw,
                uv = a * b.uv
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator *(double6 a, double6 b)
        {
            return new double6
            {
                xyzw = a.xyzw * b.xyzw,
                uv = a.uv * b.uv
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static double6 operator /(double6 a, double b)
        {
            return new double6
            {
                xyzw = a.xyzw / b,
                uv = a.uv / b
            };
        }

        public override string ToString()
        {
            return $"double6({x}f, {y}f, {z}f, {w}f, {u}f, {v}f)";
        }

        /// <summary>
        ///   <para>True if all six components are finite (not NaN or ±∞).</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool IsFinite()
        {
            return math.all(math.isfinite(xyzw))
                 & math.all(math.isfinite(uv));
        }

        #region equality
        public bool Equals(double6 other)
        {
            var xyzweq = xyzw == other.xyzw;
            var uveq = uv == other.uv;

            var eq = math.all(xyzweq) & math.all(uveq);
            return eq;
        }

        public override bool Equals(object obj)
        {
            return obj is double6 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(x, y, z, w, u, v);
        }
        #endregion
    }
}
