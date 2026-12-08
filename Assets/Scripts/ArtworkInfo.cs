using UnityEngine;

public class ArtworkInfo : MonoBehaviour
{
    public string title = "Untitled";
    public string artist = "Unknown";
    [TextArea(3, 8)] public string description;
}