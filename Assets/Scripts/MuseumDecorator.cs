using UnityEngine;

public class MuseumDecorator : MonoBehaviour
{
    public int treeCount = 45;
    public bool buildPillars = true;
    public float pillarSpacing = 3.5f;

    Shader shader;
    float entrance;

    void Start()
    {
        shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        var placer = FindFirstObjectByType<ArtworkPlacer>();
        entrance = placer != null ? placer.entranceAngle : 180f;

        BuildFloor();
        BuildGround();
        BuildPath();
        if (buildPillars) BuildPillars();
        BuildRugAndBenches();
        BuildTrees();
        BuildLamps();
        SetupAtmosphere();
    }

    Vector3 Dir(float angleDeg)
    {
        float r = angleDeg * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
    }

    Texture2D MakeTexture(int size, System.Func<int, int, Color> pixel)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        var px = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                px[y * size + x] = pixel(x, y);
        tex.SetPixels(px);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 8;
        tex.Apply(true);
        return tex;
    }

    Texture2D TileTexture()
    {
        return MakeTexture(512, (x, y) =>
        {
            int tile = 64;
            bool dark = ((x / tile) + (y / tile)) % 2 == 0;
            float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.10f;
            Color c = dark ? new Color(0.60f, 0.56f, 0.50f) : new Color(0.90f, 0.87f, 0.80f);
            c = new Color(c.r * (1f - n), c.g * (1f - n), c.b * (1f - n), 1f);
            if (x % tile < 2 || y % tile < 2) c = new Color(0.40f, 0.38f, 0.34f, 1f);
            return c;
        });
    }

    Material Mat(Color color, Texture2D tex, float tx, float ty, float smooth)
    {
        var m = new Material(shader);
        m.color = color;
        if (tex != null)
        {
            m.mainTexture = tex;
            m.mainTextureScale = new Vector2(tx, ty);
        }
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        return m;
    }

    GameObject Prim(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Material mat, bool collider)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(transform, false);
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material = mat;
        if (!collider) Destroy(go.GetComponent<Collider>());
        return go;
    }

    void BuildFloor()
    {
        var oldFloor = GameObject.Find("Floor");
        if (oldFloor != null) oldFloor.GetComponent<Renderer>().enabled = false;

        Prim(PrimitiveType.Cylinder, "FloorVisual", new Vector3(0f, 0.005f, 0f),
             new Vector3(29.8f, 0.005f, 29.8f), Mat(Color.white, TileTexture(), 4f, 4f, 0.45f), false);
    }

    void BuildGround()
    {
        var ground = GameObject.Find("Ground");
        if (ground == null) return;
        var tex = MakeTexture(256, (x, y) =>
        {
            float wave = 0.5f + 0.5f * Mathf.Sin(x * Mathf.PI * 6f / 256f) * Mathf.Sin(y * Mathf.PI * 6f / 256f);
            float n = wave * 0.5f + Random.value * 0.5f;
            return new Color(0.18f + n * 0.12f, 0.34f + n * 0.22f, 0.13f + n * 0.07f, 1f);
        });
        ground.GetComponent<Renderer>().material = Mat(Color.white, tex, 40f, 40f, 0.05f);
    }

    void BuildPath()
    {
        Vector3 d = Dir(entrance);
        var path = Prim(PrimitiveType.Cube, "Path", d * 34.5f + Vector3.up * 0.02f,
                        new Vector3(4f, 0.04f, 40f), Mat(new Color(0.80f, 0.78f, 0.74f), TileTexture(), 0.5f, 5f, 0.2f), false);
        path.transform.rotation = Quaternion.LookRotation(d);
    }

    void BuildPillars()
    {
        Vector3 d = Dir(entrance);
        Vector3 side = new Vector3(d.z, 0f, -d.x);
        var stone = Mat(new Color(0.92f, 0.88f, 0.80f), null, 1f, 1f, 0.3f);
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 p = d * 15.6f + side * (pillarSpacing * s);
            Prim(PrimitiveType.Cylinder, "Pillar", p + Vector3.up * 2.2f, new Vector3(0.7f, 2.2f, 0.7f), stone, true);
            Prim(PrimitiveType.Cube, "PillarBase", p + Vector3.up * 0.1f, new Vector3(0.95f, 0.2f, 0.95f), stone, false);
            Prim(PrimitiveType.Cube, "PillarCap", p + Vector3.up * 4.45f, new Vector3(0.95f, 0.15f, 0.95f), stone, false);
        }
    }

    void BuildRugAndBenches()
    {
        float[] sizes = { 8f, 6.8f, 6.2f };
        float[] heights = { 0.015f, 0.0165f, 0.018f };
        Color[] colors =
        {
            new Color(0.45f, 0.08f, 0.10f),
            new Color(0.80f, 0.65f, 0.30f),
            new Color(0.45f, 0.08f, 0.10f)
        };
        for (int i = 0; i < 3; i++)
            Prim(PrimitiveType.Cylinder, "Rug" + i, new Vector3(0f, heights[i], 0f),
                 new Vector3(sizes[i], 0.005f, sizes[i]), Mat(colors[i], null, 1f, 1f, 0.05f), false);

        var wood = Mat(new Color(0.36f, 0.24f, 0.16f), null, 1f, 1f, 0.35f);
        var dark = Mat(new Color(0.20f, 0.14f, 0.10f), null, 1f, 1f, 0.3f);
        for (int k = 0; k < 4; k++)
        {
            float a = entrance + 45f + 90f * k;
            Vector3 p = Dir(a) * 6.5f;
            var baseBox = Prim(PrimitiveType.Cube, "BenchBase", p + Vector3.up * 0.2f, new Vector3(2.2f, 0.4f, 0.45f), dark, true);
            var seat = Prim(PrimitiveType.Cube, "BenchSeat", p + Vector3.up * 0.46f, new Vector3(2.4f, 0.12f, 0.6f), wood, false);
            baseBox.transform.rotation = Quaternion.Euler(0f, a, 0f);
            seat.transform.rotation = Quaternion.Euler(0f, a, 0f);
        }
    }

    void BuildTrees()
    {
        Random.InitState(7);
        var trunk = Mat(new Color(0.30f, 0.20f, 0.12f), null, 1f, 1f, 0.05f);
        var leaves = new Material[]
        {
            Mat(new Color(0.16f, 0.40f, 0.16f), null, 1f, 1f, 0.05f),
            Mat(new Color(0.22f, 0.48f, 0.20f), null, 1f, 1f, 0.05f),
            Mat(new Color(0.12f, 0.33f, 0.14f), null, 1f, 1f, 0.05f)
        };

        int placed = 0, tries = 0;
        while (placed < treeCount && tries < 1000)
        {
            tries++;
            float a = Random.Range(0f, 360f);
            float r = Random.Range(24f, 75f);
            if (Mathf.Abs(Mathf.DeltaAngle(a, entrance)) < 16f) continue; // keep the entrance view clear

            Vector3 p = Dir(a) * r;
            float h = Random.Range(2.5f, 4.2f);
            float s = Random.Range(3f, 5f);
            Prim(PrimitiveType.Cylinder, "Trunk", p + Vector3.up * (h / 2f), new Vector3(0.35f, h / 2f, 0.35f), trunk, false);
            Prim(PrimitiveType.Sphere, "Canopy", p + Vector3.up * (h + s * 0.3f), new Vector3(s, s * 0.85f, s), leaves[Random.Range(0, 3)], false);
            placed++;
        }
    }

    void BuildLamps()
    {
        Vector3 d = Dir(entrance);
        Vector3 side = new Vector3(d.z, 0f, -d.x);
        var pole = Mat(new Color(0.12f, 0.12f, 0.13f), null, 1f, 1f, 0.4f);
        var glow = new Material(shader);
        glow.color = new Color(1f, 0.85f, 0.55f);
        glow.EnableKeyword("_EMISSION");
        if (glow.HasProperty("_EmissionColor")) glow.SetColor("_EmissionColor", new Color(1f, 0.8f, 0.45f) * 2.5f);

        foreach (float dist in new float[] { 20f, 30f, 40f, 50f })
        {
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 p = d * dist + side * (2.8f * s);
                Prim(PrimitiveType.Cylinder, "LampPole", p + Vector3.up * 1.6f, new Vector3(0.1f, 1.6f, 0.1f), pole, false);
                var head = Prim(PrimitiveType.Sphere, "LampHead", p + Vector3.up * 3.3f, new Vector3(0.4f, 0.4f, 0.4f), glow, false);
                var l = head.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = new Color(1f, 0.85f, 0.55f);
                l.range = 7f;
                l.intensity = 1.5f;
                l.shadows = LightShadows.None;
            }
        }
    }

    void SetupAtmosphere()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.004f;
        RenderSettings.fogColor = new Color(0.74f, 0.81f, 0.88f);

        foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type != LightType.Directional) continue;
            l.color = new Color(1f, 0.95f, 0.86f);
            l.intensity = 1.2f;
            l.shadows = LightShadows.Soft;
            l.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }
    }
}