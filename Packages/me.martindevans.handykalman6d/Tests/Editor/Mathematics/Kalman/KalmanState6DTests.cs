using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;
using Unity.Mathematics;
using static HandyKalman6D.Mathematics.Mathematics;
using static Unity.Mathematics.math;
using static Tests.Editor.Mathematics.MatrixTestHelpers;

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

            CloseToMatrix(
                (double6x6)make_diag(0.25f, 0.25f, 0.25f, 1f, 1f, 1f),
                kalman.InverseCovariance.Value,
                "inverse covariance"
            );
        }

        [Test]
        public void InformationContentIsTraceOfInverseCovariance()
        {
            // P = 4·I on every axis -> J = 0.25·I, so trace(J) = 6·0.25 = 1.5.
            var kalman = new KalmanState6D(default, new((doubleSymmetric6x6)make_diag(4f, 4f, 4f, 4f, 4f, 4f)));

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
            var kalman = new KalmanState6D(default, new((doubleSymmetric6x6)make_diag(-1f, -1f, -1f, -1f, -1f, -1f)));

            Assert.IsFalse(kalman.HasInformation);
            Assert.AreEqual(0f, kalman.InformationContent);
        }

        [Test]
        public void HasInformationTrueForSingularCovariance()
        {
            // A singular (PSD, not PD) covariance with positive trace still
            // carries information: the Cholesky pivot floor makes the inverted
            // matrix positive-definite, so its trace stays strictly positive
            // and HasInformation must agree with the InverseCovariance path.
            var kalman = new KalmanState6D(default, new((doubleSymmetric6x6)make_diag(1f, 0f, 0f, 1f, 0f, 0f)));

            Assert.IsTrue(kalman.HasInformation);
            Assert.Greater(kalman.InformationContent, 0f);
        }

        // Predict advances the state through F and adds process noise Q.

        [Test]
        public void PredictPropagatesConstantVelocity()
        {
            // P = I, one second ahead with no process noise: position gains
            // v·dt, and P' = F·Fᵀ couples position to velocity (cross term 1).
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(doubleSymmetric6x6.identity));
            var F = KalmanCore.build_F(1f);

            kalman.Predict((double6x6)F, default);

            Assert.AreEqual(new double6x1(1f, 0f, 0f, 1f, 0f, 0f), kalman.State);
            Assert.AreEqual(new double3(1f, 0f, 0f), kalman.EstimatedPosition);
            Assert.AreEqual(new double3(1f, 0f, 0f), kalman.EstimatedVelocity);

            var expectedP = from_rows(
                new double6(2f, 0f, 0f, 1f, 0f, 0f),
                new double6(0f, 2f, 0f, 0f, 1f, 0f),
                new double6(0f, 0f, 2f, 0f, 0f, 1f),
                new double6(1f, 0f, 0f, 1f, 0f, 0f),
                new double6(0f, 1f, 0f, 0f, 1f, 0f),
                new double6(0f, 0f, 1f, 0f, 0f, 1f)
            );
            Assert.AreEqual(expectedP, (double6x6)kalman.Covariance.Value);

            // The inverse covariance is recomputed from the new covariance.

            var info = KalmanCore.cholesky_inverse(kalman.Covariance.Value);

            CloseToMatrix(
                info,
                kalman.InverseCovariance.Value,
                "inverse covariance"
            );
        }

        [Test]
        public void PredictMatchesCoreAndAddsProcessNoise()
        {
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(1f, 1f, 1f), 2f, 1f);
            var F = KalmanCore.build_F(0.5f);
            var Q = make_diag(0.5f, 0.5f, 0.5f, 0.1f, 0.1f, 0.1f);

            var (coreState, coreP) = KalmanCore.predict(state, P, (double6x6)F, Q);

            var kalman = new KalmanState6D(state, P);
            kalman.Predict((double6x6)F, Q);

            Assert.AreEqual(coreState, kalman.State);
            Assert.AreEqual(coreP, kalman.Covariance);
        }

        [Test]
        public void PredictSpecialMatrixFMatchesFullMatrixOverload()
        {
            // The special-matrix Predict overload must advance the state
            // exactly like the full-matrix overload: same inputs, same result.
            var rng = new System.Random(12345);
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var F = KalmanCore.build_F(0.5f);
            var Q = RandomSymmetric6x6(rng);

            var special = new KalmanState6D(state, P);
            special.Predict(F, Q);

            var full = new KalmanState6D(state, P);
            full.Predict((double6x6)F, Q);

            CloseToVec(special.State, full.State, "state");
            CloseToMatrix(
                (double6x6)special.Covariance.Value,
                (double6x6)full.Covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void PredictSpecialMatrixFQMatchesFullMatrixOverload()
        {
            // The special-matrix Predict overload must advance the state
            // exactly like the full-matrix overload: same inputs, same result.
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var F = KalmanCore.build_F(0.5f);
            var Q = KalmanCore.build_Q(new double3(1f, 2f, 3f), 0.5f);

            var special = new KalmanState6D(state, P);
            special.Predict(F, Q);

            var full = new KalmanState6D(state, P);
            full.Predict((double6x6)F, (doubleSymmetric6x6)Q);

            CloseToVec(special.State, full.State, "state");
            CloseToMatrix(
                (double6x6)special.Covariance.Value,
                (double6x6)full.Covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void PredictSpecialMatrixFControlMatchesFullMatrixOverload()
        {
            // The special-matrix Predict overload must advance the state
            // exactly like the full-matrix overload: same inputs, same result.
            var rng = new System.Random(12345);
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var F = KalmanCore.build_F(0.5f);
            var Q = RandomSymmetric6x6(rng);
            var bu = double6x1.from_cols(RandomCol6(rng));

            var special = new KalmanState6D(state, P);
            special.Predict(F, Q, bu);

            var full = new KalmanState6D(state, P);
            full.Predict((double6x6)F, Q, bu);

            CloseToVec(special.State, full.State, "state");
            CloseToMatrix(
                (double6x6)special.Covariance.Value,
                (double6x6)full.Covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void PredictSpecialMatrixFQControlMatchesFullMatrixOverload()
        {
            // The special-matrix Predict overload must advance the state
            // exactly like the full-matrix overload: same inputs, same result.
            var rng = new System.Random(12345);
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var F = KalmanCore.build_F(0.5f);
            var Q = KalmanCore.build_Q(new double3(1f, 2f, 3f), 0.5f);
            var bu = double6x1.from_cols(RandomCol6(rng));

            var special = new KalmanState6D(state, P);
            special.Predict(F, Q, bu);

            var full = new KalmanState6D(state, P);
            full.Predict((double6x6)F, (doubleSymmetric6x6)Q, bu);

            CloseToVec(special.State, full.State, "state");
            CloseToMatrix(
                (double6x6)special.Covariance.Value,
                (double6x6)full.Covariance.Value,
                "covariance"
            );
        }

        // PredictAttached advances the mean by oracle-provided deltas while the
        // covariance propagates on the linear constant-velocity model.

        [Test]
        public void PredictAttachedFollowsOracleDeltasAndPropagatesCovariance()
        {
            // The mean follows the exact oracle deltas (position += delta_pos,
            // velocity += delta_vel). With P = I, dt = 1 and integrated white
            // noise Q (q = 1 on every axis), the covariance becomes F·Fᵀ + Q.
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(doubleSymmetric6x6.identity));
            var Q = KalmanCore.build_Q(new double3(1f, 1f, 1f), 1f);

            Assert.IsTrue(kalman.PredictAttached(1f, new double3(1f, 2f, 3f), new double3(0.5f, 0f, 0f), Q));

            Assert.AreEqual(new double6x1(1f, 2f, 3f, 1.5f, 0f, 0f), kalman.State);
            Assert.AreEqual(new double3(1f, 2f, 3f), kalman.EstimatedPosition);
            Assert.AreEqual(new double3(1.5f, 0f, 0f), kalman.EstimatedVelocity);

            var expectedP = from_rows(
                new double6(2.25f, 0f, 0f, 1.5f, 0f, 0f),
                new double6(0f, 2.25f, 0f, 0f, 1.5f, 0f),
                new double6(0f, 0f, 2.25f, 0f, 0f, 1.5f),
                new double6(1.5f, 0f, 0f, 2f, 0f, 0f),
                new double6(0f, 1.5f, 0f, 0f, 2f, 0f),
                new double6(0f, 0f, 1.5f, 0f, 0f, 2f)
            );
            Assert.AreEqual(expectedP, (double6x6)kalman.Covariance.Value);
        }

        [Test]
        public void PredictAttachedMatchesCore()
        {
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var Q = KalmanCore.build_Q(new double3(1f, 2f, 3f), 0.5f);
            var delta_pos = new double3(0.3f, -0.7f, 1.1f);
            var delta_vel = new double3(0.2f, 0.4f, -0.1f);

            var (coreState, coreP) = KalmanCore.predict_attached(state, P, delta_pos, delta_vel, 0.5f, Q);

            var kalman = new KalmanState6D(state, P);
            Assert.IsTrue(kalman.PredictAttached(0.5f, delta_pos, delta_vel, Q));

            Assert.AreEqual(coreState, kalman.State);
            Assert.AreEqual(coreP.Value, kalman.Covariance.Value);
        }

        [Test]
        public void PredictAttachedSpecialMatrixQMatchesFullMatrixOverload()
        {
            // The special-matrix PredictAttached overload must advance the
            // state exactly like the full-matrix overload: same inputs, same
            // result.
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var Q = KalmanCore.build_Q(new double3(1f, 2f, 3f), 0.5f);
            var delta_pos = new double3(0.3f, -0.7f, 1.1f);
            var delta_vel = new double3(0.2f, 0.4f, -0.1f);

            var special = new KalmanState6D(state, P);
            special.PredictAttached(0.5f, delta_pos, delta_vel, Q);

            var full = new KalmanState6D(state, P);
            full.PredictAttached(0.5f, delta_pos, delta_vel, (doubleSymmetric6x6)Q);

            CloseToVec(special.State, full.State, "state");
            CloseToMatrix(
                (double6x6)special.Covariance.Value,
                (double6x6)full.Covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void PredictAttachedRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(doubleSymmetric6x6.identity));
            var Q = KalmanCore.build_Q(new double3(1f, 1f, 1f), 1f);
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.PredictAttached(1f, new double3(float.NaN, 0f, 0f), new double3(0f, 0f, 0f), Q));
            Assert.IsFalse(kalman.PredictAttached(1f, new double3(0f, 0f, 0f), new double3(0f, float.PositiveInfinity, 0f), Q));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance.Value, kalman.Covariance.Value);
        }

        [Test]
        public void PredictAttachedFullMatrixQRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(doubleSymmetric6x6.identity));
            var Q = make_diag(0.5f, 0.5f, 0.5f, 0.1f, 0.1f, 0.1f);
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.PredictAttached(1f, new double3(float.NaN, 0f, 0f), new double3(0f, 0f, 0f), Q));
            Assert.IsFalse(kalman.PredictAttached(1f, new double3(0f, 0f, 0f), new double3(0f, float.PositiveInfinity, 0f), Q));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance.Value, kalman.Covariance.Value);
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
            var (state, P, _) = KalmanCore.init(new double3(0f, 0f, 0f), new double3(1f, 0f, 0f), 1f, 1f);
            var kalman = new KalmanState6D(state, P);
            kalman.Predict((double6x6)KalmanCore.build_F(1f), default);

            Assert.IsTrue(kalman.Observe(
                new double3(1.1f, 0f, 0f),
                KalmanCore.build_R(new double3(sqrt(2f))),
                dt: 1
            ));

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
            var kalman = new KalmanState6D(default, new(doubleSymmetric6x6.identity));

            Assert.IsTrue(kalman.Observe(default, make_diag(1f, 1f, 1f), dt: 1));

            Assert.AreEqual((double6x6)make_diag(0.5f, 0.5f, 0.5f, 1f, 1f, 1f), (double6x6)kalman.Covariance.Value);
        }

        [Test]
        public void ObserveMatchesCoreUpdate()
        {
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var R = make_diag(1f, 4f, 9f);

            var (coreState, coreP) = KalmanCore.update(state, P, new double3(1.1f, 2.2f, 3.3f), R, dt: 1);

            var kalman = new KalmanState6D(state, P);
            Assert.IsTrue(kalman.Observe(new double3(1.1f, 2.2f, 3.3f), R, dt: 1));

            Assert.AreEqual(coreState, kalman.State);
            Assert.AreEqual(coreP.Value, kalman.Covariance.Value);
        }

        [Test]
        public void ObserveRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(default, new(doubleSymmetric6x6.identity));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.Observe(new double3(float.NaN, 0f, 0f), make_diag(1f, 1f, 1f), dt: 1));
            Assert.IsFalse(kalman.Observe(default, make_diag(float.PositiveInfinity, 1, 1), dt: 1));

            Assert.AreEqual(savedState, kalman.State);
            Assert.AreEqual(savedCovariance.Value, kalman.Covariance.Value);
        }

        [Test]
        public void ObserveFailsWhenInnovationCovarianceIsSingular()
        {
            // Position variance is zero and R is zero, so S = H·P·Hᵀ + R = 0
            // cannot be inverted: the update produces NaN, SetState rejects
            // it, and the previous state is kept.
            var kalman = new KalmanState6D(default, new((doubleSymmetric6x6)make_diag(0f, 0f, 0f, 1f, 1f, 1f)));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;

            Assert.IsFalse(kalman.Observe(new double3(1f, 1f, 1f), default, dt: 1));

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
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(doubleSymmetric6x6.identity));
            var H = new double1x6(0f, 0f, 0f, 1f, 0f, 0f);

            Assert.IsTrue(kalman.Observe(2f, H, 1f, dt: 1));

            Assert.AreEqual(new double6x1(0f, 0f, 0f, 1.5f, 0f, 0f), kalman.State);
            Assert.AreEqual((double6x6)make_diag(1f, 1f, 1f, 0.5f, 1f, 1f), (double6x6)kalman.Covariance.Value);
        }

        [Test]
        public void ScalarObserveRejectsNonFiniteInputs()
        {
            var kalman = new KalmanState6D(new double6x1(0f, 0f, 0f, 1f, 0f, 0f), new(doubleSymmetric6x6.identity));
            var savedState = kalman.State;
            var savedCovariance = kalman.Covariance;
            var H = new double1x6(0f, 0f, 0f, 1f, 0f, 0f);

            Assert.IsFalse(kalman.Observe(float.NaN, H, 1f, dt:1));
            Assert.IsFalse(kalman.Observe(2f, new double1x6(0f, 0f, 0f, float.NaN, 0f, 0f), 1f, dt: 1));
            Assert.IsFalse(kalman.Observe(2f, H, float.PositiveInfinity, dt: 1));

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
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
            var a = new KalmanState6D(state, P);
            var savedState = a.State;
            var savedCovariance = a.Covariance;

            a.Intersect(new KalmanState6D(state, P));

            CloseToVec(
                savedState,
                a.State,
                "state"
            );
            CloseToMatrix(
                (double6x6)savedCovariance.Value,
                (double6x6)a.Covariance.Value,
                "covariance"
            );
        }

        [Test]
        public void IntersectAdoptsOtherWhenSelfHasNoInformation()
        {
            // Self is empty (zero information matrix): the merge adopts the
            // other filter wholesale.
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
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
            var (state, P, _) = KalmanCore.init(new double3(1f, 2f, 3f), new double3(4f, 5f, 6f), 2f, 1f);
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
            Assert.AreEqual(default(double6x6), (double6x6)a.Covariance.Value);
            Assert.AreEqual(default(double6x1), b.State);
            Assert.AreEqual(default(double6x6), (double6x6)b.Covariance.Value);
        }

        private static void CloseTo(double expected, double actual, string what)
        {
            Assert.True(
                abs(actual - expected) < 1e-4f,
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
