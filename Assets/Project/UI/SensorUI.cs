using UnityEngine;

public class SensorUI
{
    public void Draw(bool hasSensorsActive, SensorController controller, UITheme theme)
    {
        if (!hasSensorsActive)
        {
            return;
        }

        GUILayout.BeginVertical();
        theme.SectionLabel("Sensor Tips");

        GUILayoutOption height = GUILayout.Height(theme.Row);
        bool isCalibrating = controller.IsRecalibrating();

        //Disable the button while calibrating, so it can't be clicked again.
        bool wasEnabled = GUI.enabled;
        GUI.enabled = !isCalibrating;
        if (GUILayout.Button("Recalibrate", theme.Button, height))
        {
            controller.Recalibrate();
        }
        GUI.enabled = wasEnabled;

        if (isCalibrating)
        {
            GUILayout.Label("Listening to background … stay quiet", theme.Hint);
        }

        GUILayout.EndVertical();
    }
}