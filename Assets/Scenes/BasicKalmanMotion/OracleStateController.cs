using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;
using UnityEngine;
using static Unity.Mathematics.math;

namespace Scenes.BasicKalmanMotion
{
    public class OracleStateController
        : MonoBehaviour
    {
        [SerializeField] public SensorPlatform Target;

        [Header("Hysteresis")]
        [SerializeField]
        private float _demotionSigma = 3f;

        // The attach threshold is a fixed ratio of the demotion threshold, so the
        // two bands can never cross and the track can't flap between modes.
        [Range(0f, 1f)]
        [SerializeField]
        private float _attachRatio = 0.9f;

        [SerializeField]
        private float _maxPositionVariance = 1f;

        [SerializeField]
        private float _maxVelocityVariance = 0.25f;

        [SerializeField]
        private float _dwellTime = 2f;

        // How long the convergence condition has held continuously.
        private float _dwellTimer;

        // Inspector-facing monitoring: how close the track is to a mode transition.
        // The largest per-axis z-score of the estimate from truth. Compared against
        // _demotionSigma in Attached mode and against _demotionSigma * _attachRatio
        // in Loose mode.
        public float Divergence;

        // Fraction of _dwellTime accumulated while converged, 0..1. Only meaningful
        // in Loose mode, where 1.0 means promotion happens next frame.
        public float DwellProgress;

        private void Update()
        {
            if (!Target)
                return;

            var estimatedState = new double6(Target.EstimatedPosition, Target.EstimatedVelocity);
            var trueState = new double6((float3)Target.ActualTarget.position, Target.TrueVelocity);

            // For monitoring in the inspector.
            Divergence = (float)MaxZScore(estimatedState, trueState, Target.State.Covariance);

            if (Target.UseOracle)
            {
                _dwellTimer = 0f;
                DwellProgress = 0f;

                // Demote if the estimate has drifted out of the demotion band.
                if (HasDiverged(estimatedState, trueState, Target.State.Covariance, _demotionSigma))
                    SetOracle(false);
            }
            else
            {
                // Promote only after the (tighter) convergence condition has held
                // continuously for the dwell time.
                if (HasConverged(
                        estimatedState,
                        trueState,
                        Target.State.Covariance,
                        _demotionSigma * _attachRatio,
                        _maxPositionVariance,
                        _maxVelocityVariance))
                {
                    _dwellTimer += Time.deltaTime;
                    if (_dwellTimer >= _dwellTime)
                        SetOracle(true);
                }
                else
                {
                    _dwellTimer = 0f;
                }

                DwellProgress = _dwellTime > 0f ? math.min(1f, _dwellTimer / _dwellTime) : 1f;
            }
        }

        private void SetOracle(bool value)
        {
            Target.UseOracle = value;
            _dwellTimer = 0f;
        }

        /// <summary>
        ///   <para>
        ///     Returns true if the track's estimated state has drifted too far from the
        ///     oracle (true) state to keep it in Attached mode.
        ///   </para>
        ///   <para>
        ///     Checks each axis independently: if any position or velocity component of the
        ///     estimate is more than <paramref name="sigmaThreshold"/> standard deviations
        ///     away from the true value, the track is considered diverged.
        ///   </para>
        ///   <para>
        ///     This is a cheap heuristic, not a true Mahalanobis distance. It ignores
        ///     correlations between axes, so a track that is 3σ off in every axis at once
        ///     may still pass. For demotion purposes that's acceptable: we only care that
        ///     the ellipse is roughly the right size, and the track state is invisible to
        ///     the player anyway.
        ///   </para>
        /// </summary>
        /// <param name="estimatedState">
        ///   The filter's current mean state, 6D: [posX, posY, posZ, velX, velY, velZ].
        /// </param>
        /// <param name="trueState">
        ///   The oracle's ground-truth state, same layout. Only used as the reference
        ///   point to measure the estimate against; never fed back into the filter.
        /// </param>
        /// <param name="covariance">
        ///   The filter's current 6x6 covariance matrix. Only the diagonal is read;
        ///   the off-diagonal terms are ignored by this approximation.
        /// </param>
        /// <param name="sigmaThreshold">
        ///   Number of standard deviations before the track is considered diverged.
        ///   3.0 ≈ 99.7% per axis, 4.0 is more forgiving. Tune to taste.
        /// </param>
        public static bool HasDiverged(in double6 estimatedState, in double6 trueState, in CovarianceMatrix covariance, double sigmaThreshold)
        {
            var c = covariance.Value;

            // Position
            if (HasDiverged3(estimatedState.xyz, trueState.xyz, new double3(c.c0.x, c.c1.y, c.c2.z), sigmaThreshold))
                return true;

            // Velocity
            if (HasDiverged3(estimatedState.wuv, trueState.wuv, new double3(c.c3.w, c.c4.u, c.c5.v), sigmaThreshold))
                return true;

            return false;

            // 3 axis divergence check
            static bool HasDiverged3(double3 estimate, double3 actual, double3 variance, double sigmaThreshold)
            {
                var threshold = sqrt(variance) * sigmaThreshold;
                var absDiff = abs(estimate - actual);

                return any(absDiff > threshold);
            }
        }

        /// <summary>
        ///   <para>
        ///     Returns true if a Loose track's estimate has converged closely enough to
        ///     the oracle (true) state to be promoted to Attached mode.
        ///   </para>
        ///   <para>
        ///     Convergence requires two things:
        ///     <list type="number">
        ///       <item>Every axis is within a tight sigma band of truth (the estimate is
        ///       accurate, not just plausible).</item>
        ///       <item>The covariance is small enough that the offset-from-truth
        ///       representation won't drift meaningfully between frames.</item>
        ///     </list>
        ///   </para>
        ///   <para>
        ///     The track must also satisfy these continuously for a minimum dwell time, so
        ///     a single lucky frame doesn't trigger a promotion that immediately has to be
        ///     reverted. The dwell counter is owned by the caller (see TrackState), not this
        ///     method. This method answers only "is the instantaneous condition satisfied?"
        ///   </para>
        /// </summary>
        /// <param name="estimatedState">
        ///   The filter's current mean state, 6D: [posX, posY, posZ, velX, velY, velZ].
        /// </param>
        /// <param name="trueState">
        ///   The oracle's ground-truth state, same layout.
        /// </param>
        /// <param name="covariance">
        ///   The filter's current 6x6 covariance matrix. Only the diagonal is read.
        /// </param>
        /// <param name="sigmaThreshold">
        ///   Maximum per-axis z-score for the estimate to count as converged.
        ///   Should be much tighter than the demotion threshold. 1.0–1.5 is a good start.
        /// </param>
        /// <param name="maxPositionVariance">
        ///   Maximum allowed position variance (m^2) in any axis. Caps how much the
        ///   offset can drift before the next demotion check. Roughly: the ellipse
        ///   radius you're willing to accept at attach time.
        /// </param>
        /// <param name="maxVelocityVariance">
        ///   Maximum allowed velocity variance ((m/s)^2) in any axis. Velocity error is
        ///   what drives position error growth, so this matters more than it looks.
        /// </param>
        public static bool HasConverged(
            in double6 estimatedState,
            in double6 trueState,
            in CovarianceMatrix covariance,
            double sigmaThreshold,
            double maxPositionVariance,
            double maxVelocityVariance)
        {
            var c = covariance.Value;

            // Position
            if (!HasConverged3(estimatedState.xyz, trueState.xyz, new double3(c.c0.x, c.c1.y, c.c2.z), sigmaThreshold, maxPositionVariance))
                return false;

            // Velocity
            if (!HasConverged3(estimatedState.wuv, trueState.wuv, new double3(c.c3.w, c.c4.u, c.c5.v), sigmaThreshold, maxVelocityVariance))
                return false;

            return true;

            // 3 axis convergence check: the variance magnitude and the offset from
            // truth must both be within band on every axis.
            static bool HasConverged3(double3 estimate, double3 actual, double3 variance, double sigmaThreshold, double maxVariance)
            {
                if (any(variance > maxVariance))
                    return false;

                var threshold = sqrt(variance) * sigmaThreshold;
                var absDiff = abs(estimate - actual);

                return all(absDiff <= threshold);
            }
        }

        /// <summary>
        ///   <para>
        ///     Returns the largest per-axis z-score of the estimate from the true state:
        ///     max over all six axes of |estimate − truth| / σ, where σ is the per-axis
        ///     standard deviation from the covariance diagonal.
        ///   </para>
        ///   <para>
        ///     This is the raw quantity the divergence/convergence gates compare against
        ///     their thresholds, so it doubles as a live "how close to the band edge"
        ///     readout. Same cheap per-axis approximation as the gates: correlations
        ///     between axes are ignored.
        ///   </para>
        /// </summary>
        /// <param name="estimatedState">
        ///   The filter's current mean state, 6D: [posX, posY, posZ, velX, velY, velZ].
        /// </param>
        /// <param name="trueState">
        ///   The oracle's ground-truth state, same layout.
        /// </param>
        /// <param name="covariance">
        ///   The filter's current 6x6 covariance matrix. Only the diagonal is read.
        /// </param>
        public static double MaxZScore(
            in double6 estimatedState,
            in double6 trueState,
            in CovarianceMatrix covariance)
        {
            var c = covariance.Value;

            var zPos = ZScore3(estimatedState.xyz, trueState.xyz, new double3(c.c0.x, c.c1.y, c.c2.z));
            var zVel = ZScore3(estimatedState.wuv, trueState.wuv, new double3(c.c3.w, c.c4.u, c.c5.v));

            return max(cmax(zPos), cmax(zVel));

            // 3 axis z-scores: offset from truth in units of per-axis sigma.
            static double3 ZScore3(double3 estimate, double3 actual, double3 variance)
            {
                return abs(estimate - actual) / sqrt(variance);
            }
        }
    }
}
