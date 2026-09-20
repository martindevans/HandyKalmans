using HandyKalman6D.Mathematics.Matrices;
using Mathematics;
using Shapes;
using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class DopplerSensor
        : ImmediateModeShapeDrawer
    {
        [Header("Accuracy")]
        // Standard deviation of the line-of-sight velocity reading, in m/s.
        [SerializeField]
        private float _radialVelocitySigma = 5f;
        [Header("Timing")]
        [SerializeField]
        private float _measurementRate = 5f;

        [Header("Visualisation")]
        // Number of sphere wavefronts shown along the line of sight.
        [SerializeField]
        private int _sphereCount = 8;

        // How far the spheres extend from the sensor along the line of sight (metres).
        [SerializeField]
        private float _maxRange = 20f;

        // Radius of each sphere (metres).
        [SerializeField]
        private float _sphereRadius = 0.5f;

        // Converts the measured range rate (m/s) into sphere travel speed (m/s). Higher
        // makes the spheres slide faster for the same Doppler.
        [SerializeField]
        private float _sphereSpeedScale = 2f;

        // The range rate (m/s) that maps to full blue / full red. Smaller makes the
        // colour change more sensitive to small Dopplers.
        [SerializeField]
        private float _maxRangeRate = 15f;

        private SensorPlatform _platform;
        private float _nextMeasurementTime;

        // Latest radial velocity (m/s: + = receding, - = closing), the direction to the
        // target, and the accumulated sphere travel. All refreshed in LateUpdate so the
        // animation is smooth and per-frame, not tied to the 5 Hz measurement.
        private float _currentRangeRate;
        private Vector3 _currentDirection;
        private float _waveTravel;

        private void Start()
        {
            _platform = GetComponentInParent<SensorPlatform>();
        }

        private void Update()
        {
            if (!_platform || !_platform.ActualTarget)
                return;

            var target = _platform.ActualTarget.GetComponent<MovingObject>();
            if (!target)
                return;

            if (Time.time < _nextMeasurementTime)
                return;
            _nextMeasurementTime = Time.time + 1f / Mathf.Max(_measurementRate, 0.001f);

            var toTarget = _platform.ActualTarget.position - transform.position;
            var trueRange = toTarget.magnitude;
            if (trueRange < 0.001f)
                return;

            var rhat = toTarget / trueRange;

            // A Doppler sensor measures the rate of change of range (the Doppler shift):
            //   rangeRate = d(range)/dt = r̂ · (v_target − v_sensor)
            // With a static sensor (v_sensor = 0) this is r̂ · v_target, the component of
            // the target's velocity along the line of sight. We take v_target straight
            // from the target's own calculated Velocity and project it onto the line of
            // sight, rather than differencing the range ourselves.
            var trueRangeRate = Vector3.Dot(target.Velocity, rhat);

            var observedRangeRate = trueRangeRate + RandomEx.Gaussian(0f, _radialVelocitySigma);

            // ---- Build H for this observation ----
            // A Doppler measurement is a *velocity* projection, so it says nothing about
            // where the target is. The observation matrix therefore has zeros in the
            // position part and the unit line-of-sight vector in the velocity part:
            //   H = [0 0 0 r̂x r̂y r̂z]
            // H · state = r̂ · velocity, i.e. the filter's predicted line-of-sight
            // velocity. That prediction is compared against the measured range rate in the
            // innovation y = z − H·state, and the gain pushes the velocity estimate (and,
            // through the position–velocity cross-covariance, the position) to agree with it.
            //
            // R is a single variance (m/s)², not a matrix: there is only one number being
            // measured. Larger _radialVelocitySigma → the filter trusts this reading less.

            var H = new double1x6(0f, 0f, 0f, rhat.x, rhat.y, rhat.z);
            var R = _radialVelocitySigma * _radialVelocitySigma;

            _platform.Observe(observedRangeRate, H, R);
        }

        private void LateUpdate()
        {
            // Refresh the visualisation every frame (not at the 5 Hz measurement rate) so
            // the spheres glide smoothly. Recompute the line of sight and radial velocity
            // straight from the target's current velocity.
            if (!_platform || !_platform.ActualTarget)
                return;

            var target = _platform.ActualTarget.GetComponent<MovingObject>();
            if (!target)
                return;

            var toTarget = _platform.ActualTarget.position - transform.position;
            var range = toTarget.magnitude;
            if (range < 0.001f)
                return;

            var rhat = toTarget / range;
            _currentDirection = rhat;
            _currentRangeRate = Vector3.Dot(target.Velocity, rhat);

            // Advance the sphere wavefronts. A positive range rate (receding) moves them out
            // toward the target; a negative one (closing) moves them back toward the
            // sensor. The magnitude is the Doppler, scaled for a comfortable on-screen speed.
            _waveTravel += _sphereSpeedScale * _currentRangeRate * Time.deltaTime;
        }

        public override void DrawShapes(Camera cam)
        {
            if (!_platform || !_platform.ActualTarget)
                return;

            var direction = _currentDirection;
            if (direction.sqrMagnitude < 0.001f)
                return;

            // Colour: blue = closing (range rate < 0), red = receding (range rate > 0),
            // split at zero so a stationary range reads as a neutral mid blend.
            var t = Mathf.Clamp01(0.5f + _currentRangeRate / (2f * Mathf.Max(_maxRangeRate, 0.001f)));
            var baseColor = Color.Lerp(Color.cornflowerBlue, Color.orangeRed, t);

            var spacing = _maxRange / _sphereCount;

            using (Draw.Command(cam))
            {
                Draw.LineGeometry = LineGeometry.Volumetric3D;
                Draw.ThicknessSpace = ThicknessSpace.Pixels;
                Draw.Thickness = 10;
                Draw.ScaleMode = Shapes.ScaleMode.Coordinate;

                // Each sphere is a wavefront at a distance along the line of sight. The
                // base offset (i * spacing) plus the accumulated travel, wrapped into
                // [0, _maxRange), makes the set ripple: the spheres slide toward the
                // sensor when closing and away when receding, re-wrapping as they leave
                // the range. (Drawn as spheres, not rings, so they read the same edge-on.)
                for (var i = 0; i < _sphereCount; i++)
                {
                    var distance = Mathf.Repeat(i * spacing + _waveTravel, _maxRange);
                    var center = transform.position + direction * distance;
                    var color = baseColor;
                    color.a = 1f - distance / _maxRange;
                    Draw.Sphere(center, _sphereRadius, color);
                }
            }
        }
    }
}
