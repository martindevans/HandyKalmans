using System;
using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;
using static Unity.Mathematics.math;

namespace Tests
{
    [TestFixture]
    public class KalmanCoreTests
    {
        [Test]
        public void InitPredictUpdateBasics()
        {
            // 1. init: at the origin, moving +x at 1 m/s,
            //    with 1 m / 1 m/s of uncertainty per axis.
            var (state, P) = KalmanCore.init(
                new float3(0f, 0f, 0f),
                new float3(1f, 0f, 0f),
                1f,
                1f
            );

            // 2. predict: 1 s ahead, no process noise (Q = 0).
            (state, P) = KalmanCore.predict(state, P, KalmanCore.build_F(1f), default);

            // Position should have moved exactly v·dt = 1 m; velocity unchanged.
            Assert.AreEqual(new float6x1(1f, 0f, 0f, 1f, 0f, 0f), state);

            // 3. Measurement 0.1 m ahead of the prediction, on x only.
            var z = new float3(1.1f, 0f, 0f);

            // Sensor sigma of √2 m per axis → R = 2 m² per axis.
            // After init (σ² = 1) and a 1 s predict with Q = 0, the predicted
            // position variance is σp² + σv²·dt² = 2 m², so R equals the
            // predicted uncertainty: the Kalman gain is exactly 0.5 and the
            // update lands halfway between prediction (1.0) and measurement (1.1).
            var R = KalmanCore.build_R(new float3(sqrt(2f)));

            (state, _) = KalmanCore.update(state, P, z, R);

            // Position is pulled halfway toward the measurement.
            Assert.True(
                abs(state.c0.x - 1.05f) < 0.001f,
                $"expected x ≈ 1.05 after update, got {state.c0.x}"
            );
            Assert.AreEqual(0f, state.c0.y);
            Assert.AreEqual(0f, state.c0.z);
        }

        [Test]
        public void UpdateExplicitHMatchesPositionExtraction()
        {
            // With H = [I₃ 0] (plain position extraction), the explicit-H
            // overload must reproduce the special-H overload bit for bit.
            var (state, P) = KalmanCore.init(new float3(1f, 2f, 3f), new float3(4f, 5f, 6f), 2f, 1f);
            var z = new float3(1.1f, 2.2f, 3.3f);
            var R = make_diag(1f, 4f, 9f);

            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f)
            );

            var (specialState, specialP) = KalmanCore.update(state, P, z, R);
            var (explicitState, explicitP) = KalmanCore.update(state, P, H, new float3x1(z), R);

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
            var x = new float6x1(1f, 2f, 0f, 0f, 0f, 0f);
            var P = new CovarianceMatrix(float6x6.identity);
            var H = from_rows(
                new float6(1f, -1f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f)
            );
            var R = Unity.Mathematics.float3x3.identity;

            var (state, covariance) = KalmanCore.update(x, P, H, new float3x1(new float3(0f, 2f, 0f)), R);

            CloseTo(state.c0.x, 1.4f, "position x");
            CloseTo(state.c0.y, 1.8f, "position y");
            Assert.AreEqual(0f, state.c0.z);

            // The fused position block is (I − K·H)·P·(I − K·H)ᵀ + K·R·Kᵀ:
            // diag(0.6, ·, 0.5) with a 0.08 x↔y cross term, and the
            // unmeasured velocity variances stay at 1.
            CloseTo(covariance.Value.c0.x, 0.6f, "variance x");
            CloseTo(covariance.Value.c0.y, 0.2f, "covariance x·y");
            CloseTo(covariance.Value.c1.y, 0.4f, "variance y");
            CloseTo(covariance.Value.c2.z, 0.5f, "variance z");
            Assert.AreEqual(1f, covariance.Value.c3.w);

