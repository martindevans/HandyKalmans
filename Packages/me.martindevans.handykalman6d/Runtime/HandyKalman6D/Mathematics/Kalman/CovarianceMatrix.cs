using HandyKalman6D.Mathematics.Matrices;

namespace HandyKalman6D.Mathematics.Kalman
{
    public struct CovarianceMatrix
    {
        public float6x6 Value;

        public CovarianceMatrix(float6x6 value)
        {
            Value = value;
        }
    }
}
