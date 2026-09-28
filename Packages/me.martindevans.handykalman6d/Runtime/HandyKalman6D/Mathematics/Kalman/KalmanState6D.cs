using HandyKalman6D.Mathematics.Matrices;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Kalman.KalmanCore;
using static HandyKalman6D.Mathematics.Mathematics;

namespace HandyKalman6D.Mathematics.Kalman
{
    public struct KalmanState6D
    {
        private const double kInformationTraceFloor = 1E-16;

        private double6x1 _state;
        public readonly double6x1 State => _state;

        private CovarianceMatrix _covariance;
        public readonly CovarianceMatrix Covariance => _covariance;

        private InformationMatrix? _inverseCovariance;
        public InformationMatrix InverseCovariance
        {
            get
            {
                if (!_inverseCovariance.HasValue)
                {
                    if (trace(_covariance.Value) <= kInformationTraceFloor)
                    {
                        // Check for all-zero covariance matrix. We treat this as no info instead
                        // of perfect knowledge.
                        _inverseCovariance = new InformationMatrix(default);
                    }
                    else
                    {
                        _inverseCovariance = new InformationMatrix(
                            cholesky_inverse(in _covariance.Value)
                        );
                    }
                }

                return _inverseCovariance.Value;
            }
        }

        public readonly double3 EstimatedPosition => _state.c0.xyz;
        public readonly double3 EstimatedVelocity => _state.c0.wuv;

        public readonly bool HasInformation
        {
            get
            {
                var c = _covariance.Value;
                return isfinite(c) && trace(c) > kInformationTraceFloor;
            }
        }

        public readonly double InformationContent => math.max(0, trace(InverseCovariance.Value));

        public KalmanState6D(double6x1 state, CovarianceMatrix covariance)
        {
            _state = state;
            _covariance = covariance;
            _inverseCovariance = null;
        }

