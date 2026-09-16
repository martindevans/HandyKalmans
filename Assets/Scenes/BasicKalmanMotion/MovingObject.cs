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

        private void Update()
        {
            _angle += _radialSpeed * Time.deltaTime;

            // Set position
            var x = Mathf.Cos(_angle) * _radius;
            var z = Mathf.Sin(_angle) * _radius;
            var y = Altitude();
            var position = new Vector3(x, y, z);
            transform.position = position;

            // Update velocity
            if (_previousPosition.HasValue)
            {
                var dt = Time.deltaTime;
                if (dt > 0.0001f)
                    _velocity = (position - _previousPosition.Value) / dt;
            }
            _previousPosition = position;
        }

        private float Altitude()
        {
            var t = Time.time * _verticalFrequency * 2f * Mathf.PI;
            return Mathf.Sin(t) * _verticalDistance * 0.7f
                 + Mathf.Sin(t * 3f + Mathf.PI / 2f) * _verticalDistance * 0.3f;
        }
    }
}
