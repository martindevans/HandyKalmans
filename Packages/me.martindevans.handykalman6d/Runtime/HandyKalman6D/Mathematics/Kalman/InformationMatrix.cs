using HandyKalman6D.Mathematics.Matrices;

namespace HandyKalman6D.Mathematics.Kalman
{
    public struct InformationMatrix
    {
        public doubleSymmetric6x6 Value;

        public InformationMatrix(doubleSymmetric6x6 value)
        {
            Value = value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
