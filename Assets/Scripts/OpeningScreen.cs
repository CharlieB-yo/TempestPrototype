using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class OpeningScreen : MonoBehaviour
{
    GUIStyle style;
    bool loading;

    void Update()
    {
        if (loading)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.anyKey.wasPressedThisFrame)
            return;

        loading = true;
        SceneManager.LoadScene("Diner");
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 34;
            style.wordWrap = true;
            style.normal.textColor = Color.white;
        }

        GUI.color = new Color(0.05f, 0.06f, 0.09f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(
            new Rect(40f, 0f, Screen.width - 80f, Screen.height),
            "A / D to move\nSpace to interact\nQ to leave the grill\n\nGet customers orders then make their burgers at the grill!\n\nPress any key",
            style
        );
    }
}
