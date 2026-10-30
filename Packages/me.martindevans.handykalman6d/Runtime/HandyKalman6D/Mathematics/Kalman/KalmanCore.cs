using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;
using static Unity.Mathematics.math;

namespace HandyKalman6D.Mathematics.Kalman
{
    public static class KalmanCore
    {
        #region constants
        // Constant 3x6 observation matrix: extracts the first 3 components
        // (position) from the 6-component state. Observations are in cartesian
        // space, so this never changes.
        private static readonly SpecialMatrixHPosition H = default;

        // Its transpose, 6x3.
        private static readonly SpecialMatrixHTranspose HT = default;
        #endregion

        #region init
        /// <summary>
        ///   <para>Initializes the Kalman filter state for a new track.</para>
        ///   <para>
        ///     A Kalman filter tracks a target by maintaining two things:
        ///     <list type="bullet">
        ///       <item><description>
        ///         <c>state</c> - the filter's current best estimate of where the target is
        ///         and how fast it's moving: [x, y, z, vx, vy, vz]
        ///       </description></item>
        ///       <item><description>
        ///         <c>covariance</c> (P) - a 6x6 matrix describing how much the filter
        ///         trusts each part of the state. Larger values = more uncertainty.
        ///       </description></item>
        ///     </list>
        ///   </para>
        ///   <para>
        ///     This method builds the initial state [r0, v0] and a diagonal P with
        ///     per-axis sigma_p² on the position components and per-axis sigma_v² on the
        ///     velocity components. Called once at track start.
        ///   </para>
        ///   <para>
        ///     If velocity is unknown, pass v0 = (0,0,0) and sigma_v large (e.g. 100 m/s).
        ///     The large sigma_v tells the filter "I have no idea how fast it's moving",
        ///     so the first few observations will pull the velocity estimate quickly.
        ///   </para>
        /// </summary>
        /// <param name="r0">
        ///   <para>
        ///     Initial position estimate in cartesian meters (x, y, z).
        ///     This is the filter's first guess of where the target is.
        ///   </para>
        /// </param>
        /// <param name="v0">
        ///   <para>
        ///     Initial velocity estimate in meters per second (vx, vy, vz).
        ///     May be (0,0,0) if unknown; the filter will learn the true
        ///     velocity from subsequent observations.
        ///   </para>
        /// </param>
        /// <param name="sigma_p">
        ///   <para>
        ///     Standard deviation of the position estimate, in meters, per axis.
        ///     Expresses how much we trust r0: small = "we know the position well",
        ///     large = "we're not sure where it is".
        ///     It is squared to form the variance (sigma_p²) placed on P's diagonal.
        ///     E.g. a GPS with 5 m accuracy: <c>(5, 5, 5)</c>.
        ///   </para>
        /// </param>
        /// <param name="sigma_v">
        ///   <para>
        ///     Standard deviation of the velocity estimate, in meters per second, per axis.
        ///     Same idea as sigma_p but for v0. Use e.g. (100, 100, 100) when velocity is unknown.
        ///   </para>
        /// </param>
        /// <returns>
        ///   <para>
        ///     <c>state</c>: the 6-element state column vector (double6x1) [x, y, z, vx, vy, vz].
        ///     Position comes first because the special H matrix extracts the
        ///     first 3 components as the observed position.
        ///   </para>
        ///   <para>
        ///     <c>covariance</c>: the 6x6 covariance matrix P.
        ///     Diagonal entries are the variances (σ²) of each state component;
        ///     off-diagonal entries are covariances (correlations) between components.
        ///     At initialization P is diagonal (all off-diagonals zero) because we
        ///     assume position and velocity are uncorrelated before any observations.
        ///   </para>
        /// </returns>
        public static (double6x1 state, CovarianceMatrix covariance, InformationMatrix info) init(in double3 r0, in double3 v0, in double3 sigma_p, in double3 sigma_v)
        {
            // State layout: position components 0-2, velocity components 3-5.
            var state = from_rows(
                r0.x, r0.y, r0.z,
                v0.x, v0.y, v0.z
            );

            var sigma_p2 = sigma_p * sigma_p;
            var sigma_v2 = sigma_v * sigma_v;

            // P starts diagonal:
            //   variance = sigma² (sigma is a standard deviation, variance is its square)
            //   components 0-2 get the per-axis position variances (sigma_p²)
            //   components 3-5 get the per-axis velocity variances (sigma_v²)
            var covariance = make_diag(
                sigma_p2.x,
                sigma_p2.y,
                sigma_p2.z,
                sigma_v2.x,
                sigma_v2.y,
                sigma_v2.z
            );

            var info = inverse(covariance);

            return (
                state,
                new CovarianceMatrix(covariance),
                new InformationMatrix(info)
            );
        }

        /// <summary>
        ///   <para>init overload: applies the same uncertainty to all three axes.</para>
        /// </summary>
        /// <param name="r0">Initial position estimate in cartesian meters (x, y, z).</param>
        /// <param name="v0">Initial velocity estimate in meters per second (vx, vy, vz).</param>
        /// <param name="sigma_p">Standard deviation of the position estimate, in meters, applied to all axes.</param>
        /// <param name="sigma_v">Standard deviation of the velocity estimate, in meters per second, applied to all axes.</param>
        /// <returns><c>state</c> and initial <c>covariance</c>, as in the <c>double3</c> sigmas overload.</returns>
        public static (double6x1 state, CovarianceMatrix covariance, InformationMatrix info) init(in double3 r0, in double3 v0, double sigma_p, double sigma_v)
        {
            return init(
                r0, v0,
                new double3(sigma_p, sigma_p, sigma_p),
                new double3(sigma_v, sigma_v, sigma_v)
            );
        }
        #endregion

