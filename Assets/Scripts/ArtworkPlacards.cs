using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ArtworkPlacards : MonoBehaviour
{
    public float paperWidth = 1.0f;
    public float paperHeight = 1.1f;
    public float offsetX = 1.75f;
    public float offsetY = -0.15f;
    public float offsetZ = 0.1f;

    IEnumerator Start()
    {
        yield return null; // wait for ArtworkLoader to fill the data
        var texts = new List<TextMesh>();
        foreach (var info in FindObjectsByType<ArtworkInfo>(FindObjectsSortMode.None))
            texts.Add(Build(info));
        yield return null;
        yield return null;
        foreach (var t in texts) Fit(t);
    }

    TextMesh Build(ArtworkInfo info)
    {
        Transform frame = info.transform;

        GameObject paper = GameObject.CreatePrimitive(PrimitiveType.Quad);
        paper.name = "Placard";
        Destroy(paper.GetComponent<Collider>());
        paper.transform.SetParent(frame, false);
        paper.transform.localPosition = new Vector3(offsetX, offsetY, offsetZ);
        paper.transform.localScale = new Vector3(paperWidth, paperHeight, 1f);
        paper.GetComponent<Renderer>().material.color = new Color(0.96f, 0.93f, 0.85f);

        GameObject textGO = new GameObject("PlacardText");
        textGO.transform.SetParent(frame, false);
        textGO.transform.localPosition = new Vector3(
            offsetX - paperWidth / 2f + 0.07f,
            offsetY + paperHeight / 2f - 0.07f,
            offsetZ - 0.01f);

        TextMesh tm = textGO.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font;
        textGO.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        tm.anchor = TextAnchor.UpperLeft;
        tm.alignment = TextAlignment.Left;
        tm.fontSize = 64;
        tm.characterSize = 0.02f;
        tm.color = new Color(0.12f, 0.10f, 0.08f);
        tm.text = "<b>" + Wrap(info.title, 18) + "</b>\n" + Wrap(info.artist, 24) + "\n\n" + Wrap(info.description, 26);
        return tm;
    }

    void Fit(TextMesh tm)
    {
        if (tm == null) return;
        Vector3 size = tm.GetComponent<Renderer>().localBounds.size;
        if (size.x < 0.0001f || size.y < 0.0001f) return;
        float k = Mathf.Min((paperWidth - 0.14f) / size.x, (paperHeight - 0.14f) / size.y);
        tm.transform.localScale = Vector3.one * k;
    }

    static string Wrap(string s, int width)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var sb = new StringBuilder();
        int line = 0;
        foreach (var word in s.Split(' '))
        {
            if (line > 0 && line + word.Length > width) { sb.Append('\n'); line = 0; }
            else if (line > 0) { sb.Append(' '); line++; }
            sb.Append(word);
            line += word.Length;
        }
        return sb.ToString();
    }
}