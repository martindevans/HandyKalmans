using NUnit.Framework;
using Unity.Mathematics;
using Mathematics.Matrices;
using Mathematics.Kalman;
using Mathematics.Vectors;
using static Mathematics.Matrices.MatrixFuncs;
using static Unity.Mathematics.math;

namespace Tests
{
    [TestFixture]
    public class KalmanState6DTests
    {
        // Constructor and derived properties.

        [Test]
        public void ConstructorStoresStateCovarianceAndInverse()
        {
            float6x1 state = new float6x1(1f, 2f, 3f, 4f, 5f, 6f);
            float6x6 covariance = make_diag(4f, 4f, 4f, 1f, 1f, 1f);

            var kalman = new KalmanState6D(state, covariance);

            Assert.AreEqual(state, kalman.State);
            Assert.AreEqual(covariance, kalman.Covariance);
            Assert.AreEqual(new float3(1f, 2f, 3f), kalman.EstimatedPosition);
            Assert.AreEqual(new float3(4f, 5f, 6f), kalman.EstimatedVelocity);
            CloseTo6x6(make_diag(0.25f, 0.25f, 0.25f, 1f, 1f, 1f), kalman.InverseCovariance, "inverse covariance");
        }

        [Test]
        public void InformationContentIsTraceOfInverseCovariance()
        {
            // P = 4·I on every axis -> J = 0.25·I, so trace(J) = 6·0.25 = 1.5.
            var kalman = new KalmanState6D(default, make_diag(4f, 4f, 4f, 4f, 4f, 4f));

            Assert.IsTrue(kalman.HasInformation);
            Assert.AreEqual(1.5f, kalman.InformationContent);
        }

        [Test]
        public void HasInformationFalseForEmptyState()
        {
            // The default struct has a zero information matrix: trace is 0,
            // and HasInformation requires strictly positive information.
            var kalman = default(KalmanState6D);

            Assert.IsFalse(kalman.HasInformation);
            Assert.AreEqual(0f, kalman.InformationContent);
        }

        [Test]
        public void InformationContentClampsNegativeTraceToZero()
        {
            // A negative-definite covariance inverts to a negative information
            // matrix; the max(0, trace) clamp must drop that to 0, leaving no
            // usable information.
            var kalman = new KalmanState6D(default, make_diag(-1f, -1f, -1f, -1f, -1f, -1f));

            Assert.IsFalse(kalman.HasInformation);
            Assert.AreEqual(0f, kalman.InformationContent);
        }

        // Predict advances the state through F and adds process noise Q.

        [Test]
        public void PredictPropagatesConstantVelocity()
        {
            // P = I, one second ahead with no process noise: position gains
            // v·dt, and P' = F·Fᵀ couples position to velocity (cross term 1).
            var kalman = new KalmanState6D(new float6x1(0f, 0f, 0f, 1f, 0f, 0f), float6x6.identity);
            float6x6 F = KalmanCore.build_F(1f);

            kalman.Predict(F, default);

            Assert.AreEqual(new float6x1(1f, 0f, 0f, 1f, 0f, 0f), kalman.State);
            Assert.AreEqual(new float3(1f, 0f, 0f), kalman.EstimatedPosition);

            float6x6 expectedP = from_rows(
                new float6(2f, 0f, 0f, 1f, 0f, 0f),
                new float6(0f, 2f, 0f, 0f, 1f, 0f),
                new float6(0f, 0f, 2f, 0f, 0f, 1f),
                new float6(1f, 0f, 0f, 1f, 0f, 0f),
                new float6(0f, 1f, 0f, 0f, 1f, 0f),
                new float6(0f, 0f, 1f, 0f, 0f, 1f)
            );
            Assert.AreEqual(expectedP, kalman.Covariance);

            // The inverse covariance is recomputed from the new covariance.
            CloseTo6x6(inverse(kalman.Covariance), kalman.InverseCovariance, "inverse covariance");
        }

        [Test]
        public void PredictMatchesCoreAndAddsProcessNoise()
        {
            var (state, P) = KalmanCore.init(new float3(1f, 2f, 3f), new float3(1f, 1f, 1f), 2f, 1f);
            float6x6 F = KalmanCore.build_F(0.5f);
            float6x6 Q = make_diag(0.5f, 0.5f, 0.5f, 0.1f, 0.1f, 0.1f);

            var (coreState, coreP) = KalmanCore.predict(state, P, F, Q);

            var kalman = new KalmanState6D(state, P);
            kalman.Predict(F, Q);

            Assert.AreEqual(coreState, kalman.State);
            Assert.AreEqual(coreP, kalman.Covariance);
        }

