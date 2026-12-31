using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BioVerseCreatureMotionMenu
{
    private const string RootName = "BioVerse 12 Creature Showcase";

    [MenuItem("Microalgae Hunter/BioVerse/5. Add Idle Motion to Existing Showcase")]
    public static void AddIdleMotionToExistingShowcase()
    {
        GameObject root = GameObject.Find(RootName);

        if (root == null)
        {
            EditorUtility.DisplayDialog(
                "Showcase Not Found",
                "The object 'BioVerse 12 Creature Showcase' was not found in the active scene. Open the scene where you built the showcase first.",
                "OK");
            return;
        }

        int added = 0;
        int alreadyPresent = 0;

        Transform[] allChildren = root.GetComponentsInChildren<Transform>(true);
        foreach (Transform child in allChildren)
        {
            if (!child.name.EndsWith("3D Preview"))
                continue;

            if (child.GetComponent<BioVerseCreatureIdleMotion>() == null)
            {
                Undo.AddComponent<BioVerseCreatureIdleMotion>(child.gameObject);
                added++;
            }
            else
            {
                alreadyPresent++;
            }
        }

        EditorSceneManager.MarkSceneDirty(root.scene);

        EditorUtility.DisplayDialog(
            "BioVerse Creature Motion",
            "Idle motion added: " + added +
            "\nAlready had motion: " + alreadyPresent +
            "\nYour existing showcase and collection data were preserved.",
            "Great");
    }
}
