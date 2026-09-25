using HandyKalman6D.Mathematics.Matrices;

namespace HandyKalman6D.Mathematics.Kalman
{
    public struct CovarianceMatrix
    {
        public double6x6 Value;

        public CovarianceMatrix(double6x6 value)
        {
            Value = value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
