using System;
using HandyKalman6D.Mathematics.Kalman;
using HandyKalman6D.Mathematics.Matrices;
using HandyKalman6D.Mathematics.Vectors;
using NUnit.Framework;

using static HandyKalman6D.Mathematics.Mathematics;
using static HandyKalman6D.Mathematics.Kalman.KalmanCore;
using static Tests.Editor.Mathematics.MatrixTestHelpers;
// ReSharper disable ObjectCreationAsStatement

namespace Tests.Editor.Mathematics.Kalman
{
    public class SigmaPointsTests
    {
        [Test]
        public void SigmaPoints_Properties_Identity()
        {
            var x = new double6x1(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(1, 0.0, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 1, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 1, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 1, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 1, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 0.0, 1)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_TextbookKappa()
        {
            var x = new double6x1(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(1, 0.0, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 1, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 1, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 1, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 1, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 0.0, 1)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = -3;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_DiagonalNonzeroMean()
        {
            var x = new double6x1(-1, -0.5, 0.0, 0.5, 1, 1.5);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(1, 0.0, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 2, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 3, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 4, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 5, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 0.0, 6)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10), $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0), $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_AlphaOneLambdaZero()
        {
            var x = new double6x1(-1, -0.59999999999999998, -0.19999999999999996, 0.20000000000000018, 0.60000000000000009, 1);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(1, 0.0, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 1, 0.0, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 1, 0.0, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 1, 0.0, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 1, 0.0),
                    new double6(0.0, 0.0, 0.0, 0.0, 0.0, 1)
                ));
            const double alpha = 1;
            const double beta = 0.0;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_AlphaHalf()
        {
            var x = new double6x1(2.0763211363020959, 0.012341682478043486, 1.3370536921375322, -1.3404767384490441, 0.40444655022435083, 2.2932531192465619);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(4.223958308303037, -3.1056955701575046, -0.27777925065632575, -1.8233202707710419, 0.95115731353268829, -0.6063380863565615),
                    new double6(-3.1056955701575046, 5.3482838696997153, 3.1511560665596572, 6.176725093452224, 0.074791686688970474, 1.0212025216893084),
                    new double6(-0.27777925065632575, 3.1511560665596572, 7.8323905869621013, 3.4311474496668861, 4.0233858730968031, -0.047147360419575859),
                    new double6(-1.8233202707710419, 6.176725093452224, 3.4311474496668861, 9.7914209752540309, -0.10919783798742419, 0.82436954440701316),
                    new double6(0.95115731353268829, 0.074791686688970474, 4.0233858730968031, -0.10919783798742419, 6.2229072044883429, 2.9329785025217201),
                    new double6(-0.6063380863565615, 1.0212025216893084, -0.047147360419575859, 0.82436954440701316, 2.9329785025217201, 3.9681864000312603)
                ));
            const double alpha = 0.5;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_BetaZero()
        {
            var x = new double6x1(-0.18690775732057063, 0.32658385458994255, 0.79251661535388418, -0.70303264610556948, 0.27360457294789275, -1.6117491947092144);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(15.543032073615198, -4.1562441474295326, 4.9276269603497953, -3.0186669033484619, -1.245464911144893, 5.9360531857377907),
                    new double6(-4.1562441474295326, 6.9214695291758499, 0.5767520828531093, 3.3372190564747202, -3.1945087187329171, -2.6380047344848543),
                    new double6(4.9276269603497953, 0.5767520828531093, 3.8949114611245217, -1.0759949103673565, -0.86313738313766863, 0.10796571374715684),
                    new double6(-3.0186669033484619, 3.3372190564747202, -1.0759949103673565, 5.5673638174821098, -1.3945875622549349, -3.1093567521004424),
                    new double6(-1.245464911144893, -3.1945087187329171, -0.86313738313766863, -1.3945875622549349, 6.4019143834066528, -0.68325747205271026),
                    new double6(5.9360531857377907, -2.6380047344848543, 0.10796571374715684, -3.1093567521004424, -0.68325747205271026, 5.5158610754111663)
                ));
            const double alpha = 0.001;
            const double beta = 0.0;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_RandomWell()
        {
            var x = new double6x1(-0.88141440908401902, 0.29104879600909944, -0.03493427971438029, -1.4276751267153691, 0.59792436017100159, -0.33324585797525547);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(1.9814761798832412, -1.679338640707057, 0.86099058098899417, -0.86996855983824373, 0.92850642588495569, -0.91419998651707302),
                    new double6(-1.679338640707057, 2.5053357917207961, -0.15311438376924769, -0.25207954844066283, -1.1066334831635449, -0.26384048499719454),
                    new double6(0.86099058098899417, -0.15311438376924769, 1.3436671927558164, 0.30184761015888395, 0.2664245121329144, -1.8346988070199661),
                    new double6(-0.86996855983824373, -0.25207954844066283, 0.30184761015888395, 5.3193191808931282, -0.1043220274842456, -1.4485837177805476),
                    new double6(0.92850642588495569, -1.1066334831635449, 0.2664245121329144, -0.1043220274842456, 4.9693788464564799, -2.3089216427138726),
                    new double6(-0.91419998651707302, -0.26384048499719454, -1.8346988070199661, -1.4485837177805476, -2.3089216427138726, 5.8816258129546393)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_RandomCond1e4()
        {
            var x = new double6x1(0.19100207093254631, 0.19544693811113736, -0.22071348985573233, 0.020870561392664039, -0.17288808475041081, -1.474401997288038);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(2328.8419310705167, 1350.2900864820199, -1943.7277389905166, 145.96036928224828, 1956.3055867979774, -2317.2266892938032),
                    new double6(1350.2900864820199, 1232.2551396226957, -533.41811326334425, 118.43549504866385, 851.78764873947728, -702.81616843924667),
                    new double6(-1943.7277389905166, -533.41811326334425, 2600.310060400062, -6.2263490758748148, -2108.641965590773, 3040.5188320632469),
                    new double6(145.96036928224828, 118.43549504866385, -6.2263490758748148, 211.09905898943737, 154.83685122084546, 32.182207847567895),
                    new double6(1956.3055867979774, 851.78764873947728, -2108.641965590773, 154.83685122084546, 1927.3908643954089, -2466.4177697577779),
                    new double6(-2317.2266892938032, -702.81616843924667, 3040.5188320632469, 32.182207847567895, -2466.4177697577779, 3583.3050716341086)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_RandomCond1e6()
        {
            var x = new double6x1(-1.5825568596763955, -0.0070239562601853408, -0.72759685897854143, 0.8826368698272935, -0.61335039563512828, 0.2307234239844152);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(110309.48530915813, -129892.38083307269, 22782.853724092878, -117438.22245906695, -102251.97310567937, 163036.33178469056),
                    new double6(-129892.38083307269, 281765.44540545822, 13942.538332117692, 237814.10319861141, 167419.98943630396, -301132.03584922687),
                    new double6(22782.853724092878, 13942.538332117692, 18129.422102959688, 8224.2723810553507, -5205.4707492037851, -1719.1337019044599),
                    new double6(-117438.22245906695, 237814.10319861141, 8224.2723810553507, 204839.8560760878, 148333.78005599641, -260993.77258103981),
                    new double6(-102251.97310567937, 167419.98943630396, -5205.4707492037851, 148333.78005599641, 115378.59575556702, -194326.45408342406),
                    new double6(163036.33178469056, -301132.03584922687, -1719.1337019044599, -260993.77258103981, -194326.45408342406, 336922.0390793992)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-9);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        [Test]
        public void SigmaPoints_Properties_RandomCond1e8()
        {
            var x = new double6x1(-0.62904889120740315, -0.067577550226518193, 0.10826520474432161, -1.2867260427062999, 0.59948276218598562, -1.1015386006147663);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(12368223.383523267, 21171874.743969016, 3354702.1248988048, 2442571.4415912419, -21049290.132820852, -12987153.301870082),
                    new double6(21171874.743969016, 36517372.871613167, 6083474.1957972124, 4185792.9732176457, -35646542.588576205, -21775375.849363729),
                    new double6(3354702.1248988048, 6083474.1957972124, 1422804.9777497682, 710424.35181742685, -5056862.8031013664, -2715801.2858241051),
                    new double6(2442571.4415912419, 4185792.9732176457, 710424.35181742685, 503007.0027309985, -4066701.6419423623, -2440443.9913311996),
                    new double6(-21049290.132820852, -35646542.588576205, -5056862.8031013664, -4066701.6419423623, 36707925.667340532, 23219603.446446024),
                    new double6(-12987153.301870082, -21775375.849363729, -2715801.2858241051, -2440443.9913311996, 23219603.446446024, 15057273.966909373)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var output = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref output, alpha, beta, kappa));

            const int n = 6;
            const double lambda = alpha * alpha * (n + kappa) - n;
            const double w = 1.0 / (2.0 * (n + lambda));

            // ---- 1. Weight structure ------------------------------------
            Assert.That(output.MeanWeights[0],
                Is.EqualTo(lambda / (n + lambda)).Within(1e-15));
            Assert.That(output.CovarianceWeights[0],
                Is.EqualTo(lambda / (n + lambda) + 1.0 - alpha * alpha + beta)
                    .Within(1e-15));
            for (var i = 1; i < 13; i++)
            {
                Assert.That(output.MeanWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wm[{i}]");
                Assert.That(output.CovarianceWeights[i],
                    Is.EqualTo(w).Within(1e-15), $"Wc[{i}]");
            }

            // ---- 2. Point 0 is the mean ---------------------------------
            CloseToVec(output.Points[0], x, 1e-12);

            // ---- 3. Symmetric point pairs -------------------------------
            for (var i = 0; i < n; i++)
            {
                var a = output.Points[2 * i + 1] - x;
                var b = output.Points[2 * i + 2] - x;
                CloseToVec(a, -b, 1e-12);
            }

            // ---- 4. Weighted mean recovers x ----------------------------
            CloseToVec(output.GetWeightedMean(), x, 1e-9);

            // ---- 5. Weighted covariance recovers P ----------------------
            CloseToMatrix(output.GetWeightedCovariance(output.GetWeightedMean()), P.Value, 1e-4);

            // ---- 6. Extracted factor is a valid Cholesky factor ---------
            //         of (n+lambda)*P: lower-triangular, positive diagonal.
            for (var i = 0; i < n; i++)
            {
                var off = output.Points[2 * i + 1] - x;
                var v = new[] { off.c0.x, off.c0.y, off.c0.z, off.c0.w, off.c0.u, off.c0.v };
                for (var k = 0; k < i; k++)
                    Assert.That(v[k], Is.EqualTo(0.0).Within(1e-10),
                        $"column {i}: component {k} should be zero (lower-triangular)");
                Assert.That(v[i], Is.GreaterThan(0.0),
                    $"column {i}: diagonal entry should be positive");
            }
        }

        // ==============================================================
        // Metamorphic tests: relations between outputs for related inputs.
        // ==============================================================

        [Test]
        public void SigmaPoints_TranslationEquivariance()
        {
            // make_sigma_points(x + d, P) == make_sigma_points(x, P) + d
            // (every point shifts by d; weights are unchanged).
            var x = new double6x1(0.40000000000000002, -0.69999999999999996, 0.10000000000000001, 1.3, -0.20000000000000001, 0.59999999999999998);
            var d = new double6x1(0.11, -0.22, 0.33000000000000002, -0.44, 0.55000000000000004, -0.66000000000000003);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(4.9986444327674908, 2.5000897134044062, -1.6151523378023003, 1.5445297749792839, 4.3833289850487871, -1.0745553620137298),
                    new double6(2.5000897134044062, 6.9058765695904283, 0.23854866594385085, 0.75890246383984816, 1.4882043619445298, -1.0477309050006181),
                    new double6(-1.6151523378023003, 0.23854866594385085, 5.1273206203633084, 2.8203803047387859, 2.5617109718702005, 1.1398037508129817),
                    new double6(1.5445297749792839, 0.75890246383984816, 2.8203803047387859, 4.5875491768065375, 5.9193222359507773, 0.6204454244964499),
                    new double6(4.3833289850487871, 1.4882043619445298, 2.5617109718702005, 5.9193222359507773, 14.17749874623064, -3.5374309546273777),
                    new double6(-1.0745553620137298, -1.0477309050006181, 1.1398037508129817, 0.6204454244964499, -3.5374309546273777, 11.636407390729239)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var a = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            var b = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref a, alpha, beta, kappa));
            Assert.IsTrue(make_sigma_points(x + d, P, ref b, alpha, beta, kappa));

