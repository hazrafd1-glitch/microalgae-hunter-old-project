using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Source-level scene audit for the generated Sarawak expedition environment.
/// Reports missing scene systems and placeholder asset dependencies without
/// changing the open scene or pretending to judge visual realism automatically.
/// </summary>
public static class SarawakEnvironmentValidator
{
    [MenuItem("Microalgae Hunter/Environment/Validate Sarawak Environment")]
    public static void ValidateEnvironment()
    {
        Scene scene = SceneManager.GetActiveScene();
        StringBuilder report = new StringBuilder();
        int passed = 0;
        int warnings = 0;
        int failed = 0;

        report.AppendLine("SARAWAK ENVIRONMENT VALIDATION");
        report.AppendLine("Scene: " + scene.name);
        report.AppendLine("This audit checks scene structure and asset references, not visual quality.");
        report.AppendLine();

        if (!scene.IsValid() || string.IsNullOrEmpty(scene.path))
        {
            Add(report, "FAIL", "The active scene is not saved as an asset.", ref passed, ref warnings, ref failed);
            Show(report, passed, warnings, failed);
            return;
        }

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null)
        {
            Add(report, "FAIL", "No Terrain component was found.", ref passed, ref warnings, ref failed);
        }
        else
        {
            TerrainData data = terrain.terrainData;
            if (data == null)
                Add(report, "FAIL", "Terrain has no TerrainData asset.", ref passed, ref warnings, ref failed);
            else
            {
                Add(report, "PASS", "TerrainData assigned; size " + data.size + ".", ref passed, ref warnings, ref failed);
                if (data.terrainLayers == null || data.terrainLayers.Length == 0)
                    Add(report, "FAIL", "Terrain has no painted TerrainLayer.", ref passed, ref warnings, ref failed);
                else
                {
                    int texturedLayers = 0;
                    foreach (TerrainLayer layer in data.terrainLayers)
                        if (layer != null && layer.diffuseTexture != null) texturedLayers++;
                    if (texturedLayers == data.terrainLayers.Length)
                        Add(report, "PASS", texturedLayers + " terrain layer(s) have diffuse textures.", ref passed, ref warnings, ref failed);
                    else
                        Add(report, "WARN", "One or more terrain layers are missing diffuse textures.", ref passed, ref warnings, ref failed);
                }
            }
        }

        CheckObject("Sarawak Main River - Northwest to Southeast", report, ref passed, ref warnings, ref failed, true);
        CheckObject("Sarawak Riverbank Rocks", report, ref passed, ref warnings, ref failed, true);
        CheckObject("Borneo Wooden River Bridge", report, ref passed, ref warnings, ref failed, true);
        CheckObject("Borneo Riverbank Forest Trail", report, ref passed, ref warnings, ref failed, true);
        CheckObject("Sarawak Field Research Outpost", report, ref passed, ref warnings, ref failed, true);
        CheckObject("GREEN LAB - Sarawak Eco Research Centre", report, ref passed, ref warnings, ref failed, true);
        CheckObject("RESTRICTED - Blackwater Bio Experiment Facility", report, ref passed, ref warnings, ref failed, true);
        CheckObject("Tidal Mangrove Reserve - Mission 03", report, ref passed, ref warnings, ref failed, true);
        CheckObject("Sarawak Wildlife - Observation Only", report, ref passed, ref warnings, ref failed, true);

        GameObject vegetation = FindRootByPrefix("Borneo Tropical Vegetation");
        if (vegetation == null)
            Add(report, "FAIL", "Generated Borneo vegetation root is missing.", ref passed, ref warnings, ref failed);
        else
        {
            int plantCount = vegetation.transform.childCount;
            if (plantCount >= 80)
                Add(report, "PASS", "Vegetation root contains " + plantCount + " placed prefab instances.", ref passed, ref warnings, ref failed);
            else
                Add(report, "WARN", "Vegetation root contains only " + plantCount + " placed prefab instances; check imported vegetation assets.", ref passed, ref warnings, ref failed);
        }

