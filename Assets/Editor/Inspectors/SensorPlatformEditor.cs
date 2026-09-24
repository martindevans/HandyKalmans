using HandyKalman6D.Mathematics.Kalman;
using Placeholder.Editor.UI.Editor.Helpers;
using Placeholder.Editor.UI.Editor.Style;
using Scenes.BasicKalmanMotion;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

namespace Inspectors
{
    [CustomEditor(typeof(SensorPlatform))]
    public class SensorPlatformEditor
        : Editor
    {
        public override void OnInspectorGUI()
        {
            var platform = (SensorPlatform)target;

            DrawCovarianceLabels("State", platform.NEES, platform.NEESPos, platform.NEESVel, platform.MeanPositionDiff, platform.MeanVelocityDiff, platform.StdPositionDiff, platform.StdVelocityDiff, platform.State);

            base.OnInspectorGUI();
        }

        /// <summary>
        /// Draws summary labels derived from the total covariance (P = P_i + P_d).
        /// The RMS values are the square roots of the traces of the position
        /// (rows/cols 0-2) and velocity (rows/cols 3-5) blocks - the total
        /// root-mean-square error across the three axes of each block. The 95%
        /// values are the radius of the equivalent isotropic sphere enclosing
        /// 95% of the 3D Gaussian: sqrt(chi2_3(0.95) * trace / 3), where
        /// chi2_3(0.95) = 11.3449 is the 95% quantile of the chi-squared
        /// distribution with 3 degrees of freedom. NEES is the normalized
        /// estimation error squared, eᵀ·P⁻¹·e against the true state - it
        /// follows a chi-squared distribution with 6 degrees of freedom for
        /// a consistent filter. NEES pos/vel split the full NEES by state
        /// block (position components 0-2, velocity components 3-5), so
        /// they sum back to the full value. The mean diff values are the
        /// average of the estimate-minus-true differences over the last
        /// 128 frames, per state block - a persistent offset there
        /// indicates systematic (biased) estimation error. The std diff
        /// values are the population standard deviation of those same
        /// differences, per axis.
        /// </summary>
        private static void DrawCovarianceLabels(string title, float nees, float neesPos, float neesVel, double3 meanPosDiff, double3 meanVelDiff, double3 stdPosDiff, double3 stdVelDiff, KalmanState6D state)
        {
            using (new EditorGUILayout.VerticalScope(Styles.ContentOutline))
            {
                Header.Simple(new GUIContent(title));

                using (new EditorGUILayout.VerticalScope(Styles.LeftPadding))
                {
                    // 95% quantile of the chi-squared distribution with 3 degrees of freedom.
                    const float chi2_95 = 11.3449f;

                    var cov = state.Covariance.Value;

                    // Diagonals, column-major: c0.x/c1.y/c2.z are the position block,
                    // c3.w/c4.u/c5.v the velocity block (same pattern as choose_omega).
                    var posTrace = math.max(0f, cov.c0.x + cov.c1.y + cov.c2.z);
                    var velTrace = math.max(0f, cov.c3.w + cov.c4.u + cov.c5.v);

                    EditorGUILayout.LabelField("pos RMS", $"{math.sqrt(posTrace):0.##} m");
                    EditorGUILayout.LabelField("vel RMS", $"{math.sqrt(velTrace):0.##} m/s");
                    EditorGUILayout.LabelField("pos 95%", $"{math.sqrt(chi2_95 * posTrace / 3f):0.##} m");
                    EditorGUILayout.LabelField("vel 95%", $"{math.sqrt(chi2_95 * velTrace / 3f):0.##} m/s");
                    EditorGUILayout.LabelField("info", $"{state.InformationContent:0.##}");
                    EditorGUILayout.LabelField("NEES", $"{nees:0.##}");
                    EditorGUILayout.LabelField("NEES pos", $"{neesPos:0.##}");
                    EditorGUILayout.LabelField("NEES vel", $"{neesVel:0.##}");
                    EditorGUILayout.LabelField("mean pos diff", $"{meanPosDiff.x:0.##}, {meanPosDiff.y:0.##}, {meanPosDiff.z:0.##} m");
                    EditorGUILayout.LabelField("mean vel diff", $"{meanVelDiff.x:0.##}, {meanVelDiff.y:0.##}, {meanVelDiff.z:0.##} m/s");
                    EditorGUILayout.LabelField("std pos diff", $"{stdPosDiff.x:0.##}, {stdPosDiff.y:0.##}, {stdPosDiff.z:0.##} m");
                    EditorGUILayout.LabelField("std vel diff", $"{stdVelDiff.x:0.##}, {stdVelDiff.y:0.##}, {stdVelDiff.z:0.##} m/s");
                }
            }
        }

        public override bool RequiresConstantRepaint()
        {
            return EditorApplication.isPlaying;
        }
    }
}