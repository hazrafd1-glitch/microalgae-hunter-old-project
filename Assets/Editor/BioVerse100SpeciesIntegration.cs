using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Safely connects the generated 100-species resource catalog to the active
/// scene's existing collection, scan targets and companion systems.
/// Existing owned individuals are retained and their species IDs are migrated.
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
        foreach (BioVerseOwnedCreature owned in manager.OwnedCreatures)
            if (owned != null) manager.RegisterDiscovery(owned.speciesId);
        manager.Save();

        BioVerseCollectionTerminal terminal = manager.GetComponent<BioVerseCollectionTerminal>();
        if (terminal == null)
            terminal = Undo.AddComponent<BioVerseCollectionTerminal>(manager.gameObject);
        terminal.collection = manager;

        BioVerseCompanionPanel companionPanel = manager.GetComponent<BioVerseCompanionPanel>();
        if (companionPanel == null)
            companionPanel = Undo.AddComponent<BioVerseCompanionPanel>(manager.gameObject);

        BioVerseIslandCareSystem island = UnityEngine.Object.FindFirstObjectByType<BioVerseIslandCareSystem>();
        if (island == null)
            island = Undo.AddComponent<BioVerseIslandCareSystem>(manager.gameObject);

        BioVerseCollectionMilestoneSystem milestones =
            UnityEngine.Object.FindFirstObjectByType<BioVerseCollectionMilestoneSystem>();
        if (milestones == null)
            milestones = Undo.AddComponent<BioVerseCollectionMilestoneSystem>(manager.gameObject);

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(terminal);
        EditorUtility.SetDirty(companionPanel);
        EditorUtility.SetDirty(island);
        EditorUtility.SetDirty(milestones);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = manager.gameObject;

        EditorUtility.DisplayDialog("BioVerse 100-Species System Integrated",
            "100-species catalog assigned.\n" +
            "Existing owned individuals migrated: " + migratedOwned + "\n" +
            "Existing field scan targets migrated: " + migratedScans + "\n\n" +
            "B = Collection Terminal | Companion panel = on-screen button.\n" +
            "Save the active scene (Ctrl+S) to keep the scene setup. Existing objects were preserved.",
            "Excellent");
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