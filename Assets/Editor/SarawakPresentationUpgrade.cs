using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Safe presentation pass for the existing Sarawak field scene.
/// Grounds the generated research buildings on the actual terrain and adds clear approach markers.
/// Does not rebuild or replace the scene.
/// </summary>
public static class SarawakPresentationUpgrade
{
    [MenuItem("Microalgae Hunter/Environment/Polish Island Presentation - Ground Labs + Wayfinding")]
    public static void PolishPresentation()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Stop Play Mode",
                "Stop Play Mode before applying the presentation upgrade.", "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded || !scene.name.Contains("SarawakFieldScene"))
        {
            EditorUtility.DisplayDialog("Open Sarawak Field Scene",
                "Open Assets/Scenes/Sarawak/SarawakFieldScene.unity first. No scene was changed.", "OK");
            return;
        }

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Terrain Missing",
                "No Terrain was found in the active scene. No scene was changed.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Polish Island Presentation",
            "This safely grounds the GREEN LAB and field research centre on the terrain, then adds clear illuminated wayfinding markers. It does not rebuild the island or delete existing gameplay objects.",
            "Apply Upgrade", "Cancel"))
            return;

        int aligned = 0;
        aligned += GroundRoot("GREEN LAB - Sarawak Eco Research Centre", terrain);
        aligned += GroundRoot("Sarawak Field Research Outpost", terrain);

        CreateMarkerIfMissing("WAYFINDING - GREEN LAB", new Vector3(92f, 0f, -82f),
            "GREEN LAB  /  MICROSCOPY + ANALYSIS", new Color(0.20f, 0.85f, 0.62f), terrain);
        CreateMarkerIfMissing("WAYFINDING - RIVER", new Vector3(26f, 0f, 6f),
            "RIVER TRANSECT  /  FIELD SAMPLING", new Color(0.20f, 0.68f, 0.95f), terrain);
        CreateMarkerIfMissing("WAYFINDING - FIELD OUTPOST", new Vector3(0f, 0f, 22f),
            "FIELD OUTPOST  /  EXPEDITION START", new Color(0.92f, 0.72f, 0.30f), terrain);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Presentation Upgrade Complete",
            "Grounded " + aligned + " research building(s) and added island wayfinding markers. Existing terrain, river, samples and gameplay systems were preserved.",
            "OK");
    }

    private static int GroundRoot(string objectName, Terrain terrain)
    {
        GameObject root = GameObject.Find(objectName);
        if (root == null) return 0;

        Vector3 p = root.transform.position;
        float ground = terrain.SampleHeight(new Vector3(p.x, p.y, p.z));
        root.transform.position = new Vector3(p.x, ground, p.z);
        EditorUtility.SetDirty(root);
        return 1;
    }

    private static void CreateMarkerIfMissing(string objectName, Vector3 position,
        string label, Color accent, Terrain terrain)
    {
        if (GameObject.Find(objectName) != null) return;

        GameObject root = new GameObject(objectName);
        position.y = terrain.SampleHeight(position);
        root.transform.position = position;
        GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        post.name = "Marker Post";
        post.transform.SetParent(root.transform, false);
        post.transform.localPosition = new Vector3(0f, 1.25f, 0f);
        post.transform.localScale = new Vector3(0.12f, 1.25f, 0.12f);
        Collider postCollider = post.GetComponent<Collider>();
        if (postCollider != null) Object.DestroyImmediate(postCollider);

        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = "Direction Plate";
        plate.transform.SetParent(root.transform, false);
        plate.transform.localPosition = new Vector3(0f, 2.45f, 0f);
        plate.transform.localScale = new Vector3(2.8f, 0.65f, 0.16f);
        Collider plateCollider = plate.GetComponent<Collider>();
        if (plateCollider != null) Object.DestroyImmediate(plateCollider);

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader != null)
        {
            Material material = new Material(shader);
            material.color = accent;
            plate.GetComponent<Renderer>().sharedMaterial = material;
            post.GetComponent<Renderer>().sharedMaterial = material;
        }

        GameObject textObject = new GameObject("Wayfinding Label");
        textObject.transform.SetParent(root.transform, false);
        textObject.transform.localPosition = new Vector3(0f, 2.45f, -0.095f);
        textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = label;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.fontSize = 48;
        text.characterSize = 0.045f;
        text.color = new Color(0.035f, 0.08f, 0.075f);
        text.fontStyle = FontStyle.Bold;

        GameObject lamp = new GameObject("Marker Beacon");
        lamp.transform.SetParent(root.transform, false);
        lamp.transform.localPosition = new Vector3(0f, 3.05f, 0f);
        Light light = lamp.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = accent;
        light.intensity = 1.6f;
        light.range = 9f;
    }
}
