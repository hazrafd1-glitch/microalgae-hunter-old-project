using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Connects the generated 100-species resource catalog to the active scene.
/// v3: optional gameplay scripts are resolved by name at runtime, never compile-time. This file intentionally avoids compile-time dependencies on optional panel/island scripts.
/// Optional gameplay components are attached through reflection so this editor
/// tool still compiles when those optional scripts have not yet imported.
/// </summary>
public static class BioVerse100SpeciesIntegration
{
    [MenuItem("Microalgae Hunter/BioVerse/7. Integrate 100-Species Collection System")]
    public static void Integrate()
    {
        BioVerseCreatureCatalog fullCatalog =
            Resources.Load<BioVerseCreatureCatalog>("BioVerse100SpeciesCatalog");

        if (fullCatalog == null || fullCatalog.creatures == null || fullCatalog.creatures.Count != 100)
        {
            EditorUtility.DisplayDialog("100-Species Catalog Required",
                "Generate the 100-Species Catalog first. The resource must contain exactly 100 entries.", "OK");
            return;
        }

        BioVerseCreatureCollection manager = UnityEngine.Object.FindFirstObjectByType<BioVerseCreatureCollection>();
        if (manager == null)
        {
            GameObject host = new GameObject("BioVerse Creature Collection");
            Undo.RegisterCreatedObjectUndo(host, "Create BioVerse Collection Manager");
            manager = Undo.AddComponent<BioVerseCreatureCollection>(host);
        }

        BioVerseCreatureCatalog previousCatalog = manager.catalog;
        int migratedOwned = 0;
        int migratedScans = 0;

        if (previousCatalog != null && previousCatalog != fullCatalog)
        {
            foreach (BioVerseOwnedCreature owned in manager.OwnedCreatures)
            {
                if (owned == null) continue;
                BioVerseCreatureDefinition previous = previousCatalog.Find(owned.speciesId);
                if (previous == null) continue;
                BioVerseCreatureDefinition replacement = fullCatalog.Find(MakeId(previous.scientificName));
                if (replacement == null) continue;
                owned.speciesId = replacement.id;
                migratedOwned++;
            }
        }

        BioVerseFieldScanTarget[] scanTargets =
            UnityEngine.Object.FindObjectsByType<BioVerseFieldScanTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (BioVerseFieldScanTarget target in scanTargets)
        {
            if (target == null) continue;
            BioVerseCreatureDefinition oldDefinition =
                previousCatalog != null ? previousCatalog.Find(target.speciesId) : null;
            string candidateId = oldDefinition != null
                ? MakeId(oldDefinition.scientificName)
                : MakeId(target.speciesId.Replace("-", " "));
            BioVerseCreatureDefinition replacement = fullCatalog.Find(candidateId);
            if (replacement == null) continue;
            Undo.RecordObject(target, "Migrate BioVerse Field Scan Species");
            target.speciesId = replacement.id;
            EditorUtility.SetDirty(target);
            migratedScans++;
        }

        Undo.RecordObject(manager, "Assign BioVerse 100-Species Catalog");
        manager.catalog = fullCatalog;

        // Older/local collection scripts may not yet expose RegisterDiscovery.
        // Call it only when the method exists; collection data is otherwise preserved.
        MethodInfo registerDiscovery = typeof(BioVerseCreatureCollection).GetMethod(
            "RegisterDiscovery", BindingFlags.Instance | BindingFlags.Public);
        if (registerDiscovery != null)
        {
            foreach (BioVerseOwnedCreature owned in manager.OwnedCreatures)
                if (owned != null && !string.IsNullOrEmpty(owned.speciesId))
                    registerDiscovery.Invoke(manager, new object[] { owned.speciesId });
        }
        manager.Save();

        Component terminal = AddOptionalComponent(manager.gameObject, "BioVerseCollectionTerminal");
        Component companionPanel = AddOptionalComponent(manager.gameObject, "BioVerseCompanionPanel");
        Component island = AddOptionalComponent(manager.gameObject, "BioVerseIslandCareSystem");
        Component milestones = AddOptionalComponent(manager.gameObject, "BioVerseCollectionMilestoneSystem");

        SetReferenceIfPresent(terminal, "collection", manager);
        EditorUtility.SetDirty(manager);
        MarkDirty(terminal);
        MarkDirty(companionPanel);
        MarkDirty(island);
        MarkDirty(milestones);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = manager.gameObject;

        EditorUtility.DisplayDialog("BioVerse 100-Species System Integrated",
            "100-species catalog assigned.\n" +
            "Existing owned individuals migrated: " + migratedOwned + "\n" +
            "Existing field scan targets migrated: " + migratedScans + "\n\n" +
            "Optional components are added when their scripts are available.\n" +
            "Save the active scene (Ctrl+S) to keep the setup. Existing objects were preserved.",
            "Excellent");
    }

    private static Component AddOptionalComponent(GameObject host, string typeName)
    {
        Type found = FindType(typeName);
        if (found == null || !typeof(Component).IsAssignableFrom(found)) return null;
        Component existing = host.GetComponent(found);
        if (existing != null) return existing;
        return Undo.AddComponent(host, found);
    }

    private static Type FindType(string typeName)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type found = assembly.GetType(typeName);
            if (found != null) return found;
        }
        return null;
    }

    private static void SetReferenceIfPresent(Component component, string fieldName, object value)
    {
        if (component == null) return;
        FieldInfo field = component.GetType().GetField(fieldName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (field != null && field.FieldType.IsInstanceOfType(value))
            field.SetValue(component, value);
    }

    private static void MarkDirty(UnityEngine.Object target)
    {
        if (target != null) EditorUtility.SetDirty(target);
    }

    private static string MakeId(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        string id = value.ToLowerInvariant().Trim();
        id = id.Replace(" ", "_").Replace(".", "").Replace("-", "_");
        id = id.Replace("'", "").Replace(",", "").Replace("(", "").Replace(")", "");
        while (id.Contains("__")) id = id.Replace("__", "_");
        return id.Trim('_');
    }
}