        // Observe fuses a position observation; the return value reports
        // whether the fusion was accepted (inputs and result must be finite).

        [Test]
        public void ObservePullsHalfwayWithEqualUncertainties()
        {
            // Same scenario as the core test: after init (σ = 1) and a 1 s
            // predict, the position variance is 2; with R = 2 the gain is
            // exactly 0.5, so the estimate lands midway toward the
            // measurement, and the cross-covariance pushes the velocity
            // estimate along by 0.25 · innovation.
            var (state, P) = KalmanCore.init(new float3(0f, 0f, 0f), new float3(1f, 0f, 0f), 1f, 1f);
            var kalman = new KalmanState6D(state, P);
            kalman.Predict(KalmanCore.build_F(1f), default);

            Assert.IsTrue(kalman.Observe(new float3(1.1f, 0f, 0f), KalmanCore.build_R(new float3(sqrt(2f)))));

            CloseTo(1.05f, kalman.State.c0.x, "position x");
            CloseTo(1.025f, kalman.State.c0.w, "velocity x");
            Assert.AreEqual(0f, kalman.State.c0.y);
            Assert.AreEqual(0f, kalman.State.c0.z);
            Assert.IsTrue(kalman.HasInformation);
        }

        [Test]
        public void ObserveHalvesPositionVarianceWithEqualUncertainties()
        {
            // P = I and R = I: the gain is exactly 0.5 per axis, so each
            // position variance halves (1 -> 0.5) while the untouched
            // velocity variances stay at 1.
            var kalman = new KalmanState6D(default, float6x6.identity);

            Assert.IsTrue(kalman.Observe(default, make_diag(1f, 1f, 1f)));

            Assert.AreEqual(make_diag(0.5f, 0.5f, 0.5f, 1f, 1f, 1f), kalman.Covariance);
        }

        [Test]
        public void ObserveMatchesCoreUpdate()
        {
            var (state, P) = KalmanCore.init(new float3(1f, 2f, 3f), new float3(4f, 5f, 6f), 2f, 1f);
            float3x3 R = make_diag(1f, 4f, 9f);

            var (coreState, coreP) = KalmanCore.update(state, P, new float3(1.1f, 2.2f, 3.3f), R);

            var kalman = new KalmanState6D(state, P);
            Assert.IsTrue(kalman.Observe(new float3(1.1f, 2.2f, 3.3f), R));

            Assert.AreEqual(coreState, kalman.State);
            Assert.AreEqual(coreP, kalman.Covariance);
        }

