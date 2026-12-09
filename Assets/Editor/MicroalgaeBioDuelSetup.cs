using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Adds a lightweight Bio-Duel training station to the open field scene.
/// </summary>
public static class MicroalgaeBioDuelSetup
{
    [MenuItem("Microalgae Hunter/Gameplay/Add Bio-Duel Training Station")]
    public static void AddBioDuelStation()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Stop Play Mode", "Stop Play Mode before adding the Bio-Duel station.", "OK");
            return;
        }

        GameObject existing = GameObject.Find("Bio-Duel Training Station");
        if (existing != null)
        {
            Selection.activeGameObject = existing;
            EditorUtility.DisplayDialog("Bio-Duel Already Added",
                "The Bio-Duel Training Station already exists in this scene. It has been selected.", "OK");
            return;
        }

        GameObject player = GameObject.Find("Sarawak Field Player");
        Vector3 position = player != null
            ? player.transform.position + player.transform.forward * 4f
            : new Vector3(0f, 1f, 0f);
        position.y += 1.05f;

        GameObject station = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Undo.RegisterCreatedObjectUndo(station, "Add Bio-Duel Training Station");
        station.name = "Bio-Duel Training Station";
        station.transform.position = position;
        station.transform.localScale = new Vector3(0.8f, 1.05f, 0.8f);

        Renderer renderer = station.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = new Color(0.08f, 0.28f, 0.25f);
                renderer.sharedMaterial = material;
            }
        }

        station.AddComponent<MicroalgaeBioDuelStation>();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Selection.activeGameObject = station;

        EditorUtility.DisplayDialog("Bio-Duel Station Added",
            "A playable Bio-Duel training station has been added and the scene saved. In Play Mode, approach it and press E. The simulation is fictional and includes short scientific notes.",
            "OK");
    }
}
