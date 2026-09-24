using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;
using static Unity.Mathematics.math;

namespace Tests.Editor.Mathematics.Kalman
{
    [TestFixture]
    public class KalmanState6DTests
    {
        // Constructor and derived properties.

        [Test]
        public void ConstructorStoresStateCovarianceAndInverse()
        {
            var state = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var covariance = new CovarianceMatrix(make_diag(4f, 4f, 4f, 1f, 1f, 1f));

            var kalman = new KalmanState6D(state, covariance);

            Assert.AreEqual(state, kalman.State);
            Assert.AreEqual(covariance, kalman.Covariance);
            Assert.AreEqual(new double3(1f, 2f, 3f), kalman.EstimatedPosition);
            Assert.AreEqual(new double3(4f, 5f, 6f), kalman.EstimatedVelocity);
            CloseTo6x6(make_diag(0.25f, 0.25f, 0.25f, 1f, 1f, 1f), kalman.InverseCovariance.Value, "inverse covariance");
        }

        [Test]
        public void InformationContentIsTraceOfInverseCovariance()
        {
            // P = 4·I on every axis -> J = 0.25·I, so trace(J) = 6·0.25 = 1.5.
            var kalman = new KalmanState6D(default, new(make_diag(4f, 4f, 4f, 4f, 4f, 4f)));

            Assert.IsTrue(kalman.HasInformation);
            Assert.AreEqual(1.5f, kalman.InformationContent, delta:0.001f);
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
            var kalman = new KalmanState6D(default, new(make_diag(-1f, -1f, -1f, -1f, -1f, -1f)));

            Assert.IsFalse(kalman.HasInformation);
            Assert.AreEqual(0f, kalman.InformationContent);
        }

        // Predict advances the state through F and adds process noise Q.

        [Test]
        public void PredictPropagatesConstantVelocity()
        {
            // P = I, one second ahead with no process noise: position gains
            // v·dt, and P' = F·Fᵀ couples position to velocity (cross term 1).
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(double6x6.identity));
            var F = KalmanCore.build_F(1f);

            kalman.Predict(F, default);

            Assert.AreEqual(new double6x1(1f, 0f, 0f, 1f, 0f, 0f), kalman.State);
            Assert.AreEqual(new double3(1f, 0f, 0f), kalman.EstimatedPosition);

            var expectedP = from_rows(
                new double6(2f, 0f, 0f, 1f, 0f, 0f),
                new double6(0f, 2f, 0f, 0f, 1f, 0f),
                new double6(0f, 0f, 2f, 0f, 0f, 1f),
                new double6(1f, 0f, 0f, 1f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 1f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 1f)
            );
            Assert.AreEqual(expectedP, kalman.Covariance.Value);

            // The inverse covariance is recomputed from the new covariance.
            CloseTo6x6(
                KalmanCore.safe_inverse(kalman.Covariance.Value),
                kalman.InverseCovariance.Value,
                "inverse covariance"
            );
        }

        [Test]
        public void PredictMatchesCoreAndAddsProcessNoise()
        {
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(1f, 1f, 1f), 2f, 1f);
            var F = KalmanCore.build_F(0.5f);
            var Q = make_diag(0.5f, 0.5f, 0.5f, 0.1f, 0.1f, 0.1f);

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
            var (state, P) = KalmanCore.init(new double3(0f, 0f, 0f), new double3(1f, 0f, 0f), 1f, 1f);
            var kalman = new KalmanState6D(state, P);
            kalman.Predict(KalmanCore.build_F(1f), default);

            Assert.IsTrue(kalman.Observe(new double3(1.1f, 0f, 0f), KalmanCore.build_R(new double3(sqrt(2f)))));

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
            var kalman = new KalmanState6D(default, new(double6x6.identity));

            Assert.IsTrue(kalman.Observe(default, make_diag(1f, 1f, 1f)));