        [Test]
        public void ObserveRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(default, float6x6.identity);
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.Observe(new float3(float.NaN, 0f, 0f), make_diag(1f, 1f, 1f)));
            Assert.IsFalse(kalman.Observe(default, new float3x3(
                new float3(float.PositiveInfinity, 0f, 0f),
                new float3(0f, 1f, 0f),
                new float3(0f, 0f, 1f)
            )));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance, kalman.Covariance);
        }

        [Test]
        public void ObserveFailsWhenInnovationCovarianceIsSingular()
        {
            // Position variance is zero and R is zero, so S = H·P·Hᵀ + R = 0
            // cannot be inverted: the update produces NaN, SetState rejects
            // it, and the previous state is kept.
            var kalman = new KalmanState6D(default, make_diag(0f, 0f, 0f, 1f, 1f, 1f));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.Observe(new float3(1f, 1f, 1f), default));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance, kalman.Covariance);
        }

        // Observe (scalar) fuses a single number, e.g. a Doppler reading.

        [Test]
        public void ScalarObserveUpdatesMeasuredComponent()
        {
            // Doppler-like: H measures vx only. P = I, R = 1 -> gain 0.5,
            // so vx moves halfway toward the measurement (1 -> 1.5) and its
            // variance halves (1 -> 0.5); everything else is untouched.
            var kalman = new KalmanState6D(new float6x1(0f, 0f, 0f, 1f, 0f, 0f), float6x6.identity);
            float1x6 H = new float1x6(0f, 0f, 0f, 1f, 0f, 0f);

            Assert.IsTrue(kalman.Observe(2f, H, 1f));

            Assert.AreEqual(new float6x1(0f, 0f, 0f, 1.5f, 0f, 0f), kalman.State);
            Assert.AreEqual(make_diag(1f, 1f, 1f, 0.5f, 1f, 1f), kalman.Covariance);
        }

        [Test]
        public void ScalarObserveRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(new float6x1(0f, 0f, 0f, 1f, 0f, 0f), float6x6.identity);
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;
            float1x6 H = new float1x6(0f, 0f, 0f, 1f, 0f, 0f);

            Assert.IsFalse(kalman.Observe(float.NaN, H, 1f));
            Assert.IsFalse(kalman.Observe(2f, new float1x6(0f, 0f, 0f, float.NaN, 0f, 0f), 1f));
            Assert.IsFalse(kalman.Observe(2f, H, float.PositiveInfinity));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance, kalman.Covariance);
        }

        // Intersect merges two filters by covariance intersection, handling
        // every combination of HasInformation.

        [Test]
        public void IntersectIdenticalEstimatesIsNoop()
        {
            // Two identical estimates carry no new information: the fused
            // state and covariance come back as they went in.
            var (state, P) = KalmanCore.init(new float3(1f, 2f, 3f), new float3(4f, 5f, 6f), 2f, 1f);
            var a = new KalmanState6D(state, P);
            var savedState = a.State;
            var savedCovariance = a.Covariance;

            a.Intersect(new KalmanState6D(state, P));

            CloseTo6x1(savedState, a.State, "state");
            CloseTo6x6(savedCovariance, a.Covariance, "covariance");
        }

        [Test]
        public void IntersectAdoptsOtherWhenSelfHasNoInformation()
        {
            // Self is empty (zero information matrix): the merge adopts the
            // other filter wholesale.
            var (state, P) = KalmanCore.init(new float3(1f, 2f, 3f), new float3(4f, 5f, 6f), 2f, 1f);
            var a = default(KalmanState6D);
            var b = new KalmanState6D(state, P);

            a.Intersect(b);

            Assert.AreEqual(b.State, a.State);
            Assert.AreEqual(b.Covariance, a.Covariance);
            Assert.AreEqual(b.InverseCovariance, a.InverseCovariance);
        }

        [Test]
        public void IntersectKeepsSelfWhenOtherHasNoInformation()
        {
            // Only self has information: the merge is a no-op for self.
            var (state, P) = KalmanCore.init(new float3(1f, 2f, 3f), new float3(4f, 5f, 6f), 2f, 1f);
            var a = new KalmanState6D(state, P);
            var savedState = a.State;
            var savedCovariance = a.Covariance;

            a.Intersect(default);

            Assert.AreEqual(savedState, a.State);
            Assert.AreEqual(savedCovariance, a.Covariance);
        }

        [Test]
        public void IntersectNoopWhenNeitherHasInformation()
        {
            // Both empty: nothing to merge, both stay as they were.
            var a = default(KalmanState6D);
            var b = default(KalmanState6D);

            a.Intersect(b);

            Assert.AreEqual(default(float6x1), a.State);
            Assert.AreEqual(default(float6x6), a.Covariance);
            Assert.AreEqual(default(float6x1), b.State);
            Assert.AreEqual(default(float6x6), b.Covariance);
        }

        private static void CloseTo(float expected, float actual, string what)
        {
            Assert.True(
                abs(actual - expected) < 1e-4f,
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static void CloseTo6x1(float6x1 expected, float6x1 actual, string what)
        {
            Assert.True(
                AbsAllLessThan(expected.c0 - actual.c0, 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static void CloseTo6x6(float6x6 expected, float6x6 actual, string what)
        {
            Assert.True(
                AbsAllLessThan(expected.c0 - actual.c0, 1e-4f)
                    && AbsAllLessThan(expected.c1 - actual.c1, 1e-4f)
                    && AbsAllLessThan(expected.c2 - actual.c2, 1e-4f)
                    && AbsAllLessThan(expected.c3 - actual.c3, 1e-4f)
                    && AbsAllLessThan(expected.c4 - actual.c4, 1e-4f)
                    && AbsAllLessThan(expected.c5 - actual.c5, 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static bool AbsAllLessThan(float6 vector, float value)
        {
            var absolute = abs(vector);

            return all(absolute.xyz < value)
                && all(absolute.wuv < value);
        }
    }
}
