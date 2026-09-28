using System.Runtime.CompilerServices;
using HandyKalman6D.Mathematics.Matrices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Kalman
{
    public struct CovarianceMatrix
    {
        public doubleSymmetric6x6 Value;

        public CovarianceMatrix(doubleSymmetric6x6 value)
        {
            Value = value;
        }

        /// <summary>
        ///   <para>Position xyz variance.</para>
        /// </summary>
        public double3 PositionVariance => new(Value.s00, Value.s11, Value.s22);

        /// <summary>
        ///   <para>Velocity xyz variance.</para>
        /// </summary>
        public double3 VelocityVariance => new(Value.s33, Value.s44, Value.s55);

        /// <summary>
        ///   <para>Extracts the 3x3 position covariance block (top-left block) of the covariance.</para>
        /// </summary>
        public readonly doubleSymmetric3x3 PositionCovariance
        {
            get
            {
                var s = Value;
                return new doubleSymmetric3x3(
                    s.s00, 
                    s.s10, s.s11, 
                    s.s20, s.s21, s.s22
                );
            }
        }

        /// <summary>
        ///   <para>Position X covariance with the X, Y and Z axes (X.X hardcoded to 1).</para>
        /// </summary>
        public double3 PositionCovarianceX => new(1, Value.s10, Value.s20);

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
