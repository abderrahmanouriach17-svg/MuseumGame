using UnityEngine;

public static class AutoSetup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Run()
    {
        Add("MuseumDecorator", "Decor");
        Add("FpsCounter", "FPS");
    }

    static void Add(string className, string objectName)
    {
        var type = System.Type.GetType(className);
        if (type == null)
        {
            Debug.LogError("Script '" + className + "' is missing in Assets/Scripts. Create it first.");
            return;
        }
        if (Object.FindFirstObjectByType(type) != null) return;
        new GameObject(objectName).AddComponent(type);
    }
}