        MeshRenderer riverRenderer = null;
        GameObject river = GameObject.Find("Sarawak Main River - Northwest to Southeast");
        if (river != null)
        {
            riverRenderer = river.GetComponent<MeshRenderer>();
            MeshFilter filter = river.GetComponent<MeshFilter>();
            if (riverRenderer != null && filter != null && filter.sharedMesh != null)
                Add(report, "PASS", "River mesh and renderer are assigned.", ref passed, ref warnings, ref failed);
            else
                Add(report, "FAIL", "River object is missing its mesh or renderer.", ref passed, ref warnings, ref failed);
            if (riverRenderer != null && riverRenderer.sharedMaterial != null)
            {
                Material water = riverRenderer.sharedMaterial;
                if (water.renderQueue >= 3000)
                    Add(report, "PASS", "River material is configured for a transparent render queue.", ref passed, ref warnings, ref failed);
                else
                    Add(report, "WARN", "River material is not using a transparent render queue; inspect shader compatibility.", ref passed, ref warnings, ref failed);
            }
        }

        Light sun = RenderSettings.sun;
        if (sun == null)
            Add(report, "WARN", "RenderSettings.sun is not assigned.", ref passed, ref warnings, ref failed);
        else
            Add(report, "PASS", "Directional sun is assigned to RenderSettings.", ref passed, ref warnings, ref failed);

        if (RenderSettings.skybox == null)
            Add(report, "WARN", "No skybox material is assigned in the active editor scene.", ref passed, ref warnings, ref failed);
        else
            Add(report, "PASS", "Skybox material is assigned: " + RenderSettings.skybox.name + ".", ref passed, ref warnings, ref failed);

        SarawakEnvironmentDirector director = Object.FindAnyObjectByType<SarawakEnvironmentDirector>();
        if (director == null)
            Add(report, "WARN", "Sarawak day/night and weather controller is missing.", ref passed, ref warnings, ref failed);
        else
            Add(report, "PASS", "Sarawak day/night and weather controller is present.", ref passed, ref warnings, ref failed);

        report.AppendLine();
        report.AppendLine("PASS: " + passed + "   WARN: " + warnings + "   FAIL: " + failed);
        report.AppendLine();
        report.AppendLine("A passing structural audit does not prove photorealism, correct scale, playable access, shader appearance, frame rate or runtime behaviour. Review the scene in Unity Play Mode and on the target PC.");
        Debug.Log(report.ToString());
        Show(report, passed, warnings, failed);
    }

    private static void CheckObject(string objectName, StringBuilder report,
        ref int passed, ref int warnings, ref int failed, bool required)
    {
        GameObject found = GameObject.Find(objectName);
        if (found != null)
            Add(report, "PASS", "Found: " + objectName + ".", ref passed, ref warnings, ref failed);
        else
            Add(report, required ? "FAIL" : "WARN", "Missing scene object: " + objectName + ".", ref passed, ref warnings, ref failed);
    }

    private static GameObject FindRootByPrefix(string prefix)
    {
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject root in roots)
            if (root != null && root.name.StartsWith(prefix)) return root;
        return null;
    }

    private static void Add(StringBuilder report, string status, string message,
        ref int passed, ref int warnings, ref int failed)
    {
        report.AppendLine("[" + status + "] " + message);
        if (status == "PASS") passed++;
        else if (status == "WARN") warnings++;
        else failed++;
    }

    private static void Show(StringBuilder report, int passed, int warnings, int failed)
    {
        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog(
            "Sarawak Environment Audit",
            "PASS: " + passed + "    WARN: " + warnings + "    FAIL: " + failed +
            "\\n\\nFull details have been written to the Unity Console. This is a structural audit, not a visual realism test.",
            "OK");
    }
}
