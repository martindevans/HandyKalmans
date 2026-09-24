using Unity.Mathematics;
using UnityEngine;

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

            // Weighted euclidean distance
            var posDist = math.distance((float3)Target.ActualTarget.position, Target.EstimatedPosition);
            var velDist = math.distance((float3)Target.TrueVelocity, Target.EstimatedVelocity);
            var dist = posDist * _positionWeight + velDist * _velocityWeight;

            _score = (float)dist - _threshold;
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
