using System;
using Unity.Mathematics;
using Mathematics.Matrices;
using Mathematics.Vectors;

using static Mathematics.Matrices.MatrixFuncs;
using static Unity.Mathematics.math;

namespace Mathematics.Kalman
{
    public static class KalmanCore
    {
        #region constants
        // Constant 3x6 observation matrix: extracts the first 3 components
        // (position) from the 6-component state. Observations are in cartesian
        // space, so this never changes.
        private static readonly SpecialMatrixH H = default;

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
        ///     <c>state</c>: the 6-element state column vector (float6x1) [x, y, z, vx, vy, vz].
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
        public static (float6x1 state, float6x6 covariance) init(in float3 r0, in float3 v0, in float3 sigma_p, in float3 sigma_v)
        {
            // State layout: position components 0-2, velocity components 3-5.
            float6x1 state = from_rows(
                r0.x, r0.y, r0.z,
                v0.x, v0.y, v0.z
            );

            var sigma_p2 = sigma_p * sigma_p;
            var sigma_v2 = sigma_v * sigma_v;

            // P starts diagonal:
            //   variance = sigma² (sigma is a standard deviation, variance is its square)
            //   components 0-2 get the per-axis position variances (sigma_p²)
            //   components 3-5 get the per-axis velocity variances (sigma_v²)
            float6x6 covariance = make_diag(
                sigma_p2.x,
                sigma_p2.y,
                sigma_p2.z,
                sigma_v2.x,
                sigma_v2.y,
                sigma_v2.z
            );

            return (state, covariance);
        }

