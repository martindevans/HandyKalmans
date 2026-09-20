using Mathematics;
using Shapes;
using Unity.Mathematics;
using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class OpticalSensor
        : ImmediateModeShapeDrawer
    {
        [Header("Accuracy")]
        // Range error is a fraction of the true range (e.g. 0.05 = 5% of range). Tying the
        // noise to range keeps it from dwarfing a close target - a fixed 500 m σ could push
        // a close target's noisy range negative - and scales realistically with distance.
        [SerializeField]
        private float _rangeSigmaFraction = 0.05f;

        [SerializeField]
        private float _directionSigma = 0.01f;

        [Header("Timing")]
        [SerializeField]
        private float _measurementRate = 5f;

        [Header("Draw")]
        // How far the wireframe cone extends from the sensor (world-space metres).
        // A fixed length keeps the cone a stable size as the target moves in and out,
        // instead of pulsing with the range.
        [SerializeField]
        private float _coneLength = 12f;

        // Multiplies _directionSigma to get the cone's visible half-angle. The raw
        // angular sigma (e.g. 0.01 rad) is far too narrow to see at scene scale, so it
        // is magnified for display; the cone still widens as the angular accuracy drops.
        [Range(1f, 100f)]
        [SerializeField]
        private float _coneAngleScale = 1f;

        [SerializeField]
        private Color _coneColor = Color.cyan;

        private SensorPlatform _platform;
        private float _nextMeasurementTime;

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

            var toTarget = _platform.ActualTarget.position - transform.position;
            var trueRange = toTarget.magnitude;
            if (trueRange < 0.001f)
                return;

            var trueDirection = toTarget / trueRange;

            var noisyDirection = (trueDirection + new Vector3(
                RandomEx.Gaussian(0f, _directionSigma),
                RandomEx.Gaussian(0f, _directionSigma),
                RandomEx.Gaussian(0f, _directionSigma)
            )).normalized;

            // Range error is a fraction of the range, so the noise can't swamp a close
            // target (the reason the noisy range used to go negative and get clamped to 0).
            var rangeSigma = _rangeSigmaFraction * trueRange;
            var observedRange = Mathf.Max(0f, trueRange + RandomEx.Gaussian(0f, rangeSigma));

            var observedPosition = transform.position + noisyDirection * observedRange;

            // ---- Build R for this observation ----
            // A bearing + weak-range measurement does not constrain the target's position
            // equally in every direction, so R must be anisotropic (different variances
            // along different axes):
            //
            //   • RADIAL (along the line of sight, rhat): only the range measurement acts
            //     here. Its error is a fraction of the range, so σ = _rangeSigmaFraction ×
            //     trueRange and variance = (_rangeSigmaFraction × trueRange)². Like the
            //     transverse term it grows with distance, so R stays well-conditioned at
            //     every range.
            //
            //   • TRANSVERSE (perpendicular to the line of sight): the angular accuracy
            //     acts here. An angular error of _directionSigma radians, at a distance of
            //     `trueRange`, corresponds to a sideways position error of
            //     `trueRange × _directionSigma` metres (arc length = radius × angle).
            //     So the transverse σ grows with distance: at 1000 m with 0.01 rad that is
            //     10 m sideways, i.e. variance = (10 m)² = 100 m².
            //
            // To assemble that matrix without rotating coordinates:
            //   outer = rhat·rhatᵀ  is the *projector* onto the line of sight:
            //     multiplying any vector by `outer` keeps only its component along rhat.
            //   (I − outer) is therefore the projector onto the plane perpendicular to rhat.
            // So:
            //   R = outer·σr²          → σr² spread along the line of sight
            //     + (I − outer)·σt²    → σt² spread in the plane perpendicular to it
            // is exactly "σr radial, σt transverse", in world coordinates.

            var rhat = (float3)noisyDirection;
            var outer = new double3x3(
                rhat * rhat.x, // column 0 of rhat·rhatᵀ
                rhat * rhat.y, // column 1
                rhat * rhat.z  // column 2
            );

            var radialVariance = rangeSigma * rangeSigma;
            var transverseSigma = trueRange * _directionSigma;
            var transverseVariance = transverseSigma * transverseSigma;

            var R = outer * radialVariance + (double3x3.identity - outer) * transverseVariance;

            _platform.Observe((float3)observedPosition, R);
        }

        public override void DrawShapes(Camera cam)
        {
            if (!_platform || !_platform.ActualTarget)
                return;

            var origin = transform.position;
            var toTarget = _platform.ActualTarget.position - origin;
            var range = toTarget.magnitude;
            if (range < 0.001f)
                return;

            var direction = toTarget / range;

            // The cone's half-angle encodes the angular resolution: a larger
            // _directionSigma (worse angular accuracy) opens the cone wider. It is
            // magnified by _coneAngleScale because the raw sigma (e.g. 0.01 rad) is far
            // too narrow to read at scene scale.
            var halfAngle = _directionSigma * _coneAngleScale;
            var ringRadius = _coneLength * Mathf.Tan(halfAngle);
            var ringCenter = origin + direction * _coneLength;

            using (Draw.Command(cam))
            {
                Draw.LineGeometry = LineGeometry.Volumetric3D;
                Draw.ThicknessSpace = ThicknessSpace.Pixels;
                Draw.Thickness = 3;
                // Keep the wireframe a constant 3px regardless of distance, matching the
                // platform's covariance ellipsoid.
                Draw.ScaleMode = Shapes.ScaleMode.Coordinate;

                // Two orthonormal vectors spanning the plane perpendicular to the line of
                // sight (the plane the end ring lies in). The reference vector is chosen so
                // it is never parallel to the line of sight, which would collapse the cross
                // product to zero.
                var refVec = math.abs(direction.y) > 0.9f
                    ? new Vector3(1f, 0f, 0f)
                    : new Vector3(0f, 1f, 0f);
                var u = Vector3.Cross(direction, refVec).normalized;
                var v = Vector3.Cross(direction, u);

                // End ring: lies in the plane perpendicular to the line of sight at the
                // far end of the cone.
                Draw.Ring(ringCenter, direction, ringRadius, _coneColor);

                // Four generators from the apex (origin) to points 90° apart on the ring -
                // with the ring they read as a wireframe cone.
                Draw.Line(origin, ringCenter + ringRadius * u, _coneColor);
                Draw.Line(origin, ringCenter + ringRadius * v, _coneColor);
                Draw.Line(origin, ringCenter - ringRadius * u, _coneColor);
                Draw.Line(origin, ringCenter - ringRadius * v, _coneColor);
            }
        }
    }
}
