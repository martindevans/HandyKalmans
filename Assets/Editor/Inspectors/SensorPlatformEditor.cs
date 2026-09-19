using Mathematics.Kalman;
using Mathematics.Matrices;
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

            DrawCovarianceLabels("State", platform.State);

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
        /// distribution with 3 degrees of freedom.
        /// </summary>
        private static void DrawCovarianceLabels(string title, KalmanState6D state)
        {
            using (new EditorGUILayout.VerticalScope(Styles.ContentOutline))
            {
                Header.Simple(new GUIContent(title));

                using (new EditorGUILayout.VerticalScope(Styles.LeftPadding))
                {
                    // 95% quantile of the chi-squared distribution with 3 degrees of freedom.
                    const float chi2_95 = 11.3449f;

                    var cov = state.Covariance;

                    // Diagonals, column-major: c0.x/c1.y/c2.z are the position block,
                    // c3.w/c4.u/c5.v the velocity block (same pattern as choose_omega).
                    var posTrace = math.max(0f, cov.c0.x + cov.c1.y + cov.c2.z);
                    var velTrace = math.max(0f, cov.c3.w + cov.c4.u + cov.c5.v);

                    EditorGUILayout.LabelField("pos RMS", $"{math.sqrt(posTrace):0.##} m");
                    EditorGUILayout.LabelField("vel RMS", $"{math.sqrt(velTrace):0.##} m/s");
                    EditorGUILayout.LabelField("pos 95%", $"{math.sqrt(chi2_95 * posTrace / 3f):0.##} m");
                    EditorGUILayout.LabelField("vel 95%", $"{math.sqrt(chi2_95 * velTrace / 3f):0.##} m/s");
                    EditorGUILayout.LabelField("info", $"{state.InformationContent:0.##}");
                }
            }
        }

        public override bool RequiresConstantRepaint()
        {
            return EditorApplication.isPlaying;
        }
    }
}