            Assert.AreEqual(make_diag(0.5f, 0.5f, 0.5f, 1f, 1f, 1f), kalman.Covariance.Value);
        }

        [Test]
        public void ObserveMatchesCoreUpdate()
        {
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var R = make_diag(1f, 4f, 9f);

            var (coreState, coreP) = KalmanCore.update(state, P, new double3(1.1f, 2.2f, 3.3f), R);

            var kalman = new KalmanState6D(state, P);
            Assert.IsTrue(kalman.Observe(new double3(1.1f, 2.2f, 3.3f), R));

            Assert.AreEqual(coreState, kalman.State);
            Assert.AreEqual(coreP.Value, kalman.Covariance.Value);
        }

        [Test]
        public void ObserveRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(default, new(double6x6.identity));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.Observe(new double3(float.NaN, 0f, 0f), make_diag(1f, 1f, 1f)));
            Assert.IsFalse(kalman.Observe(default, new double3x3(
                new double3(float.PositiveInfinity, 0f, 0f),
                new double3(0f, 1f, 0f),
                new double3(0f, 0f, 1f)
            )));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance.Value, kalman.Covariance.Value);
        }

        [Test]
        public void ObserveFailsWhenInnovationCovarianceIsSingular()
        {
            // Position variance is zero and R is zero, so S = H·P·Hᵀ + R = 0
            // cannot be inverted: the update produces NaN, SetState rejects
            // it, and the previous state is kept.
            var kalman = new KalmanState6D(default, new(make_diag(0f, 0f, 0f, 1f, 1f, 1f)));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.Observe(new double3(1f, 1f, 1f), default));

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
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(double6x6.identity));
            var H = new double1x6(0f, 0f, 0f, 1f, 0f, 0f);

            Assert.IsTrue(kalman.Observe(2f, H, 1f));

            Assert.AreEqual(new double6x1(0f, 0f, 0f, 1.5f, 0f, 0f), kalman.State);
            Assert.AreEqual(make_diag(1f, 1f, 1f, 0.5f, 1f, 1f), kalman.Covariance.Value);
        }

        [Test]
        public void ScalarObserveRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(double6x6.identity));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;
            var H = new double1x6(0f, 0f, 0f, 1f, 0f, 0f);

            Assert.IsFalse(kalman.Observe(float.NaN, H, 1f));
            Assert.IsFalse(kalman.Observe(2f, new double1x6(0f, 0f, 0f, float.NaN, 0f, 0f), 1f));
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
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var a = new KalmanState6D(state, P);
            var savedState = a.State;
            var savedCovariance = a.Covariance;

            a.Intersect(new KalmanState6D(state, P));

            CloseTo6x1(savedState, a.State, "state");
            CloseTo6x6(savedCovariance.Value, a.Covariance.Value, "covariance");
        }

        [Test]
        public void IntersectAdoptsOtherWhenSelfHasNoInformation()
        {
            // Self is empty (zero information matrix): the merge adopts the
            // other filter wholesale.
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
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
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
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

            Assert.AreEqual(default(double6x1), a.State);
            Assert.AreEqual(default(double6x6), a.Covariance.Value);
            Assert.AreEqual(default(double6x1), b.State);
            Assert.AreEqual(default(double6x6), b.Covariance.Value);
        }

        // MahalanobisDistance measures a candidate point's separation from the
        // mean, normalized by the estimate's own uncertainty.

        [Test]
        public void MahalanobisDistanceDiagonalAnalyticSolution()
        {
            // P = diag(4, 1, 4, 9, 1, 9) -> J ≈ diag(1/4, 1, 1/4, 1/9, 1, 1/9).
            // point − state = (2, 1, 2, 3, 1, 3):
            //   d² = 4/4 + 1/1 + 4/4 + 9/9 + 1/1 + 9/9 = 6
            var kalman = new KalmanState6D(default, new(make_diag(4f, 1f, 4f, 9f, 1f, 9f)));

            CloseTo(sqrt(6f), kalman.MahalanobisDistance(new double6x1(2f, 1f, 2f, 3f, 1f, 3f)), "mahalanobis distance");
        }

        [Test]
        public void MahalanobisDistanceOfMeanIsZero()
        {
            // The mean is zero from itself, whatever the covariance.
            var state = new double6x1(1f, 2f, 3f, 4f, 5f, 6f);
            var kalman = new KalmanState6D(state, new(make_diag(4f, 1f, 4f, 9f, 1f, 9f)));

            Assert.AreEqual(0f, kalman.MahalanobisDistance(kalman.State));
        }

        [Test]
        public void MahalanobisDistanceMatchesCore()
        {
            // The wrapper must be exactly the core function applied to the
            // state's mean and information matrix.
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var kalman = new KalmanState6D(state, P);
            var point = new double6x1(2f, 2.5f, 3f, 4f, 5f, 6.5f);

            var core = KalmanCore.mahalanobis_distance(state, point, kalman.InverseCovariance);

            Assert.AreEqual(core, kalman.MahalanobisDistance(point));
        }

        [Test]
        public void PositionMahalanobisDistanceDiagonalAnalyticSolution()
        {
            // The overload splices the candidate position with the estimated
            // velocity, so only the position difference (2, 1, 2) contributes:
            //   d² = 4/4 + 1/1 + 4/4 = 3
            var kalman = new KalmanState6D(new double6x1(1f, 2f, 3f, 4f, 5f, 6f), new(make_diag(4f, 1f, 4f, 9f, 1f, 9f)));

            CloseTo(sqrt(3f), kalman.MahalanobisDistance(new double3(3f, 3f, 5f)), "position mahalanobis distance");
        }

        [Test]
        public void PositionMahalanobisDistanceMatchesStateOverload()
        {
            // Must equal the 6D overload called with the position spliced
            // into the estimated velocity.
            var (state, P) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var kalman = new KalmanState6D(state, P);
            var position = new double3(2f, 2.5f, 3f);
            var full = from_cols(new double6(position, kalman.EstimatedVelocity));

            Assert.AreEqual(kalman.MahalanobisDistance(full), kalman.MahalanobisDistance(position));
        }

        private static void CloseTo(double expected, double actual, string what)
        {
            Assert.True(
                abs(actual - expected) < 1e-4f,
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static void CloseTo6x1(double6x1 expected, double6x1 actual, string what)
        {
            Assert.True(
                AbsAllLessThan(expected.c0 - actual.c0, 1e-4f),
                $"{what}: expected {expected}, got {actual}"
            );
        }

        private static void CloseTo6x6(double6x6 expected, double6x6 actual, string what)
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

        private static bool AbsAllLessThan(double6 vector, float value)
        {
            var absolute = abs(vector);

            return all(absolute.xyz < value)
                && all(absolute.wuv < value);
        }
    }
}
