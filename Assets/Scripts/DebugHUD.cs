using UnityEngine;

public class DebugHUD : MonoBehaviour
{
    float fps = 60f;
    string blocked = "-";
    float blockedTime = -10f;
    ArtworkInfo[] infos;
    GUIStyle style;

    void Start()
    {
        infos = FindObjectsByType<ArtworkInfo>(FindObjectsSortMode.None);
    }

    void Update()
    {
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.05f);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y < 0.5f)
        {
            var t = hit.collider.transform;
            blocked = t.name + (t.parent != null ? " (in " + t.parent.name + ")" : "");
            blockedTime = Time.time;
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 16 };
            style.normal.textColor = Color.yellow;
        }

        float nearest = 9999f;
        string nearestName = "-";
        foreach (var i in infos)
        {
            if (i == null) continue;
            float d = Vector3.Distance(transform.position, i.transform.position);
            if (d < nearest) { nearest = d; nearestName = i.name; }
        }

        Vector3 p = transform.position;
        string s =
            "FPS: " + Mathf.RoundToInt(fps) + "\n" +
            "Pos: " + p.x.ToString("0.0") + ", " + p.z.ToString("0.0") +
            "   from center: " + new Vector2(p.x, p.z).magnitude.ToString("0.0") + " m\n" +
            "Paintings found: " + infos.Length + "\n" +
            "Nearest: " + nearestName + " at " + nearest.ToString("0.0") + " m\n" +
            "Blocked by: " + (Time.time - blockedTime < 1f ? blocked : "-") + "\n" +
            "Cursor locked: " + (Cursor.lockState == CursorLockMode.Locked);
        GUI.Box(new Rect(10, 10, 420, 130), "");
        GUI.Label(new Rect(18, 14, 410, 125), s, style);
    }
}