        /// <summary>
        ///   <para>init overload: applies the same uncertainty to all three axes.</para>
        /// </summary>
        /// <param name="r0">Initial position estimate in cartesian meters (x, y, z).</param>
        /// <param name="v0">Initial velocity estimate in meters per second (vx, vy, vz).</param>
        /// <param name="sigma_p">Standard deviation of the position estimate, in meters, applied to all axes.</param>
        /// <param name="sigma_v">Standard deviation of the velocity estimate, in meters per second, applied to all axes.</param>
        /// <returns><c>state</c> and initial <c>covariance</c>, as in the <c>float3</c> sigmas overload.</returns>
        public static (float6x1 state, float6x6 covariance) init(in float3 r0, in float3 v0, float sigma_p, float sigma_v)
        {
            return init(
                r0, v0,
                new float3(sigma_p, sigma_p, sigma_p),
                new float3(sigma_v, sigma_v, sigma_v)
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
        public static (float6x1 state, float6x6 covariance) predict(in float6x1 x, in float6x6 P, in float6x6 F, in float6x6 Q)
        {
            // Fᵀ is needed once for the covariance update.
            float6x6 Ft = transpose(F);

            // x' = F · x
            float6x1 state = matmul(F, x);

            // P' = F · P · Fᵀ + Q
            float6x6 covariance = matmul(matmul(F, P), Ft) + Q;

            return (state, covariance);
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
        /// <returns>The updated (state, covariance) after the observation is fused.</returns>
        public static (float6x1 state, float6x6 covariance) update(in float6x1 x, in float6x6 P, in float3 z, in float3x3 R_cart)
        {
            // ---- Innovation (measurement residual) ----
            // What this block does: finds out how far the new observation z is
            // from where the filter currently predicts the target to be.
            // If the filter's prediction were perfect and the observation noiseless,
            // y would be exactly zero and nothing else would need to happen.
            // y = z - H·x
            // H·x extracts the position part (first 3 components) of the state,
            // so the subtraction compares observation against prediction.
            float3x1 Hx = matmul(H, x);
            float3x1 y = new float3x1(z) - Hx;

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
            float3x6 HP = matmul(H, P);
            float3x3 S = matmul(HP, HT) + R_cart;

            // ---- Kalman gain ----
            // What this block does: computes the weighting K that decides how much of
            // the innovation y actually gets applied to the state.
            // K is large when the observation is trustworthy relative to the state
            // (small R or large P) and small when it isn't.
            // K is 6x3: it maps the 3D innovation into a 6D state correction.
            // Note that it also spreads the correction into the velocity components -
            // that is how the filter learns velocity from position-only observations.
            // K = P·Hᵀ · S⁻¹
            float6x3 K = matmul(matmul(P, HT), inverse(S));

            // ---- State update ----
            // What this block does: nudges the state toward the observation, by the
            // amount weighted by K. Small K means the state barely moves;
            // large K means it jumps most of the way to the observation.
            // x' = x + K·y
            float6x1 state = x + matmul(K, y);

            // ---- Covariance update ----
            // What this block does: shrinks the uncertainty now that the observation
            // has been fused in. The bigger K was, the more uncertainty is removed.
            // P can only stay the same or get smaller, which is why the filter
            // becomes more confident with every observation.
            // Joseph form: P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ
            // Numerically more stable than the shortcut P - K·(H·P): the result is
            // guaranteed to stay symmetric positive semi-definite even when the
            // observation noise is very anisotropic (e.g. a near-zero range variance).
            float6x6 I_KH = float6x6.identity - matmul(K, H);
            float6x6 covariance = matmul(matmul(I_KH, P), transpose(I_KH)) + matmul(matmul(K, R_cart), transpose(K));

            return (state, covariance);
        }

        /// <summary>
        ///   <para>Measurement update with an explicit 3x6 observation matrix.</para>
        ///   <para>
        ///     Same algorithm as the <c>float3</c> overload, but H is passed explicitly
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
        public static (float6x1 state, float6x6 covariance) update(in float6x1 x, in float6x6 P, in float3x6 H, in float3x1 z, in float3x3 R)
        {
            // y = z - H·x
            float3x1 Hx = matmul(H, x);
            float3x1 y = z - Hx;

            // S = H·P·Hᵀ + R
            float3x6 HP = matmul(H, P);
            float3x3 S = matmul(HP, transpose(H)) + R;

            // K = P·Hᵀ · S⁻¹
            float6x3 K = matmul(matmul(P, transpose(H)), inverse(S));

            // x' = x + K·y
            float6x1 state = x + matmul(K, y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            float6x6 I_KH = float6x6.identity - matmul(K, H);
            float6x6 covariance = matmul(matmul(I_KH, P), transpose(I_KH)) + matmul(matmul(K, R), transpose(K));

            return (state, covariance);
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
        public static (float6x1 state, float6x6 covariance) update(in float6x1 x, in float6x6 P, in float1x6 H, float z, float R)
        {
            // y = z - H·x (scalar innovation)
            float y = z - matmul(H, x);

            // S = H·P·Hᵀ + R (scalar innovation covariance)
            float1x6 HP = matmul(H, P);
            float S = matmul(HP, transpose(H)) + R;

            // K = P·Hᵀ / S (S is a scalar, so S⁻¹ = 1/S)
            float6x1 K = float6x1.from_cols(matmul(P, transpose(H)).c0 * (1f / S));

            // x' = x + K·y
            float6x1 state = x + from_cols(K.c0 * y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            float6x6 I_KH = float6x6.identity - matmul(K, H);
            float6x6 covariance = matmul(matmul(I_KH, P), transpose(I_KH)) + scale(matmul(K, transpose(K)), R);

            return (state, covariance);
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
        public static (float6x1 state, float6x6 covariance) update(in float6x1 x, in float6x6 P, in float4x6 H, in float4x1 z, in float4x4 R)
        {
            // y = z - H·x
            float4x1 Hx = matmul(H, x);
            float4x1 y = z - Hx;

            // S = H·P·Hᵀ + R
            float4x6 HP = matmul(H, P);
            float4x4 S = matmul(HP, transpose(H)) + R;

            // K = P·Hᵀ · S⁻¹
            float6x4 K = matmul(matmul(P, transpose(H)), inverse(S));

            // x' = x + K·y
            float6x1 state = x + matmul(K, y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            float6x6 I_KH = float6x6.identity - matmul(K, H);
            float6x6 covariance = matmul(matmul(I_KH, P), transpose(I_KH)) + matmul(matmul(K, R), transpose(K));

            return (state, covariance);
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
        public static (float6x1 state, float6x6 covariance) update(in float6x1 x, in float6x6 P, in float6x6 H, in float6x1 z, in float6x6 R)
        {
            // y = z - H·x
            float6x1 Hx = matmul(H, x);
            float6x1 y = z - Hx;

            // S = H·P·Hᵀ + R
            float6x6 HP = matmul(H, P);
            float6x6 S = matmul(HP, transpose(H)) + R;

            // K = P·Hᵀ · S⁻¹
            float6x6 K = matmul(matmul(P, transpose(H)), inverse(S));

            // x' = x + K·y
            float6x1 state = x + matmul(K, y);

            // P' = (I - K·H)·P·(I - K·H)ᵀ + K·R·Kᵀ  (Joseph form, numerically stable)
            float6x6 I_KH = float6x6.identity - matmul(K, H);
            float6x6 covariance = matmul(matmul(I_KH, P), transpose(I_KH)) + matmul(matmul(K, R), transpose(K));

            return (state, covariance);
        }
        #endregion

        #region intersection
        /// <summary>
        /// Perform intersection with per-inverted matrices
        /// </summary>
        /// <param name="x0"></param>
        /// <param name="J0"></param>
        /// <param name="x1"></param>
        /// <param name="J1"></param>
        /// <param name="omega"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private static (float6x1 state, float6x6 covariance) intersect_inverse(in float6x1 x0, in float6x6 J0, in float6x1 x1, in float6x6 J1, float omega)
        {
            if (omega is < 0 or > 1)
                throw new ArgumentOutOfRangeException(nameof(omega));

            // Fused information is the convex combination of the two information
            // matrices; inverting it yields the fused covariance.
            float6x6 J = scale(J0, omega) + scale(J1, 1f - omega);
            float6x6 covariance = inverse(J);

            // Fused state: weight each estimate by its own information, sum the
            // weighted information vectors, then map back to the state domain
            // through P. float6x1 has no scalar operator, so the weight is applied
            // to the inner float6 - the same pattern the update methods use.
            float6x1 info = from_cols(
                matmul(J0, x0).c0 * omega
              + matmul(J1, x1).c0 * (1f - omega)
            );
            float6x1 state = matmul(covariance, info);

            return (state, covariance);
        }

        /// <summary>
        ///   <para>Merges two state estimates with Covariance Intersection (CI).</para>
        ///   <para>
        ///     A plain Kalman fusion assumes the two estimates are independent and
        ///     accounts for their shared history through a known cross-covariance.
        ///     That assumption breaks when the estimates share information without a
        ///     known cross-term (e.g. two filters on the same target, or a filter and
        ///     one of its own earlier snapshots): fusing them directly double-counts
        ///     the shared information, so the merged P comes out too small and the
        ///     track is overconfident.
        ///   </para>
        ///   <para>
        ///     Covariance intersection drops the independence assumption entirely by
        ///     fusing in the information (inverse-covariance) domain with a weight ω:
        ///     <code>
        ///       J    = ω·P0⁻¹ + (1−ω)·P1⁻¹          fused information
        ///       P    = J⁻¹                          fused covariance
        ///       x    = P · (ω·P0⁻¹·x0 + (1−ω)·P1⁻¹·x1)
        ///     </code>
        ///     Because J is a convex combination of the local information matrices,
        ///     P is guaranteed to stay at least as large as each input P (in the
        ///     Loewner order) - the merge can only remove confidence, never add
        ///     false confidence, even when the two estimates are fully correlated.
        ///   </para>
        ///   <para>
        ///     ω = 0.5 is the symmetric choice and the safe default. A smaller ω
        ///     leans on estimate 0, a larger ω on estimate 1. The exact optimum
        ///     (the ω that minimises trace(P) over [0,1]) needs a 1-D search; for a
        ///     cheap pick without a search use <c>choose_omega</c>, or just call the
        ///     no-ω overload which applies it automatically.
        ///   </para>
        /// </summary>
        /// <param name="x0">First state estimate [x, y, z, vx, vy, vz].</param>
        /// <param name="P0">First estimate's 6x6 covariance.</param>
        /// <param name="x1">Second state estimate [x, y, z, vx, vy, vz].</param>
        /// <param name="P1">Second estimate's 6x6 covariance.</param>
        /// <param name="omega">
        ///   <para>
        ///     Fusing weight in [0, 1]: the share given to estimate 0 in the
        ///     information sum; estimate 1 gets (1 − ω). 0.5 = symmetric fusion.
        ///   </para>
        /// </param>
        /// <returns>The merged (state, covariance).</returns>
        public static (float6x1 state, float6x6 covariance) intersect(in float6x1 x0, in float6x6 P0, in float6x1 x1, in float6x6 P1, float omega)
        {
            // Information matrices: the inverse of each covariance. Fusing in this
            // domain is precisely what lets CI ignore the cross-covariance.
            float6x6 J0 = inverse(P0);
            float6x6 J1 = inverse(P1);

            return intersect_inverse(x0, J0, x1, J1, omega);
        }

        /// <summary>
        ///   <para>Picks a Covariance Intersection weight from the two covariances.</para>
        ///   <para>
        ///     A cheap, closed-form alternative to a 1-D search for the optimal ω.
        ///     Each estimate's information content is measured by the trace of its
        ///     information matrix P⁻¹ (the sum of the per-axis precisions), and each
        ///     is weighted in proportion to that content:
        ///     <code>
        ///       ω = trace(P0⁻¹) / (trace(P0⁻¹) + trace(P1⁻¹))
        ///     </code>
        ///     The more confident estimate (smaller P, larger P⁻¹ trace) takes the
        ///     larger share. Equal covariances give ω = 0.5, the symmetric default.
        ///     This is a heuristic, not the exact trace-minimising optimum, but it
        ///     needs only the two inverses that intersect already performs - no search.
        ///   </para>
        /// </summary>
        /// <param name="J0">Inverse of First estimate's 6x6 covariance.</param>
        /// <param name="J1">Inverse of Second estimate's 6x6 covariance.</param>
        /// <returns>
        ///   <para>
        ///     Fusing weight ω in [0, 1], favouring the more confident estimate.
        ///     Falls back to 0.5 if the combined information is degenerate
        ///     (non-finite or non-positive).
        ///   </para>
        /// </returns>
        public static float choose_omega(in float6x6 J0, in float6x6 J1)
        {
            // Information content = sum of the per-axis precisions (diagonal of P⁻¹).
            float i0 = J0.c0.x + J0.c1.y + J0.c2.z + J0.c3.w + J0.c4.u + J0.c5.v;
            float i1 = J1.c0.x + J1.c1.y + J1.c2.z + J1.c3.w + J1.c4.u + J1.c5.v;

            float sum = i0 + i1;
            if (!isfinite(sum) || sum <= 0f)
                return 0.5f;

            return i0 / sum;
        }

        /// <summary>
        ///   <para>intersect overload: automatically picks the weight via
        ///   <c>choose_omega</c>.</para>
        /// </summary>
        /// <param name="x0">First state estimate [x, y, z, vx, vy, vz].</param>
        /// <param name="P0">First estimate's 6x6 covariance.</param>
        /// <param name="x1">Second state estimate [x, y, z, vx, vy, vz].</param>
        /// <param name="P1">Second estimate's 6x6 covariance.</param>
        /// <returns>The merged (state, covariance), with ω chosen by <c>choose_omega</c>.</returns>
        public static (float6x1 state, float6x6 covariance) intersect(in float6x1 x0, in float6x6 P0, in float6x1 x1, in float6x6 P1)
        {
            float6x6 J0 = inverse(P0);
            float6x6 J1 = inverse(P1);

            return intersect_inverse(x0, J0, x1, J1, choose_omega(J0, J1));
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
        public static float6x6 build_F(float dt)
        {
            // Rows of F, matching the layout in the docs above:
            // position identity on the top-left, dt·I₃ top-right,
            // zeros bottom-left, velocity identity bottom-right.
            return from_rows(
                new float6(1f, 0f, 0f, dt, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, dt, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, dt),
                new float6(0f, 0f, 0f, 1f, 0f, 0f),
                new float6(0f, 0f, 0f, 0f, 1f, 0f),
                new float6(0f, 0f, 0f, 0f, 0f, 1f)
            );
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
        ///     The inputs are per-axis noise rates (x, y, z); the variances are
        ///     computed internally, scaled by the length of the prediction step:
        ///     <code>
        ///       q_pos   = rate_pos * dt⁴    (per axis)
        ///       q_vel   = rate_vel * dt²    (per axis)
        ///       q_cross = 0                 (implicit rate_cross = 0)
        ///     </code>
        ///     The powers of dt express how far the state drifts the longer we
        ///     predict without an observation: position error grows with dt⁴,
        ///     velocity error with dt².
        ///     <code>
        ///       Q = [ q_pos    0        0        q_cross  0        0       ]
        ///           [ 0        q_pos    0        0        q_cross  0       ]
        ///           [ 0        0        q_pos    0        0        q_cross ]
        ///           [ q_cross  0        0        q_vel    0        0       ]
        ///           [ 0        q_cross  0        0        q_vel    0       ]
        ///           [ 0        0        q_cross  0        0        q_vel   ]
        ///     </code>
        ///     (q_pos / q_vel above are the per-axis values, one row per axis.)
        ///   </para>
        /// </summary>
        /// <param name="rate_pos">Per-axis position noise rates; each axis variance is rate·dt⁴.</param>
        /// <param name="rate_vel">Per-axis velocity noise rates; each axis variance is rate·dt².</param>
        /// <param name="dt">Time step in seconds.</param>
        public static float6x6 build_Q(in float3 rate_pos, in float3 rate_vel, float dt)
        {
            // Inputs are rates; the variances grow with the prediction step length.
            float dt2 = dt * dt;
            float q_pos_x = rate_pos.x * dt2 * dt2;
            float q_pos_y = rate_pos.y * dt2 * dt2;
            float q_pos_z = rate_pos.z * dt2 * dt2;
            float q_vel_x = rate_vel.x * dt2;
            float q_vel_y = rate_vel.y * dt2;
            float q_vel_z = rate_vel.z * dt2;

            // q_cross would be rate_cross * dt³, but rate_cross is implicitly zero.
            float q_cross = 0f;

            // Rows of Q, matching the layout in the docs above.
            return from_rows(
                new float6(q_pos_x, 0f, 0f, q_cross, 0f, 0f),
                new float6(0f, q_pos_y, 0f, 0f, q_cross, 0f),
                new float6(0f, 0f, q_pos_z, 0f, 0f, q_cross),
                new float6(q_cross, 0f, 0f, q_vel_x, 0f, 0f),
                new float6(0f, q_cross, 0f, 0f, q_vel_y, 0f),
                new float6(0f, 0f, q_cross, 0f, 0f, q_vel_z)
            );
        }

        /// <summary>
        ///   <para>build_Q overload: applies the same noise rate to all three axes.</para>
        /// </summary>
        /// <param name="rate_pos">Position noise rate, applied to x, y and z.</param>
        /// <param name="rate_vel">Velocity noise rate, applied to x, y and z.</param>
        /// <param name="dt">Time step in seconds.</param>
        public static float6x6 build_Q(float rate_pos, float rate_vel, float dt)
        {
            return build_Q(
                new float3(rate_pos, rate_pos, rate_pos),
                new float3(rate_vel, rate_vel, rate_vel),
                dt
            );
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
        public static float3x3 build_R(in float3 sigma_p)
        {
            // R holds variances, so the sigmas (meters) are squared to m².
            return make_diag(
                sigma_p.x * sigma_p.x,
                sigma_p.y * sigma_p.y,
                sigma_p.z * sigma_p.z
            );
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
        public static bool CovarianceDecompositionJacobi3x3(in float3x3 matrix, out float3 lambda, out float3x3 vectors)
        {
            var a = matrix;
            vectors = Unity.Mathematics.float3x3.identity;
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

                if (max < 1e-6f)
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
                var t = (tau < 0f ? -1f : 1f) / (abs(tau) + sqrt(1f + tau * tau));
                var c = 1f / sqrt(1f + t * t);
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
                a[p][q] = 0f;
                a[q][p] = 0f;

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

            lambda = new float3(a.c0.x, a.c1.y, a.c2.z);
            return converged;
        }
    }
}

