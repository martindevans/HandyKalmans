using System;
using HandyKalman6D.Mathematics.Matrices;

namespace HandyKalman6D.Mathematics.Kalman
{
    public readonly ref struct SigmaPointsSet
    {
        public readonly Span<double6x1> Points;
        public readonly Span<double> MeanWeights;
        public readonly Span<double> CovarianceWeights;

        public SigmaPointsSet(Span<double6x1> points, Span<double> meanWeights, Span<double> covarianceWeights)
        {
            if (points.Length != 13)
                throw new ArgumentException("Points span must be Length=13");
            if (meanWeights.Length != 13)
                throw new ArgumentException("MeanWeights span must be Length=13");
            if (covarianceWeights.Length != 13)
                throw new ArgumentException("CovarianceWeights span must be Length=13");

            Points = points;
            MeanWeights = meanWeights;
            CovarianceWeights = covarianceWeights;
        }

        public double6x1 GetWeightedMean()
        {
            var result = double6x1.zero;

            for (var i = 0; i < 13; i++)
                result += Points[i] * MeanWeights[i];

            return result;
        }

        public double6x6 GetWeightedCovariance(double6x1 mean)
        {
            var cov = double6x6.zero;

            for (var i = 0; i < 13; i++)
            {
                var diff = Points[i] - mean;
                cov += CovarianceWeights[i] * Mathematics.outer_product(diff.c0, diff.c0);
            }

            return cov;
        }
    }
}
