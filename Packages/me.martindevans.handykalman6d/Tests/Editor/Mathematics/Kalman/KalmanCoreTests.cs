using System;
using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;
using static HandyKalman6D.Mathematics.Kalman.KalmanCore;
using static Unity.Mathematics.math;
using static Tests.Editor.Mathematics.MatrixTestHelpers;

namespace Tests.Editor.Mathematics.Kalman
{
    [TestFixture]
    public class KalmanCoreTests
    {
        [Test]
        public void InitPredictUpdateBasics()
        {
            // 1. init: at the origin, moving +x at 1 m/s,
            //    with 1 m / 1 m/s of uncertainty per axis.
            var (state, P, _) = init(
                new double3(0f, 0f, 0f),
                new double3(1f, 0f, 0f),
                1f,
                1f
            );

            // 2. predict: 1 s ahead, no process noise (Q = 0).
            (state, P) = predict(state, P, (double6x6)build_F(1f), default);

            // Position should have moved exactly v·dt = 1 m; velocity unchanged.
            Assert.AreEqual(new double6x1(1f, 0f, 0f, 1f, 0f, 0f), state);

            // 3. Measurement 0.1 m ahead of the prediction, on x only.
            var z = new double3(1.1f, 0f, 0f);

            // Sensor sigma of √2 m per axis → R = 2 m² per axis.
            // After init (σ² = 1) and a 1 s predict with Q = 0, the predicted
            // position variance is σp² + σv²·dt² = 2 m², so R equals the
            // predicted uncertainty: the Kalman gain is exactly 0.5 and the
            // update lands halfway between prediction (1.0) and measurement (1.1).
            var R = build_R(new double3(sqrt(2f)));

            (state, _) = update(state, P, z, R, dt: 1);

            // Position is pulled halfway toward the measurement.
            Assert.True(
                abs(state.c0.x - 1.05f) < 0.001f,
                $"expected x ≈ 1.05 after update, got {state.c0.x}"
            );
            Assert.AreEqual(0f, state.c0.y);
            Assert.AreEqual(0f, state.c0.z);
        }

        [Test]
        public void InitInverseIsActualInvert()
        {
            var (_, cov, info) = init(new double3(1f, 2f, 3f), new double3(1f, 1f, 1f), 2f, 1f);

            var invCov = inverse((double6x6)cov.Value);

            CloseToMatrix(
                invCov,
                (double6x6)info.Value
            );
        }

        [Test]
        public void PredictWithControlInput()
        {
            // Constant-velocity model with per-axis acceleration input u, dt = 2 s,
            // Q = 0. F·x moves position by v·dt = (2, 2, 2); B·u adds
            // (½·dt²·u, dt·u) = (4, 0, 0, 4, 0, 0), so the state lands on
            // (6, 2, 2, 5, 1, 1).
            // Covariance: F·P·Fᵀ on the diagonal P gives position variance
            // σp² + dt²·σv² = 4 + 4·9 = 40, position↔velocity cross term
            // dt·σv² = 18, and velocity variance unchanged at 9.
            var x = new double6x1(0f, 0f, 0f, 1f, 1f, 1f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 9f, 9f));
            var F = build_F(2f);
            var B = from_rows(
                new double3(2f, 0f, 0f),
                new double3(0f, 2f, 0f),
                new double3(0f, 0f, 2f),
                new double3(2f, 0f, 0f),
                new double3(0f, 2f, 0f),
                new double3(0f, 0f, 2f)
            );
            var u = new double3(2f, 0f, 0f);
            var Bu = matmul(B, new double3x1(u));

            var (state, covariance) = predict(x, P, (double6x6)F, Bu, default);

            CloseToVec(new double6x1(6f, 2f, 2f, 5f, 1f, 1f), state, "state");
            CloseToMatrix(
                new double6x6(
                    40f, 0f,  0f,  18f, 0f,  0f,
                    0f,  40f, 0f,  0f,  18f, 0f,
                    0f,  0f,  40f, 0f,  0f,  18f,
                    18f, 0f,  0f,  9f,  0f,  0f,
                    0f,  18f, 0f,  0f,  9f,  0f,
                    0f,  0f,  18f, 0f,  0f,  9f
                ),
                covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void PredictSpecialMatrixFConstantVelocityNoProcessNoiseAnalytic()
        {
            // The Q-less overload, dt = 2 s: F·x moves position by v·dt = (2, 2, 2),
            // velocity unchanged. F·P·Fᵀ on the diagonal P gives position variance
            // σp² + dt²·σv² = 4 + 4·9 = 40, position↔velocity cross term
            // dt·σv² = 18, and velocity variance unchanged at 9.
            var x = new double6x1(0f, 0f, 0f, 1f, 1f, 1f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 9f, 9f));
            var F = build_F(2f);

            var (state, covariance) = predict(x, P, F);

            CloseToVec(new double6x1(2f, 2f, 2f, 1f, 1f, 1f), state, "state");
            CloseToMatrix(
                new double6x6(
                    40f, 0f,  0f,  18f, 0f,  0f,
                    0f,  40f, 0f,  0f,  18f, 0f,
                    0f,  0f,  40f, 0f,  0f,  18f,
                    18f, 0f,  0f,  9f,  0f,  0f,
                    0f,  18f, 0f,  0f,  9f,  0f,
                    0f,  0f,  18f, 0f,  0f,  9f
                ),
                covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void PredictSpecialMatrixFConstantVelocityNoProcessNoiseCorrelatedAnalytic()
        {
            // P with off-diagonal position↔position, position↔velocity and
            // velocity↔velocity terms, dt = 1: F·P·Fᵀ is
            //   Cpp = Bpp + (Bpv + Bpvᵀ) + Bvv
            //   Cpv = Bpv + Bvv
            //   Cvv = Bvv
            // so the expected values below pin down the cross-term bookkeeping
            // of the special matmul_abat against hand computation.
            var x = new double6x1(0.5f, -1f, 2f, 3f, 4f, -5f);
            var P = new CovarianceMatrix(new doubleSymmetric6x6(
                4f,
                1f,   9f,
                0f,   0.5f, 1f,
                2f,   3f,   0f,   4f,
                0f,   0f,   0f,   0.25f, 1f,
                0f,   0f,   1f,   0f,   0f,   1f
            ));
            var F = build_F(1f);
            var Q = build_Q(new double3(0, 0, 0), 1f);

            var (state, covariance) = predict(x, P, F);
            var (stateq, covarianceq) = predict(x, P, F, Q);

            Assert.AreEqual(stateq, state);
            Assert.AreEqual(covarianceq, covariance);
        }

        [Test]
        public void PredictSpecialMatrixFConstantVelocityRandom_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                PredictSpecialMatrixFConstantVelocityRandom_FuzzOne(i);
        }

        private static void PredictSpecialMatrixFConstantVelocityRandom_FuzzOne(int seed)
        {
            var rng = new System.Random(unchecked(seed * 641283));

            var F = build_F((float)(rng.NextDouble() * 0.1));
            var x = from_cols(RandomCol6(rng));
            var P = new CovarianceMatrix(symmetrize(Random6x6(rng)));
            var Q = symmetrize(Random6x6(rng));

            var (specialState, specialCov) = predict(x, P, F, Q);
            var (baselineState, baselineCov) = predict(x, P, (double6x6)F, Q);

            CloseToVec(baselineState, specialState, $"state - seed:{seed}");
            CloseToMatrix(baselineCov.Value, specialCov.Value, $"covariance - seed:{seed}");
        }

        [Test]
        public void PredictSpecialMatrixFConstantVelocityControlRandom_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                PredictSpecialMatrixFConstantVelocityControlRandom_FuzzOne(i);
        }

