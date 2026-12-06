using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ArtworkPlacer : MonoBehaviour
{
    public GameObject framePrefab;
    public int count = 20;
    public float radius = 13.8f;
    public float height = 1.6f;
    public float entranceAngle = 180f;
    public float entranceWidth = 40f;

    [ContextMenu("Place Artworks")]
    void Place()
    {
#if UNITY_EDITOR
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);

        float step = (360f - entranceWidth) / count;
        float start = entranceAngle + entranceWidth / 2f + step / 2f;

        for (int i = 0; i < count; i++)
        {
            float a = start + i * step;
            float rad = a * Mathf.Deg2Rad;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(framePrefab, transform);
            go.transform.localPosition = new Vector3(Mathf.Sin(rad) * radius, height, Mathf.Cos(rad) * radius);
            go.transform.localRotation = Quaternion.Euler(0f, a, 0f);
            go.name = "Artwork_" + (i + 1);
        }
#endif
    }
}