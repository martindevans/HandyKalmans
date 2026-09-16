using Drawing;
using UnityEngine;
using Unity.Mathematics;
using Mathematics.Matrices;
using Shapes;

using static Mathematics.Kalman.KalmanCore;
using static Mathematics.Matrices.MatrixFuncs;

namespace Scenes.BasicKalmanMotion
{
    public class SensorPlatform
        : ImmediateModeShapeDrawer
    {
        public Transform ActualTarget;
        public Transform EstimatedTarget;

        [Header("Initial state")]
        [SerializeField]
        private float3 _initialPosition;

        [SerializeField]
        private float3 _initialVelocity;

        [SerializeField]
        private float _initialSigmaP = 10f;

        [SerializeField]
        private float _initialSigmaV = 50f;

        [Header("Process noise")]
        [SerializeField]
        private float _processNoisePos = 1f;

        [SerializeField]
        private float _processNoiseVel = 1f;

        [Header("Draw")]
        [Range(0f, 5f)]
        [SerializeField]
        private float _sigmaScale = 1f;

        private float6x1 _state;
        private float6x6 _covariance;

        public float6x1 State => _state;
        public float6x6 Covariance => _covariance;

        public Vector3 EstimatedPosition => new Vector3(_state.c0.x, _state.c0.y, _state.c0.z);
        public Vector3 EstimatedVelocity => new Vector3(_state.c0.w, _state.c0.u, _state.c0.v);

        private void Start()
        {
            (_state, _covariance) = init(
                _initialPosition,
                _initialVelocity,
                _initialSigmaP,
                _initialSigmaV
            );
        }

        private void Update()
        {
            var dt = Time.deltaTime;
            var F = build_F(dt);
            var Q = build_Q(_processNoisePos, _processNoiseVel, dt);
            var (state, covariance) = predict(_state, _covariance, F, Q);
            SetState(state, covariance);

            if (EstimatedTarget)
                EstimatedTarget.position = EstimatedPosition;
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
        ///         <b>Covariance update</b> <c>P′ = P − K·H·P</c>: the uncertainty shrinks.
        ///         Measuring something always removes some uncertainty (at least along the
        ///         directions measured), which is why P can only stay the same or get
        ///         smaller here - it only grows again in <c>Update()</c> when the state is
        ///         propagated forward with process noise.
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
        public void Observe(float3 position, float3x3 R)
        {
            // The five-stage update (innovation → innovation covariance → gain →
            // state → covariance) is implemented in KalmanCore.update; the summary
            // above describes what each stage does.

            // Sanity: reject an observation that already carries NaN/inf - fusing it
            // would poison the state and the covariance irrecoverably.
            if (!math.any(math.isfinite(position)) || !isfinite(R))
            {
                Debug.LogWarning($"SensorPlatform: rejected position observation (non-finite input): position={position}, R={R}");
                return;
            }

            var (state, covariance) = update(_state, _covariance, position, R);
            SetState(state, covariance);
        }

        /// <summary>
        ///   <para>
        ///     Fuses a single scalar observation into the tracked state. This is the
        ///     counterpart of <c>Observe(float3, float3x3)</c> for sensors that measure one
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
        ///     position–velocity cross-covariance, the position as well).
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
        public void Observe(float z, float1x6 H, float R)
        {
            // Sanity: reject an observation that already carries NaN/inf - fusing it
            // would poison the state and the covariance irrecoverably.
            if (!float.IsFinite(z) || !isfinite(H) || !float.IsFinite(R))
            {
                Debug.LogWarning($"SensorPlatform: rejected scalar observation (non-finite input): z={z}, H={H}, R={R}");
                return;
            }

            var (state, covariance) = update(in _state, in _covariance, in H, z, R);
            SetState(state, covariance);
        }

        /// <summary>
        /// Fuse an estimate into this state with covariance intersection. Safe to do even if the filters
        /// share some unaccounted for common information.
        /// </summary>
        /// <param name="inpState"></param>
        /// <param name="inpCovariance"></param>
        public void CovarianceIntersection(float6x1 inpState, float6x6 inpCovariance)
        {
            var (state, covariance) = intersect(
                inpState,
                inpCovariance,
                _state,
                _covariance
            );

            SetState(state, covariance);
        }

        /// <summary>
        /// Set the state kalman state, with sanity checking for inf/NaN
        /// </summary>
        public void SetState(float6x1 state, float6x6 covariance)
        {
            if (!isfinite(state) || !isfinite(covariance))
            {
                Debug.LogWarning($"SensorPlatform: rejected state (non-finite input): state={state}, covariance={covariance}");
                return;
            }

            _state = state;
            _covariance = covariance;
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
                var Ppos = new float3x3(
                    new float3(_covariance.c0.x, _covariance.c0.y, _covariance.c0.z),
                    new float3(_covariance.c1.x, _covariance.c1.y, _covariance.c1.z),
                    new float3(_covariance.c2.x, _covariance.c2.y, _covariance.c2.z)
                );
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
                DrawEx.DrawEllipseRing(pos, a2, a1, math.length(a1), math.length(a0));
                Draw.Color = Color.green;
                DrawEx.DrawEllipseRing(pos, a0, a2, math.length(a2), math.length(a1));
                Draw.Color = Color.cyan;
                DrawEx.DrawEllipseRing(pos, a1, a0, math.length(a0), math.length(a2));
            }
        }
    }
}