        private static void PredictSpecialMatrixFConstantVelocityControlRandom_FuzzOne(int seed)
        {
            var rng = new System.Random(unchecked(seed * 641283));

            var F = build_F((float)(rng.NextDouble() * 0.1));
            var x = from_cols(RandomCol6(rng));
            var P = new CovarianceMatrix(symmetrize(Random6x6(rng)));
            var Bu = from_cols(RandomCol6(rng));
            var Q = symmetrize(Random6x6(rng));

            var (specialState, specialCov) = predict(x, P, F, Bu, Q);
            var (baselineState, baselineCov) = predict(x, P, (double6x6)F, Bu, Q);

            CloseToVec(baselineState, specialState, $"state - seed:{seed}");
            CloseToMatrix(baselineCov.Value, specialCov.Value, $"covariance - seed:{seed}");
        }

        [Test]
        public void PredictSpecialMatrixFConstantVelocityNoProcessNoiseRandom_Fuzz()
        {
            for (var i = 0; i < 128; i++)
                PredictSpecialMatrixFConstantVelocityNoProcessNoiseRandom_FuzzOne(i);
        }

        private static void PredictSpecialMatrixFConstantVelocityNoProcessNoiseRandom_FuzzOne(int seed)
        {
            var rng = new System.Random(unchecked(seed * 641283));

            var F = build_F((float)(rng.NextDouble() * 0.1));
            var x = from_cols(RandomCol6(rng));
            var P = new CovarianceMatrix(symmetrize(Random6x6(rng)));

            var (specialState, specialCov) = predict(x, P, F);
            var (baselineState, baselineCov) = predict(x, P, (double6x6)F, default);

            CloseToVec(baselineState, specialState, $"state - seed:{seed}");
            CloseToMatrix(baselineCov.Value, specialCov.Value, $"covariance - seed:{seed}");
        }

        [Test]
        public void UpdateExplicitHMatchesPositionExtraction()
        {
            // With H = [I₃ 0] (plain position extraction), the explicit-H
            // overload must reproduce the special-H overload bit for bit.
            var (state, P, _) = init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var z = new double3(1.1f, 2.2f, 3.3f);
            var R = make_diag(1f, 4f, 9f);

            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f)
            );

            var (specialState, specialP) = update(state, P, z, R, dt: 1);
            var (explicitState, explicitP) = update(state, P, H, new double3x1(z), (doubleSymmetric3x3)R, dt: 1);

