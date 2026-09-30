using System.Collections.Generic;
using Drawing;
using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using Shapes;
using Unity.Mathematics;
using UnityEngine;
using static HandyKalman6D.Mathematics.Kalman.KalmanCore;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Scenes.BasicKalmanMotion
{
    /// <summary>
    ///   <para>
    ///     Tracks a target with a Kalman filter whose covariance is split into
    ///     two parts:
    ///   </para>
    ///   <list type="bullet">
    ///     <item><description>
    ///       <b>Independent</b> (<c>P_i</c>): the portion of the uncertainty that
    ///       is provably uncorrelated with any other platform's estimate. Only
    ///       this platform's own local sensor measurements (<c>Observe</c>) and
    ///       own process noise update this part.
    ///     </description></item>
    ///     <item><description>
    ///       <b>Dependent</b> (<c>P_d</c>): the portion of the uncertainty that
    ///       may be correlated with other platforms' estimates. It grows whenever
    ///       a remote estimate is fused in (<c>CovarianceIntersection</c>).
    ///     </description></item>
    ///   </list>
    ///   <para>
    ///     The total covariance (<c>Covariance</c>) is always <c>P_i + P_d</c>,
    ///     so consumers that don't need the split (drawing, comms links) see the
    ///     same matrix a plain filter would expose.
    ///   </para>
    ///   <para>
    ///     When <c>UseOracle</c> is enabled, the state is advanced with
    ///     <c>PredictAttached</c> instead of <c>Predict</c>: the mean follows the
    ///     target's true motion (deltas computed from <c>ActualTarget</c>'s exact
    ///     position each frame), while the covariance still propagates on the
    ///     linear constant-velocity model.
    ///   </para>
    /// </summary>
    public class SensorPlatform
        : ImmediateModeShapeDrawer
    {
        public Transform ActualTarget;
        public Transform EstimatedTarget;

        [Header("Initial state")]
        [SerializeField]
        private double3 _initialPosition;

        [SerializeField]
        private double3 _initialVelocity;

        [SerializeField]
        private float _initialSigmaP = 10f;

        [SerializeField]
        private float _initialSigmaV = 50f;

        [Header("Update")]
        [SerializeField]
        private float _processNoise = 1f;

        [SerializeField]
        private bool _useOracle;

        [SerializeField]
        private bool _useRadialAcceleration;

        [SerializeField]
        private bool _useVerticalAcceleration;

        [Header("Draw")]
        [Range(0f, 5f)]
        [SerializeField]
        private float _sigmaScale = 1f;

        private KalmanState6D _state;

        private double3 _lastTruePos;
        private double3 _lastTrueVel;

        // Set once a frame has recorded the target's true state, so the first
        // oracle step can compute real deltas instead of a jump from the origin.
        private bool _oraclePrimed;

        private readonly List<double3> _positionDiffs = new();
        private readonly List<double3> _velocityDiffs = new();

        public double3 EstimatedPosition => _state.EstimatedPosition;
        public double3 EstimatedVelocity => _state.EstimatedVelocity;

        public KalmanState6D State => _state;

        public bool UseOracle
        {
            get => _useOracle;
            set => _useOracle = value;
        }

        public double3 TrueVelocity => _lastTrueVel;

        public double NEES { get; private set; }

        public double NEESPos { get; private set; }

        public double NEESVel { get; private set; }

        public double3 MeanPositionDiff => MeanDiff(_positionDiffs);

        public double3 MeanVelocityDiff => MeanDiff(_velocityDiffs);

        public double3 StdPositionDiff => StdDiff(_positionDiffs);

        public double3 StdVelocityDiff => StdDiff(_velocityDiffs);

        private void Start()
        {
            var (state, covariance, _) = init(
                _initialPosition,
                _initialVelocity,
                _initialSigmaP,
                _initialSigmaV
            );
            _state = new KalmanState6D(state, covariance);
        }

        private void Update()
        {
            var dt = Time.deltaTime;

            // The target's true state this frame, relative to the last recorded one.
            var truePos = (float3)ActualTarget.position;
            var trueVel = dt > 0f ? (truePos - _lastTruePos) / dt : double3.zero;

            var Q = build_Q(_processNoise, dt);

            if (_useOracle && _oraclePrimed)
            {
                // Oracle propagation: the mean follows the target's exact motion
                // (deltas from its true position), the covariance follows the linear model.
                _state.PredictAttached(
                    dt,
                    truePos - _lastTruePos,
                    trueVel - _lastTrueVel,
                    Q
                );
            }
            else
            {
                var F = new SpecialMatrixFConstantVelocity(dt);

                if ((_useRadialAcceleration || _useVerticalAcceleration) && ActualTarget.TryGetComponent(out MovingObject movObj))
                {
                    var accel = float3.zero;
                    if (_useRadialAcceleration)
                        accel += movObj.RadialAcceleration;
                    if (_useVerticalAcceleration)
                        accel += movObj.VerticalAcceleration;

                    var dt2 = dt * dt;
                    var Bu = from_cols(new double6(0.5f * dt2 * accel, dt * accel));

                    // Advance state, using the acceleration values as control inputs
                    _state.Predict(F, Q, Bu);
                }
                else
                {
                    // Advance state using a constant linear velocity model
                    _state.Predict(F, Q);
                }

                _oraclePrimed = _useOracle;
            }

            _lastTruePos = truePos;
            _lastTrueVel = trueVel;

            // Update out best-guess
            if (EstimatedTarget)
            {
                EstimatedTarget.position = (float3)EstimatedPosition;

                if (EstimatedTarget.TryGetComponent<TrailController>(out var tc))
                    tc.SetTrailType(UseOracle);
            }

            var r = new double6(truePos, trueVel) - _state.State.c0;
            var Jr = matmul(_state.InverseCovariance.Value, from_cols(r)).c0;
            var nees = (float)csum(r * Jr);

            // Extract marginal blocks
            var Prr = _state.Covariance.PositionCovariance;
            var Pvv = _state.Covariance.VelocityCovariance;
            var PrrInv = math.inverse((double3x3)Prr);
            var PvvInv = math.inverse((double3x3)Pvv);

            var rPos = r.xyz;
            var rVel = r.wuv;

            var JrPos = math.mul(PrrInv, rPos);
            var JrVel = math.mul(PvvInv, rVel);

            var neesPos = math.csum(rPos * JrPos);
            var neesVel = math.csum(rVel * JrVel);

            float alpha = 1f - math.exp(-0.25f * dt);
            NEES = math.lerp(NEES, nees, alpha);
            NEESPos = math.lerp(NEESPos, neesPos, alpha);
            NEESVel = math.lerp(NEESVel, neesVel, alpha);

            // Rolling window of estimate-minus-true differences (position and
            // velocity), capped at 128 samples by dropping the oldest.
            _positionDiffs.Add(EstimatedPosition - truePos);
            _velocityDiffs.Add(EstimatedVelocity - trueVel);
            while (_positionDiffs.Count > 512)
                _positionDiffs.RemoveAt(0);
            while (_velocityDiffs.Count > 512)
                _velocityDiffs.RemoveAt(0);
        }

        private static double3 MeanDiff(List<double3> diffs)
        {
            if (diffs.Count == 0)
                return double3.zero;

            var sum = double3.zero;
            foreach (var d in diffs)
                sum += d;

            return sum / diffs.Count;
        }

        private static double3 StdDiff(List<double3> diffs)
        {
            if (diffs.Count < 2)
                return double3.zero;

            var mean = MeanDiff(diffs);
            var sumSq = double3.zero;
            foreach (var d in diffs)
            {
                var e = d - mean;
                sumSq += e * e;
            }

            return math.sqrt(sumSq / diffs.Count);
        }

        /// <summary>
        ///   <para>
        ///     Fuses a single position observation into the tracked state. The observation
        ///     noise covariance R is supplied by the calling sensor, because accuracy is a
        ///     property of the *sensor*, not the platform: a GPS-style sensor passes a small
        ///     isotropic R (via <c>build_R</c> from its per-axis σ), while an optical/bearing
        ///     sensor passes an anisotropic R that is very accurate sideways but useless
        ///     along the line of sight.
        ///   </para>
        ///   <para>
        ///     The maths is done by <c>KalmanCore.update</c>, in five stages:
        ///     <list type="number">
        ///       <item><description>
        ///         <b>Innovation</b> <c>y = position − H·state</c>: the surprise. How far
        ///         the observation is from where the filter currently predicts the target
        ///         to be. If prediction and observation agreed perfectly, y would be zero
        ///         and nothing would change.
        ///       </description></item>
        ///       <item><description>
        ///         <b>Innovation covariance</b> <c>S = H·P·Hᵀ + R</c>: how uncertain that
        ///         surprise is. The surprise can come from two sources - the prediction
        ///         being off (state uncertainty P projected into observation space,
        ///         H·P·Hᵀ) or the observation being off (R). S is the sum of both, and it
        ///         acts as the denominator of the gain below.
        ///       </description></item>
        ///       <item><description>
        ///         <b>Kalman gain</b> <c>K = P·Hᵀ·S⁻¹</c>: the blend factor. It compares
        ///         the state's uncertainty (P) with the observation's uncertainty (R):
        ///         if R is large relative to P, K is small and the state barely moves;
        ///         if R is tiny, K is large and the state jumps most of the way to the
        ///         observation. K also spreads part of the position correction into the
        ///         velocity components - that is how the filter learns velocity from
        ///         position-only observations.
        ///       </description></item>
        ///       <item><description>
        ///         <b>State update</b> <c>state′ = state + K·y</c>: the observation pulls
        ///         the estimate toward itself, weighted by K.
        ///       </description></item>
        ///       <item><description>
        ///         <b>Covariance update</b> (Joseph form): the uncertainty shrinks.
        ///         Measuring something always removes some uncertainty (at least along the
        ///         directions measured), which is why P can only stay the same or get
        ///         smaller here - it only grows again in <c>Update()</c> when the state is
        ///         propagated forward with process noise. Because this is a *local*
        ///         observation, the new information is attributed to the independent part:
        ///         <c>P_i′ = (I−K·H)·P_i·(I−K·H)ᵀ + K·R·Kᵀ</c>, while the dependent part
        ///         only receives the shared shrinkage <c>P_d′ = (I−K·H)·P_d·(I−K·H)ᵀ</c>.
        ///       </description></item>
        ///     </list>
        ///   </para>
        /// </summary>
        /// <param name="position">
        ///   <para>
        ///     Where the sensor saw the target: a position in world-space metres (x, y, z).
        ///     Noisy - see R for how noisy, and in which directions.
        ///   </para>
        /// </param>
        /// <param name="R">
        ///   <para>
        ///     Observation noise covariance: a 3x3 matrix modelling the sensor's error for
        ///     *this* observation. The diagonal entries are per-axis variances in m²:
        ///     R[0,0] = 2500 means "the x reading is typically off by ±50 m" (σ = √2500).
        ///     Off-diagonal entries couple the axes, describing correlated errors.
        ///     The filter compares R against the state's own position uncertainty to
        ///     decide how much to believe the observation - large R = mostly ignored,
        ///     small R = the state snaps toward it.
        ///   </para>
        /// </param>
        public void Observe(double3 position, doubleSymmetric3x3 R)
        {
            _state.Observe(position, R, Time.deltaTime);
        }

        /// <summary>
        ///   <para>
        ///     Fuses a single scalar observation into the tracked state. This is the
        ///     counterpart of <c>Observe(double3, double3x3)</c> for sensors that measure one
        ///     number rather than a position - most notably a Doppler sensor, which measures
        ///     the line-of-sight (radial) velocity. The observation matrix H maps the 6D
        ///     state to that one scalar, and R is the scalar observation noise variance. As
        ///     with the position overload, the measurement model (H) and the accuracy (R)
        ///     are supplied by the calling sensor.
        ///   </para>
        ///   <para>
        ///     The maths is done by <c>KalmanCore.update</c> (the scalar overload). Because
        ///     the observation is a single number, the innovation covariance S = H·P·Hᵀ + R
        ///     collapses to a scalar, so the "matrix inversion" in the gain is just a
        ///     division by S. The gain K = P·Hᵀ / S still spreads the scalar correction
        ///     across whichever state components H touches - for a Doppler measurement that
        ///     is the velocity components along the line of sight (and, through the
        ///     position–velocity cross-covariance, the position as well). As with the
        ///     position overload, the new local information from this observation goes
        ///     into the independent part P_i; the dependent part P_d only receives the
        ///     shared <c>(I−K·H)</c> shrinkage.
        ///   </para>
        /// </summary>
        /// <param name="z">
        ///   <para>The observed scalar value, in the units H produces (e.g. m/s for a Doppler reading).</para>
        /// </param>
        /// <param name="H">
        ///   <para>
        ///     1x6 observation matrix mapping the state to this scalar. For Doppler,
        ///     H = [0 0 0 r̂x r̂y r̂z], so H·state is the predicted line-of-sight velocity.
        ///   </para>
        /// </param>
        /// <param name="R">
        ///   <para>
        ///     Observation noise variance (scalar) for this measurement. E.g. a Doppler with
        ///     a 5 m/s standard deviation passes R = 25.
        ///   </para>
        /// </param>
        public void Observe(float z, double1x6 H, float R)
        {
            _state.Observe(z, H, R, Time.deltaTime);
        }

        /// <summary>
        /// Mix a remote state into this remote state
        /// </summary>
        /// <param name="remote"></param>
        public void RemoteObservation(KalmanState6D remote)
        {
            _state.Intersect(remote);
        }

        public override void DrawShapes(Camera cam)
        {
            using (Draw.Command(cam))
            {
                Draw.LineGeometry = LineGeometry.Volumetric3D;
                Draw.ThicknessSpace = ThicknessSpace.Pixels;
                Draw.Thickness = 3;
                // Keep the ring outline a constant 3px even though Draw.Matrix scales it
                // non-uniformly into an ellipse (Uniform would multiply the pixel thickness
                // by the model scale).
                Draw.ScaleMode = Shapes.ScaleMode.Coordinate;

                var pos = EstimatedPosition;

                // The world-axis variance lines above are axis-aligned and ignore the
                // covariance's off-diagonal (correlation) terms, so they don't outline the
                // true uncertainty region. The proper covariance ellipsoid comes from the
                // upper-left 3x3 position block's eigendecomposition P = V Λ Vᵀ: the columns
                // of V are the principal-axis directions and λ the variance along each.
                var Ppos = _state.Covariance.PositionCovariance;
                CovarianceDecompositionJacobi3x3(Ppos, out var lambda, out var vectors);

                // The three principal semi-axes are k·√λᵢ along each eigenvector (k = the
                // shared sigma scale; λ clamped to ≥ 0 to guard against tiny negative values
                // from floating-point error).
                var a0 = _sigmaScale * math.sqrt(math.max(0f, lambda.x)) * vectors.c0;
                var a1 = _sigmaScale * math.sqrt(math.max(0f, lambda.y)) * vectors.c1;
                var a2 = _sigmaScale * math.sqrt(math.max(0f, lambda.z)) * vectors.c2;

                // Draw the ellipsoid's three "great circles": each lies in the plane spanned
                // by two principal axes (normal = the third), so each is an ellipse whose
                // semi-axes are exactly those two principal semi-axes.
                Draw.Color = Color.red;
                DrawEx.DrawEllipseRing((float3)pos, (float3)a2, (float3)a1, (float)math.length(a1), (float)math.length(a0));
                Draw.Color = Color.green;
                DrawEx.DrawEllipseRing((float3)pos, (float3)a0, (float3)a2, (float)math.length(a2), (float)math.length(a1));
                Draw.Color = Color.cyan;
                DrawEx.DrawEllipseRing((float3)pos, (float3)a1, (float3)a0, (float)math.length(a0), (float)math.length(a2));
            }
        }
    }
}
