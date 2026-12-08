using System.Collections;
using TMPro;
using UnityEngine;

public class ArtworkPlacards : MonoBehaviour
{
    public float cardWidth = 1.3f;
    public float cardHeight = 1.7f;
    public float cardOffsetX = 2.0f;
    public float cardOffsetY = -0.2f;
    public float zOffset = 0.06f;
    public float titleHeight = 1.15f;

    Shader unlit;

    IEnumerator Start()
    {
        yield return null; // wait for ArtworkLoader to fill the data
        unlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlit == null) unlit = Shader.Find("Unlit/Color");

        foreach (var info in FindObjectsByType<ArtworkInfo>(FindObjectsSortMode.None))
            Build(info);
    }

    void Build(ArtworkInfo info)
    {
        Transform f = info.transform;

        // Title above the painting
        MakeQuad(f, "TitlePlate", new Vector3(0f, titleHeight, zOffset), new Vector2(2.6f, 0.42f), new Color(0.10f, 0.09f, 0.08f));
        MakeText(f, "TitleText", info.title, new Vector3(0f, titleHeight, zOffset - 0.012f),
                 new Vector2(2.45f, 0.34f), new Color(0.97f, 0.84f, 0.45f), FontStyles.Bold, TextAlignmentOptions.Center, 0.4f, 3f);

        // Paper card beside the painting
        MakeQuad(f, "CardBorder", new Vector3(cardOffsetX, cardOffsetY, zOffset), new Vector2(cardWidth + 0.08f, cardHeight + 0.08f), new Color(0.25f, 0.18f, 0.12f));
        MakeQuad(f, "Card", new Vector3(cardOffsetX, cardOffsetY, zOffset - 0.006f), new Vector2(cardWidth, cardHeight), new Color(0.98f, 0.96f, 0.90f));
        MakeText(f, "CardText", "<size=115%><b>" + info.artist + "</b></size>\n\n" + info.description,
                 new Vector3(cardOffsetX, cardOffsetY, zOffset - 0.014f),
                 new Vector2(cardWidth - 0.16f, cardHeight - 0.16f), new Color(0.07f, 0.06f, 0.05f), FontStyles.Normal, TextAlignmentOptions.TopLeft, 0.5f, 2.2f);
    }

    void MakeQuad(Transform parent, string name, Vector3 localPos, Vector2 size, Color color)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        q.name = name;
        Destroy(q.GetComponent<Collider>());
        q.transform.SetParent(parent, false);
        q.transform.localPosition = localPos;
        q.transform.localScale = new Vector3(size.x, size.y, 1f);
        var m = new Material(unlit);
        m.color = color;
        q.GetComponent<Renderer>().material = m;
    }

    void MakeText(Transform parent, string name, string text, Vector3 localPos, Vector2 size, Color color,
                  FontStyles style, TextAlignmentOptions align, float minSize, float maxSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        var t = go.AddComponent<TextMeshPro>();
        t.rectTransform.sizeDelta = size;
        t.text = text;
        t.color = color;
        t.fontStyle = style;
        t.alignment = align;
        t.enableAutoSizing = true;
        t.fontSizeMin = minSize;
        t.fontSizeMax = maxSize;
    }
}