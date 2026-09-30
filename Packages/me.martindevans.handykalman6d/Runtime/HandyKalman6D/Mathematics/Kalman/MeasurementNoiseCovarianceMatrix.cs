using HandyKalman6D.Mathematics.Matrices;
using Unity.Mathematics;

namespace HandyKalman6D.Mathematics.Kalman
{
    /// <summary>
    /// Helpers for constructing kalman R matrix
    /// </summary>
    public static class MeasurementNoiseCovarianceMatrix
    {
        /// <summary>
        /// Anisotropic world-space position covariance for a line-of-sight
        /// measurement: <paramref name="longitudinalVariance"/> along the LOS,
        /// <paramref name="transverseVariance"/> perpendicular to it.
        /// </summary>
        /// <remarks>
        /// Equivalent to: transverse * I + (longitudinal - transverse) * u uᵀ
        /// </remarks>
        public static doubleSymmetric3x3 FromLos(in double3 losDirUnitVector, double longitudinalVariance, double transverseVariance)
        {
            var d = longitudinalVariance - transverseVariance;

            var l = losDirUnitVector;
            var l2 = l * l;

            return new doubleSymmetric3x3(
                transverseVariance + d * l2.x,
                d * l.x * l.y,                 transverseVariance + d * l2.y,
                d * l.x * l.z,                 d * l.y * l.z,                 transverseVariance + d * l2.z
            );
        }

        /// <summary>
        /// Same as <see cref="FromLos"/> but derived from physical resolutions.
        /// <paramref name="varianceScale"/> multiplies both variances (e.g. 1/SNR).
        /// </summary>
        /// <param name="losDir">Unit vector pointing from sensor to target</param>
        /// <param name="range">distance sensor -> target</param>
        /// <param name="rangeResolution">Resolution in meters</param>
        /// <param name="angularResolution">Resolution in radians</param>
        /// <param name="varianceScale">Scale for variance, e.g. calculate from sensor SNR</param>
        public static doubleSymmetric3x3 FromResolutions(in double3 losDir, double range, double rangeResolution, double angularResolution, double varianceScale = 1.0)
        {
            var varLong = rangeResolution * rangeResolution;
            var varTrans = range * range * angularResolution * angularResolution;

            return FromLos(losDir, varLong * varianceScale, varTrans * varianceScale);
        }
    }
}