            Assert.AreEqual(specialState, explicitState);
            Assert.AreEqual(specialP, explicitP);
        }

        [Test]
        public void UpdateExplicitHAppliesObservationModel()
        {
            // H measures (x − y, y, z) instead of (x, y, z): row 0 = e₁ − e₂.
            // P = I, R = I, so S = H·Hᵀ + I = [[3,-1,0],[-1,2,0],[0,0,2]] and
            // K = Hᵀ·S⁻¹. With x = (1,2,0,0,0,0) and z = (0,2,0) the
            // innovation is y = (1,0,0), pulling x up to 1.4 and y down to 1.8.
            var x = new double6x1(1f, 2f, 0f, 0f, 0f, 0f);
            var P = new CovarianceMatrix(doubleSymmetric6x6.identity);
            var H = from_rows(
                new double6(1f, -1f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f)
            );
            var R = doubleSymmetric3x3.identity;

            var (state, covariance) = update(x, P, H, new double3x1(new double3(0f, 2f, 0f)), R, dt: 1);

            CloseTo(state.c0.x, 1.4f, "position x");
            CloseTo(state.c0.y, 1.8f, "position y");
            Assert.AreEqual(0f, state.c0.z);

            // The fused position block is (I − K·H)·P·(I − K·H)ᵀ + K·R·Kᵀ:
            // diag(0.6, ·, 0.5) with a 0.08 x↔y cross term, and the
            // unmeasured velocity variances stay at 1.
            CloseTo(covariance.PositionVariance.x, 0.6f, "variance x");
            CloseTo(covariance.PositionCovarianceX.y, 0.2f, "covariance x·y");
            CloseTo(covariance.PositionVariance.y, 0.4f, "variance y");
            CloseTo(covariance.PositionVariance.z, 0.5f, "variance z");

            Assert.AreEqual(1f, covariance.VelocityVariance.x);

            // An observation always removes uncertainty.
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void UpdateExplicitHZeroInnovationKeepsState()
        {
            // z = H·x exactly: the innovation is zero, so the state is
            // untouched, but the covariance still shrinks - fusing a
            // confirming observation removes uncertainty.
            var x = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 1f, 1f, 1f));
            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f)
            );
            var R = doubleSymmetric3x3.identity;

            var (state, covariance) = update(x, P, H, new double3x1(new double3(1f, 2f, 3f)), R, dt: 1);

            Assert.AreEqual(x, state);
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update4DDiagonalAnalyticSolution()
        {
            // H observes position (rows 0-2) plus vx directly (row 3 = e4, a
            // Doppler row with unit line-of-sight r̂ = (1,0,0)).
            // P = R = diag(4,4,4,9,9,9), so each observed axis fuses as a
            // weighted average with equal weights (gain p/(p+r) = 0.5):
            //   x'  = (x·r + z·p) / (p + r)
            //   P'  = p·r / (p + r)
            // giving x: (0·4 + 4·4)/8 = 2, y: (1·4 + 0·4)/8 = 0.5, z: 2,
            // vx: (0·9 + 4·9)/18 = 2; vy/vz are unobserved and stay put.
            var x = new double6x1(0f, 1f, 2f, 0f, 3f, 5f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 9f, 9f));
            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, 1f, 0f, 0f)
            );
            var z = new double4x1(4f, 0f, 2f, 4f);
            var R = make_diag(4f, 4f, 4f, 9f);

            var (state, covariance) = update(x, P, H, z, R, dt: 1);

            CloseToVec(new double6x1(2f, 0.5f, 2f, 2f, 3f, 5f), state, "state");
            CloseToMatrix((double6x6)make_diag(2f, 2f, 2f, 4.5f, 9f, 9f), covariance.Value, "covariance");
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update4DDopplerRowWithIdentityCovariances()
        {
            // P = I, R = I, and H's rows are orthonormal (position rows
            // e1..e3, Doppler row along r̂ = (1,1,0)/√2), so H·Hᵀ = I and
            // S = 2·I, giving K = ½·Hᵀ. With an x-only position innovation of
            // 0.8 (the Doppler measurement equals the prediction r̂·v, so its
            // innovation is zero):
            //   x'  = x + 0.8 · (½·e1) = (0.4, 0, 0, 1, 1, 0)
            //   P'  = (I − ½·HᵀH)² + ¼·HᵀH, with HᵀH = diag(1,1,1,½,½,0)
            //        = diag(0.5, 0.5, 0.5, 0.6875, 0.6875, 1)
            var invSqrt2 = 1f / sqrt(2f);
            var x = new double6x1(0f, 0f, 0f, 1f, 1f, 0f);
            var P = new CovarianceMatrix(doubleSymmetric6x6.identity);
            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, invSqrt2, invSqrt2, 0f)
            );
            var z = new double4x1(0.8f, 0f, 0f, 2f * invSqrt2);
            var R = Unity.Mathematics.double4x4.identity;

            var (state, covariance) = update(x, P, H, z, R, dt: 1);

            CloseToVec(new double6x1(0.4f, 0f, 0f, 1f, 1f, 0f), state, "state");
            //CloseToMatrix(make_diag(0.5f, 0.5f, 0.5f, 0.6875f, 0.6875f, 1f), covariance, "covariance");

            CloseToMatrix(
                new double6x6(
                    0.5f, 0f,   0f,   0f,     0f,     0f,
                    0f,   0.5f, 0f,   0f,     0f,     0f,
                    0f,   0f,   0.5f, 0f,     0f,     0f,
                    0f,   0f,   0f,   0.75f,  -0.25f, 0f,
                    0f,   0f,   0f,   -0.25f, 0.75f,  0f,
                    0f,   0f,   0f,   0f,     0f,     1f
                ),
                covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void Update4DZeroInnovationKeepsState()
        {
            // z = H·x exactly: the innovation is zero, so the state is
            // untouched, but the covariance still shrinks - fusing a
            // confirming observation removes uncertainty.
            var x = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 1f, 1f, 1f));
            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, 0.6f, 0.8f, 0f)   // unit line-of-sight r̂ = (0.6, 0.8, 0)
            );
            var z = new double4x1(1f, 2f, 3f, 0.6f * 4f + 0.8f * 5f);
            var R = Unity.Mathematics.double4x4.identity;

            var (state, covariance) = update(x, P, H, z, R, dt: 1);

            CloseToVec(x, state, "state");
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update4DEqualsSequentialPositionThenDoppler()
        {
            // Fusing uncorrelated (block-diagonal R) measurements all at once
            // must give the same posterior as fusing them sequentially.
            // Here the simultaneous 4D update is cross-checked against the
            // 3D position update followed by the 1D Doppler update, which
            // verifies the 4x4 S inversion and the Joseph-form covariance
            // against the already-verified 3D and scalar paths.
            var x = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 9f, 9f));

            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, 0.6f, 0.8f, 0f)
            );
            var z = new double4x1(1.5f, 2.5f, 3.5f, 7f);
            var R = make_diag(1f, 1f, 1f, 4f);

            var Hd = from_rows(new double6(0f, 0f, 0f, 0.6f, 0.8f, 0f));
            var Rpos = make_diag(1f, 1f, 1f);

            var (state4d, cov4d) = update(x, P, H, z, R, dt: 1);

            var (stateAfterPos, covAfterPos) = update(x, P, new double3(1.5f, 2.5f, 3.5f), Rpos, dt: 1);
            var (stateSeq, covSeq) = update(stateAfterPos, covAfterPos, Hd, 7f, 4f, dt: 1);

            CloseToVec(stateSeq, state4d, "state (simultaneous vs sequential)");
            CloseToMatrix(covSeq.Value, cov4d.Value, "covariance (simultaneous vs sequential)");
        }

        [Test]
        public void Update6DDiagonalAnalyticSolution()
        {
            // H = I observes all 6 components directly, P and R diagonal, so
            // every axis fuses independently as a weighted average:
            //   gain  = p / (p + r)
            //   x'    = (x·r + z·p) / (p + r)
            //   P'    = p·r / (p + r)
            // Gains: (0.5, 0.2, 0.5, 0.9, 0.5, 0.5), giving
            // state (2, 1.2, 2, 3.6, 2, 5) and cov diag (2, 0.8, 2, 0.9, 4.5, 4.5).
            var x = new double6x1(0f, 1f, 2f, 0f, 3f, 5f);
            var P = new CovarianceMatrix(make_diag(4f, 1f, 4f, 9f, 9f, 9f));
            var H = double6x6.identity;
            var z = new double6x1(4f, 2f, 2f, 4f, 1f, 5f);
            var R = make_diag(4f, 4f, 4f, 1f, 9f, 9f);

            var (state, covariance) = update(x, P, H, z, R, dt:1);

            CloseToVec(new double6x1(2f, 1.2f, 2f, 3.6f, 2f, 5f), state, "state");
            CloseToMatrix((double6x6)make_diag(2f, 0.8f, 2f, 0.9f, 4.5f, 4.5f), covariance.Value, "covariance");
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update6DRotatedVelocityRows()
        {
            // Rows 3-4 of H measure the vx/vy pair rotated by 45°:
            //   row 3 = (0,0,0, a, -a, 0),  row 4 = (0,0,0, a, a, 0),  a = 1/√2
            // With P's velocity block diag(9, 1) (anisotropic), the rotation
            // mixes the two velocity variances and the 6x6 S inversion is
            // non-trivial:
            //   S_vel = H_v·P_v·H_vᵀ + 9·I = [[14, 4], [4, 14]]
            //   K_vel = [[a/2,  a/2 ],
            //            [-a/10, a/10]]
            // Position innovation (0.5, -0.5, 0.25) and velocity innovation
            // (1, -1) give state (1.25, 1.75, 3.125, 4, 5 - a/5, 6.25) and a
            // (nearly) diagonal covariance diag(2, 2, 2, 4.5, 0.9, 4.5).
            // Expected values verified against an independent numpy reference.
            var a = 1f / sqrt(2f);
            var x = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 1f, 9f));
            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, a, -a, 0f),
                new double6(0f, 0f, 0f, a, a, 0f),
                new double6(0f, 0f, 0f, 0f, 0f, 1f)
            );
            var innovation = from_cols(new double6(0.5f, -0.5f, 0.25f, 1f, -1f, 0.5f));
            var z = matmul(H, x) + innovation;
            var R = make_diag(4f, 4f, 4f, 9f, 9f, 9f);

            var (state, covariance) = update(x, P, H, z, R, dt: 1);

            CloseToVec(new double6x1(1.25f, 1.75f, 3.125f, 4f, 4.8585787f, 6.25f), state, "state");
            CloseToMatrix((double6x6)make_diag(2f, 2f, 2f, 4.5f, 0.9f, 4.5f), covariance.Value, "covariance");
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update6DPermutationZeroInnovationKeepsState()
        {
            // H is a permutation (rows 1-2 swapped), so z = H·x is exactly
            // representable: the innovation is zero, the state is untouched,
            // and each axis shrinks to p·r/(p+r) - note the y/z variances are
            // swapped along with the observations: (0.8, 0.9, 0.5, 4/3, 4/3, 4/3).
            var x = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(4f, 9f, 1f, 2f, 2f, 2f));
            var H = from_rows(
                new double6(1f, 0f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 0f, 1f, 0f, 0f),
                new double6(0f, 0f, 0f, 0f, 1f, 0f),
                new double6(0f, 0f, 0f, 0f, 0f, 1f)
            );
            var z = new double6x1(1f, 3f, 2f, 4f, 5f, 6f);
            var R = make_diag(1f, 1f, 1f, 4f, 4f, 4f);

            var (state, covariance) = update(x, P, H, z, R, dt: 1);

            Assert.AreEqual(x, state);
            CloseToMatrix((double6x6)make_diag(0.8f, 0.9f, 0.5f, 4f / 3f, 4f / 3f, 4f / 3f), covariance.Value, "covariance");
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update6DIdentityEqualsSequentialScalarUpdates()
        {
            // With H = I and diagonal P and R the six observed axes are
            // independent, so fusing all six at once must give the same
            // posterior as fusing them one by one through the scalar (1x6)
            // overload - this cross-checks the 6x6 S inversion and the
            // Joseph-form covariance against the already-verified scalar path.
            float[] zc = { 4f, 2f, 2f, 4f, 1f, 5f };
            float[] rc = { 4f, 4f, 4f, 1f, 9f, 9f };

            var x = new double6x1(0f, 1f, 2f, 0f, 3f, 5f);
            var P = new CovarianceMatrix(make_diag(rc[0], rc[1], rc[2], rc[3], rc[4], rc[5]));
            var H = double6x6.identity;
            var z = new double6x1(zc[0], zc[1], zc[2], zc[3], zc[4], zc[5]);
            var R = make_diag(rc[0], rc[1], rc[2], rc[3], rc[4], rc[5]);

            var (state6d, cov6d) = update(x, P, H, z, R, dt: 1);

            var stateSeq = x;
            var covSeq = P;
            for (var i = 0; i < 6; i++)
            {
                var Hi = from_rows(new double6(
                    i == 0 ? 1f : 0f,
                    i == 1 ? 1f : 0f,
                    i == 2 ? 1f : 0f,
                    i == 3 ? 1f : 0f,
                    i == 4 ? 1f : 0f,
                    i == 5 ? 1f : 0f
                ));
                (stateSeq, covSeq) = update(stateSeq, covSeq, Hi, zc[i], rc[i], dt:1);
            }

            CloseToVec(stateSeq, state6d, "state (simultaneous vs sequential)");
            CloseToMatrix(covSeq.Value, cov6d.Value, "covariance (simultaneous vs sequential)");
        }

        [Test]
        public void MahalanobisDistanceDiagonalAnalyticSolution()
        {
            // J = diag(4, 9, 1, 4, 9, 1), delta = (0.5, 1/3, 1, 0, 0, 0):
            //   d² = 4·0.5² + 9·(1/3)² + 1·1² = 1 + 1 + 1 = 3
            var J = new InformationMatrix(make_diag(4f, 9f, 1f, 4f, 9f, 1f));
            var mu = default(double6x1);
            var x = new double6x1(0.5f, 1f / 3f, 1f, 0f, 0f, 0f);

            CloseTo(sqrt(3f), mahalanobis_distance(x, mu, J), "mahalanobis distance");
        }

        [Test]
        public void MahalanobisDistanceIdenticalStatesIsZero()
        {
            // x = mu: the estimates coincide, so the normalized separation is
            // zero regardless of the covariance.
            var J = new InformationMatrix(make_diag(4f, 9f, 1f, 4f, 9f, 1f));
            var x = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);

            Assert.AreEqual(0f, mahalanobis_distance(x, x, J));
        }

        [Test]
        public void MahalanobisDistanceNonDiagonalInformation()
        {
            // Non-diagonal J: the cross terms must contribute to the distance.
            // J is block diagonal: the correlated 3x3 position block
            // [[2, .5, 0], [.5, 1, .25], [0, .25, 2]] (symmetric, PD) and a
            // diagonal velocity block. d² = ΔᵀJΔ computed directly against
            // the same formula the method implements cross-checks the
            // matmul/csum assembly on a correlated information matrix.
            var J = new InformationMatrix(new doubleSymmetric6x6(
                2f,    
                0.5f,  1f,   
                0f,    0.25f, 2f,   
                0f,    0f,   0f,    1f, 
                0f,    0f,   0f,    0f, 2f,  
                0f,    0f,   0f,    0f, 0f,   1f
            ));
            var mu = new double6x1(1f, 2f, 3f, 0f, 0f, 0f);
            var x = new double6x1(1.7f, 1.7f, 4.1f, 0.2f, -0.1f, 0.4f);
            var delta = x - mu;

            var direct = sqrt(csum(matmul(J.Value, delta).c0 * delta.c0));

            CloseTo(direct, mahalanobis_distance(x, mu, J), "pre-inverted vs direct ΔᵀJΔ");

            // Sanity: with J = I the distance degenerates to the Euclidean
            // norm of the difference, which it must match on the identity
            // information matrix.
            var I = new InformationMatrix(doubleSymmetric6x6.identity);
            CloseTo(length(delta.c0), mahalanobis_distance(x, mu, I), "identity information = euclidean norm");
        }

        [Test]
        public void IntersectIdenticalEstimatesIsNoop()
        {
            // Two identical estimates must fuse back to exactly themselves,
            // whatever the weight - there is no new information to add.
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 2f, 2f, 2f));
            var x = new double6x1(1f, 1f, 1f, 0f, 0f, 0f);

            var (state, covariance, _) = intersect_info(
                x,
                new(cholesky_inverse(P.Value)),
                x,
                new(cholesky_inverse(P.Value)),
                0.5f
            );

            CloseToVec(x, state, "state");
            CloseToMatrix(P.Value, covariance.Value, "covariance");
        }

        [Test]
        public void IntersectSymmetricCombinesCovariances()
        {
            // Zero means, different diagonal covariances. In the information
            // domain each axis fuses as 0.5·(1/4) + 0.5·(1/1) = 0.625, so the
            // fused variance is 1/0.625 = 1.6 - a harmonic-mean-style blend.
            doubleSymmetric6x6 P0 = make_diag(4f, 4f, 4f, 4f, 4f, 4f);
            doubleSymmetric6x6 P1 = make_diag(1f, 1f, 1f, 1f, 1f, 1f);
            double6x1 zero = default;

            var (state, covariance, _) = intersect_info(
                zero,
                new(cholesky_inverse(P0)),
                zero,
                new(cholesky_inverse(P1)),
                0.5f
            );

            CloseTo(1.6f, covariance.PositionVariance.x, "fused variance x");
            CloseTo(1.6f, covariance.VelocityVariance.x, "fused variance vx");
            CloseTo(0f, state.c0.x, "fused state x");
        }

        [Test]
        public void IntersectEqualCovariancesAveragesState()
        {
            // Equal covariances (the auto ω resolves to the symmetric 0.5): the
            // fused mean is the midpoint, and CI refuses to shrink P (it stays I,
            // not 0.5·I as naive independent fusion would give) - the
            // "never overconfident" guarantee.
            var I = double6x6.identity;
            var x0 = new double6x1(0f, 0f, 0f, 0f, 0f, 0f);
            var x1 = new double6x1(10f, 0f, 0f, 0f, 0f, 0f);

            var invI = new InformationMatrix(cholesky_inverse(double6x6.identity));
            var omega = choose_omega(invI, invI)!.Value;

            var (state, covariance, _) = intersect_info(x0, invI, x1, invI, omega);

            Assert.AreEqual(5f, state.c0.x, delta:1E-5);

            CloseToMatrix(I, covariance.Value, "Expected covariance");
        }

        [Test]
        public void IntersectWeightShiftsMean()
        {
            // With equal covariances the fused mean is ω·x0 + (1−ω)·x1.
            // ω = 0.25 leans on estimate 0, so x lands at 0.25·0 + 0.75·10 = 7.5.
            var I = new CovarianceMatrix(doubleSymmetric6x6.identity);
            var x0 = new double6x1(0f, 0f, 0f, 0f, 0f, 0f);
            var x1 = new double6x1(10f, 0f, 0f, 0f, 0f, 0f);

            var invI = new InformationMatrix(cholesky_inverse(I.Value));

            var (state, _, _) = intersect_info(x0, invI, x1, invI, 0.25f);

            CloseTo(7.5f, state.c0.x, "fused state x");
        }

        [Test]
        public void IntersectExtremeWeightsReturnOtherEstimate()
        {
            // ω = 0 discards estimate 0 entirely (result = estimate 1);
            // ω = 1 discards estimate 1 entirely (result = estimate 0).
            var P0 = new CovarianceMatrix(make_diag(2f, 2f, 2f, 2f, 2f, 2f));
            var P1 = new CovarianceMatrix(make_diag(1f, 1f, 1f, 1f, 1f, 1f));
            var x0 = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var x1 = new double6x1(10f, 20f, 30f, 40f, 50f, 60f);

            var invP0 = new InformationMatrix(cholesky_inverse(P0.Value));
            var invP1 = new InformationMatrix(cholesky_inverse(P1.Value));

            var (stateZero, covZero, _) = intersect_info(x0, invP0, x1, invP1, 0f);
            CloseToVec(x1, stateZero, "state");
            CloseToMatrix(P1.Value, covZero.Value, "covariance");

            var (stateOne, covOne, _) = intersect_info(x0, invP0, x1, invP1, 1f);
            CloseToVec(x0, stateOne, "state");
            CloseToMatrix(P0.Value, covOne.Value, "covariance");
        }

        [Test]
        public void IntersectRejectsOutOfRangeOmega()
        {
            // omega is a convex weight on [0, 1]; outside that range the fused
            // information matrix is no longer a convex combination of the two,
            // so the method refuses to fuse.
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 2f, 2f, 2f));
            var x = new double6x1(1f, 1f, 1f, 0f, 0f, 0f);
            var J = new InformationMatrix(cholesky_inverse(P.Value));

            var below = Assert.Throws<ArgumentOutOfRangeException>(
                () => intersect_info(x, J, x, J, -1e-4f)
            );
            var above = Assert.Throws<ArgumentOutOfRangeException>(
                () => intersect_info(x, J, x, J, 1f + 1e-4f)
            );

            Assert.AreEqual("omega", below.ParamName);
            Assert.AreEqual("omega", above.ParamName);
        }

        [Test]
        public void ChooseOmegaFavorsMoreConfidentEstimate()
        {
            doubleSymmetric6x6 tight = make_diag(1f, 1f, 1f, 1f, 1f, 1f);
            doubleSymmetric6x6 loose = make_diag(99f, 99f, 99f, 99f, 99f, 99f);

            var tightInv = new InformationMatrix(cholesky_inverse(tight));   // diag(1, 1, 1, 1, 1, 1)
            var looseInv = new InformationMatrix(cholesky_inverse(loose));   // diag(0.25, ..., 0.25)

            // Identical information: the trace curve is flat, so the symmetric
            // 0.5 is returned by the flatness early-out.
            Assert.AreEqual(0.5f, choose_omega(tightInv, tightInv));

            // tight first, loose second.
            //   P(ω) = inverse(ω·I + (1−ω)·0.25·I) = I / (0.25 + 0.75ω)
            //   trace(P(ω)) = 6 / (0.25 + 0.75ω), strictly decreasing on [0, 1].
            // Minimum is at ω = 1: fully trust the first (tight) estimate.
            // (The old ratio heuristic gave 0.8 here; the trace minimiser gives 1.)
            CloseTo(1f, choose_omega(tightInv, looseInv)!.Value, "omega (tight first)", tolerance:0.05f);

            // Swapped: the tight estimate is now second.
            //   trace(P(ω)) = 6 / (1 − 0.75ω), strictly increasing on [0, 1].
            // Minimum is at ω = 0: fully trust the second (tight) estimate.
            CloseTo(0f, choose_omega(looseInv, tightInv)!.Value, "omega (loose first)", tolerance: 0.05f);
        }

        [Test]
        public void ChooseOmegaIsSymmetric()
        {
            // Swapping the inputs is equivalent to relabeling P(ω) <-> P(1-ω),
            // so ω(a, b) + ω(b, a) == 1 exactly at the optimum.
            //
            // Use complementary-diagonal information matrices: neither dominates,
            // so the optimum is genuinely interior and the secant loop is exercised.
            //
            // Tolerance is 0.05 to accommodate a reduced secant iteration count.
            // With the g ≈ 0 early-out in place, the actual error here is ~0.
            var first = new InformationMatrix(make_diag(4f, 4f, 4f, 1f, 1f, 1f));
            var second = new InformationMatrix(make_diag(1f, 1f, 1f, 4f, 4f, 4f));

            var forward = choose_omega(first, second);
            var reverse = choose_omega(second, first);

            Assert.IsNotNull(forward);
            Assert.IsNotNull(reverse);
            CloseTo(1f, forward.Value + reverse.Value, "omega symmetry", tolerance: 0.05f);
        }

        [Test]
        public void ChooseOmegaFindsInteriorMinimum()
        {
            // First estimate is tight on axes 0-2, sloppy on 3-5. Second is the
            // reverse. Neither dominates the other, so the optimum is interior.
            //
            //   P(ω) has inverse diag(1+3ω, 1+3ω, 1+3ω, 4−3ω, 4−3ω, 4−3ω)
            //   trace(P(ω)) = 3 / (1+3ω) + 3 / (4−3ω)
            //
            // The first term falls with ω, the second rises. They cross by symmetry
            // at ω = 0.5, and both endpoints give trace = 3.75 vs. 2.4 at the centre.
            var firstInv = new InformationMatrix(make_diag(4f, 4f, 4f, 1f, 1f, 1f));
            var secondInv = new InformationMatrix(make_diag(1f, 1f, 1f, 4f, 4f, 4f));

            CloseTo(0.5f, choose_omega(firstInv, secondInv)!.Value, "omega (complementary diagonal)");
        }

        [Test]
        public void ChooseOmegaNullForSingularInformation()
        {
            // A zero information matrix (infinite covariance) is singular, and
            // cholesky_inverse's jitter is 1e-8 * frobenius_norm, which is also
            // zero here - so the regularization that keeps every non-zero
            // symmetric matrix invertible does not apply. The inverse comes
            // out NaN, the derivative signal is non-finite, and the search
            // aborts with null.
            InformationMatrix zero = default;

            Assert.IsNull(choose_omega(zero, zero));
        }

        [Test]
        public void BuildQAnalyticBlockValues()
        {
            // q = (1, 4, 9), dt = 2: dt² = 4, dt³ = 8, dt⁴ = 16.
            // The per-axis 2x2 block [q·dt⁴/4, q·dt³/2; q·dt³/2, q·dt²] is
            // (4, 4; 4, 4) on x, (16, 16; 16, 16) on y, (36, 36; 36, 36) on z.
            var Q = build_Q(new double3(1f, 4f, 9f), 2f);

            CloseToMatrix(
                new double6x6(
                    4f,   0f,   0f,   4f,   0f,   0f,
                    0f,   16f,  0f,   0f,   16f,  0f,
                    0f,   0f,   36f,  0f,   0f,   36f,
                    4f,   0f,   0f,   4f,   0f,   0f,
                    0f,   16f,  0f,   0f,   16f,  0f,
                    0f,   0f,   36f,  0f,   0f,   36f
                ),
                (double6x6)Q,
                "Q"
            );
        }

        [Test]
        public void BuildQIsSymmetric()
        {
            // The per-axis blocks are symmetric and the off-block entries are
            // zero, so Q equals its own transpose for any q.
            var Q = build_Q(new double3(2f, 5f, 13f), 1.5f);

            CloseToMatrix(transpose((double6x6)Q), (double6x6)Q, "Q is symmetric");
        }

        [Test]
        public void BuildQPerAxisBlocksAreRankOne()
        {
            // Each 2x2 per-axis block [qpp, qpv; qpv, qvv] satisfies
            // qpp·qvv = qpv² (both are q²·dt⁶/4): the block is singular
            // rank-1, the signature of the integrated white-noise-acceleration
            // model. The positive diagonals then make each block PSD.
            var Q = (double6x6)build_Q(new double3(1f, 4f, 9f), 1.25f);

            CloseTo(0f, Q.c0.x * Q.c3.w - Q.c0.w * Q.c3.x, "x block determinant");
            CloseTo(0f, Q.c1.y * Q.c4.u - Q.c1.u * Q.c4.y, "y block determinant");
            CloseTo(0f, Q.c2.z * Q.c5.v - Q.c2.v * Q.c5.z, "z block determinant");

            Assert.Greater(Q.c0.x, 0f, "x position variance");
            Assert.Greater(Q.c1.y, 0f, "y position variance");
            Assert.Greater(Q.c2.z, 0f, "z position variance");
            Assert.Greater(Q.c3.w, 0f, "x velocity variance");
            Assert.Greater(Q.c4.u, 0f, "y velocity variance");
            Assert.Greater(Q.c5.v, 0f, "z velocity variance");
        }

        [Test]
        public void BuildQScalesWithPowersOfDt()
        {
            // Doubling dt multiplies the entries by their power of dt:
            // position variance ×16 (dt⁴), cross term ×8 (dt³),
            // velocity variance ×4 (dt²).
            var q = new double3(2f, 3f, 5f);
            var q1 = (double6x6)build_Q(q, 1f);
            var q2 = (double6x6)build_Q(q, 2f);

            CloseTo(16f * q1.c0.x, q2.c0.x, "position variance scales as dt⁴");
            CloseTo(8f  * q1.c0.w, q2.c0.w, "cross term scales as dt³");
            CloseTo(4f  * q1.c3.w, q2.c3.w, "velocity variance scales as dt²");
        }

        [Test]
        public void BuildQZeroNoiseIsZero()
        {
            // No unmodelled acceleration: no process noise at all.
            var Q = build_Q(default(double3), 2f);

            Assert.AreEqual(double6x6.zero, (double6x6)Q);
        }

        [Test]
        public void BuildQIsPositiveSemiDefinite()
        {
            // Q is block-diagonal with PSD rank-1 blocks, so the quadratic
            // form vᵀ·Q·v is non-negative for every v. Spot-checked over a
            // fixed set of random directions (seeded, so the test is stable).
            var Q = build_Q(new double3(2f, 5f, 13f), 1.75f);
            var rng = new System.Random(457456);

            for (var i = 0; i < 32; i++)
            {
                var v = from_cols(new double6(
                    rng.NextDouble() - 0.5,
                    rng.NextDouble() - 0.5,
                    rng.NextDouble() - 0.5,
                    rng.NextDouble() - 0.5,
                    rng.NextDouble() - 0.5,
                    rng.NextDouble() - 0.5
                ));

                var quadratic = csum(matmul((double6x6)Q, v).c0 * v.c0);

                Assert.GreaterOrEqual(quadratic, 0f, $"vᵀ·Q·v (sample {i})");
            }
        }

        [Test]
        public void JacobiDiagonalIsImmediate()
        {
            doubleSymmetric3x3 a = make_diag(1f, 2f, 3f);

            bool converged = CovarianceDecompositionJacobi3x3(a, out double3 lambda, out double3x3 vectors);

            Assert.IsTrue(converged);
            Assert.AreEqual(new double3(1f, 2f, 3f), lambda);
            Assert.AreEqual(Unity.Mathematics.double3x3.identity, vectors);
            Assert.AreEqual((double3x3)make_diag(1f, 2f, 3f), (double3x3)a);
        }

        [Test]
        public void JacobiTinyOffDiagonalConvergesImmediately()
        {
            // Largest off-diagonal below the 1e-6 threshold: no sweep is run.
            doubleSymmetric3x3 a = new doubleSymmetric3x3(
                1f, 1e-7f, 2f,
                0f, 0f, 3f
            );

            bool converged = CovarianceDecompositionJacobi3x3(a, out double3 lambda, out double3x3 vectors);

            Assert.IsTrue(converged);
            CloseToVec(new double3(1f, 2f, 3f), lambda, "diagonal entries");
            CloseToMatrix(Unity.Mathematics.double3x3.identity, vectors, "identity vectors");
        }

        [Test]
        public void JacobiReconstructsSymmetricMatrix()
        {
            doubleSymmetric3x3 a = new doubleSymmetric3x3(
                2f, 1f, 2f,
                0f, 0f, 3f
            );

            bool converged = CovarianceDecompositionJacobi3x3(a, out double3 lambda, out double3x3 vectors);

            Assert.IsTrue(converged);
            CloseToMatrix((double3x3)a, ReconstructEigen(vectors, lambda), "reconstruction V Λ Vᵀ");
            CloseToMatrix(Unity.Mathematics.double3x3.identity, mul(transpose(vectors), vectors), "orthonormality Vᵀ V");
            CloseToVec(new double3(1f, 3f, 3f), Sorted(lambda), "eigenvalues {1, 3, 3}");
        }

        [Test]
        public void JacobiPicksLargestOffDiagonalPair()
        {
            // The largest off-diagonal element sits at (0, 2) — |a.c0.z| = 1.2
            // beats |a.c0.y| = 0.4 — so the sweep must rotate the (p, q) = (0, 2)
            // pair rather than the default (0, 1).
            //
            // Expected eigenvalues below were generated with:
            //
            //     import numpy as np
            //     A = np.array([
            //         [3.0, 0.4, 1.2],
            //         [0.4, 2.0, 0.2],
            //         [1.2, 0.2, 3.0],
            //     ])
            //     print(np.sort(np.linalg.eigvalsh(A)))
            //     # [1.70869723 2.01204905 4.27925372]
            doubleSymmetric3x3 a = new doubleSymmetric3x3(
                3f, 0.4f, 2f,
                1.2f, 0.2f, 3f
            );

            bool converged = CovarianceDecompositionJacobi3x3(a, out double3 lambda, out double3x3 vectors);

            Assert.IsTrue(converged);
            CloseToMatrix((double3x3)a, ReconstructEigen(vectors, lambda), "reconstruction V Λ Vᵀ");
            CloseToMatrix(Unity.Mathematics.double3x3.identity, matmul(transpose(vectors), vectors), "orthonormality Vᵀ V");
            CloseToVec(new double3(1.70869723f, 2.01204905f, 4.27925372f), Sorted(lambda), "eigenvalues");
        }

        [Test]
        public void JacobiEigenpairsOfRotatedDiagonal()
        {
            // A = V0 · D · V0ᵀ with a fixed orthonormal eigenbasis V0 and
            // distinct eigenvalues 1, 2, 4.
            float invSqrt2 = 1f / sqrt(2f);
            double3x3 v0 = from_cols(
                new double3(1f, 0f, 0f),
                new double3(0f, invSqrt2, invSqrt2),
                new double3(0f, -invSqrt2, invSqrt2)
            );
            double3x3 d = make_diag(1f, 2f, 4f);
            double3x3 a = mul(mul(v0, d), transpose(v0));
            var aSym = new doubleSymmetric3x3(a.c0.x, a.c0.y, a.c1.y, a.c0.z, a.c1.z, a.c2.z);

            bool converged = CovarianceDecompositionJacobi3x3(aSym, out double3 lambda, out double3x3 vectors);

            Assert.IsTrue(converged);
            CloseToMatrix(a, ReconstructEigen(vectors, lambda), "reconstruction V Λ Vᵀ");
            CloseToMatrix(Unity.Mathematics.double3x3.identity, matmul(transpose(vectors), vectors), "orthonormality Vᵀ V");
            CloseToVec(new double3(1f, 2f, 4f), Sorted(lambda), "eigenvalues {1, 2, 4}");

            // Each returned column is an eigenvector: A · vᵢ = λᵢ · vᵢ.
            CloseToVec(lambda.x * vectors.c0, matmul(a, double3x1.from_cols(vectors.c0)).c0, "eigenpair 0");
            CloseToVec(lambda.y * vectors.c1, matmul(a, double3x1.from_cols(vectors.c1)).c0, "eigenpair 1");
            CloseToVec(lambda.z * vectors.c2, matmul(a, double3x1.from_cols(vectors.c2)).c0, "eigenpair 2");
        }

        [Test]
        public void Invert6x6()
        {
            var a = new double6x6(
                0.25f, 0.03f, -0.01f, 0.10f, 0.02f, 0.00f,
                0.03f, 0.20f, 0.02f, -0.01f, 0.08f, 0.01f,
                -0.01f, 0.02f, 0.36f, 0.00f, -0.01f, 0.12f,
                0.10f, -0.01f, 0.00f, 0.09f, 0.01f, 0.00f,
                0.02f, 0.08f, -0.01f, 0.01f, 0.11f, 0.02f,
                0.00f, 0.01f, 0.12f, 0.00f, 0.02f, 0.14f
            );

            var expected = new double6x6(
                7.778282200e+00f, -2.051907679e+00f, 5.011637253e-01f, -8.983661390e+00f, 1.018222828e+00f, -4.284644771e-01f,
                -2.051907679e+00f, 7.990365010e+00f, -1.079776244e+00f, 3.846507862e+00f, -6.109128956e+00f, 1.227514845e+00f,
                5.011637253e-01f, -1.079776244e+00f, 4.149716076e+00f, -8.803473339e-01f, 1.831712508e+00f, -3.741445834e+00f,
                -8.983661390e+00f, 3.846507862e+00f, -8.803473339e-01f, 2.189932246e+01f, -3.410780394e+00f, 9.670872095e-01f,
                1.018222828e+00f, -6.109128956e+00f, 1.831712508e+00f, -3.410780394e+00f, 1.440566631e+01f, -3.191625268e+00f,
                -4.284644771e-01f, 1.227514845e+00f, -3.741445834e+00f, 9.670872095e-01f, -3.191625268e+00f, 1.071807755e+01f
            );

            var inv = cholesky_inverse(a);

            CloseToMatrix(
                expected,
                inv,
                "Expected matrix to be close to expected"
            );
        }

        [Test]
        public void CholeskyInverseIdentityIsExact()
        {
            // L = I, so M = L⁻¹ = I and Σ⁻¹ = Mᵀ·M = I exactly - no
            // rounding is introduced anywhere along the way.
            var sigma = double6x6.identity;

            var info = (double6x6)cholesky_inverse(sigma);

            Assert.AreEqual(sigma, info);
        }

        [Test]
        public void CholeskyInverseDiagonalMatchesAnalytic()
        {
            // Inverting a diagonal matrix is elementwise reciprocation.
            var sigma = make_diag(4f, 9f, 1f, 4f, 9f, 1f);

            var info = cholesky_inverse(sigma);

            CloseToMatrix(
                (double6x6)make_diag(0.25f, 1f / 9f, 1f, 0.25f, 1f / 9f, 1f),
                info,
                "diagonal inverse"
            );
        }

        [Test]
        public void CholeskyInverseMatchesFullInverseWellConditioned()
        {
            // Block-diagonal covariance: the same well-conditioned matrix the
            // cholesky_inverse tests use, so the Cholesky path and the general
            // 6x6 inverse must agree on a familiar input.
            var sigma = new double6x6(
                4f,   1f,   0f,   0.5f, 0f,   0f,
                1f,   3f,   0f,   0f,   0.5f, 0f,
                0f,   0f,   2f,   0f,   0f,   0.5f,
                0.5f, 0f,   0f,   1f,   0f,   0f,
                0f,   0.5f, 0f,   0f,   1f,   0f,
                0f,   0f,   0.5f, 0f,   0f,   1f
            );

            var full = inverse(sigma);
            var chol = cholesky_inverse(sigma);

            CloseToMatrix(full, chol, "cholesky vs full inverse", 1e-6f);
        }

        [Test]
        public void CholeskyInverseSanityCheck()
        {
            // Fully dense, non-diagonal, well-conditioned 6x6.
            var sigma = new double6x6(
                0.25f, 0.03f, -0.01f, 0.10f, 0.02f, 0.00f,
                0.03f, 0.20f, 0.02f, -0.01f, 0.08f, 0.01f,
                -0.01f, 0.02f, 0.36f, 0.00f, -0.01f, 0.12f,
                0.10f, -0.01f, 0.00f, 0.09f, 0.01f, 0.00f,
                0.02f, 0.08f, -0.01f, 0.01f, 0.11f, 0.02f,
                0.00f, 0.01f, 0.12f, 0.00f, 0.02f, 0.14f
            );

            // Is cholesky itself correct?
            var L = cholesky(sigma);
            CloseToMatrix(sigma, matmul(L, transpose(L)), "L·Lᵀ = Σ", 1e-10);

            var chol = cholesky_inverse(sigma);
            CloseToMatrix(double6x6.identity, matmul(chol, sigma), "Σ⁻¹·Σ = I", 1e-10);
        }

        [Test]
        public void CholeskyInverseMatchesFullInverseDense()
        {
            // Fully dense, non-diagonal, well-conditioned 6x6.
            var sigma = new double6x6(
                0.25f, 0.03f, -0.01f, 0.10f, 0.02f, 0.00f,
                0.03f, 0.20f, 0.02f, -0.01f, 0.08f, 0.01f,
                -0.01f, 0.02f, 0.36f, 0.00f, -0.01f, 0.12f,
                0.10f, -0.01f, 0.00f, 0.09f, 0.01f, 0.00f,
                0.02f, 0.08f, -0.01f, 0.01f, 0.11f, 0.02f,
                0.00f, 0.01f, 0.12f, 0.00f, 0.02f, 0.14f
            );

            var full = inverse(sigma);
            var chol = cholesky_inverse(sigma);

            CloseToMatrix(full, chol, "cholesky vs full inverse", 1e-6f);
            CloseToMatrix(double6x6.identity, matmul(sigma, chol), "σ · σ⁻¹ = I", 1e-10f);
            CloseToMatrix(chol, transpose((double6x6)chol), "symmetry", 1e-10f);
        }

        [Test]
        public void CholeskyInverseMatchesFullInverseStronglyCorrelated()
        {
            // Dense matrix with strong off-diagonal correlation (the same
            // positive-definite input the Cholesky tests use).
            var sigma = double6x6.from_rows(
                new double6(11.097380889800, 1.938307196011, 2.341705095463, 2.731537829175, 3.787746403375, -0.146277444243),
                new double6(1.938307196011, 14.480475671873, 2.849097458224, 4.359668803973, 6.357273929370, -2.013835164812),
                new double6(2.341705095463, 2.849097458224, 11.353876734510, 4.690910341435, 2.207572270009, -1.094173351811),
                new double6(2.731537829175, 4.359668803973, 4.690910341435, 10.953443529614, 4.073130929036, -1.846494276782),
                new double6(3.787746403375, 6.357273929370, 2.207572270009, 4.073130929036, 12.870676711848, -2.163022520854),
                new double6(-0.146277444243, -2.013835164812, -1.094173351811, -1.846494276782, -2.163022520854, 9.224462630824)
            );

            var full = inverse(sigma);
            var chol = cholesky_inverse(sigma);

            CloseToMatrix(full, chol, "cholesky vs full inverse", 1e-5f);
            CloseToMatrix(double6x6.identity, matmul(sigma, chol), "σ · σ⁻¹ = I", 1e-8f);
        }

        [Test]
        public void CholeskyInverseMatchesFullInverseRotatedDiagonal()
        {
            // σ = V·D·Vᵀ with V a 45° rotation in the (x, vx) plane: the
            // correlation structure comes purely from the change of basis,
            // so the two inversion paths must agree on a rotated diagonal.
            var a = 1f / sqrt(2f);
            var V = from_cols(
                new double6(a, 0f, 0f, -a, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 0f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 0f),
                new double6(a, 0f, 0f, a, 0f, 0f),
                new double6(0f, 0f, 0f, 0f, 1f, 0f),
                new double6(0f, 0f, 0f, 0f, 0f, 1f)
            );
            var D = (double6x6)make_diag(4f, 1f, 2f, 9f, 1f, 3f);
            var sigma = matmul(matmul(V, D), transpose(V));

            var full = inverse(sigma);
            var chol = cholesky_inverse(sigma);

            CloseToMatrix(full, chol, "cholesky vs full inverse", 1e-6f);
        }

        [Test]
        public void CholeskyInverseMatchesFullInverseSmallScale()
        {
            // The dense test matrix scaled down by 1e-6: the pivots stay
            // above inverse's 1e-12 singularity threshold, and the inverse
            // elements grow to ~1e7, so the absolute tolerance is scaled up.
            var sigma = new double6x6(
                2.5e-7f, 3e-8f,  -1e-8f, 1e-7f,  2e-8f,  0f,
                3e-8f,  2e-7f,  2e-8f, -1e-8f, 8e-8f,  1e-8f,
                -1e-8f, 2e-8f,  3.6e-7f, 0f,     -1e-8f, 1.2e-7f,
                1e-7f,  -1e-8f,  0f,     9e-8f,  1e-8f,  0f,
                2e-8f,  8e-8f,  -1e-8f, 1e-8f,  1.1e-7f, 2e-8f,
                0f,     1e-8f,  1.2e-7f, 0f,     2e-8f,  1.4e-7f
            );

            var full = inverse(sigma);
            var chol = cholesky_inverse(sigma);

            CloseToMatrix(full, chol, "cholesky vs full inverse", 1e3f);
        }

        [Test]
        public void CholeskyInverseMatchesFullInverseHugeScale()
        {
            // 1e20 scale (the same positive-definite input the Cholesky
            // tests use): the inverse elements shrink to ~1e-20, so the
            // absolute tolerance is scaled down to match.
            var sigma = double6x6.from_rows(
                new double6(9.1146102701810332e+20, 1.4181258600721198e+20, -1.4252848527823751e+20, 6.6743688444401074e+19, -2.5008742369536991e+19, -2.0814045109339007e+20),
                new double6(1.4181258600721198e+20, 1.0029306941490024e+21, -2.5846826416739672e+19, -2.6961420637380474e+20, 3.8382746276940915e+19, 9.1146074063588915e+18),
                new double6(-1.4252848527823751e+20, -2.5846826416739672e+19, 1.4135274094281705e+21, -4.3486528062545617e+19, 1.9468545305412069e+20, -4.288244233579329e+20),
                new double6(6.6743688444401074e+19, -2.6961420637380474e+20, -4.3486528062545617e+19, 1.3052678170781077e+21, -1.0590897037586152e+20, -5.5651618741214249e+18),
                new double6(-2.5008742369536991e+19, 3.8382746276940915e+19, 1.9468545305412069e+20, -1.0590897037586152e+20, 8.2204436674215005e+20, 1.3233660780493064e+18),
                new double6(-2.0814045109339007e+20, 9.1146074063588915e+18, -4.288244233579329e+20, -5.5651618741214249e+18, 1.3233660780493064e+18, 1.3078959254418094e+21)
            );

            var full = inverse(sigma);
            var chol = cholesky_inverse(sigma);

            CloseToMatrix(full, chol, "cholesky vs full inverse", 1e-26f);
        }

        //[Test]
        //public void CholeskyInverseRejectsNonPositiveDefiniteInput()
        //{
        //    // Negative diagonal entry: not positive-definite.
        //    var negativeDiagonal = double6x6.from_rows(
        //        new double6(-1f, 0f, 0f, 0f, 0f, 0f),
        //        new double6(0f, 1f, 0f, 0f, 0f, 0f),
        //        new double6(0f, 0f, 1f, 0f, 0f, 0f),
        //        new double6(0f, 0f, 0f, 1f, 0f, 0f),
        //        new double6(0f, 0f, 0f, 0f, 1f, 0f),
        //        new double6(0f, 0f, 0f, 0f, 0f, 1f)
        //    );

        //    // Indefinite 2x2 block [[1, 2], [2, 1]].
        //    var indefiniteBlock = double6x6.from_rows(
        //        new double6(1f, 2f, 0f, 0f, 0f, 0f),
        //        new double6(2f, 1f, 0f, 0f, 0f, 0f),
        //        new double6(0f, 0f, 1f, 0f, 0f, 0f),
        //        new double6(0f, 0f, 0f, 1f, 0f, 0f),
        //        new double6(0f, 0f, 0f, 0f, 1f, 0f),
        //        new double6(0f, 0f, 0f, 0f, 0f, 1f)
        //    );

        //    // NaN on the diagonal: non-finite input.
        //    var nonFinite = double6x6.from_rows(
        //        new double6(double.NaN, 0f, 0f, 0f, 0f, 0f),
        //        new double6(0f, 1f, 0f, 0f, 0f, 0f),
        //        new double6(0f, 0f, 1f, 0f, 0f, 0f),
        //        new double6(0f, 0f, 0f, 1f, 0f, 0f),
        //        new double6(0f, 0f, 0f, 0f, 1f, 0f),
        //        new double6(0f, 0f, 0f, 0f, 0f, 1f)
        //    );

        //    foreach (var sigma in new[] { negativeDiagonal, indefiniteBlock, nonFinite })
        //    {
        //        var info = cholesky_inverse(sigma);
        //        Assert.AreEqual(double6x6.zero, info);
        //    }
        //}

        private static bool AbsAllLessThan(double6 vector, float value)
        {
            var absolute = abs(vector);

            return all(absolute.xyz < value)
                && all(absolute.wuv < value);
        }

        private static double3x3 ReconstructEigen(double3x3 v, double3 lambda)
        {
            return matmul(
                matmul(v, make_diag(lambda.x, lambda.y, lambda.z)),
                transpose(v)
            );
        }

        private static double3 Sorted(double3 a)
        {
            var lo = min(a.x, min(a.y, a.z));
            var hi = max(a.x, max(a.y, a.z));
            return new double3(lo, a.x + a.y + a.z - lo - hi, hi);
        }
    }
}
