using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Vectors
{
    [StructLayout(LayoutKind.Explicit)]
    public struct double6
        : IEquatable<double6>
    {
        [FieldOffset(00)] public double x;
        [FieldOffset(08)] public double y;
        [FieldOffset(16)] public double z;
        [FieldOffset(24)] public double w;
        [FieldOffset(32)] public double u;
        [FieldOffset(40)] public double v;

        [FieldOffset(00)] public double3 xyz;
        [FieldOffset(24)] public double3 wuv;

        public double6(double value)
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

        public double6(double x, double y, double z, double w, double u, double v)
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

        public double6(in double3 xyz, in double3 wuv)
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

        public static double6 operator -(in double6 a)
        {
            return new double6(
                -a.xyz,
                -a.wuv
            );
        }

        public static double6 operator +(in double6 a, in double6 b)
        {
            return new double6(
                a.xyz + b.xyz,
                a.wuv + b.wuv
            );
        }

        public static double6 operator -(in double6 a, in double6 b)
        {
            return new double6(
                a.xyz - b.xyz,
                a.wuv - b.wuv
            );
        }

        public static double6 operator *(in double6 a, double b)
        {
            return new double6(
                a.xyz * b,
                a.wuv * b
            );
        }

        public static double6 operator *(double a, in double6 b)
        {
            return new double6(
                a * b.xyz,
                a * b.wuv
            );
        }

        public static double6 operator *(in double6 a, in double6 b)
        {
            var xyz = a.xyz * b.xyz;
            var wuv = a.wuv * b.wuv;

            return new double6(
                xyz, wuv
            );
        }

        public static double6 operator /(in double6 a, double b)
        {
            return new double6(
                a.xyz / b,
                a.wuv / b
            );
        }

        public override string ToString()
        {
            return $"double6({x}f, {y}f, {z}f, {w}f, {u}f, {v}f)";
        }

        /// <summary>
        ///   <para>True if all six components are finite (not NaN or ±∞).</para>
        /// </summary>
        public readonly bool IsFinite()
        {
            return math.all(math.isfinite(xyz) & math.isfinite(wuv));
        }

        #region equality
        public bool Equals(double6 other)
        {
            var xyzeq = xyz == other.xyz;
            var wuveq = wuv == other.wuv;

            var eq = math.all(xyzeq & wuveq);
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
