using Shapes;
using Unity.Mathematics;
using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class HardlockDecision
        : ImmediateModeShapeDrawer
    {
        [SerializeField] public SensorPlatform Target;

        [Range(0f, 1f)]
        [SerializeField]
        private float _positionWeight = 1f;

        [Range(0f, 1f)]
        [SerializeField]
        private float _velocityWeight = 1f;

        // The distance over which the lock quality decays: quality = e^(-dist/decay),
        // smoothly falling from 1 at dist = 0 towards 0 as dist grows.
        [SerializeField]
        private float _decay = 55f;

        [Range(0f, 1f)]
        [SerializeField]
        private float _lockThreshold = 0.5f;

        [SerializeField]
        private float _reticleRadius = 14f;

        // Blob size, in pixels, for the lock-progress ring of blobs.
        [SerializeField]
        private float _blobRadius = 8f;

        [SerializeField]
        private float _lockQuality;

        [SerializeField]
        private bool _hardLock;

        [SerializeField]
        private int _filledBlobs;

        private const int BlobCount = 10;

        public float LockQuality => _lockQuality;

        public bool HardLock => _hardLock;

        private void Update()
        {
            if (!Target)
                return;

            // Weighted euclidean distance
            var posDist = math.distance((float3)Target.ActualTarget.position, Target.EstimatedPosition);
            var velDist = math.distance((float3)Target.TrueVelocity, Target.EstimatedVelocity);
            var dist = posDist * _positionWeight + velDist * _velocityWeight;

            _lockQuality = (float)math.exp(-dist / _decay);

            // Enable/disable hard lock mode
            if (_lockQuality < _lockThreshold)
                _hardLock = false;
            else if (_lockQuality >= _lockThreshold * 1.05f)
                _hardLock = true;

            // Lock quality as a percentage of the way to hardlock, clamped to
            // 0-100 (0% with no info at infinity, 100% at the moment of
            // hardlock).
            var pct = _lockThreshold > 0f ? math.min(1f, _lockQuality / _lockThreshold) * 100f : 100f;

            // Blob hysteresis: a tiny score bias keeps the number of lit blobs
            // from flickering when the score hovers at a blob boundary. The bias
            // is positive while blobs are lit, negative while they are unlit.
            _filledBlobs = Mathf.Clamp(Mathf.FloorToInt(pct / 100f * BlobCount), 0, BlobCount);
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
                var filled = _filledBlobs;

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
