#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Checks imported BLACKWATER researcher prefabs before they are used in the
/// generated rescue bay. This validates asset structure only; it does not
/// certify visual quality or replace an in-Unity appearance review.
/// </summary>
public static class BlackwaterResearcherPrefabValidator
{
    private static readonly string[] ResearcherPrefabNames =
    {
        "DrLiyana", "DrHafiz", "DrMeiLin", "DrArman"
    };

    private const string PrefabFolder = "Assets/Characters/Researchers/";

    [MenuItem("Microalgae Hunter/Characters/Validate BLACKWATER Researcher Prefabs")]
    public static void ValidateResearcherPrefabs()
    {
        int ready = 0;
        int needsWork = 0;
        StringBuilder report = new StringBuilder();
        report.AppendLine("BLACKWATER RESEARCHER PREFAB CHECK");
        report.AppendLine("Structure checks only — review appearance and animation in Unity.");
        report.AppendLine();

        foreach (string researcherName in ResearcherPrefabNames)
        {
            string assetPath = PrefabFolder + researcherName + ".prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

            if (prefab == null)
            {
                needsWork++;
                report.AppendLine("[MISSING] " + researcherName +
                    " — expected " + assetPath);
                Debug.LogWarning("[Microalgae Hunter] Missing researcher prefab: " + assetPath);
                continue;
            }

            List<string> issues = new List<string>();
            Animator[] animators = prefab.GetComponentsInChildren<Animator>(true);
            Animator humanoidAnimator = null;

            foreach (Animator animator in animators)
            {
                if (animator != null && animator.isHuman)
                {
                    humanoidAnimator = animator;
                    break;
                }
            }

            if (humanoidAnimator == null)
            {
                issues.Add("no Humanoid Animator found");
            }
            else if (humanoidAnimator.GetBoneTransform(HumanBodyBones.Head) == null)
            {
                issues.Add("Humanoid rig has no mapped Head bone");
            }

            SkinnedMeshRenderer[] skinnedMeshes =
                prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (skinnedMeshes.Length == 0)
            {
                issues.Add("no SkinnedMeshRenderer found");
            }
            else
            {
                bool hasUsableMesh = false;
                bool hasAssignedMaterial = false;

                foreach (SkinnedMeshRenderer renderer in skinnedMeshes)
                {
                    if (renderer.sharedMesh != null)
                        hasUsableMesh = true;

                    foreach (Material material in renderer.sharedMaterials)
                    {
                        if (material != null)
                            hasAssignedMaterial = true;
                    }
                }

                if (!hasUsableMesh)
                    issues.Add("skinned renderers have no mesh assigned");
                if (!hasAssignedMaterial)
                    issues.Add("no material is assigned to the skinned renderers");
            }

            if (issues.Count == 0)
            {
                ready++;
                report.AppendLine("[STRUCTURE OK] " + researcherName +
                    " — Humanoid rig, Head bone, skinned mesh and material assignments found.");
                Debug.Log("[Microalgae Hunter] Researcher prefab structure OK: " + assetPath, prefab);
            }
            else
            {
                needsWork++;
                report.AppendLine("[NEEDS REVIEW] " + researcherName + " — " +
                    string.Join("; ", issues.ToArray()) + ".");
                Debug.LogWarning("[Microalgae Hunter] Researcher prefab needs review: " +
                    assetPath + " — " + string.Join("; ", issues.ToArray()), prefab);
            }
        }

        report.AppendLine();
        report.AppendLine("Structurally ready: " + ready + " / " + ResearcherPrefabNames.Length);
        report.AppendLine("Missing or needing review: " + needsWork);
        report.AppendLine();
        report.AppendLine("A passing result does not confirm realistic faces, correct clothing fit,");
        report.AppendLine("natural animation, correct scale, good lighting or acceptable performance.");
        report.AppendLine("Open each prefab and inspect it in the scene before release.");

        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog(
            "BLACKWATER Researcher Prefab Check",
            "Structurally ready: " + ready + " / " + ResearcherPrefabNames.Length +
            "\nMissing or needing review: " + needsWork +
            "\n\nThe full checklist is in the Console.",
            "OK");
    }
}
#endif
