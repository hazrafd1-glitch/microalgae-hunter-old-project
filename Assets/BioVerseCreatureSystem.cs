using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BioVerseCreatureDefinition
{
    public string id;
    public string scientificName;
    public string displayName;
    public string group;
    public string habitat;
    [TextArea(2, 5)] public string researchFact;
    [TextArea(2, 4)] public string identificationNote;
    public string battleRole;
    public string abilityName;
    [TextArea(2, 5)] public string visualDesign;
    public string rarity = "Common";
    [Header("Growth and evolution")]
    public string nextEvolutionSpeciesId;
    [Min(1)] public int evolutionRequiredLevel = 10;
    [Min(0)] public int evolutionResearchCredits;
    [Range(1f, 3f)] public float matureScale = 1.35f;
}

[CreateAssetMenu(fileName = "BioVerseCreatureCatalog", menuName = "Microalgae Hunter/BioVerse Creature Catalog")]
public class BioVerseCreatureCatalog : ScriptableObject
{
    public List<BioVerseCreatureDefinition> creatures = new List<BioVerseCreatureDefinition>();

    public BioVerseCreatureDefinition Find(string speciesId)
    {
        if (string.IsNullOrEmpty(speciesId)) return null;
        return creatures.Find(item => item != null &&
            string.Equals(item.id, speciesId, StringComparison.OrdinalIgnoreCase));
    }
}

[Serializable]
public class BioVerseOwnedCreature
{
    public string instanceId;
    public string speciesId;
    public int level = 1;
    public int experience;
    public string companionName;
    [Range(0, 100)] public int bond = 50;
    [Range(0, 100)] public int vitality = 100;
    [Range(0, 100)] public int nutrition = 100;
    [Range(0, 100)] public int cultureCondition = 100;
    public long acquiredUtcTicks;
}

[DisallowMultipleComponent]
public class BioVerseCreatureCollection : MonoBehaviour
{
    private const string SaveKey = "MicroalgaeHunter.BioVerse.CreatureCollection.v1";
    public BioVerseCreatureCatalog catalog;
    [SerializeField] private List<BioVerseOwnedCreature> ownedCreatures = new List<BioVerseOwnedCreature>();

    [Serializable]
    private class SaveData
    {
        public int schemaVersion = 1;
        public List<BioVerseOwnedCreature> ownedCreatures = new List<BioVerseOwnedCreature>();
    }

    public IReadOnlyList<BioVerseOwnedCreature> OwnedCreatures { get { return ownedCreatures; } }

    private void Awake() { Load(); }

    public bool TryGetDefinition(string speciesId, out BioVerseCreatureDefinition definition)
    {
        definition = catalog != null ? catalog.Find(speciesId) : null;
        return definition != null;
    }

    public BioVerseOwnedCreature AddCreature(string speciesId)
    {
        BioVerseCreatureDefinition definition;
        if (!TryGetDefinition(speciesId, out definition))
        {
            Debug.LogWarning("BioVerse: species ID not found in assigned catalog: " + speciesId, this);
            return null;
        }

        BioVerseOwnedCreature creature = new BioVerseOwnedCreature
        {
            instanceId = Guid.NewGuid().ToString("N"),
            speciesId = definition.id,
            level = 1,
            experience = 0,
            vitality = 100,
            nutrition = 100,
            cultureCondition = 100,
            acquiredUtcTicks = DateTime.UtcNow.Ticks
        };
        ownedCreatures.Add(creature);
        Save();
        BioVerseMissionSystem missions = FindFirstObjectByType<BioVerseMissionSystem>();
        if (missions != null) missions.Record(BioVerseMissionObjective.CollectCreature, definition.id);
        return creature;
    }

    /// <summary>Changes an owned creature to a verified catalogue species ID while preserving its instance and progression.</summary>
    public bool TryEvolveCreature(string instanceId, string nextSpeciesId)
    {
        BioVerseOwnedCreature creature = FindOwned(instanceId);
        BioVerseCreatureDefinition nextDefinition;
        if (creature == null || !TryGetDefinition(nextSpeciesId, out nextDefinition)) return false;
        if (string.Equals(creature.speciesId, nextDefinition.id, StringComparison.OrdinalIgnoreCase)) return false;
        creature.speciesId = nextDefinition.id;
        Save();
        return true;
    }

    public bool TryEvolveCreatureWithRequirements(string instanceId, int availableResearchCredits, out int creditsToSpend)
    {
        creditsToSpend = 0;
        BioVerseOwnedCreature creature = FindOwned(instanceId);
        BioVerseCreatureDefinition current;
        if (creature == null || !TryGetDefinition(creature.speciesId, out current)) return false;
        if (string.IsNullOrEmpty(current.nextEvolutionSpeciesId) ||
            creature.level < current.evolutionRequiredLevel ||
            creature.bond < 60 ||
            !TryGetDefinition(current.nextEvolutionSpeciesId, out _)) return false;
        if (availableResearchCredits < current.evolutionResearchCredits) return false;
        creditsToSpend = current.evolutionResearchCredits;
        return TryEvolveCreature(instanceId, current.nextEvolutionSpeciesId);
    }

    public float GetGrowthScale(BioVerseOwnedCreature creature)
    {
        if (creature == null) return 1f;
        BioVerseCreatureDefinition definition;
        if (!TryGetDefinition(creature.speciesId, out definition)) return 1f;
        float progress = Mathf.Clamp01((creature.level - 1) / 49f);
        return Mathf.Lerp(1f, Mathf.Max(1f, definition.matureScale), progress);
    }

    public bool AddBond(string instanceId, int amount)
    {
        BioVerseOwnedCreature creature = FindOwned(instanceId);
        if (creature == null || amount == 0) return false;
        creature.bond = Mathf.Clamp(creature.bond + amount, 0, 100);
        Save();
        return true;
    }

    public bool CareCreature(string instanceId, int nutritionChange, int conditionChange, int vitalityChange)
    {
        BioVerseOwnedCreature creature = FindOwned(instanceId);
        if (creature == null) return false;
        creature.nutrition = Mathf.Clamp(creature.nutrition + nutritionChange, 0, 100);
        creature.cultureCondition = Mathf.Clamp(creature.cultureCondition + conditionChange, 0, 100);
        creature.vitality = Mathf.Clamp(creature.vitality + vitalityChange, 0, 100);
        Save();
        return true;
    }

    public bool AddExperience(string instanceId, int amount)
    {
        BioVerseOwnedCreature creature = FindOwned(instanceId);
        if (creature == null || amount <= 0) return false;
        creature.experience += amount;
        while (creature.level < 50 && creature.experience >= creature.level * 100)
        {
            creature.experience -= creature.level * 100;
            creature.level++;
        }
        Save();
        return true;
    }

    public int CountSpecies(string speciesId)
    {
        int count = 0;
        for (int i = 0; i < ownedCreatures.Count; i++)
            if (ownedCreatures[i] != null && ownedCreatures[i].speciesId == speciesId) count++;
        return count;
    }

    public BioVerseOwnedCreature FindOwned(string instanceId)
    {
        if (string.IsNullOrEmpty(instanceId)) return null;
        return ownedCreatures.Find(item => item != null && item.instanceId == instanceId);
    }

    public void Save()
    {
        SaveData data = new SaveData { ownedCreatures = ownedCreatures };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrEmpty(json)) return;
        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data != null && data.ownedCreatures != null) ownedCreatures = data.ownedCreatures;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("BioVerse creature save could not be read: " + exception.Message, this);
        }
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() { Save(); }
}
