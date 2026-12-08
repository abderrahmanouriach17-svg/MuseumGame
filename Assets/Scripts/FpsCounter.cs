using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    float fps = 60f;
    GUIStyle style;

    void Update()
    {
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.05f);
    }

    void OnGUI()
    {
        if (style == null)
            style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperRight, fontStyle = FontStyle.Bold };
        style.fontSize = Mathf.RoundToInt(Screen.height * 0.03f);

        Rect r = new Rect(Screen.width - 210f, 10f, 200f, 50f);
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), "FPS " + Mathf.RoundToInt(fps), style);
        style.normal.textColor = Color.white;
        GUI.Label(r, "FPS " + Mathf.RoundToInt(fps), style);
    }
}