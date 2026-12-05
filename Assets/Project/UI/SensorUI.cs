using UnityEngine;

public class SensorUI
{
    private const float BULB_SIZE = 0.5f;   //relative to theme.Row

    public void Draw(bool hasSensorsActive, SensorController controller, UITheme theme, ShapeFeatures features)
    {
        if (!hasSensorsActive)
        {
            return;
        }

        GUILayout.BeginVertical();
        theme.SectionLabel("Sensor Tips", "BETA", theme.Beta);

        GUILayoutOption height = GUILayout.Height(theme.Row);
        bool isCalibrating = controller.IsRecalibrating();

        if (features == ShapeFeatures.Clap)
        {
            DrawClapRow(controller, theme, height);
        }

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
        else
        {
            GUILayout.Label("Not working? Recalibrate and try again.", theme.Caption);
        }

        GUILayout.EndVertical();
    }

    //"Clap twice" with one bulb per clap, in a single row.
    private void DrawClapRow(SensorController controller, UITheme theme, GUILayoutOption height)
    {
        GUILayout.BeginHorizontal(height);
        GUILayout.Label("Clap twice", theme.Body, height);
        GUILayout.FlexibleSpace();
        DrawBulb(controller.HasFirstClapHappened(), theme);
        GUILayout.Space(theme.Gap);
        DrawBulb(controller.HasSecondClapHappened(), theme);
        GUILayout.EndHorizontal();
    }

    private void DrawBulb(bool isOn, UITheme theme)
    {
        float size = theme.Row * BULB_SIZE;
        Rect rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
        theme.DrawCircle(rect, isOn ? UITheme.BUSY : UITheme.OFF);
    }
}