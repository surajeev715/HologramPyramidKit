using UnityEngine;

public class EffectButtonsUI
{
    public const string LET_IT_SNOW = "Let it snow";

    public static bool HasButtons(ShapeFeatures features)
    {
        return (features & ShapeFeatures.Snow) != 0;
    }

    public bool Draw(UITheme theme, bool isSnowing, ShapeFeatures features)
    {
        if ((features & ShapeFeatures.Snow) == 0)
        {
            return isSnowing;
        }

        bool isTapped = GUILayout.Button(LET_IT_SNOW, isSnowing ? theme.AccentButton : theme.Button,
            GUILayout.Height(theme.Row), GUILayout.ExpandWidth(true));
        return isTapped ? !isSnowing : isSnowing;
    }
}
