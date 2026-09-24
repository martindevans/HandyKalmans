using HandyKalman6D.Mathematics.Vectors;
using Unity.Mathematics;
using UnityEngine;
using static HandyKalman6D.Mathematics.Mathematics;

namespace Scenes.BasicKalmanMotion
{
    public class OracleStateController
        : MonoBehaviour
    {
        [SerializeField] public SensorPlatform Target;

        [SerializeField]
        private float _threshold = 3f;

        [Range(0f, 1f)]
        [SerializeField]
        private float _deadband = 0.1f;

        [Range(0f, 1f)]
        [SerializeField]
        private float _positionWeight = 1f;

        [Range(0f, 1f)]
        [SerializeField]
        private float _velocityWeight = 1f;

        [SerializeField]
        private float _score;

        private void Update()
        {
            if (!Target)
                return;

            // Calculate distance of true state from estimate
            var trueState = new double6((float3)Target.ActualTarget.position, Target.TrueVelocity);
            var weights = new double6(_positionWeight, _positionWeight, _positionWeight, _velocityWeight, _velocityWeight, _velocityWeight);
            var dist = Target.State.MahalanobisDistance(from_cols(trueState), weights);

            _score = dist - _threshold;
            var deadband = _threshold * _deadband * 0.5f;

            // Set oracle mode
            if (Target.UseOracle)
            {
                if (_score > deadband)
                    SetOracle(false);
            }
            else
            {
                if (_score < -deadband)
                    SetOracle(true);
            }
        }

        private void SetOracle(bool value)
        {
            Target.UseOracle = value;
        }
    }
}