        #region predict
        /// <summary>
        ///   <para>Time update (prediction step).</para>
        ///   <para>
        ///     Propagates the state forward through the dynamics model F and
        ///     adds the process noise Q:
        ///     <code>
        ///       x' = F · x
        ///       P' = F · P · Fᵀ + Q
        ///     </code>
        ///   </para>
        ///   <para>
        ///     F (the state transition matrix) encodes how position and velocity evolve
        ///     over a time step dt. For simple linear motion: new position = old position
        ///     + velocity · dt, velocity unchanged.
        ///     Q (the process noise covariance) represents the uncertainty introduced by
        ///     the dynamics model being imperfect (e.g. accelerations the model doesn't
        ///     know about). P grows with Q every step, so the filter becomes less
        ///     confident the longer it has to predict without an observation.
        ///   </para>
        ///   <para>
        ///     Linear state/covariance prediction. Use only when you're not doing the
        ///     Kepler split - for short dt between measurements, this is fine. If you
        ///     always propagate state with propagate_state, you can skip the state line
        ///     here and only use F for P.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <param name="Q">6x6 process noise covariance for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in double6x6 F, in doubleSymmetric6x6 Q)
        {
            ref readonly var p = ref P.Value;

            // x' = F · x
            var state = matmul(F, x);

            // P' = F · P · Fᵀ + Q
            //var covariance = matmul(matmul(F, p), transpose(F)) + Q;
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Time update (prediction step).</para>
        ///   <para>
        ///     Propagates the state forward through the dynamics model F and
        ///     adds the process noise Q:
        ///     <code>
        ///       x' = F · x
        ///       P' = F · P · Fᵀ + Q
        ///     </code>
        ///   </para>
        ///   <para>
        ///     F (the state transition matrix) encodes how position and velocity evolve
        ///     over a time step dt. For simple linear motion: new position = old position
        ///     + velocity · dt, velocity unchanged.
        ///     Q (the process noise covariance) represents the uncertainty introduced by
        ///     the dynamics model being imperfect (e.g. accelerations the model doesn't
        ///     know about). P grows with Q every step, so the filter becomes less
        ///     confident the longer it has to predict without an observation.
        ///   </para>
        ///   <para>
        ///     Linear state/covariance prediction. Use only when you're not doing the
        ///     Kepler split - for short dt between measurements, this is fine. If you
        ///     always propagate state with propagate_state, you can skip the state line
        ///     here and only use F for P.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <param name="Q">6x6 process noise covariance for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in SpecialMatrixFConstantVelocity F, in doubleSymmetric6x6 Q)
        {
            ref readonly var p = ref P.Value;

            // x' = F · x
            var state = matmul(F, x);

            // P' = F · P · Fᵀ + Q
            //var covariance = matmul(matmul(F, p), transpose(F)) + Q;
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Time update (prediction step).</para>
        ///   <para>
        ///     Propagates the state forward through the dynamics model F and
        ///     adds the process noise Q:
        ///     <code>
        ///       x' = F · x
        ///       P' = F · P · Fᵀ + Q
        ///     </code>
        ///   </para>
        ///   <para>
        ///     F (the state transition matrix) encodes how position and velocity evolve
        ///     over a time step dt. For simple linear motion: new position = old position
        ///     + velocity · dt, velocity unchanged.
        ///     Q (the process noise covariance) represents the uncertainty introduced by
        ///     the dynamics model being imperfect (e.g. accelerations the model doesn't
        ///     know about). P grows with Q every step, so the filter becomes less
        ///     confident the longer it has to predict without an observation.
        ///   </para>
        ///   <para>
        ///     Linear state/covariance prediction. Use only when you're not doing the
        ///     Kepler split - for short dt between measurements, this is fine. If you
        ///     always propagate state with propagate_state, you can skip the state line
        ///     here and only use F for P.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <param name="Q">6x6 process noise covariance for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in SpecialMatrixFConstantVelocity F, in SpecialMatrixQConstantVelocity Q)
        {
            ref readonly var p = ref P.Value;

            // x' = F · x
            var state = matmul(F, x);

            // P' = F · P · Fᵀ + Q
            //var covariance = matmul(matmul(F, p), transpose(F)) + Q;
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Time update (prediction step).</para>
        ///   <para>
        ///     Propagates the state forward through the dynamics model F:
        ///     <code>
        ///       x' = F · x
        ///       P' = F · P · Fᵀ
        ///     </code>
        ///   </para>
        ///   <para>
        ///     F (the state transition matrix) encodes how position and velocity evolve
        ///     over a time step dt. For simple linear motion: new position = old position
        ///     + velocity · dt, velocity unchanged.
        ///     This overload assumes the dynamics model is perfect (no process noise),
        ///     so P does not grow between observations. Use an overload that takes Q
        ///     when the model is imperfect (e.g. accelerations the model doesn't know
        ///     about) - P grows with Q every step, so the filter becomes less confident
        ///     the longer it has to predict without an observation.
        ///   </para>
        ///   <para>
        ///     Linear state/covariance prediction. Use only when you're not doing the
        ///     Kepler split - for short dt between measurements, this is fine. If you
        ///     always propagate state with propagate_state, you can skip the state line
        ///     here and only use F for P.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in SpecialMatrixFConstantVelocity F)
        {
            ref readonly var p = ref P.Value;

            // x' = F · x
            var state = matmul(F, x);

            // P' = F · P · Fᵀ
            //var covariance = matmul(matmul(F, p), transpose(F));
            var covariance = matmul_abat(F, p);

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Time update with a known control input.</para>
        ///   <para>
        ///     Same as the plain <c>predict</c>, but the state model includes the
        ///     control term B·u, which the caller pre-computes:
        ///     <code>
        ///       x' = F · x + B·u
        ///       P' = F · P · Fᵀ + Q
        ///     </code>
        ///   </para>
        ///   <para>
        ///     B (6x3) maps the 3D control input u into the 6D state; the caller
        ///     passes the product B·u as <paramref name="Bu"/>. For the
        ///     constant-velocity model driven by a per-axis acceleration u:
        ///     <code>
        ///       B = [ ½dt²  0      0      ]
        ///           [ 0     ½dt²   0      ]
        ///           [ 0     0      ½dt²   ]
        ///           [ dt    0      0      ]
        ///           [ 0     dt     0      ]
        ///           [ 0     0      dt     ]
        ///     </code>
        ///     (rows 0-2 position, rows 3-5 velocity).
        ///     Since u is assumed known exactly, it shifts the mean but adds no
        ///     uncertainty: P propagates exactly as in <c>predict</c>.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <param name="Bu">Pre-computed control term B·u (6x1), e.g. from a per-axis acceleration u.</param>
        /// <param name="Q">6x6 process noise covariance for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in double6x6 F, in double6x1 Bu, in doubleSymmetric6x6 Q)
        {
            ref readonly var p = ref P.Value;

            // x' = F·x + B·u
            var state = matmul(F, x) + Bu;

            // P' = F·P·Fᵀ + Q (u is known exactly, so it adds no uncertainty)
            //var covariance = matmul(matmul(F, p), transpose(F)) + Q;
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Time update with a known control input.</para>
        ///   <para>
        ///     Same as the plain <c>predict</c>, but the state model includes the
        ///     control term B·u, which the caller pre-computes:
        ///     <code>
        ///       x' = F · x + B·u
        ///       P' = F · P · Fᵀ + Q
        ///     </code>
        ///   </para>
        ///   <para>
        ///     B (6x3) maps the 3D control input u into the 6D state; the caller
        ///     passes the product B·u as <paramref name="Bu"/>. For the
        ///     constant-velocity model driven by a per-axis acceleration u:
        ///     <code>
        ///       B = [ ½dt²  0      0      ]
        ///           [ 0     ½dt²   0      ]
        ///           [ 0     0      ½dt²   ]
        ///           [ dt    0      0      ]
        ///           [ 0     dt     0      ]
        ///           [ 0     0      dt     ]
        ///     </code>
        ///     (rows 0-2 position, rows 3-5 velocity).
        ///     Since u is assumed known exactly, it shifts the mean but adds no
        ///     uncertainty: P propagates exactly as in <c>predict</c>.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <param name="Bu">Pre-computed control term B·u (6x1), e.g. from a per-axis acceleration u.</param>
        /// <param name="Q">6x6 process noise covariance for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in SpecialMatrixFConstantVelocity F, in double6x1 Bu, in doubleSymmetric6x6 Q)
        {
            ref readonly var p = ref P.Value;

            // x' = F·x + B·u
            var state = matmul(F, x) + Bu;

            // P' = F·P·Fᵀ + Q (u is known exactly, so it adds no uncertainty)
            //var covariance = matmul(matmul(F, p), transpose(F)) + Q;
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Time update with a known control input.</para>
        ///   <para>
        ///     Same as the plain <c>predict</c>, but the state model includes the
        ///     control term B·u, which the caller pre-computes:
        ///     <code>
        ///       x' = F · x + B·u
        ///       P' = F · P · Fᵀ + Q
        ///     </code>
        ///   </para>
        ///   <para>
        ///     B (6x3) maps the 3D control input u into the 6D state; the caller
        ///     passes the product B·u as <paramref name="Bu"/>. For the
        ///     constant-velocity model driven by a per-axis acceleration u:
        ///     <code>
        ///       B = [ ½dt²  0      0      ]
        ///           [ 0     ½dt²   0      ]
        ///           [ 0     0      ½dt²   ]
        ///           [ dt    0      0      ]
        ///           [ 0     dt     0      ]
        ///           [ 0     0      dt     ]
        ///     </code>
        ///     (rows 0-2 position, rows 3-5 velocity).
        ///     Since u is assumed known exactly, it shifts the mean but adds no
        ///     uncertainty: P propagates exactly as in <c>predict</c>.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="F">6x6 state transition matrix for the time step.</param>
        /// <param name="Bu">Pre-computed control term B·u (6x1), e.g. from a per-axis acceleration u.</param>
        /// <param name="Q">6x6 process noise covariance for the time step.</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict(in double6x1 x, in CovarianceMatrix P, in SpecialMatrixFConstantVelocity F, in double6x1 Bu, in SpecialMatrixQConstantVelocity Q)
        {
            ref readonly var p = ref P.Value;

            // x' = F·x + B·u
            var state = matmul(F, x) + Bu;

            // P' = F·P·Fᵀ + Q (u is known exactly, so it adds no uncertainty)
            //var covariance = matmul(matmul(F, p), transpose(F)) + Q;
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>
        ///     Oracle-driven time update. The mean follows exact (oracle) motion -
        ///     e.g. a propagator's true orbital deltas - while the covariance
        ///     propagates on the linear constant-velocity model:
        ///     <code>
        ///       x' = x + [Δp; Δv]
        ///       P' = F(dt)·P·F(dt)ᵀ + Q(dt)
        ///     </code>
        ///   </para>
        ///   <para>
        ///     Use this when external information supplies the exact position and
        ///     velocity change over the step, so the mean no longer needs the linear
        ///     model. The covariance still propagates with the linear F (the exact
        ///     F of the true dynamics is unknown) plus Q to keep it honest.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="delta_pos">Exact position change over the step, in meters, from the oracle.</param>
        /// <param name="delta_vel">Exact velocity change over the step, in meters per second, from the oracle.</param>
        /// <param name="dt">Time step in seconds.</param>
        /// <param name="Q">Process noise matrix</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict_attached(in double6x1 x, in CovarianceMatrix P, in double3 delta_pos, in double3 delta_vel, double dt, doubleSymmetric6x6 Q)
        {
            ref readonly var p = ref P.Value;

            // Mean follows the oracle deltas (exact motion).
            var state = x + from_cols(new double6(delta_pos, delta_vel));

            // Covariance propagates on the linear model.
            var F = build_F(dt);
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>
        ///     Oracle-driven time update. The mean follows exact (oracle) motion -
        ///     e.g. a propagator's true orbital deltas - while the covariance
        ///     propagates on the linear constant-velocity model:
        ///     <code>
        ///       x' = x + [Δp; Δv]
        ///       P' = F(dt)·P·F(dt)ᵀ + Q(dt)
        ///     </code>
        ///   </para>
        ///   <para>
        ///     Use this when external information supplies the exact position and
        ///     velocity change over the step, so the mean no longer needs the linear
        ///     model. The covariance still propagates with the linear F (the exact
        ///     F of the true dynamics is unknown) plus Q to keep it honest.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="delta_pos">Exact position change over the step, in meters, from the oracle.</param>
        /// <param name="delta_vel">Exact velocity change over the step, in meters per second, from the oracle.</param>
        /// <param name="dt">Time step in seconds.</param>
        /// <param name="Q">Process noise matrix</param>
        /// <returns>The updated (state, covariance) after the time step.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) predict_attached(in double6x1 x, in CovarianceMatrix P, in double3 delta_pos, in double3 delta_vel, double dt, SpecialMatrixQConstantVelocity Q)
        {
            ref readonly var p = ref P.Value;

            // Mean follows the oracle deltas (exact motion).
            var state = x + from_cols(new double6(delta_pos, delta_vel));

            // Covariance propagates on the linear model.
            var F = build_F(dt);
            var covariance = matmul_abat(F, p) + Q;

            return (state, new(covariance));
        }
        #endregion

        #region update

        /// <summary>
        ///   <para>Measurement update (correction step).</para>
        ///   <para>
        ///     Fuses a new observation z with the current state:
        ///     <code>
        ///       y    = z - H·x         innovation: observation minus prediction
        ///       S    = H·P·Hᵀ + R      innovation covariance (uncertainty of y)
        ///       Sinv = invert3x3(S)
        ///       K    = P·Hᵀ · Sinv     Kalman gain: how much to trust the observation
        ///       x'   = x + K·y
        ///       P'   = P - K·(H·P)     shortcut form, avoids building I - K·H
        ///     </code>
        ///   </para>
        ///   <para>
        ///     The innovation y is the mismatch between where the filter thinks the
        ///     target is and where the observation says it is. S measures how uncertain
        ///     that mismatch is: H·P·Hᵀ is the observation-space uncertainty of the
        ///     predicted position, R is the observation noise itself.
        ///     The Kalman gain K balances the two: if the observation is very noisy
        ///     (large R), K is small and the state barely moves; if the state is very
        ///     uncertain (large P), K is large and the state jumps toward the observation.
        ///     P shrinks after every update - an observation always reduces uncertainty.
        ///   </para>
        ///   <para>All H operations hit the special H matrix type dispatch.</para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="z">Observed position in cartesian meters (3D).</param>
        /// <param name="R_cart">3x3 observation noise covariance (position only).</param>
        /// <param name="dt"></param>
        /// <returns>The updated (state, covariance) after the observation is fused.</returns>
        public static (double6x1 state, CovarianceMatrix covariance) update(in double6x1 x, in CovarianceMatrix P, in double3 z, doubleSymmetric3x3 R_cart, double dt)
        {
            // Fix timestep
            R_cart /= dt;

            ref readonly var p = ref P.Value;

            // ---- Innovation (measurement residual) ----
            // What this block does: finds out how far the new observation z is
            // from where the filter currently predicts the target to be.
            // If the filter's prediction were perfect and the observation noiseless,
            // y would be exactly zero and nothing else would need to happen.
            // y = z - H·x
            // H·x extracts the position part (first 3 components) of the state,
            // so the subtraction compares observation against prediction.
            var Hx = matmul(H, x);
            var y = new double3x1(z) - Hx;

            // ---- Innovation covariance ----
            // What this block does: works out how uncertain y is, so the filter
            // can judge whether this observation deserves to be believed.
            // y is uncertain for two reasons: the predicted position is itself
            // uncertain (measured by H·P·Hᵀ, the state uncertainty projected into
            // observation space) and the observation is noisy (R_cart).
            // S is the sum of both. S acts as the denominator of the gain below:
            // larger S means the observation carries less weight.
            // S = H·P·Hᵀ + R
            // H·P is computed once and reused in the covariance update below.
            var S = matmul_abat(H, p) + R_cart;

            // ---- Kalman gain ----
            // What this block does: computes the weighting K that decides how much of
            // the innovation y actually gets applied to the state.
            // K is large when the observation is trustworthy relative to the state
            // (small R or large P) and small when it isn't.
            // K is 6x3: it maps the 3D innovation into a 6D state correction.
            // Note that it also spreads the correction into the velocity components -
            // that is how the filter learns velocity from position-only observations.
            // K = P·Hᵀ · S⁻¹
            var K = matmul(matmul(p, HT), inverse(S));

            // ---- State update ----
            // What this block does: nudges the state toward the observation, by the
            // amount weighted by K. Small K means the state barely moves;
            // large K means it jumps most of the way to the observation.
            // x' = x + K·y
            var state = x + matmul(K, y);

            // ---- Covariance update ----
            // What this block does: shrinks the uncertainty now that the observation
            // has been fused in. The bigger K was, the more uncertainty is removed.
            // P can only stay the same or get smaller, which is why the filter
            // becomes more confident with every observation.
            // Joseph form: P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ
            // Numerically more stable than the shortcut P - K·(H·P): the result is
            // guaranteed to stay symmetric positive semi-definite even when the
            // observation noise is very anisotropic (e.g. a near-zero range variance).
            var I_KH = double6x6.identity - matmul(K, H);

            //var covariance = matmul(matmul(I_KH, p), transpose(I_KH)) + matmul(matmul(K, R_cart), transpose(K));
            var covariance = matmul_abat(I_KH, p) + matmul_abat(K, R_cart);

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Measurement update with an explicit 3x6 observation matrix.</para>
        ///   <para>
        ///     Same algorithm as the <c>double3</c> overload, but H is passed explicitly
        ///     instead of the constant position-only special matrix. Use this for 3D
        ///     observations that are not a plain position extraction (e.g. a position
        ///     measured in a rotated frame, or a mix of position and velocity).
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="H">3x6 observation matrix mapping the 6D state to the 3D observation.</param>
        /// <param name="z">Observed value (3x1).</param>
        /// <param name="R">3x3 observation noise covariance.</param>
        /// <param name="dt"></param>
        public static (double6x1 state, CovarianceMatrix covariance) update(in double6x1 x, in CovarianceMatrix P, in double3x6 H, in double3x1 z, doubleSymmetric3x3 R, double dt)
        {
            // Fix timestep
            R /= dt;

            ref readonly var p = ref P.Value;

            // y = z - H·x
            var Hx = matmul(H, x);
            var y = z - Hx;

            // S = H·P·Hᵀ + R
            var HP = matmul(H, p);
            var S = matmul(HP, transpose(H)) + (double3x3)R;

            // K = P·Hᵀ · S⁻¹
            var K = matmul(transpose(HP), inverse(S));

            // x' = x + K·y
            var state = x + matmul(K, y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            var I_KH = double6x6.identity - matmul(K, H);

            //var covariance = matmul(matmul(I_KH, p), transpose(I_KH)) + matmul(matmul(K, R), transpose(K));
            var covariance = matmul_abat(I_KH, p) + matmul_abat(K, R);

            return (state, new(covariance));
        }

        /// <summary>
        ///   <para>Measurement update for a single scalar observation, e.g. Doppler (line-of-sight velocity).</para>
        ///   <para>
        ///     Same algorithm as the other update overloads, with a 1x6 H, a scalar
        ///     observation and a scalar R. S collapses to a scalar, so no matrix
        ///     inversion is needed - just a division.
        ///     For Doppler, H = [0 0 0 r̂x r̂y r̂z] where r̂ is the unit line-of-sight
        ///     vector, rebuilt from the current state estimate every measurement.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="H">1x6 observation matrix.</param>
        /// <param name="z">Observed scalar value.</param>
        /// <param name="R">Observation noise variance (scalar).</param>
        /// <param name="dt"></param>
        public static (double6x1 state, CovarianceMatrix covariance) update(in double6x1 x, in CovarianceMatrix P, in double1x6 H, double z, double R, double dt)
        {
            // Fix timestep
            R /= dt;

            ref readonly var p = ref P.Value;

            // y = z - H·x (scalar innovation)
            var y = z - matmul(H, x);

            // S = H·P·Hᵀ + R (scalar innovation covariance)
            var HP = matmul(H, p);
            var S = matmul(HP, transpose(H)) + R;

            // K = P·Hᵀ / S (S is a scalar, so S⁻¹ = 1/S)
            var K = double6x1.from_cols(transpose(HP).c0 * (1.0 / S));

            // x' = x + K·y
            var state = x + from_cols(K.c0 * y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            var I_KH = double6x6.identity - matmul(K, H);

            //var covariance = matmul(matmul(I_KH, p), transpose(I_KH)) + matmul(K, transpose(K)) * R;
            var covariance = (double6x6)matmul_abat(I_KH, p) + matmul(K, transpose(K)) * R;

            return (state, new(symmetrize(covariance)));
        }

        /// <summary>
        ///   <para>Measurement update for 4D observations, e.g. position + Doppler.</para>
        ///   <para>
        ///     Same algorithm as the other update overloads, with a 4x6 H, a 4x1
        ///     observation and a 4x4 R. S is a 4x4, inverted with math.inverse.
        ///     A typical H stacks the position rows above the Doppler row:
        ///     <code>
        ///       H = [ 1 0 0  0  0  0  ]
        ///           [ 0 1 0  0  0  0  ]
        ///           [ 0 0 1  0  0  0  ]
        ///           [ 0 0 0  r̂x r̂y r̂z ]
        ///     </code>
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="H">4x6 observation matrix mapping the 6D state to the 4D observation.</param>
        /// <param name="z">Observed value (4x1).</param>
        /// <param name="R">4x4 observation noise covariance.</param>
        /// <param name="dt"></param>
        public static (double6x1 state, CovarianceMatrix covariance) update(in double6x1 x, in CovarianceMatrix P, in double4x6 H, in double4x1 z, double4x4 R, double dt)
        {
            // Fix timestep
            R /= dt;

            ref readonly var p = ref P.Value;

            // y = z - H·x
            var Hx = matmul(H, x);
            var y = z - Hx;

            // S = H·P·Hᵀ + R
            var HP = matmul(H, p);
            var S = matmul(HP, transpose(H)) + R;

            // K = P·Hᵀ · S⁻¹
            var K = matmul(transpose(HP), inverse(S));

            // x' = x + K·y
            var state = x + matmul(K, y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            var I_KH = double6x6.identity - matmul(K, H);

            //var covariance = matmul(matmul(I_KH, p), transpose(I_KH)) + matmul(matmul(K, R), transpose(K));
            var covariance = (double6x6)matmul_abat(I_KH, p) + matmul_abat(K, R);

            return (state, new(symmetrize(covariance)));
        }

        /// <summary>
        ///   <para>Measurement update for 6D observations, i.e. position and full velocity observed directly.</para>
        ///   <para>
        ///     Same algorithm as the other update overloads, with a 6x6 H, a 6x1
        ///     observation and a 6x6 R. S is a 6x6, inverted with invert6x6.
        ///     For a pure position+velocity sensor H is the identity; a non-identity
        ///     H can mix or rotate the observed components.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">Current 6x6 state covariance.</param>
        /// <param name="H">6x6 observation matrix mapping the 6D state to the 6D observation.</param>
        /// <param name="z">Observed value (6x1).</param>
        /// <param name="R">6x6 observation noise covariance.</param>
        /// <param name="dt"></param>
        public static (double6x1 state, CovarianceMatrix covariance) update(in double6x1 x, in CovarianceMatrix P, in double6x6 H, in double6x1 z, doubleSymmetric6x6 R, double dt)
        {
            // Fix timestep
            R /= dt;

            ref readonly var p = ref P.Value;

            // y = z - H·x
            var Hx = matmul(H, x);
            var y = z - Hx;

            // S = H·P·Hᵀ + R
            var HP = matmul(H, p);
            var S = matmul(HP, transpose(H)) + (double6x6)R;

            // K = P·Hᵀ · S⁻¹
            var K = matmul(transpose(HP), cholesky_inverse(S));

            // x' = x + K·y
            var state = x + matmul(K, y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            var I_KH = double6x6.identity - matmul(K, H);

            //var covariance = matmul(matmul(I_KH, p), transpose(I_KH)) + matmul(matmul(K, R), transpose(K));
            var covariance = matmul_abat(I_KH, p) + matmul_abat(K, R);

            return (state, new(covariance));
        }
        #endregion

        #region mahalanobis
        /// <summary>
        ///   <para>Mahalanobis distance between two 6D state estimates,
        ///     measured with a pre-inverted covariance:
        ///     <code>
        ///       d = sqrt(Δᵀ · J · Δ),   Δ = x − μ,   J = Σ⁻¹
        ///     </code>
        ///   </para>
        ///   <para>
        ///     The distance is in normalized (σ) units: d = 0 means the two
        ///     estimates coincide, and d grows as their disagreement becomes
        ///     large relative to the covariance. It answers "how many sigma
        ///     apart are these two state estimates?" - useful for judging
        ///     whether two tracks refer to the same target, or how far an
        ///     estimate has drifted from a reference state.
        ///   </para>
        ///   <para>
        ///     The covariance inverse J is passed in rather than computed
        ///     here, so callers that already carry an information matrix
        ///     (e.g. from intersect_info) can reuse it without a 6x6
        ///     inversion on the hot path. J must be the inverse of the
        ///     covariance of the difference x − μ.
        ///   </para>
        /// </summary>
        /// <param name="x">First state column vector [x, y, z, vx, vy, vz] (6x1).</param>
        /// <param name="mu">Reference state column vector [x, y, z, vx, vy, vz] (6x1).</param>
        /// <param name="info">Pre-inverted 6x6 covariance (information matrix) J = Σ⁻¹ of the difference x − mu.</param>
        /// <returns>Mahalanobis distance d = sqrt((x−mu)ᵀ·J·(x−mu)), in σ units.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double mahalanobis_distance(in double6x1 x, in double6x1 mu, in InformationMatrix info)
        {
            var delta = x - mu;
            var Jd = matmul(info.Value, delta);
            return sqrt(csum(Jd.c0 * delta.c0));
        }
        #endregion

        #region intersection
        /// <summary>
        /// Perform intersection with per-inverted matrices
        /// </summary>
        /// <param name="x0"></param>
        /// <param name="J0m">Information matrix (inverted covariance)</param>
        /// <param name="x1"></param>
        /// <param name="J1m">Information matrix (inverted covariance)</param>
        /// <param name="omega"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static (double6x1 state, CovarianceMatrix covariance, InformationMatrix invCovariance) intersect_info(in double6x1 x0, in InformationMatrix J0m, in double6x1 x1, in InformationMatrix J1m, double omega)
        {
            if (omega is < 0 or > 1)
                throw new ArgumentOutOfRangeException(nameof(omega));

            ref readonly var J0 = ref J0m.Value;
            ref readonly var J1 = ref J1m.Value;

            // Fused information is the convex combination of the two information
            // matrices; inverting it yields the fused covariance.
            var J = J0 * omega + J1 * (1f - omega);
            var covariance = cholesky_inverse(J);

            // Fused state: weight each estimate by its own information, sum the
            // weighted information vectors, then map back to the state domain
            // through P. double6x1 has no scalar operator, so the weight is applied
            // to the inner double6 - the same pattern the update methods use.
            var info = from_cols(
                matmul(J0, x0).c0 * omega
              + matmul(J1, x1).c0 * (1f - omega)
            );
            var state = matmul(covariance, info);

            return (state, new(covariance), new(J));
        }

        /// <summary>
        /// Fast approximation, usually within 1-5% of optimal.
        /// </summary>
        /// <param name="firstInformation"></param>
        /// <param name="secondInformation"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double? choose_omega(in InformationMatrix firstInformation, in InformationMatrix secondInformation)
        {
            var tr1 = trace(firstInformation.Value);
            var tr2 = trace(secondInformation.Value);
            var denom = tr1 + tr2;

            // Both traces should be positive for PD information matrices.
            if (denom <= 0f || !isfinite(denom))
                return null;

            var omega = tr1 / denom;

            // Clamp for numerical safety.
            return clamp(omega, 0f, 1f);
        }
        #endregion

        #region build
        /// <summary>
        ///   <para>Builds the state transition matrix F for the constant-velocity model.</para>
        ///   <para>
        ///     With the constant-velocity assumption, position advances by v·dt and
        ///     velocity is unchanged:
        ///     <code>
        ///       F = [ 1 0 0  dt 0  0  ]
        ///           [ 0 1 0  0  dt 0  ]
        ///           [ 0 0 1  0  0  dt ]
        ///           [ 0 0 0  1  0  0  ]
        ///           [ 0 0 0  0  1  0  ]
        ///           [ 0 0 0  0  0  1  ]
        ///     </code>
        ///   </para>
        ///   <para>
        ///     Block structure:
        ///     <list type="bullet">
        ///       <item><description>Top-left 3×3 is identity (position stays position).</description></item>
        ///       <item><description>Top-right 3×3 is dt·I₃ (velocity feeds into position).</description></item>
        ///       <item><description>Bottom-left 3×3 is zeros (position doesn't affect velocity).</description></item>
        ///       <item><description>Bottom-right 3×3 is identity (velocity stays velocity).</description></item>
        ///     </list>
        ///   </para>
        ///   <para>
        ///     Pass this F to predict() to advance the state by one time step
        ///     of dt seconds, assuming straight-line constant-velocity motion.
        ///   </para>
        /// </summary>
        /// <param name="dt">Time step in seconds since the previous state.</param>
        /// <returns>The 6x6 constant-velocity state transition matrix.</returns>
        public static SpecialMatrixFConstantVelocity build_F(double dt)
        {
            return new SpecialMatrixFConstantVelocity(dt);
        }

        /// <summary>
        ///   <para>Builds the process noise covariance matrix Q for the constant-velocity model.</para>
        ///   <para>
        ///     Q describes how much uncertainty the dynamics model injects every step -
        ///     the accelerations and manoeuvres the model doesn't know about.
        ///     It is added to P in predict(), so larger Q means the filter trusts the
        ///     model less and leans more on the observations.
        ///   </para>
        ///   <para>
        ///     The input is a per-axis acceleration noise rate q; the individual
        ///     variances are derived from it using the standard integrated
        ///     white-noise-acceleration structure:
        ///     <code>
        ///       q_pos   = q * dt⁴ / 4   (per axis)
        ///       q_vel   = q * dt²       (per axis)
        ///       q_cross = q * dt³ / 2   (per axis)
        ///     </code>
        ///     The powers of dt express how far the state drifts the longer we
        ///     predict without an observation: position error grows with dt⁴,
        ///     velocity error with dt², and the cross term with dt³.
        ///   </para>
        ///   <para>
        ///     Note that q_pos, q_vel and q_cross all come from the <b>same</b> q.
        ///     In a constant-velocity model there is only one physical quantity
        ///     being modeled - unmodeled acceleration - and position, velocity and
        ///     cross uncertainty are all consequences of it. They are not
        ///     independent knobs and must not be tuned separately. The cross term
        ///     is what lets a position update inform velocity (and vice versa),
        ///     so it must be present and consistent with the diagonals.
        ///   </para>
        ///   <para>
        ///   <code>
        ///       Q = [ q_pos    0        0        q_cross  0        0       ]
        ///           [ 0        q_pos    0        0        q_cross  0       ]
        ///           [ 0        0        q_pos    0        0        q_cross ]
        ///           [ q_cross  0        0        q_vel    0        0       ]
        ///           [ 0        q_cross  0        0        q_vel    0       ]
        ///           [ 0        0        q_cross  0        0        q_vel   ]
        ///     </code>
        ///     (q_pos / q_vel / q_cross above are the per-axis values, one row per axis.)
        ///   </para>
        /// </summary>
        /// <param name="q">
        ///   Per-axis acceleration noise rates. For a target accelerating at
        ///   a_max (e.g. centripetal + manoeuvre), a reasonable scale is q ≈ a_max².
        /// </param>
        /// <param name="dt">Time step in seconds.</param>
        public static SpecialMatrixQConstantVelocity build_Q(in double3 q, double dt)
        {
            return new SpecialMatrixQConstantVelocity(q, dt);
        }

        /// <summary>
        ///   <para>Builds the observation noise covariance matrix R.</para>
        ///   <para>
        ///     R is the "how noisy is my sensor" matrix: the variance of the
        ///     position error each observation carries. It is used in update() to
        ///     compute the Kalman gain - large R makes the filter trust the
        ///     observations less and lean more on the prediction.
        ///     <code>
        ///       R = [ σx²  0    0   ]
        ///           [ 0    σy²  0   ]
        ///           [ 0    0    σz² ]
        ///     </code>
        ///     The diagonal entries are variances (m²), so the input sigmas are squared.
        ///     Off-diagonals are zero, assuming the per-axis sensor errors are uncorrelated.
        ///   </para>
        /// </summary>
        /// <param name="sigma_p">
        ///   <para>
        ///     Sensor position error, in meters, per axis (the 1σ standard deviation).
        ///     E.g. a GPS with 5 m accuracy: <c>(5, 5, 5)</c>.
        ///   </para>
        /// </param>
        public static doubleDiagonal3x3 build_R(in double3 sigma_p)
        {
            // R holds variances, so the sigmas (meters) are squared to m².
            return make_diag(
                sigma_p.x * sigma_p.x,
                sigma_p.y * sigma_p.y,
                sigma_p.z * sigma_p.z
            );
        }

        /// <summary>
        /// Build a control matrix with constant acceleration over a period of time
        /// </summary>
        /// <param name="accel"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static double6x1 build_BuAccel(in double3 accel, double dt)
        {
            return from_cols(
                new double6(
                    0.5 * dt * dt * accel,
                    dt * accel
                )
            );
        }

        /// <summary>
        /// Build a control matrix with constant jerk over a period of time
        /// </summary>
        /// <param name="accel"></param>
        /// <param name="jerk"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static double6x1 build_BuAccelJerk(in double3 accel, double3 jerk, double dt)
        {
            var h2 = dt * dt;
            var h3 = h2 * dt;

            var posFromA = accel * (0.5 * h2);
            var posFromJ = jerk * (h3 / 6.0);
            var velFromA = accel * dt;
            var velFromJ = jerk * (0.5 * h2);

            return from_cols(
                new double6(
                    posFromA + posFromJ,
                    velFromA + velFromJ
                )
            );
        }
        #endregion

        #region sigma points
        /// <summary>
        ///   <para>Builds the 2n+1 sigma points and their weights for the UKF.</para>
        ///   <para>
        ///     The sigma points are a deterministic sample set capturing the state
        ///     distribution: the mean itself, plus one ± pair per state dimension,
        ///     offset by the columns of the scaled Cholesky factor of P. Propagating
        ///     them through the (possibly nonlinear) model and re-combining with
        ///     these weights is how the UKF predicts state and covariance without
        ///     linearization.
        ///     <code>
        ///       λ       = α²(n + κ) − n
        ///       sqrt_P  = chol((n + λ)·P)   lower triangular, sqrt_P·sqrt_Pᵀ = (n + λ)·P
        ///       χ₀      = x
        ///       χ₂ᵢ₊₁   = x + sqrt_P[:, i]
        ///       χ₂ᵢ₊₂   = x − sqrt_P[:, i]
        ///     </code>
        ///   </para>
        ///   <para>
        ///     Weights: the mean point carries λ/(n + λ) for the mean and
        ///     λ/(n + λ) + (1 − α² + β) for the covariance (the β term injects
        ///     extra information about the true distribution); every other point
        ///     carries 1/(2(n + λ)) for both.
        ///   </para>
        /// </summary>
        /// <param name="x">Current state column vector [x, y, z, vx, vy, vz].</param>
        /// <param name="P">
        ///     <para>
        ///         Current 6x6 state covariance. Must be positive-definite: its
        ///         Cholesky factor (scaled by n + λ) is the square root used for the
        ///         point offsets.
        ///     </para>
        /// </param>
        /// <param name="output">The 13 sigma points, mean first. Wm (mean weights) and Wc (covariance weights)</param>
        /// <param name="alpha">Spread parameter; small values concentrate the points near the mean. Typical: 1e-3.</param>
        /// <param name="beta">Distributional parameter; for a Gaussian, 2 is optimal.</param>
        /// <param name="kappa">Secondary spread parameter; 0 is typical.</param>
        /// <returns>
        /// true if it succeeded, false if the matrix could not be decomposed with cholesky (when P is not positive-definite, so no real Cholesky square root exists).
        /// </returns>
        public static bool make_sigma_points(in double6x1 x, in CovarianceMatrix P, ref SigmaPointsSet output, double alpha = 1e-3, double beta = 2.0, double kappa = 0.0)
        {
            const int n = 6;
            var lambda = alpha * alpha * (n + kappa) - n;

            ref readonly var p = ref P.Value;

            // Square root of (n + λ)·P via Cholesky (lower triangular L with
            // L·Lᵀ = (n + λ)·P).
            var scaled = p * (n + lambda);
            var sqrtP = cholesky(scaled);

            // Columns of the Cholesky factor are the ± offsets of the point pairs.
            Span<double6> offsets = stackalloc double6[]
            {
                sqrtP.c0, sqrtP.c1, sqrtP.c2,
                sqrtP.c3, sqrtP.c4, sqrtP.c5
            };

            // Initialise directly into output struct
            var points = output.Points;
            var Wc = output.CovarianceWeights;
            var Wm = output.MeanWeights;

            // Point 0 is the mean itself.
            points[0] = x;
            Wm[0] = lambda / (n + lambda);
            Wc[0] = Wm[0] + 1.0 - alpha * alpha + beta;

            // Remaining points: x ± column i of the square root.
            var w = 1.0 / (2.0 * (n + lambda));
            for (var i = 0; i < n; i++)
            {
                points[2 * i + 1] = from_cols(x.c0 + offsets[i]);
                points[2 * i + 2] = from_cols(x.c0 - offsets[i]);

                Wm[2 * i + 1] = w;
                Wc[2 * i + 1] = w;
                Wm[2 * i + 2] = w;
                Wc[2 * i + 2] = w;
            }

            return true;
        }
        #endregion

        #region cholesky inverse
        /// <summary>
        /// Inverts a symmetric positive-definite 6x6 via Cholesky:
        ///   Σ = L·Lᵀ,  M = L⁻¹ (forward substitution),  Σ⁻¹ = Mᵀ·M.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 cholesky_inverse(in doubleDiagonal6x6 input)
        {
            var full = (double6x6)input;
            return cholesky_inverse(full);
        }

        /// <summary>
        /// Inverts a symmetric positive-definite 6x6 via Cholesky:
        ///   Σ = L·Lᵀ,  M = L⁻¹ (forward substitution),  Σ⁻¹ = Mᵀ·M.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static doubleSymmetric6x6 cholesky_inverse(in doubleSymmetric6x6 input)
        {
            var full = (double6x6)input;
            return cholesky_inverse(full);
        }

        /// <summary>
        /// Inverts a symmetric positive-definite 6x6 via Cholesky:
        ///   Σ = L·Lᵀ,  M = L⁻¹ (forward substitution),  Σ⁻¹ = Mᵀ·M.
        /// </summary>
        public static doubleSymmetric6x6 cholesky_inverse(in double6x6 input)
        {
            var L = cholesky(input);

            // ---- M = L⁻¹ via forward substitution (L·M = I), column by column ----
            // M is lower triangular; M[i,j] = 0 for i < j.
            // Recall L[i,j] = L.c_j[i], so e.g. L[2,1] = L.c1.z.

            // Reciprocals
            var rcpLc0x = rcp(L.c0.x);
            var rcpLc1y = rcp(L.c1.y);
            var rcpLc2z = rcp(L.c2.z);
            var rcpLc3w = rcp(L.c3.w);
            var rcpLc4u = rcp(L.c4.u);
            var rcpLc5v = rcp(L.c5.v);

            // Column 0
            var m00 = rcpLc0x;
            var m10 = -(L.c0.y * m00) * rcpLc1y;
            var m20 = -(L.c0.z * m00 + L.c1.z * m10) * rcpLc2z;
            var m30 = -(L.c0.w * m00 + L.c1.w * m10 + L.c2.w * m20) * rcpLc3w;
            var m40 = -(L.c0.u * m00 + L.c1.u * m10 + L.c2.u * m20 + L.c3.u * m30) * rcpLc4u;
            var m50 = -(L.c0.v * m00 + L.c1.v * m10 + L.c2.v * m20 + L.c3.v * m30 + L.c4.v * m40) * rcpLc5v;

            // Column 1
            var m11 = rcpLc1y;
            var m21 = -(L.c1.z * m11) * rcpLc2z;
            var m31 = -(L.c1.w * m11 + L.c2.w * m21) * rcpLc3w;
            var m41 = -(L.c1.u * m11 + L.c2.u * m21 + L.c3.u * m31) * rcpLc4u;
            var m51 = -(L.c1.v * m11 + L.c2.v * m21 + L.c3.v * m31 + L.c4.v * m41) * rcpLc5v;

            // Column 2
            var m22 = rcpLc2z;
            var m32 = -(L.c2.w * m22) * rcpLc3w;
            var m42 = -(L.c2.u * m22 + L.c3.u * m32) * rcpLc4u;
            var m52 = -(L.c2.v * m22 + L.c3.v * m32 + L.c4.v * m42) * rcpLc5v;

            // Column 3
            var m33 = rcpLc3w;
            var m43 = -(L.c3.u * m33) * rcpLc4u;
            var m53 = -(L.c3.v * m33 + L.c4.v * m43) * rcpLc5v;

            // Column 4
            var m44 = rcp(L.c4.u);
            var m54 = -(L.c4.v * m44) * rcpLc5v;

            // Column 5
            var m55 = rcp(L.c5.v);

            // ---- Σ⁻¹ = Mᵀ·M.  M is lower triangular, so use symmetry ----
            // (Mᵀ M)[i,j] = Σ_k M[k,i]·M[k,j] = Σ_k M.c_i[k]·M.c_j[k],
            // with the sum starting at k = max(i,j).  Only the upper triangle is
            // computed; the lower triangle is the mirror.

            var d00 = m00 * m00 + m10 * m10 + m20 * m20 + m30 * m30 + m40 * m40 + m50 * m50;
            var d01 = m10 * m11 + m20 * m21 + m30 * m31 + m40 * m41 + m50 * m51;
            var d02 = m20 * m22 + m30 * m32 + m40 * m42 + m50 * m52;
            var d03 = m30 * m33 + m40 * m43 + m50 * m53;
            var d04 = m40 * m44 + m50 * m54;
            var d05 = m50 * m55;

            var d11 = m11 * m11 + m21 * m21 + m31 * m31 + m41 * m41 + m51 * m51;
            var d12 = m21 * m22 + m31 * m32 + m41 * m42 + m51 * m52;
            var d13 = m31 * m33 + m41 * m43 + m51 * m53;
            var d14 = m41 * m44 + m51 * m54;
            var d15 = m51 * m55;

            var d22 = m22 * m22 + m32 * m32 + m42 * m42 + m52 * m52;
            var d23 = m32 * m33 + m42 * m43 + m52 * m53;
            var d24 = m42 * m44 + m52 * m54;
            var d25 = m52 * m55;

            var d33 = m33 * m33 + m43 * m43 + m53 * m53;
            var d34 = m43 * m44 + m53 * m54;
            var d35 = m53 * m55;

            var d44 = m44 * m44 + m54 * m54;
            var d45 = m54 * m55;

            var d55 = m55 * m55;

            return new doubleSymmetric6x6(
                d00, 
                d01, d11, 
                d02, d12, d22, 
                d03, d13, d23, d33,
                d04, d14, d24, d34, d44, 
                d05, d15, d25, d35, d45, d55
            );
        }
        #endregion

        #region NEES
        /// <summary>
        /// Calculate the Normalised Error Estimate Squared (NEES) of a kalman filter. A correctly calibrated filter should
        /// return roughly the dimension (6). A filter below the expected value is underconfident. A filter above the expected
        /// value is overconfident.
        /// </summary>
        /// <param name="trueState"></param>
        /// <param name="estimatedState"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        public static double NEES(double6x1 trueState, double6x1 estimatedState, InformationMatrix info)
        {
            var r = trueState - estimatedState;
            var Jr = matmul(info.Value, r).c0;
            return csum(r.c0 * Jr);
        }

        /// <summary>
        /// Calculate the position-only Normalised Error Estimate Squared (NEES) of a Kalman filter.
        /// A correctly calibrated filter should return roughly the dimension (3) when averaged over
        /// many runs. A filter consistently below the expected value is underconfident (P too large).
        /// A filter consistently above the expected value is overconfident (P too small).
        /// </summary>
        /// <param name="trueState">True position (3D).</param>
        /// <param name="estimatedState">Estimated position (3D).</param>
        /// <param name="covariance">
        /// Covariance matrix
        /// </param>
        /// <returns>Position-only NEES, distributed as chi-squared with 3 degrees of freedom.</returns>
        public static double NEES(double3x1 trueState, double3x1 estimatedState, CovarianceMatrix covariance)
        {
            var r = trueState - estimatedState;
            var inv = inverse(covariance.PositionCovariance);
            var Jr = matmul(inv, r);
            return csum(r.c0 * Jr.c0);
        }
        #endregion

        /// <summary>
        /// Jacobi eigen-decomposition of a symmetric 3x3 covariance matrix.
        /// Computes <c>matrix = V Λ Vᵀ</c> for a symmetric, positive semi-definite input.
        /// </summary>
        /// <param name="matrix">The symmetric 3x3 covariance matrix to decompose.</param>
        /// <param name="lambda">
        /// Receives the eigenvalues. <c>lambda.x</c>, <c>lambda.y</c>, and <c>lambda.z</c>
        /// correspond to <c>vectors.c0</c>, <c>vectors.c1</c>, and <c>vectors.c2</c> respectively.
        /// </param>
        /// <param name="vectors">
        /// Receives the eigenvectors as orthonormal columns. The result satisfies
        /// <c>matrix = V Λ Vᵀ</c>, with <c>V</c> = <paramref name="vectors"/> and <c>Λ</c>
        /// the diagonal matrix formed from <paramref name="lambda"/>.
        /// </param>
        /// <remarks>
        /// <para><b>Specialized, not general-purpose.</b> This routine is hard-coded for
        /// symmetric 3x3 matrices (e.g. position covariance blocks). It is <i>not</i> a general
        /// NxN or non-symmetric eigen-solver and should not be repurposed as one.</para>
        /// <para><b>Assumptions on input.</b> The matrix is assumed symmetric and finite.
        /// Symmetry is not validated; an asymmetric input produces undefined results.</para>
        /// <para><b>Fixed iteration budget.</b> The Jacobi sweep runs for at most 8 iterations
        /// and stops early when the largest off-diagonal magnitude drops below 1e-6.
        /// For pathological inputs, convergence to machine precision is not guaranteed.</para>
        /// <para><b>Unsorted output.</b> Eigenvalues are returned in the order the Jacobi
        /// sweeps happen to produce them. They are not sorted by magnitude or sign. Callers
        /// that need a canonical ordering (e.g. largest-to-smallest for PCA-style use) must
        /// sort the columns of <paramref name="vectors"/> and the components of
        /// <paramref name="lambda"/> together.</para>
        /// <para><b>No error reporting.</b> Failure to converge within the iteration budget
        /// is silent. Callers requiring a guarantee should check the residual
        /// <c>‖matrix − V Λ Vᵀ‖</c> themselves.</para>
        /// </remarks>
        public static bool CovarianceDecompositionJacobi3x3(in doubleSymmetric3x3 matrix, out double3 lambda, out double3x3 vectors)
        {
            var a = (double3x3)matrix;
            vectors = Unity.Mathematics.double3x3.identity;
            var converged = false;

            for (var i = 0; i < 8; i++)
            {
                // Find the largest off-diagonal element.
                var p = 0;
                var q = 1;
                var max = abs(a.c0.y);

                if (abs(a.c0.z) > max)
                {
                    p = 0;
                    q = 2;
                    max = abs(a.c0.z);
                }

                if (abs(a.c1.z) > max)
                {
                    p = 1;
                    q = 2;
                    max = abs(a.c1.z);
                }

                if (max < 1e-6)
                {
                    converged = true;
                    break;
                }

                var app = a[p][p];
                var aqq = a[q][q];
                var apq = a[q][p];

                // Calculate the Jacobi rotation that zeros out a[p, q].
                var tau = (aqq - app) / (2f * apq);
                // sign(0) is 0 in Unity.Mathematics, which would yield t = 0 and
                // apply no rotation when app == aqq; the Jacobi convention is t = 1.
                var t = (tau < 0 ? -1 : 1) / (abs(tau) + sqrt(1 + tau * tau));
                var c = rsqrt(1 + t * t);
                var s = t * c;

                // A = Transpose(J) A J
                for (var k = 0; k < 3; k++)
                {
                    if (k == p || k == q)
                        continue;

                    var akp = a[p][k];
                    var akq = a[q][k];

                    a[p][k] = c * akp - s * akq;
                    a[k][p] = a[p][k];

                    a[q][k] = s * akp + c * akq;
                    a[k][q] = a[q][k];
                }

                a[p][p] = app - t * apq;
                a[q][q] = aqq + t * apq;
                a[p][q] = 0;
                a[q][p] = 0;

                // Accumulate the eigenvectors: V' = V J mixes columns p and q.
                // NOTE: in Unity.Mathematics, vectors[j][k] is the element at row k of
                // column j (i.e. V[k][j] in standard matrix notation). To mix columns
                // p and q we therefore index with [p] / [q] on the outside, and k on
                // the inside.
                for (var k = 0; k < 3; k++)
                {
                    var vkp = vectors[p][k];
                    var vkq = vectors[q][k];

                    vectors[p][k] = c * vkp - s * vkq;
                    vectors[q][k] = s * vkp + c * vkq;
                }
            }

            lambda = new double3(a.c0.x, a.c1.y, a.c2.z);
            return converged;
        }
    }
}

