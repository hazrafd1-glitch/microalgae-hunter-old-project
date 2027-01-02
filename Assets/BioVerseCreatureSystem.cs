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
