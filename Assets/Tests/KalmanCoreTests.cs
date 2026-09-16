using NUnit.Framework;
using Unity.Mathematics;
using Mathematics.Matrices;
using Mathematics.Kalman;

using static Mathematics.Matrices.MatrixFuncs;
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
            (float6x1 state, float6x6 P) = KalmanCore.init(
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
            float3 z = new float3(1.1f, 0f, 0f);

            // Sensor sigma of √2 m per axis → R = 2 m² per axis.
            // After init (σ² = 1) and a 1 s predict with Q = 0, the predicted
            // position variance is σp² + σv²·dt² = 2 m², so R equals the
            // predicted uncertainty: the Kalman gain is exactly 0.5 and the
            // update lands halfway between prediction (1.0) and measurement (1.1).
            float3x3 R = KalmanCore.build_R(new float3(sqrt(2f)));

            (state, _) = KalmanCore.update(state, P, z, R);

            // Position is pulled halfway toward the measurement.
            Assert.True(
                abs(state.c0.x - 1.05f) < 0.001f,
                $"expected x ≈ 1.05 after update, got {state.c0.x}"
            );
            Assert.AreEqual(0f, state.c0.y);
            Assert.AreEqual(0f, state.c0.z);
        }

        // intersect fuses two (state, covariance) pairs by covariance
        // intersection. These pin down the closed-form behaviour using diagonal
        // covariances, where the information-domain math is exact.

        [Test]
        public void IntersectIdenticalEstimatesIsNoop()
        {
            // Two identical estimates must fuse back to exactly themselves,
            // whatever the weight - there is no new information to add.
            float6x6 P = make_diag(2f, 2f, 2f, 2f, 2f, 2f);
            float6x1 x = new float6x1(1f, 1f, 1f, 0f, 0f, 0f);

            (float6x1 state, float6x6 covariance) =
                KalmanCore.intersect(x, P, x, P, 0.5f);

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

            (float6x1 state, float6x6 covariance) =
                KalmanCore.intersect(zero, P0, zero, P1, 0.5f);

            CloseTo(covariance.c0.x, 1.6f, "fused variance x");
            CloseTo(covariance.c3.w, 1.6f, "fused variance vx");
            CloseTo(state.c0.x, 0f, "fused state x");
        }

        [Test]
        public void IntersectEqualCovariancesAveragesState()
        {
            // Equal covariances (the auto ω resolves to the symmetric 0.5): the
            // fused mean is the midpoint, and CI refuses to shrink P (it stays I,
            // not 0.5·I as naive independent fusion would give) - the
            // "never overconfident" guarantee.
            float6x6 I = float6x6.identity;
            float6x1 x0 = new float6x1(0f, 0f, 0f, 0f, 0f, 0f);
            float6x1 x1 = new float6x1(10f, 0f, 0f, 0f, 0f, 0f);

            (float6x1 state, float6x6 covariance) =
                KalmanCore.intersect(x0, I, x1, I);

            Assert.AreEqual(5f, state.c0.x);
            Assert.AreEqual(I, covariance);
        }

        [Test]
        public void IntersectWeightShiftsMean()
        {
            // With equal covariances the fused mean is ω·x0 + (1−ω)·x1.
            // ω = 0.25 leans on estimate 0, so x lands at 0.25·0 + 0.75·10 = 7.5.
            float6x6 I = float6x6.identity;
            float6x1 x0 = new float6x1(0f, 0f, 0f, 0f, 0f, 0f);
            float6x1 x1 = new float6x1(10f, 0f, 0f, 0f, 0f, 0f);

            (float6x1 state, _) =
                KalmanCore.intersect(x0, I, x1, I, 0.25f);

            CloseTo(state.c0.x, 7.5f, "fused state x");
        }

        [Test]
        public void IntersectExtremeWeightsReturnOtherEstimate()
        {
            // ω = 0 discards estimate 0 entirely (result = estimate 1);
            // ω = 1 discards estimate 1 entirely (result = estimate 0).
            float6x6 P0 = make_diag(2f, 2f, 2f, 2f, 2f, 2f);
            float6x6 P1 = make_diag(1f, 1f, 1f, 1f, 1f, 1f);
            float6x1 x0 = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            float6x1 x1 = new float6x1(10f, 20f, 30f, 40f, 50f, 60f);

            (float6x1 stateZero, float6x6 covZero) =
                KalmanCore.intersect(x0, P0, x1, P1, 0f);
            Assert.AreEqual(x1, stateZero);
            Assert.AreEqual(P1, covZero);

            (float6x1 stateOne, float6x6 covOne) =
                KalmanCore.intersect(x0, P0, x1, P1, 1f);
            Assert.AreEqual(x0, stateOne);
            Assert.AreEqual(P0, covOne);
        }

        [Test]
        public void ChooseOmegaFavorsMoreConfidentEstimate()
        {
            float6x6 tight = make_diag(1f, 1f, 1f, 1f, 1f, 1f);
            float6x6 loose = make_diag(4f, 4f, 4f, 4f, 4f, 4f);

            var tightInv = inverse(tight);
            var looseInv = inverse(loose);

            // Equal covariances -> the symmetric 0.5.
            Assert.AreEqual(0.5f, KalmanCore.choose_omega(tightInv, tightInv));

            // P0 is the tight (confident) estimate -> weight leans toward 0:
            // trace(P0⁻¹) = 6, trace(P1⁻¹) = 1.5, so ω = 6 / 7.5 = 0.8.
            CloseTo(KalmanCore.choose_omega(tightInv, looseInv), 0.8f, "omega (tight first)");

            // Swapped -> the mirror weight, 1.5 / 7.5 = 0.2.
            CloseTo(KalmanCore.choose_omega(looseInv, tightInv), 0.2f, "omega (loose first)");
        }

        // CovarianceDecompositionJacobi3x3 decomposes a symmetric 3x3 matrix as
        // A = V Λ Vᵀ via cyclic Jacobi rotations. These pin down the contract:
        // the convergence flag, the reconstruction identity, and the
        // orthonormality of the returned eigenvectors.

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
            CloseToVec3(new float3(1f, 2f, 3f), lambda, "diagonal entries");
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
            CloseToVec3(new float3(1f, 3f, 3f), Sorted(lambda), "eigenvalues {1, 3, 3}");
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
            CloseToVec3(new float3(1f, 2f, 4f), Sorted(lambda), "eigenvalues {1, 2, 4}");

            // Each returned column is an eigenvector: A · vᵢ = λᵢ · vᵢ.
            CloseToVec3(lambda.x * vectors.c0, matmul(a, float3x1.from_cols(vectors.c0)).c0, "eigenpair 0");
            CloseToVec3(lambda.y * vectors.c1, matmul(a, float3x1.from_cols(vectors.c1)).c0, "eigenpair 1");
            CloseToVec3(lambda.z * vectors.c2, matmul(a, float3x1.from_cols(vectors.c2)).c0, "eigenpair 2");
        }

        static float3x3 ReconstructEigen(float3x3 v, float3 lambda)
        {
            return matmul(
                matmul(v, make_diag(lambda.x, lambda.y, lambda.z)),
                transpose(v)
            );
        }

        static float3 Sorted(float3 a)
        {
            var lo = min(a.x, min(a.y, a.z));
            var hi = max(a.x, max(a.y, a.z));
            return new float3(lo, a.x + a.y + a.z - lo - hi, hi);
        }

        private static void CloseToVec3(float3 expected, float3 actual, string what)
        {
            Assert.True(
                all(abs(expected - actual) < 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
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

        private static void CloseTo(float actual, float expected, string what)
        {
            Assert.True(
                abs(actual - expected) < 1e-4f,
                $"{what}: expected {expected}, got {actual}"
            );
        }
    }
}