            for (var i = 0; i < 13; i++)
            {
                CloseToVec(b.Points[i], a.Points[i] + d, 1e-9);
                Assert.That(b.MeanWeights[i],
                    Is.EqualTo(a.MeanWeights[i]).Within(1e-15));
                Assert.That(b.CovarianceWeights[i],
                    Is.EqualTo(a.CovarianceWeights[i]).Within(1e-15));
            }

            // The weighted mean should shift by exactly d.
            CloseToVec(b.GetWeightedMean(), a.GetWeightedMean() + d, 1e-9);

            // The weighted covariance should be unchanged (translation invariant).
            CloseToMatrix(b.GetWeightedCovariance(b.GetWeightedMean()), a.GetWeightedCovariance(a.GetWeightedMean()), 1e-9);
        }

        [Test]
        public void SigmaPoints_ScaleEquivariance()
        {
            // Cholesky(k^2 * A) == k * Cholesky(A) for k > 0.
            // Therefore make_sigma_points(x, k^2 P) has the same weights and
            // every offset scaled by k; covariance scales by k^2.
            var x = new double6x1(0.40000000000000002, -0.69999999999999996, 0.10000000000000001, 1.3, -0.20000000000000001, 0.59999999999999998);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(4.9986444327674908, 2.5000897134044062, -1.6151523378023003, 1.5445297749792839, 4.3833289850487871, -1.0745553620137298),
                    new double6(2.5000897134044062, 6.9058765695904283, 0.23854866594385085, 0.75890246383984816, 1.4882043619445298, -1.0477309050006181),
                    new double6(-1.6151523378023003, 0.23854866594385085, 5.1273206203633084, 2.8203803047387859, 2.5617109718702005, 1.1398037508129817),
                    new double6(1.5445297749792839, 0.75890246383984816, 2.8203803047387859, 4.5875491768065375, 5.9193222359507773, 0.6204454244964499),
                    new double6(4.3833289850487871, 1.4882043619445298, 2.5617109718702005, 5.9193222359507773, 14.17749874623064, -3.5374309546273777),
                    new double6(-1.0745553620137298, -1.0477309050006181, 1.1398037508129817, 0.6204454244964499, -3.5374309546273777, 11.636407390729239)
                ));
            const double k = 2.5;
            var Pk = new CovarianceMatrix(k * k * P.Value);
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var a = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            var b = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref a, alpha, beta, kappa));
            Assert.IsTrue(make_sigma_points(x, Pk, ref b, alpha, beta, kappa));

            for (var i = 0; i < 13; i++)
            {
                // b's point i is x + k * (a's point i - x)
                CloseToVec(b.Points[i], x + k * (a.Points[i] - x), 1e-9);
                Assert.That(b.MeanWeights[i],
                    Is.EqualTo(a.MeanWeights[i]).Within(1e-15));
                Assert.That(b.CovarianceWeights[i],
                    Is.EqualTo(a.CovarianceWeights[i]).Within(1e-15));
            }

            // Weighted covariance scales by k^2.
            CloseToMatrix(b.GetWeightedCovariance(b.GetWeightedMean()), k * k * a.GetWeightedCovariance(a.GetWeightedMean()), 1e-9);
        }

        [Test]
        public void SigmaPoints_WeightsIndependentOfInputs()
        {
            // The weights depend only on (n, alpha, beta, kappa), not on x or P.
            var x1 = new double6x1(0.0, 0.0, 0.0, 0.0, 0.0, 0.0);
            var P1 = new CovarianceMatrix(
                 from_cols(
                     new double6(1, 0.0, 0.0, 0.0, 0.0, 0.0),
                     new double6(0.0, 1, 0.0, 0.0, 0.0, 0.0),
                     new double6(0.0, 0.0, 1, 0.0, 0.0, 0.0),
                     new double6(0.0, 0.0, 0.0, 1, 0.0, 0.0),
                     new double6(0.0, 0.0, 0.0, 0.0, 1, 0.0),
                     new double6(0.0, 0.0, 0.0, 0.0, 0.0, 1)
                 ));
            var x2 = new double6x1(1, -2, 3, -4, 5, -6);
            var P2 = new CovarianceMatrix(
                 from_cols(
                     new double6(0.01, 0.0, 0.0, 0.0, 0.0, 0.0),
                     new double6(0.0, 0.10000000000000001, 0.0, 0.0, 0.0, 0.0),
                     new double6(0.0, 0.0, 1, 0.0, 0.0, 0.0),
                     new double6(0.0, 0.0, 0.0, 4, 0.0, 0.0),
                     new double6(0.0, 0.0, 0.0, 0.0, 9, 0.0),
                     new double6(0.0, 0.0, 0.0, 0.0, 0.0, 25)
                 ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var a = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            var b = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x1, P1, ref a, alpha, beta, kappa));
            Assert.IsTrue(make_sigma_points(x2, P2, ref b, alpha, beta, kappa));

            for (var i = 0; i < 13; i++)
            {
                Assert.That(a.MeanWeights[i],
                    Is.EqualTo(b.MeanWeights[i]).Within(0.0));
                Assert.That(a.CovarianceWeights[i],
                    Is.EqualTo(b.CovarianceWeights[i]).Within(0.0));
            }
        }

        [Test]
        public void SigmaPoints_Deterministic()
        {
            // Same input -> bit-identical output.
            var x = new double6x1(0.40000000000000002, -0.69999999999999996, 0.10000000000000001, 1.3, -0.20000000000000001, 0.59999999999999998);
            var P = new CovarianceMatrix(
                from_cols(
                    new double6(4.9986444327674908, 2.5000897134044062, -1.6151523378023003, 1.5445297749792839, 4.3833289850487871, -1.0745553620137298),
                    new double6(2.5000897134044062, 6.9058765695904283, 0.23854866594385085, 0.75890246383984816, 1.4882043619445298, -1.0477309050006181),
                    new double6(-1.6151523378023003, 0.23854866594385085, 5.1273206203633084, 2.8203803047387859, 2.5617109718702005, 1.1398037508129817),
                    new double6(1.5445297749792839, 0.75890246383984816, 2.8203803047387859, 4.5875491768065375, 5.9193222359507773, 0.6204454244964499),
                    new double6(4.3833289850487871, 1.4882043619445298, 2.5617109718702005, 5.9193222359507773, 14.17749874623064, -3.5374309546273777),
                    new double6(-1.0745553620137298, -1.0477309050006181, 1.1398037508129817, 0.6204454244964499, -3.5374309546273777, 11.636407390729239)
                ));
            const double alpha = 0.001;
            const double beta = 2;
            const double kappa = 0.0;

            var a = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            var b = new SigmaPointsSet(
                stackalloc double6x1[13],
                stackalloc double[13],
                stackalloc double[13]
            );
            Assert.IsTrue(make_sigma_points(x, P, ref a, alpha, beta, kappa));
            Assert.IsTrue(make_sigma_points(x, P, ref b, alpha, beta, kappa));

            for (var i = 0; i < 13; i++)
            {
                Assert.AreEqual(a.Points[i], b.Points[i]);

                Assert.AreEqual(a.MeanWeights[i], b.MeanWeights[i], 0.0);
                Assert.AreEqual(a.CovarianceWeights[i], b.CovarianceWeights[i], 0.0);
            }

            Assert.AreEqual(a.GetWeightedMean(), b.GetWeightedMean());
            Assert.AreEqual(a.GetWeightedCovariance(a.GetWeightedMean()), b.GetWeightedCovariance(b.GetWeightedMean()));
        }

        [Test]
        public void SigmaPointsSet_Constructor_ThrowsWhenPointsLengthInvalid()
        {
            var meanWeights = new double[13];
            var covarianceWeights = new double[13];

            Assert.Throws<ArgumentException>(() => new SigmaPointsSet(new double6x1[12], meanWeights, covarianceWeights));
            Assert.Throws<ArgumentException>(() => new SigmaPointsSet(new double6x1[14], meanWeights, covarianceWeights));
        }

        [Test]
        public void SigmaPointsSet_Constructor_ThrowsWhenMeanWeightsLengthInvalid()
        {
            var points = new double6x1[13];
            var covarianceWeights = new double[13];

            Assert.Throws<ArgumentException>(() => new SigmaPointsSet(points, new double[12], covarianceWeights));
            Assert.Throws<ArgumentException>(() => new SigmaPointsSet(points, new double[14], covarianceWeights));
        }

        [Test]
        public void SigmaPointsSet_Constructor_ThrowsWhenCovarianceWeightsLengthInvalid()
        {
            var points = new double6x1[13];
            var meanWeights = new double[13];

            Assert.Throws<ArgumentException>(() => new SigmaPointsSet(points, meanWeights, new double[12]));
            Assert.Throws<ArgumentException>(() => new SigmaPointsSet(points, meanWeights, new double[14]));
        }

        [Test]
        public void SigmaPointsSet_Constructor_AcceptsValidLengths()
        {
            var points = new double6x1[13];
            var meanWeights = new double[13];
            var covarianceWeights = new double[13];

            var output = new SigmaPointsSet(points, meanWeights, covarianceWeights);

            Assert.AreEqual(13, output.Points.Length);
            Assert.AreEqual(13, output.MeanWeights.Length);
            Assert.AreEqual(13, output.CovarianceWeights.Length);
        }
    }
}