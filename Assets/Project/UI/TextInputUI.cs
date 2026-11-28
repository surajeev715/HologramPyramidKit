using UnityEngine;

public class TextInputUI
{

    private string _draft = "";

    //has to be true by default...or the error message will be displayed
    private bool _isSuccess = true;

    private int MAX_TEXTFIELD_SIZE = 100;

    public void Draw(UITheme theme, ShapeFeatures features, TextController controller)
    {
        if (features == ShapeFeatures.Text)
        {
            GUILayoutOption height = GUILayout.Height(theme.Row);

            GUILayout.BeginVertical();
            _draft = GUILayout.TextField(_draft, MAX_TEXTFIELD_SIZE, theme.TextField, height, GUILayout.ExpandWidth(true));
            GUILayout.Space(theme.Gap);
            GUI.enabled = !string.IsNullOrEmpty(_draft);
            if (GUILayout.Button("Send", theme.AccentButton, height, GUILayout.ExpandWidth(true)))
            {
                _isSuccess = controller.WriteText(_draft);
            }

            if (!_isSuccess)
            {
                //return an Error message
                GUILayout.Label($"Input is too long max number of characters: {TextController.MAX_NUMBER_OF_CHARACTERS}", theme.Error);
            }

            GUI.enabled = true;
            GUILayout.EndVertical();
        }
    }
}
