using System;
using HandyKalman6D.Mathematics.Kalman;
using Shapes;
using Unity.Mathematics;
using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class HardlockDecision
        : ImmediateModeShapeDrawer
    {
        [SerializeField] public SensorPlatform Target;

        [Range(0f, 1f), SerializeField] private float _lockThreshold = 0.5f;

        [SerializeField] private float _reticleRadius = 14f;
        [SerializeField] private int BlobCount = 10;
        [SerializeField] private float _blobRadius = 8f;

        [SerializeField] private double _lockVariance;
        [SerializeField] private bool _hardLock;
        [SerializeField] private double _smoothedScore = double.PositiveInfinity;

        // tau in seconds. Larger = smoother + laggier.
        // Rule of thumb: slow tau ~ 1.0s, fast tau ~ 0.05s
        private const double TauSlow = 1.0;   // when score is improving
        private const double TauFast = 0.05;  // when score is worsening

        public double LockVariance => _lockVariance;
        public bool HardLock => _hardLock;

        private void Update()
        {
            if (!Target)
                return;

            _lockVariance = LockScore((float3)Target.ActualTarget.position, Target.EstimatedPosition, Target.State.Covariance);
            _smoothedScore = SmoothLockScore(_lockVariance, Time.deltaTime);

            if (_smoothedScore < _lockThreshold * 0.9)
                _hardLock = true;
            else if (_smoothedScore > _lockThreshold)
                _hardLock = false;
        }

        private static double LockScore(double3 truePos, double3 estPos, in CovarianceMatrix cov)
        {
            var e = truePos - estPos;
            var errorSq = math.lengthsq(e);

            var c = cov.Value;
            var varianceSum = c.c0.x + c.c1.y + c.c2.z;

            return math.sqrt(errorSq + varianceSum);   // expected RMS position error, in meters
        }

        private double SmoothLockScore(double raw, double dt)
        {
            if (double.IsPositiveInfinity(_smoothedScore))
            {
                _smoothedScore = raw;   // initialize on first sample
                return raw;
            }

            // Time-based EMA coefficient (framerate independent)
            var tau = (raw < _smoothedScore) ? TauSlow : TauFast;
            var alpha = 1.0 - math.exp(-dt / tau);

            _smoothedScore += alpha * (raw - _smoothedScore);
            return _smoothedScore;
        }

        public override void DrawShapes(Camera cam)
        {
            if (!Target)
                return;

            using (Draw.Command(cam))
            {
                Draw.ThicknessSpace = ThicknessSpace.Pixels;
                Draw.Thickness = 3f;
                Draw.DiscGeometry = DiscGeometry.Billboard;

                if (HardLock)
                {
                    Draw.Ring((float3)Target.ActualTarget.position, _reticleRadius, Color.green);
                    return;
                }

                var pos = (float3)Target.EstimatedPosition;

                var pct = (float)math.min(1f, _lockThreshold / _smoothedScore) * 100f;
                var filled = Mathf.Clamp(Mathf.FloorToInt(pct / 100f * BlobCount), 0, BlobCount);

                // Ring of blobs around the estimated position. The blobs are
                // semi-transparent and turn opaque one by one, clockwise from
                // the top, as the lock percentage grows (10% per blob).

                // Colour the lit blobs in discrete bands (no lerp) based on the
                // number of lit blobs: red under half, orange under 75%,
                // yellow under 90%, green above.
                Color color;
                if (filled < BlobCount * 0.5f)
                    color = Color.red;
                else if (filled < BlobCount * 0.75f)
                    color = Color.orange;
                else if (filled < BlobCount * 0.9f)
                    color = Color.yellow;
                else
                    color = Color.green;

                const float top = 0.5f * math.PI;
                var step = 2f * math.PI / BlobCount;

                var right = (float3)cam.transform.right;
                var up = (float3)cam.transform.up;
                Draw.RadiusSpace = ThicknessSpace.Pixels;
                for (var i = 0; i < BlobCount; i++)
                {
                    var ang = top - i * step;
                    var blobPos = pos + (right * math.cos(ang) + up * math.sin(ang)) * _reticleRadius;
                    var c = i < filled ? color : new Color(0.5f, 0.5f, 0.5f, 0.25f);
                    Draw.Disc(blobPos, _blobRadius, c);

                    // Without an invisible draw command here the blobs are not visible. This is a workaround for a Shapes bug!
                    Draw.Line(Vector3.zero, Vector3.zero, new Color(0, 0, 0, 0));
                }
            }
        }
    }
}
