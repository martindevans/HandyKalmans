using HandyKalman6D.Mathematics.Matrices;

namespace HandyKalman6D.Mathematics.Kalman
{
    public struct InformationMatrix
    {
        public float6x6 Value;

        public InformationMatrix(float6x6 value)
        {
            Value = value;
        }
    }
}
