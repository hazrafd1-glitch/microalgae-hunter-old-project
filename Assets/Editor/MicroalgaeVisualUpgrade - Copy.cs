using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Replaces plain glowing sample spheres with microscopy-inspired 3D morphology models.
/// The forms are educational visualisations, not confirmed identifications of field samples.
/// </summary>
public static class MicroalgaeVisualUpgrade
{
    private const string RootName = "Phytoplankton Visual Collection";
    private const string MaterialFolder = "Assets/Scenes/Sarawak/GeneratedMaterials";

    [MenuItem("Microalgae Hunter/Environment/Upgrade Samples With Phytoplankton Models")]
    public static void UpgradeSamples()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Stop Play Mode", "Stop Play Mode before upgrading sample visuals.", "OK");
            return;
        }

        CollectAlgae[] samples = Object.FindObjectsByType<CollectAlgae>(FindObjectsSortMode.None);
        if (samples.Length == 0)
        {
            EditorUtility.DisplayDialog("No Field Samples Found",
                "Open the saved Sarawak field scene and make sure its collectible samples exist first.", "OK");
            return;
        }

        EnsureMaterialFolder();
        Material green = LoadOrCreateMaterial("Phytoplankton Emerald", new Color(0.12f, 0.82f, 0.43f), new Color(0.04f, 0.55f, 0.22f));
        Material teal = LoadOrCreateMaterial("Phytoplankton Teal", new Color(0.12f, 0.72f, 0.76f), new Color(0.03f, 0.38f, 0.52f));
        Material gold = LoadOrCreateMaterial("Diatom Silica Gold", new Color(0.94f, 0.68f, 0.25f), new Color(0.65f, 0.30f, 0.04f));
        Material blue = LoadOrCreateMaterial("Cyanobacteria Blue Green", new Color(0.10f, 0.62f, 0.58f), new Color(0.02f, 0.38f, 0.36f));
        Material shell = LoadOrCreateMaterial("Microscopy Outer Membrane", new Color(0.45f, 0.92f, 0.77f, 0.24f), Color.clear);
        Material accent = LoadOrCreateMaterial("Microscopy Pigment Accent", new Color(0.94f, 0.78f, 0.28f), new Color(0.75f, 0.38f, 0.05f));

        GameObject oldRoot = GameObject.Find(RootName);
        if (oldRoot != null) Undo.DestroyObjectImmediate(oldRoot);
        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Phytoplankton Visual Collection");

        for (int i = 0; i < samples.Length; i++)
        {
            CollectAlgae sample = samples[i];
            if (sample == null) continue;

            Transform previous = sample.transform.Find("Microscopy Morphology Model");
            if (previous != null) Undo.DestroyObjectImmediate(previous.gameObject);

            Renderer baseRenderer = sample.GetComponent<Renderer>();
            if (baseRenderer != null) baseRenderer.enabled = false;

            GameObject model = new GameObject("Microscopy Morphology Model");
            Undo.RegisterCreatedObjectUndo(model, "Create Phytoplankton Morphology");
            model.transform.SetParent(sample.transform, false);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one * 0.78f;

            switch (i % 6)
            {
                case 0: BuildCoccoidCell(model.transform, green, shell, accent); break;
                case 1: BuildColonialCells(model.transform, teal, shell); break;
                case 2: BuildFilament(model.transform, blue); break;
                case 3: BuildDiatom(model.transform, gold); break;
                case 4: BuildFlagellate(model.transform, green, teal); break;
                default: BuildCellChain(model.transform, gold); break;
            }

            // Keep the original root collider for the existing centre-screen collection raycast.
            sample.gameObject.name = "Field Sample " + (i + 1).ToString("00") + " - " + sample.sampleName;
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;
        EditorUtility.DisplayDialog("Phytoplankton Visuals Added",
            "Upgraded " + samples.Length + " field sample markers with distinct 3D microscopy-inspired forms. Collection colliders and scientific sample records are preserved. These are morphology illustrations, not confirmed species IDs.",
            "OK");
    }

    private static void BuildCoccoidCell(Transform parent, Material body, Material membrane, Material accent)
    {
        MakeSphere(parent, "Cell body", Vector3.zero, Vector3.one * 0.88f, body);
        MakeSphere(parent, "Outer membrane", Vector3.zero, Vector3.one * 1.02f, membrane);
        MakeSphere(parent, "Chloroplast region", new Vector3(0.12f, 0.08f, -0.12f), new Vector3(0.38f, 0.28f, 0.34f), body);
        MakeSphere(parent, "Pigment detail", new Vector3(-0.12f, -0.10f, 0.30f), Vector3.one * 0.12f, accent);
    }

    private static void BuildColonialCells(Transform parent, Material body, Material membrane)
    {
        MakeSphere(parent, "Colony envelope", Vector3.zero, Vector3.one * 1.05f, membrane);
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.PI * 2f / 12f;
            Vector3 p = new Vector3(Mathf.Cos(a) * 0.36f, Mathf.Sin(a * 2f) * 0.12f, Mathf.Sin(a) * 0.36f);
            MakeSphere(parent, "Colony cell " + (i + 1), p, Vector3.one * 0.25f, body);
        }
        MakeSphere(parent, "Central matrix", Vector3.zero, Vector3.one * 0.18f, body);
    }

    private static void BuildFilament(Transform parent, Material body)
    {
        for (int i = 0; i < 22; i++)
        {
            float t = i / 21f;
            float a = t * Mathf.PI * 5f;
            Vector3 p = new Vector3(Mathf.Cos(a) * 0.28f, (t - 0.5f) * 1.45f, Mathf.Sin(a) * 0.28f);
            MakeSphere(parent, "Helical filament cell " + (i + 1), p, Vector3.one * 0.14f, body);
        }
    }

    private static void BuildDiatom(Transform parent, Material body)
    {
        MakeCylinder(parent, "Silica frustule", Vector3.zero, new Vector3(0.42f, 0.55f, 0.42f), body, Quaternion.identity);
        MakeSphere(parent, "Frustule end A", new Vector3(0f, 0.55f, 0f), new Vector3(0.42f, 0.15f, 0.42f), body);
        MakeSphere(parent, "Frustule end B", new Vector3(0f, -0.55f, 0f), new Vector3(0.42f, 0.15f, 0.42f), body);
        for (int i = -3; i <= 3; i++)
        {
            float y = i * 0.13f;
            MakeCylinder(parent, "Silica stria " + i, new Vector3(0f, y, 0f), new Vector3(0.44f, 0.018f, 0.44f), ColorMaterial(new Color(1f, 0.86f, 0.53f)), Quaternion.identity);
        }
    }

    private static void BuildFlagellate(Transform parent, Material body, Material flagella)
    {
        MakeSphere(parent, "Cell body", Vector3.zero, Vector3.one * 0.72f, body);
        MakeSphere(parent, "Pigment body", new Vector3(0.12f, 0.08f, 0.18f), Vector3.one * 0.28f, flagella);
        for (int strand = 0; strand < 2; strand++)
        {
            Vector3 start = new Vector3(strand == 0 ? -0.16f : 0.16f, 0.28f, 0.1f);
            for (int i = 0; i < 9; i++)
            {
                float t = (i + 1) / 9f;
                Vector3 p = start + new Vector3(Mathf.Sin(t * 5f + strand) * 0.16f, t * 0.92f, t * 0.12f);
                MakeSphere(parent, "Flagellum " + strand + " segment " + i, p, Vector3.one * 0.045f, flagella);
            }
        }
    }

    private static void BuildCellChain(Transform parent, Material body)
    {
        for (int i = 0; i < 9; i++)
        {
            Vector3 p = new Vector3(Mathf.Sin(i * 0.65f) * 0.12f, (i - 4) * 0.16f, 0f);
            MakeSphere(parent, "Cell chain segment " + i, p, Vector3.one * 0.19f, body);
        }
    }

    private static GameObject MakeSphere(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return obj;
    }

    private static GameObject MakeCylinder(Transform parent, string name, Vector3 position, Vector3 scale, Material material, Quaternion rotation)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localRotation = rotation;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return obj;
    }

    private static Material ColorMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        Material m = new Material(shader);
        m.color = color;
        return m;
    }

    private static Material LoadOrCreateMaterial(string name, Color color, Color emission)
    {
        string path = MaterialFolder + "/" + name.Replace(" ", "") + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        material = new Material(shader) { name = name, color = color };
        if (material.HasProperty("_EmissionColor") && emission.maxColorComponent > 0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission * 0.35f);
        }
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void EnsureMaterialFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/Scenes/Sarawak"))
            AssetDatabase.CreateFolder("Assets/Scenes", "Sarawak");
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder("Assets/Scenes/Sarawak", "GeneratedMaterials");
    }
}