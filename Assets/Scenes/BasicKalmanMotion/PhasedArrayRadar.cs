using Mathematics;
using Shapes;
using Unity.Mathematics;
using UnityEngine;
using static HandyKalman6D.Mathematics.Kalman.KalmanCore;

namespace Scenes.BasicKalmanMotion
{
    public class PhasedArrayRadar
        : ImmediateModeShapeDrawer
    {
        [Header("Accuracy")]
        // 1-sigma position error, in metres, per axis. The radar reports the target's
        // world position directly, so the same sigma applies to all three axes.
        [SerializeField]
        private float _positionSigma = 2f;

        [Header("Timing")]
        [SerializeField]
        private float _measurementRate = 5f;

        [Header("Draw")]
        [SerializeField]
        private Color _observationColor = Color.green;

        private SensorPlatform _platform;
        private float _nextMeasurementTime;

        // Last reported position, kept so DrawShapes can show the raw reading between
        // the 5 Hz measurements.
        private Vector3 _lastObservedPosition;
        private bool _hasObservation;

        private void Start()
        {
            _platform = GetComponentInParent<SensorPlatform>();
        }

        private void Update()
        {
            if (!_platform || !_platform.ActualTarget)
                return;

            if (Time.time < _nextMeasurementTime)
                return;
            _nextMeasurementTime = Time.time + 1f / Mathf.Max(_measurementRate, 0.001f);

            // A phased array radar reports the target's world position directly: a plain
            // position observation, with no bearing, range or velocity. Each axis of the
            // reading is perturbed by an independent Gaussian error of _positionSigma.
            var truePosition = _platform.ActualTarget.position;
            var observedPosition = truePosition + new Vector3(
                RandomEx.Gaussian(0f, _positionSigma),
                RandomEx.Gaussian(0f, _positionSigma),
                RandomEx.Gaussian(0f, _positionSigma)
            );

            _lastObservedPosition = observedPosition;
            _hasObservation = true;

            // H is the constant position-extraction matrix handled inside Observe, so only
            // R needs building: a diagonal of per-axis variances (m^2).
            var R = build_R(new double3(_positionSigma));

            _platform.Observe((float3)observedPosition, R);
        }

        public override void DrawShapes(Camera cam)
        {
            if (!_hasObservation)
                return;

            using (Draw.Command(cam))
            {
                Draw.LineGeometry = LineGeometry.Volumetric3D;
                Draw.ThicknessSpace = ThicknessSpace.Pixels;
                Draw.Thickness = 3;
                Draw.ScaleMode = Shapes.ScaleMode.Coordinate;

                // A sphere at the last reported position, radius = the 1-sigma position
                // error: how accurate this reading is.
                Draw.Sphere(_lastObservedPosition, _positionSigma, _observationColor);

                // Line of sight from the radar to the reported position.
                Draw.Line(transform.position, _lastObservedPosition, _observationColor);
            }
        }
    }
}
