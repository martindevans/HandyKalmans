using UnityEngine;
using Unity.Mathematics;

namespace Scenes.BasicKalmanMotion
{
    public class AutoNeesTuning
        : MonoBehaviour
    {
        public SensorPlatform Target;

        public double Deadband = 1;

        public float StepSize = 0.6f;

        public float MinProcessNoise = 0.001f;
        public float MaxProcessNoise = 100f;

        private bool _inBand;

        private void Update()
        {
            if (!Target)
                return;

            // Deadband with hysteresis
            var error = Target.NEES - 6;
            if (math.abs(error) < Deadband * 0.9f)
                _inBand = true;
            if (math.abs(error) > Deadband * 1.1f)
                _inBand = false;
            if (_inBand)
                return;

            // Calculate scale based on expected value
            var rho = Target.NEES / 6;
            double scale;
            if (rho > 1)
                scale = math.min(4, math.max(1, rho));
            else
                scale = math.max(0.5, rho);

            var Q = Target.ProcessNoise;

            var step = Q * scale - Q;
            step *= StepSize;
            step *= Time.deltaTime;

            var Q_new = Q + step;

            Target.ProcessNoise = math.clamp(Q_new, MinProcessNoise, MaxProcessNoise);
        }
    }
}
