using UnityEngine;

namespace Scenes.BasicKalmanMotion
{
    public class TimeSpeedController
        : MonoBehaviour
    {
        public void OnGUI()
        {
            Time.timeScale = GUILayout.HorizontalSlider(Time.timeScale, 0.1f, 10f);

            if (GUILayout.Button("Reset"))
                Time.timeScale = 1;
        }
    }
}
