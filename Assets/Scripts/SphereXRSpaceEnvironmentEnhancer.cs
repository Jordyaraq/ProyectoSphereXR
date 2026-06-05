using UnityEngine;

public class SphereXRSpaceEnvironmentEnhancer : MonoBehaviour
{
    public bool buildOnStart = true;
    public string rootName = "SphereXR_Expanded_Space_Decor";
    public Vector3 orbitCenter = new Vector3(0f, 4f, 0f);

    [Header("Materials")]
    public Material planetMaterial;
    public Material moonMaterial;
    public Material asteroidMaterial;
    public Material ringMaterial;
    public Material starMaterial;

    void Start()
    {
        if (buildOnStart)
        {
            EnsureEnvironment();
        }
    }

    public void EnsureEnvironment()
    {
        if (GameObject.Find(rootName) != null)
            return;

        GameObject root = new GameObject(rootName);
        root.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

        Material planet = ResolveMaterial(planetMaterial, "VR360_Fallback_Planet", new Color(0.18f, 0.45f, 0.95f, 1f), true);
        Material moon = ResolveMaterial(moonMaterial, "VX_Distant_Planet_Fallback", new Color(0.85f, 0.52f, 1f, 1f), true);
        Material asteroid = ResolveMaterial(asteroidMaterial, "DiverseSpaceMaterial", new Color(0.42f, 0.46f, 0.5f, 1f), false);
        Material ring = ResolveMaterial(ringMaterial, "VR360_Planet_Rings", new Color(0.25f, 0.95f, 1f, 1f), true);
        Material star = ResolveMaterial(starMaterial, "VR360_Star_Dots", new Color(1f, 0.86f, 0.42f, 1f), true);

        CreatePlanet(root.transform, "SphereXR_Distant_Blue_Planet", new Vector3(-7.5f, 5.7f, 4.8f), 0.9f, planet, new Vector3(4f, 17f, -8f));
        CreatePlanet(root.transform, "SphereXR_Rose_Moon", new Vector3(6.8f, 3.7f, 4.2f), 0.42f, moon, new Vector3(-8f, -24f, 5f));
        CreatePlanet(root.transform, "SphereXR_Amber_Guide_Star", new Vector3(0f, 7.2f, 6.5f), 0.55f, star, new Vector3(12f, 35f, 0f));

        CreateOrbitRing(root.transform, "SphereXR_Wide_Cyan_Orbit", orbitCenter, new Vector2(8.7f, 5.2f), new Vector3(18f, 0f, 0f), 0.035f, ring);
        CreateOrbitRing(root.transform, "SphereXR_Tilted_Rose_Orbit", orbitCenter + new Vector3(0f, 0.35f, 0f), new Vector2(6.2f, 9f), new Vector3(0f, 38f, 16f), 0.026f, moon);

        for (int i = 0; i < 18; i++)
        {
            float angle = i * 20f * Mathf.Deg2Rad;
            float radius = i % 2 == 0 ? 6.6f : 8.1f;
            float height = 3.4f + Mathf.Sin(i * 1.37f) * 1.15f;
            Vector3 position = orbitCenter + new Vector3(Mathf.Cos(angle) * radius, height - orbitCenter.y, Mathf.Sin(angle) * radius);
            Vector3 scale = new Vector3(0.22f + (i % 4) * 0.07f, 0.16f + (i % 3) * 0.05f, 0.28f + (i % 5) * 0.06f);
            GameObject rock = CreatePrimitive(root.transform, "SphereXR_Orbit_Asteroid_" + (i + 1).ToString("00"), PrimitiveType.Sphere, position, scale, asteroid);
            rock.transform.rotation = Quaternion.Euler(i * 17f, i * 31f, i * 11f);

            SpaceDriftAnimator drift = rock.AddComponent<SpaceDriftAnimator>();
            drift.orbitCenter = orbitCenter;
            drift.orbitRadius = radius;
            drift.verticalAmplitude = 0.25f + (i % 3) * 0.12f;
            drift.orbitSpeed = 1.2f + (i % 5) * 0.28f;
            drift.phase = angle;
            drift.spinAxis = new Vector3(0.3f + i % 2, 0.7f, 0.2f + i % 3);
            drift.spinSpeed = 10f + i * 1.3f;
        }

        for (int i = 0; i < 26; i++)
        {
            float angle = i * 13.85f * Mathf.Deg2Rad;
            float radius = 10.5f + (i % 4) * 1.1f;
            float y = 3.5f + (i % 7) * 0.42f;
            Vector3 position = orbitCenter + new Vector3(Mathf.Cos(angle) * radius, y - orbitCenter.y, Mathf.Sin(angle) * radius);
            float size = 0.045f + (i % 3) * 0.018f;
            CreatePrimitive(root.transform, "SphereXR_Distant_Star_Shard_" + (i + 1).ToString("00"), PrimitiveType.Sphere, position, Vector3.one * size, star);
        }
    }

    private GameObject CreatePlanet(Transform parent, string name, Vector3 position, float radius, Material material, Vector3 euler)
    {
        GameObject planet = CreatePrimitive(parent, name, PrimitiveType.Sphere, position, Vector3.one * radius, material);
        planet.transform.rotation = Quaternion.Euler(euler);
        RotateObject rotate = planet.AddComponent<RotateObject>();
        rotate.rotationAxis = new Vector3(0.2f, 1f, 0.05f);
        rotate.speed = 4f;
        return planet;
    }

    private GameObject CreatePrimitive(Transform parent, string name, PrimitiveType primitive, Vector3 position, Vector3 scale, Material material)
    {
        GameObject instance = GameObject.CreatePrimitive(primitive);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.position = position;
        instance.transform.localScale = scale;

        Collider collider = instance.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }

        MeshRenderer renderer = instance.GetComponent<MeshRenderer>();
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }

        return instance;
    }

    private void CreateOrbitRing(Transform parent, string name, Vector3 center, Vector2 radii, Vector3 euler, float width, Material material)
    {
        GameObject ring = new GameObject(name);
        ring.transform.SetParent(parent, false);
        ring.transform.position = center;
        ring.transform.rotation = Quaternion.Euler(euler);

        LineRenderer line = ring.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 160;
        line.widthMultiplier = width;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        if (material != null)
        {
            line.sharedMaterial = material;
        }

        for (int i = 0; i < line.positionCount; i++)
        {
            float t = (i / (float)line.positionCount) * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(t) * radii.x, 0f, Mathf.Sin(t) * radii.y));
        }
    }

    private Material ResolveMaterial(Material assigned, string assetName, Color color, bool emission)
    {
        if (assigned != null)
            return assigned;

        Material[] materials = Resources.FindObjectsOfTypeAll<Material>();
        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i] != null && materials[i].name == assetName)
                return materials[i];
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material generated = new Material(shader);
        generated.name = "Generated_" + assetName;
        generated.color = color;
        if (emission && generated.HasProperty("_EmissionColor"))
        {
            generated.EnableKeyword("_EMISSION");
            generated.SetColor("_EmissionColor", color * 1.25f);
        }

        return generated;
    }
}