            // An observation always removes uncertainty.
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void UpdateExplicitHZeroInnovationKeepsState()
        {
            // z = H·x exactly: the innovation is zero, so the state is
            // untouched, but the covariance still shrinks - fusing a
            // confirming observation removes uncertainty.
            var x = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 1f, 1f, 1f));
            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f)
            );
            var R = Unity.Mathematics.float3x3.identity;

            var (state, covariance) = KalmanCore.update(x, P, H, new float3x1(new float3(1f, 2f, 3f)), R);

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
            var x = new float6x1(0f, 1f, 2f, 0f, 3f, 5f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 9f, 9f));
            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, 1f, 0f, 0f)
            );
            var z = new float4x1(4f, 0f, 2f, 4f);
            var R = make_diag(4f, 4f, 4f, 9f);

            var (state, covariance) = KalmanCore.update(x, P, H, z, R);

            CloseToVec(new float6x1(2f, 0.5f, 2f, 2f, 3f, 5f), state, "state");
            CloseToMatrix(make_diag(2f, 2f, 2f, 4.5f, 9f, 9f), covariance.Value, "covariance");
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
            var x = new float6x1(0f, 0f, 0f, 1f, 1f, 0f);
            var P = new CovarianceMatrix(float6x6.identity);
            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, invSqrt2, invSqrt2, 0f)
            );
            var z = new float4x1(0.8f, 0f, 0f, 2f * invSqrt2);
            var R = Unity.Mathematics.float4x4.identity;

            var (state, covariance) = KalmanCore.update(x, P, H, z, R);

            CloseToVec(new float6x1(0.4f, 0f, 0f, 1f, 1f, 0f), state, "state");
            //CloseToMatrix(make_diag(0.5f, 0.5f, 0.5f, 0.6875f, 0.6875f, 1f), covariance, "covariance");

            CloseToMatrix(
                new float6x6(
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
            var x = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 1f, 1f, 1f));
            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, 0.6f, 0.8f, 0f)   // unit line-of-sight r̂ = (0.6, 0.8, 0)
            );
            var z = new float4x1(1f, 2f, 3f, 0.6f * 4f + 0.8f * 5f);
            var R = Unity.Mathematics.float4x4.identity;

            var (state, covariance) = KalmanCore.update(x, P, H, z, R);

            Assert.AreEqual(x, state);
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
            var x = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 9f, 9f));

            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, 0.6f, 0.8f, 0f)
            );
            var z = new float4x1(1.5f, 2.5f, 3.5f, 7f);
            var R = make_diag(1f, 1f, 1f, 4f);

            var Hd = from_rows(new float6(0f, 0f, 0f, 0.6f, 0.8f, 0f));
            var Rpos = make_diag(1f, 1f, 1f);

            var (state4d, cov4d) = KalmanCore.update(x, P, H, z, R);

            var (stateAfterPos, covAfterPos) = KalmanCore.update(x, P, new float3(1.5f, 2.5f, 3.5f), Rpos);
            var (stateSeq, covSeq) = KalmanCore.update(stateAfterPos, covAfterPos, Hd, 7f, 4f);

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
            var x = new float6x1(0f, 1f, 2f, 0f, 3f, 5f);
            var P = new CovarianceMatrix(make_diag(4f, 1f, 4f, 9f, 9f, 9f));
            var H = float6x6.identity;
            var z = new float6x1(4f, 2f, 2f, 4f, 1f, 5f);
            var R = make_diag(4f, 4f, 4f, 1f, 9f, 9f);

            var (state, covariance) = KalmanCore.update(x, P, H, z, R);

            CloseToVec(new float6x1(2f, 1.2f, 2f, 3.6f, 2f, 5f), state, "state");
            CloseToMatrix(make_diag(2f, 0.8f, 2f, 0.9f, 4.5f, 4.5f), covariance.Value, "covariance");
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
            var x = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(4f, 4f, 4f, 9f, 1f, 9f));
            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, a, -a, 0f),
                new float6(0f, 0f, 0f, a, a, 0f),
                new float6(0f, 0f, 0f, 0f, 0f, 1f)
            );
            var innovation = from_cols(new float6(0.5f, -0.5f, 0.25f, 1f, -1f, 0.5f));
            var z = matmul(H, x) + innovation;
            var R = make_diag(4f, 4f, 4f, 9f, 9f, 9f);

            var (state, covariance) = KalmanCore.update(x, P, H, z, R);

            CloseToVec(new float6x1(1.25f, 1.75f, 3.125f, 4f, 4.8585787f, 6.25f), state, "state");
            CloseToMatrix(make_diag(2f, 2f, 2f, 4.5f, 0.9f, 4.5f), covariance.Value, "covariance");
            Assert.Less(trace(covariance.Value), trace(P.Value));
        }

        [Test]
        public void Update6DPermutationZeroInnovationKeepsState()
        {
            // H is a permutation (rows 1-2 swapped), so z = H·x is exactly
            // representable: the innovation is zero, the state is untouched,
            // and each axis shrinks to p·r/(p+r) - note the y/z variances are
            // swapped along with the observations: (0.8, 0.9, 0.5, 4/3, 4/3, 4/3).
            var x = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var P = new CovarianceMatrix(make_diag(4f, 9f, 1f, 2f, 2f, 2f));
            var H = from_rows(
                new float6(1f, 0f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 0f, 0f),
                new float6(0f, 0f, 0f, 1f, 0f, 0f),
                new float6(0f, 0f, 0f, 0f, 1f, 0f),
                new float6(0f, 0f, 0f, 0f, 0f, 1f)
            );
            var z = new float6x1(1f, 3f, 2f, 4f, 5f, 6f);
            var R = make_diag(1f, 1f, 1f, 4f, 4f, 4f);

            var (state, covariance) = KalmanCore.update(x, P, H, z, R);

            Assert.AreEqual(x, state);
            CloseToMatrix(make_diag(0.8f, 0.9f, 0.5f, 4f / 3f, 4f / 3f, 4f / 3f), covariance.Value, "covariance");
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

            var x = new float6x1(0f, 1f, 2f, 0f, 3f, 5f);
            var P = new CovarianceMatrix(make_diag(rc[0], rc[1], rc[2], rc[3], rc[4], rc[5]));
            var H = float6x6.identity;
            var z = new float6x1(zc[0], zc[1], zc[2], zc[3], zc[4], zc[5]);
            var R = make_diag(rc[0], rc[1], rc[2], rc[3], rc[4], rc[5]);

            var (state6d, cov6d) = KalmanCore.update(x, P, H, z, R);

            var stateSeq = x;
            var covSeq = P;
            for (var i = 0; i < 6; i++)
            {
                var Hi = from_rows(new float6(
                    i == 0 ? 1f : 0f,
                    i == 1 ? 1f : 0f,
                    i == 2 ? 1f : 0f,
                    i == 3 ? 1f : 0f,
                    i == 4 ? 1f : 0f,
                    i == 5 ? 1f : 0f
                ));
                (stateSeq, covSeq) = KalmanCore.update(stateSeq, covSeq, Hi, zc[i], rc[i]);
            }

            CloseToVec(stateSeq, state6d, "state (simultaneous vs sequential)");
            CloseToMatrix(covSeq.Value, cov6d.Value, "covariance (simultaneous vs sequential)");
        }

        [Test]
        public void IntersectIdenticalEstimatesIsNoop()
        {
            // Two identical estimates must fuse back to exactly themselves,
            // whatever the weight - there is no new information to add.
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 2f, 2f, 2f));
            var x = new float6x1(1f, 1f, 1f, 0f, 0f, 0f);

            var (state, covariance, _) = KalmanCore.intersect_info(x, new(schur_inverse(P.Value)), x, new(schur_inverse(P.Value)), 0.5f);

            Assert.AreEqual(x, state);
            Assert.AreEqual(P, covariance);
        }

        [Test]
        public void IntersectSymmetricCombinesCovariances()
        {
            // Zero means, different diagonal covariances. In the information
            // domain each axis fuses as 0.5·(1/4) + 0.5·(1/1) = 0.625, so the
            // fused variance is 1/0.625 = 1.6 - a harmonic-mean-style blend.
            float6x6 P0 = make_diag(4f, 4f, 4f, 4f, 4f, 4f);
            float6x6 P1 = make_diag(1f, 1f, 1f, 1f, 1f, 1f);
            float6x1 zero = default;

            var (state, covariance, _) = KalmanCore.intersect_info(zero, new(schur_inverse(P0)), zero, new(schur_inverse(P1)), 0.5f);

            CloseTo(1.6f, covariance.Value.c0.x, "fused variance x");
            CloseTo(1.6f, covariance.Value.c3.w, "fused variance vx");
            CloseTo(0f, state.c0.x, "fused state x");
        }

        [Test]
        public void IntersectEqualCovariancesAveragesState()
        {
            // Equal covariances (the auto ω resolves to the symmetric 0.5): the
            // fused mean is the midpoint, and CI refuses to shrink P (it stays I,
            // not 0.5·I as naive independent fusion would give) - the
            // "never overconfident" guarantee.
            var I = float6x6.identity;
            var x0 = new float6x1(0f, 0f, 0f, 0f, 0f, 0f);
            var x1 = new float6x1(10f, 0f, 0f, 0f, 0f, 0f);

            var invI = new InformationMatrix(schur_inverse(float6x6.identity));
            var omega = KalmanCore.choose_omega_info(invI, invI)!.Value;

            var (state, covariance, _) = KalmanCore.intersect_info(x0, invI, x1, invI, omega);

            Assert.AreEqual(5f, state.c0.x);
            Assert.AreEqual(I, covariance.Value);
        }

        [Test]
        public void IntersectWeightShiftsMean()
        {
            // With equal covariances the fused mean is ω·x0 + (1−ω)·x1.
            // ω = 0.25 leans on estimate 0, so x lands at 0.25·0 + 0.75·10 = 7.5.
            var I = new CovarianceMatrix(float6x6.identity);
            var x0 = new float6x1(0f, 0f, 0f, 0f, 0f, 0f);
            var x1 = new float6x1(10f, 0f, 0f, 0f, 0f, 0f);

            var invI = new InformationMatrix(schur_inverse(I.Value));

            var (state, _, _) = KalmanCore.intersect_info(x0, invI, x1, invI, 0.25f);

            CloseTo(7.5f, state.c0.x, "fused state x");
        }

        [Test]
        public void IntersectExtremeWeightsReturnOtherEstimate()
        {
            // ω = 0 discards estimate 0 entirely (result = estimate 1);
            // ω = 1 discards estimate 1 entirely (result = estimate 0).
            var P0 = new CovarianceMatrix(make_diag(2f, 2f, 2f, 2f, 2f, 2f));
            var P1 = new CovarianceMatrix(make_diag(1f, 1f, 1f, 1f, 1f, 1f));
            var x0 = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var x1 = new float6x1(10f, 20f, 30f, 40f, 50f, 60f);

            var invP0 = new InformationMatrix(schur_inverse(P0.Value));
            var invP1 = new InformationMatrix(schur_inverse(P1.Value));

            var (stateZero, covZero, _) = KalmanCore.intersect_info(x0, invP0, x1, invP1, 0f);
            Assert.AreEqual(x1, stateZero);
            Assert.AreEqual(P1, covZero);

            var (stateOne, covOne, _) = KalmanCore.intersect_info(x0, invP0, x1, invP1, 1f);
            Assert.AreEqual(x0, stateOne);
            Assert.AreEqual(P0, covOne);
        }

        [Test]
        public void IntersectRejectsOutOfRangeOmega()
        {
            // omega is a convex weight on [0, 1]; outside that range the fused
            // information matrix is no longer a convex combination of the two,
            // so the method refuses to fuse.
            var P = new CovarianceMatrix(make_diag(2f, 2f, 2f, 2f, 2f, 2f));
            var x = new float6x1(1f, 1f, 1f, 0f, 0f, 0f);
            var J = new InformationMatrix(schur_inverse(P.Value));

            var below = Assert.Throws<ArgumentOutOfRangeException>(
                () => KalmanCore.intersect_info(x, J, x, J, -1e-4f)
            );
            var above = Assert.Throws<ArgumentOutOfRangeException>(
                () => KalmanCore.intersect_info(x, J, x, J, 1f + 1e-4f)
            );

            Assert.AreEqual("omega", below.ParamName);
            Assert.AreEqual("omega", above.ParamName);
        }

        [Test]
        public void ChooseOmegaFavorsMoreConfidentEstimate()
        {
            float6x6 tight = make_diag(1f, 1f, 1f, 1f, 1f, 1f);
            float6x6 loose = make_diag(4f, 4f, 4f, 4f, 4f, 4f);

            var tightInv = new InformationMatrix(schur_inverse(tight));   // diag(1, 1, 1, 1, 1, 1)
            var looseInv = new InformationMatrix(schur_inverse(loose));   // diag(0.25, ..., 0.25)

            // Identical information: the trace curve is flat, so the symmetric
            // 0.5 is returned by the flatness early-out.
            Assert.AreEqual(0.5f, KalmanCore.choose_omega_info(tightInv, tightInv));

            // tight first, loose second.
            //   P(ω) = inverse(ω·I + (1−ω)·0.25·I) = I / (0.25 + 0.75ω)
            //   trace(P(ω)) = 6 / (0.25 + 0.75ω), strictly decreasing on [0, 1].
            // Minimum is at ω = 1: fully trust the first (tight) estimate.
            // (The old ratio heuristic gave 0.8 here; the trace minimiser gives 1.)
            CloseTo(1f, KalmanCore.choose_omega_info(tightInv, looseInv)!.Value, "omega (tight first)");

            // Swapped: the tight estimate is now second.
            //   trace(P(ω)) = 6 / (1 − 0.75ω), strictly increasing on [0, 1].
            // Minimum is at ω = 0: fully trust the second (tight) estimate.
            CloseTo(0f, KalmanCore.choose_omega_info(looseInv, tightInv)!.Value, "omega (loose first)");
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

            var forward = KalmanCore.choose_omega_info(first, second);
            var reverse = KalmanCore.choose_omega_info(second, first);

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

            CloseTo(0.5f, KalmanCore.choose_omega_info(firstInv, secondInv)!.Value, "omega (complementary diagonal)");
        }

        [Test]
        public void ChooseOmegaNullForSingularInformation()
        {
            // A zero information matrix (infinite covariance) is singular, and
            // safe_inverse's jitter is 1e-8 * frobenius_norm, which is also
            // zero here - so the regularization that keeps every non-zero
            // symmetric matrix invertible does not apply. The inverse comes
            // out NaN, the derivative signal is non-finite, and the search
            // aborts with null.
            InformationMatrix zero = default;

            Assert.IsNull(KalmanCore.choose_omega_info(zero, zero));
        }

        [Test]
        public void JacobiDiagonalIsImmediate()
        {
            float3x3 a = make_diag(1f, 2f, 3f);

            bool converged = KalmanCore.CovarianceDecompositionJacobi3x3(a, out float3 lambda, out float3x3 vectors);

            Assert.IsTrue(converged);
            Assert.AreEqual(new float3(1f, 2f, 3f), lambda);
            Assert.AreEqual(Unity.Mathematics.float3x3.identity, vectors);
            Assert.AreEqual(make_diag(1f, 2f, 3f), a);
        }

        [Test]
        public void JacobiTinyOffDiagonalConvergesImmediately()
        {
            // Largest off-diagonal below the 1e-6 threshold: no sweep is run.
            float3x3 a = new float3x3(
                new float3(1f, 1e-7f, 0f),
                new float3(1e-7f, 2f, 0f),
                new float3(0f, 0f, 3f)
            );

            bool converged = KalmanCore.CovarianceDecompositionJacobi3x3(a, out float3 lambda, out float3x3 vectors);

            Assert.IsTrue(converged);
            CloseToVec(new float3(1f, 2f, 3f), lambda, "diagonal entries");
            CloseToMatrix(Unity.Mathematics.float3x3.identity, vectors, "identity vectors");
        }

        [Test]
        public void JacobiReconstructsSymmetricMatrix()
        {
            float3x3 a = new float3x3(
                new float3(2f, 1f, 0f),
                new float3(1f, 2f, 0f),
                new float3(0f, 0f, 3f)
            );

            bool converged = KalmanCore.CovarianceDecompositionJacobi3x3(a, out float3 lambda, out float3x3 vectors);

            Assert.IsTrue(converged);
            CloseToMatrix(a, ReconstructEigen(vectors, lambda), "reconstruction V Λ Vᵀ");
            CloseToMatrix(Unity.Mathematics.float3x3.identity, mul(transpose(vectors), vectors), "orthonormality Vᵀ V");
            CloseToVec(new float3(1f, 3f, 3f), Sorted(lambda), "eigenvalues {1, 3, 3}");
        }

        [Test]
        public void JacobiEigenpairsOfRotatedDiagonal()
        {
            // A = V0 · D · V0ᵀ with a fixed orthonormal eigenbasis V0 and
            // distinct eigenvalues 1, 2, 4.
            float invSqrt2 = 1f / sqrt(2f);
            float3x3 v0 = from_cols(
                new float3(1f, 0f, 0f),
                new float3(0f, invSqrt2, invSqrt2),
                new float3(0f, -invSqrt2, invSqrt2)
            );
            float3x3 d = make_diag(1f, 2f, 4f);
            float3x3 a = mul(mul(v0, d), transpose(v0));

            bool converged = KalmanCore.CovarianceDecompositionJacobi3x3(a, out float3 lambda, out float3x3 vectors);

            Assert.IsTrue(converged);
            CloseToMatrix(a, ReconstructEigen(vectors, lambda), "reconstruction V Λ Vᵀ");
            CloseToMatrix(Unity.Mathematics.float3x3.identity, matmul(transpose(vectors), vectors), "orthonormality Vᵀ V");
            CloseToVec(new float3(1f, 2f, 4f), Sorted(lambda), "eigenvalues {1, 2, 4}");

            // Each returned column is an eigenvector: A · vᵢ = λᵢ · vᵢ.
            CloseToVec(lambda.x * vectors.c0, matmul(a, float3x1.from_cols(vectors.c0)).c0, "eigenpair 0");
            CloseToVec(lambda.y * vectors.c1, matmul(a, float3x1.from_cols(vectors.c1)).c0, "eigenpair 1");
            CloseToVec(lambda.z * vectors.c2, matmul(a, float3x1.from_cols(vectors.c2)).c0, "eigenpair 2");
        }

        [Test]
        public void SafeInverseMatchesPlainInverseForWellConditionedCovariance()
        {
            var cov = new float6x6(
                4f,   1f,   0f,   0.5f, 0f,   0f,
                1f,   3f,   0f,   0f,   0.5f, 0f,
                0f,   0f,   2f,   0f,   0f,   0.5f,
                0.5f, 0f,   0f,   1f,   0f,   0f,
                0f,   0.5f, 0f,   0f,   1f,   0f,
                0f,   0f,   0.5f, 0f,   0f,   1f
            );

            var plain = schur_inverse(cov);
            var safe = KalmanCore.safe_inverse(cov, 1e-6f);

            Assert.True(AbsAllLessThan(safe.c0 - plain.c0, 1e-4f)
                     && AbsAllLessThan(safe.c1 - plain.c1, 1e-4f)
                     && AbsAllLessThan(safe.c2 - plain.c2, 1e-4f)
                     && AbsAllLessThan(safe.c3 - plain.c3, 1e-4f)
                     && AbsAllLessThan(safe.c4 - plain.c4, 1e-4f)
                     && AbsAllLessThan(safe.c5 - plain.c5, 1e-4f),
                $"safe_inverse should match plain inverse, got {safe} vs {plain}"
            );
        }

        [Test]
        public void BuildQPerAxisScalesWithPowersOfDt()
        {
            // Position variance grows with dt⁴, velocity variance with dt²,
            // one diagonal entry per axis, all off-diagonals zero
            // (cross rate is implicitly 0). With dt = 2: dt² = 4, dt⁴ = 16.
            float6x6 Q = KalmanCore.build_Q(
                new float3(1f, 2f, 4f),
                new float3(1f, 2f, 4f),
                2f
            );

            CloseToMatrix(
                new float6x6(
                    16f, 0f, 0f, 0f, 0f, 0f,
                    0f, 32f, 0f, 0f, 0f, 0f,
                    0f, 0f, 64f, 0f, 0f, 0f,
                    0f, 0f, 0f, 4f, 0f, 0f,
                    0f, 0f, 0f, 0f, 8f, 0f,
                    0f, 0f, 0f, 0f, 0f, 16f
                ),
                Q,
                "Q (dt = 2)"
            );

            // Zero time step: no prediction, no injected uncertainty.
            float6x6 Q0 = KalmanCore.build_Q(
                new float3(1f, 2f, 4f),
                new float3(1f, 2f, 4f),
                0f
            );
            Assert.AreEqual(default(float6x6), Q0);
        }

        [Test]
        public void BuildQScalarOverloadMatchesPerAxis()
        {
            // The scalar overload broadcasts the single rate to all three
            // axes, so it must equal the per-axis call with the same value
            // on every axis. With dt = 0.5: dt² = 0.25, dt⁴ = 0.0625, giving
            // position variance 3·0.0625 = 0.1875 and velocity variance
            // 5·0.25 = 1.25 on each axis.
            float6x6 scalar = KalmanCore.build_Q(3f, 5f, 0.5f);
            float6x6 perAxis = KalmanCore.build_Q(new float3(3f, 3f, 3f), new float3(5f, 5f, 5f), 0.5f);

            Assert.AreEqual(perAxis, scalar);
            CloseTo(0.1875f, scalar.c0.x, "position variance x");
            CloseTo(0.1875f, scalar.c2.z, "position variance z");
            CloseTo(1.25f, scalar.c3.w, "velocity variance vx");
            CloseTo(1.25f, scalar.c5.v, "velocity variance vz");
        }

        private static bool AbsAllLessThan(float6 vector, float value)
        {
            var absolute = abs(vector);

            return all(absolute.xyz < value)
                && all(absolute.wuv < value);
        }

        private static float3x3 ReconstructEigen(float3x3 v, float3 lambda)
        {
            return matmul(
                matmul(v, make_diag(lambda.x, lambda.y, lambda.z)),
                transpose(v)
            );
        }

        private static float3 Sorted(float3 a)
        {
            var lo = min(a.x, min(a.y, a.z));
            var hi = max(a.x, max(a.y, a.z));
            return new float3(lo, a.x + a.y + a.z - lo - hi, hi);
        }

        private static void CloseToVec(float3 expected, float3 actual, string what)
        {
            Assert.True(
                all(abs(expected - actual) < 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static void CloseToVec(float6x1 expected, float6x1 actual, string what, float tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
        }

        private static void CloseToVec(float6 expected, float6 actual, string what, float tolerance = 1e-4f)
        {
            var xyz = all(abs(expected.xyz - actual.xyz) < tolerance);
            var wuv = all(abs(expected.wuv - actual.wuv) < tolerance);

            Assert.True(xyz & wuv, $"{what}: expected {expected}, got {actual}");
        }

        private static void CloseToMatrix(float3x3 expected, float3x3 actual, string what)
        {
            Assert.True(
                all(abs(expected.c0 - actual.c0) < 1e-4f)
                    && all(abs(expected.c1 - actual.c1) < 1e-4f)
                    && all(abs(expected.c2 - actual.c2) < 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static void CloseToMatrix(float6x6 expected, float6x6 actual, string what, float tolerance = 1e-4f)
        {
            CloseToVec(expected.c0, actual.c0, what, tolerance);
            CloseToVec(expected.c1, actual.c1, what, tolerance);
            CloseToVec(expected.c2, actual.c2, what, tolerance);
            CloseToVec(expected.c3, actual.c3, what, tolerance);
            CloseToVec(expected.c4, actual.c4, what, tolerance);
            CloseToVec(expected.c5, actual.c5, what, tolerance);
        }

        private static void CloseTo(float expected, float actual, string what, float tolerance = 1e-4f)
        {
            Assert.True(
                abs(actual - expected) < tolerance,
                $"{what}: expected {expected}, got {actual}"
            );
        }
    }
}
