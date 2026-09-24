using Unity.Mathematics;
using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class MovingObject
        : MonoBehaviour
    {
        [SerializeField]
        private float _radius = 10f;

        [SerializeField]
        private float _radialSpeed = 1f;

        [SerializeField]
        private float _verticalDistance = 2f;

        [SerializeField]
        private float _verticalFrequency = 0.5f;

        private float _angle;

        // Recalculated every frame as the change in position over the frame's time step.
        private Vector3 _velocity;
        private Vector3? _previousPosition;

        public Vector3 Velocity => _velocity;

        // The radial (centripetal) acceleration, as the second partial difference of Position().
        public float3 RadialAcceleration
        {
            get
            {
                var t = Time.time;
                const float h = 0.001f;

                var pos0 = Position(t - h);
                var pos1 = Position(t);
                var pos2 = Position(t + h);

                return (pos2 - pos1 * 2f + pos0) / (h * h);
            }
        }

        // The vertical acceleration, as the second partial difference of Altitude().
        public float3 VerticalAcceleration
        {
            get
            {
                var t = Time.time;
                const float h = 0.001f;

                var vertical = (Altitude(t + h) - Altitude(t) * 2f + Altitude(t - h)) / (h * h);
                return new Vector3(0f, vertical, 0f);
            }
        }

        private void Update()
        {
            var pos = Position(Time.time);
            pos.y = Altitude(Time.time);

            transform.position = pos;

            // Update velocity
            if (_previousPosition.HasValue)
            {
                var dt = Time.deltaTime;
                if (dt > 0.0001f)
                    _velocity = (pos - _previousPosition.Value) / dt;
            }
            _previousPosition = pos;
        }

        private Vector3 Position(float time)
        {
            var angle = (_radialSpeed * time) % math.PI2;

            // Set position
            var x = Mathf.Cos(angle) * _radius;
            var z = Mathf.Sin(angle) * _radius;

            return new float3(x, 0, z);
        }

        private float Altitude(float time)
        {
            var t = time * _verticalFrequency * 2f * Mathf.PI;
            return Mathf.Sin(t) * _verticalDistance * 0.7f
                 + Mathf.Sin(t * 3f + Mathf.PI / 2f) * _verticalDistance * 0.3f;
        }
    }
}
