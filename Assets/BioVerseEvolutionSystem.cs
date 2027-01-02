using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BioVerseEvolutionCatalog", menuName = "Microalgae Hunter/BioVerse Evolution Catalog")]
public class BioVerseEvolutionCatalog : ScriptableObject
{
    public List<BioVerseEvolutionRule> rules = new List<BioVerseEvolutionRule>();

    public BioVerseEvolutionRule Find(string speciesId)
    {
        return rules.Find(rule => rule != null &&
            string.Equals(rule.fromSpeciesId, speciesId, StringComparison.OrdinalIgnoreCase));
    }
}

[Serializable]
public class BioVerseEvolutionRule
{
    public string fromSpeciesId;
    public string toSpeciesId;
    [Min(1)] public int requiredLevel = 5;
    [Min(0)] public int requiredCopies = 1;
    public string researchHint = "Complete field research to discover this evolution.";
}

public static class BioVerseEvolutionSystem
{
    public static bool CanEvolve(
        BioVerseCreatureCollection collection,
        BioVerseOwnedCreature owned,
        BioVerseEvolutionCatalog evolutionCatalog,
        out BioVerseEvolutionRule rule,
        out string reason)
    {
        rule = null;
        reason = "";

        if (collection == null || owned == null || evolutionCatalog == null)
        {
            reason = "Evolution data is not ready.";
            return false;
        }

        rule = evolutionCatalog.Find(owned.speciesId);
        if (rule == null)
        {
            reason = "This creature has no evolution path discovered yet.";
            return false;
        }
        if (string.IsNullOrEmpty(rule.toSpeciesId) || !collection.TryGetDefinition(rule.toSpeciesId, out _))
        {
            reason = "The next evolution form is not in the assigned creature catalogue.";
            return false;
        }
        if (owned.level < Mathf.Max(1, rule.requiredLevel))
        {
            reason = "Reach level " + rule.requiredLevel + " to evolve.";
            return false;
        }
        if (collection.CountSpecies(owned.speciesId) < Mathf.Max(1, rule.requiredCopies))
        {
            reason = "You need " + rule.requiredCopies + " owned copy/copies of this species.";
            return false;
        }

        return true;
    }

    public static bool TryEvolve(
        BioVerseCreatureCollection collection,
        string instanceId,
        BioVerseEvolutionCatalog evolutionCatalog,
        out string message)
    {
        message = "";
        if (collection == null)
        {
            message = "Creature collection is missing.";
            return false;
        }

        BioVerseOwnedCreature owned = collection.FindOwned(instanceId);
        BioVerseEvolutionRule rule;
        string reason;
        if (!CanEvolve(collection, owned, evolutionCatalog, out rule, out reason))
        {
            message = reason;
            return false;
        }

        if (!collection.TryEvolveCreature(instanceId, rule.toSpeciesId))
        {
            message = "Evolution could not be saved.";
            return false;
        }

        BioVerseCreatureDefinition evolved;
        collection.TryGetDefinition(rule.toSpeciesId, out evolved);
        message = "Evolution complete: " + (evolved != null ? evolved.displayName : rule.toSpeciesId) + "!";
        return true;
    }
}