        /// <summary>
        /// Advance this state forwards in time using dynamics model (f) and process noise (q)
        /// </summary>
        /// <param name="f">Dynamics model</param>
        /// <param name="q">Process noise</param>
        public void Predict(double6x6 f, doubleSymmetric6x6 q)
        {
            var (state, covariance) = predict(_state, Covariance, f, q);
            SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state forwards in time using dynamics model (f) and process noise (q)
        /// </summary>
        /// <param name="f">Dynamics model</param>
        /// <param name="q">Process noise</param>
        public void Predict(SpecialMatrixFConstantVelocity f, doubleSymmetric6x6 q)
        {
            var (state, covariance) = predict(_state, Covariance, f, q);
            SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state forwards in time using dynamics model (f) and process noise (q)
        /// </summary>
        /// <param name="f">Dynamics model</param>
        /// <param name="q">Process noise</param>
        public void Predict(SpecialMatrixFConstantVelocity f, SpecialMatrixQConstantVelocity q)
        {
            var (state, covariance) = predict(_state, Covariance, f, q);
            SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state forwards in time using dynamics model (f), process noise (q)
        /// and a pre-computed control term (bu)
        /// </summary>
        /// <param name="f">Dynamics model</param>
        /// <param name="q">Process noise</param>
        /// <param name="bu">Pre-computed control term B·u (6x1)</param>
        public void Predict(double6x6 f, doubleSymmetric6x6 q, double6x1 bu)
        {
            var (state, covariance) = predict(_state, Covariance, f, bu, q);
            SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state forwards in time using dynamics model (f), process noise (q)
        /// and a pre-computed control term (bu)
        /// </summary>
        /// <param name="f">Dynamics model</param>
        /// <param name="q">Process noise</param>
        /// <param name="bu">Pre-computed control term B·u (6x1)</param>
        public void Predict(SpecialMatrixFConstantVelocity f, doubleSymmetric6x6 q, double6x1 bu)
        {
            var (state, covariance) = predict(_state, Covariance, f, bu, q);
            SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state forwards in time using dynamics model (f), process noise (q)
        /// and a pre-computed control term (bu)
        /// </summary>
        /// <param name="f">Dynamics model</param>
        /// <param name="q">Process noise</param>
        /// <param name="bu">Pre-computed control term B·u (6x1)</param>
        public void Predict(SpecialMatrixFConstantVelocity f, SpecialMatrixQConstantVelocity q, double6x1 bu)
        {
            var (state, covariance) = predict(_state, Covariance, f, bu, q);
            SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state with oracle-provided motion: the mean follows the
        /// exact position/velocity deltas while the covariance propagates on the
        /// linear constant-velocity model. See <c>KalmanCore.predict_attached</c>.
        /// </summary>
        /// <param name="dt">Time step in seconds.</param>
        /// <param name="delta_pos">Exact position change over the step, in meters.</param>
        /// <param name="delta_vel">Exact velocity change over the step, in meters per second.</param>
        /// <param name="true_pos">Oracle true position at the end of the step.</param>
        /// <param name="Q">Process noise matrix.</param>
        /// <returns>true if the state was updated, false if the inputs were not finite.</returns>
        public bool PredictAttached(float dt, in double3 delta_pos, in double3 delta_vel, in double3 true_pos, doubleSymmetric6x6 Q)
        {
            // Sanity check inputs
            if (!math.any(math.isfinite(delta_pos))
             || !math.any(math.isfinite(delta_vel))
             || !math.any(math.isfinite(true_pos)))
                return false;

            var (state, covariance) = predict_attached(_state, Covariance, delta_pos, delta_vel, dt, Q);
            return SetState(state, covariance, null);
        }

        /// <summary>
        /// Advance this state with oracle-provided motion: the mean follows the
        /// exact position/velocity deltas while the covariance propagates on the
        /// linear constant-velocity model. See <c>KalmanCore.predict_attached</c>.
        /// </summary>
        /// <param name="dt">Time step in seconds.</param>
        /// <param name="delta_pos">Exact position change over the step, in meters.</param>
        /// <param name="delta_vel">Exact velocity change over the step, in meters per second.</param>
        /// <param name="true_pos">Oracle true position at the end of the step.</param>
        /// <param name="Q">Process noise matrix.</param>
        /// <returns>true if the state was updated, false if the inputs were not finite.</returns>
        public bool PredictAttached(float dt, in double3 delta_pos, in double3 delta_vel, in double3 true_pos, SpecialMatrixQConstantVelocity Q)
        {
            // Sanity check inputs
            if (!math.any(math.isfinite(delta_pos))
             || !math.any(math.isfinite(delta_vel))
             || !math.any(math.isfinite(true_pos)))
                return false;

            var (state, covariance) = predict_attached(_state, Covariance, delta_pos, delta_vel, dt, Q);
            return SetState(state, covariance, null);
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
        public bool Observe(double3 position, doubleSymmetric3x3 R)
        {
            // Sanity check inputs
            if (!math.any(math.isfinite(position)) || !isfinite(R))
                return false;

            var (state, covariance) = update(_state, Covariance, position, R);
            return SetState(state, covariance, null);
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
        public bool Observe(float z, double1x6 H, float R)
        {
            // Sanity check inputs
            if (!float.IsFinite(z) || !isfinite(H) || !float.IsFinite(R))
                return false;

            var (state, covariance) = update(in _state, in _covariance, in H, z, R);
            return SetState(state, covariance, null);
        }

        /// <summary>
        /// Fuse an estimate into this state with covariance intersection. Safe to do even if the filters
        /// share some unaccounted for common information.
        /// </summary>
        /// <param name="other"></param>
        public void Intersect(in KalmanState6D other)
        {
            switch (HasInformation, other.HasInformation)
            {
                // Both have information, merge
                case (true, true):
                {
                    // Choose blending value, exit if it fails
                    var omega = choose_omega(InverseCovariance, other.InverseCovariance);
                    if (!omega.HasValue)
                        break;

                    var (state, covariance, invCov) = intersect_info(
                        _state,
                        InverseCovariance,
                        other.State,
                        other.InverseCovariance,
                        omega.Value
                    );

                    SetState(state, covariance, invCov);

                    break;
                }

                case (true, false):
                {
                    // Only local filter has information, do nothing!
                    break;
                }

                case (false, true):
                {
                    // Only remote filter has information, adopt.
                    SetState(other.State, other.Covariance, other.InverseCovariance);
                    break;
                }

                case (false, false):
                {
                    // Neither has information, do nothing!
                    break;
                }
            }
        }

        /// <summary>
        /// Set the state kalman state, with sanity checking for inf/NaN
        /// </summary>
        private bool SetState(in double6x1 state, CovarianceMatrix covariance, InformationMatrix? inverseCovariance)
        {
            if (!isfinite(state) || !isfinite(covariance.Value))
                return false;

            if (inverseCovariance.HasValue && !isfinite(inverseCovariance.Value.Value))
                inverseCovariance = null;

            _state = state;
            _covariance = covariance;
            _inverseCovariance = inverseCovariance;

            return true;
        }
    }
}
