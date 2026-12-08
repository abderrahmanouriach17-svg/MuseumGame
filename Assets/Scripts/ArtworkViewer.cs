using UnityEngine;

public class ArtworkViewer : MonoBehaviour
{
    const float MaxDistance = 15f;
    const float MaxAngle = 25f;

    ArtworkInfo[] all;
    ArtworkInfo current;
    Camera cam;
    Texture2D bg;
    GUIStyle titleStyle, artistStyle, bodyStyle;

    void Start()
    {
        cam = Camera.main != null ? Camera.main : GetComponentInChildren<Camera>();
        all = FindObjectsByType<ArtworkInfo>(FindObjectsSortMode.None);
        bg = new Texture2D(1, 1);
        bg.SetPixel(0, 0, new Color(0.16f, 0.16f, 0.18f, 0.85f));
        bg.Apply();
    }

    void Update()
    {
        current = null;
        if (cam == null || all == null) return;

        float best = MaxAngle;
        foreach (var info in all)
        {
            if (info == null) continue;
            Vector3 to = info.transform.position - cam.transform.position;
            if (to.magnitude > MaxDistance) continue;
            float a = Vector3.Angle(cam.transform.forward, to);
            if (a < best) { best = a; current = info; }
        }
    }

    void OnGUI()
    {
        if (current == null) return;

        int size = Mathf.RoundToInt(Screen.height * 0.035f);
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = true };
            artistStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Italic, wordWrap = true };
            bodyStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
            titleStyle.normal.textColor = artistStyle.normal.textColor = bodyStyle.normal.textColor = Color.white;
        }
        titleStyle.fontSize = Mathf.RoundToInt(size * 1.3f);
        artistStyle.fontSize = size;
        bodyStyle.fontSize = size;

        float w = Screen.width * 0.6f;
        float h = Screen.height * 0.3f;
        Rect r = new Rect((Screen.width - w) / 2f, Screen.height - h - 20f, w, h);
        GUI.DrawTexture(r, bg);

        GUILayout.BeginArea(new Rect(r.x + 20f, r.y + 12f, r.width - 40f, r.height - 24f));
        GUILayout.Label(current.title, titleStyle);
        GUILayout.Label(current.artist, artistStyle);
        GUILayout.Space(6f);
        GUILayout.Label(current.description, bodyStyle);
        GUILayout.EndArea();
    }
}