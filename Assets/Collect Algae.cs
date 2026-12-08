using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Handles one collectible microalgae sample and tracks field collection progress.
/// </summary>
public class CollectAlgae : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoCardUI;
    public GameObject promptTextUI;

    [Header("Sample")]
    public string sampleName = "Unknown Microalgae";
    [Tooltip("Optional stable save identity for this specimen, e.g. RIVER-A-CHLORELLA-01. Leave blank to use the legacy sample-name identity.")]
    public string persistentSampleId = "";
    [Tooltip("Freshwater, Brackish, Marine, or Peat Swamp")]
    public string habitatType = "Freshwater";
    [TextArea(2, 4)]
    public string habitatClue = "Search calm, sunlit freshwater near riverbanks and shallow pools.";
    [TextArea(2, 5)]
    public string learningNote = "Microalgae are microscopic photosynthetic organisms. Their presence and abundance depend on environmental conditions; a field observation alone cannot identify a species.";
    [TextArea(2, 4)]
    [Tooltip("Describe only a visible field clue; do not use this to claim a confirmed taxonomic identity.")]
    public string fieldMorphologyClue = "Visible morphology is not confirmed at this field stage. Use microscopy to compare cell shape, size, arrangement and diagnostic structures.";
    [TextArea(2, 4)]
    [Tooltip("A plain-language next step for the player at the GREEN LAB microscope.")]
    public string microscopyTask = "Prepare a slide and compare visible cell shape, arrangement and structures with the Species Codex. Record uncertainty when the evidence is insufficient.";
    [TextArea(2, 4)]
    public string identificationCaution = "A habitat clue or scanner reading cannot confirm a species. Reliable identification may require microscopy, expert review and molecular methods.";

    [Header("Field Measurements - Simulated Scenario Data")]
    [Tooltip("Illustrative values for gameplay and learning, not real field measurements.")]
    [Range(0f, 40f)] public float waterTemperatureC = 29f;
    [Range(0f, 14f)] public float pH = 7f;
    [Range(0f, 40f)] public float salinityPsu = 0.1f;
    [Range(0f, 500f)] public float turbidityNtu = 10f;

    [Min(0.1f)] public float interactDistance = 3.5f;

    private Transform playerTransform;
    private Camera playerCamera;
    private float nextCameraRetryTime;
    private static CollectAlgae activeReader;
    private static readonly HashSet<CollectAlgae> activeSamples = new HashSet<CollectAlgae>();
    private static int nearestSampleCacheFrame = -1;
    private static Transform nearestSampleCachePlayer;
    private static CollectAlgae cachedNearestSample;
    private static float cachedNearestSampleSqrDistance = float.MaxValue;
    private static int collectedCount;
    private static string latestCollectionMessage = "";
    private static readonly List<string> fieldJournalEntries = new List<string>();
    private static readonly List<string> fieldObservationEntries = new List<string>();
    private static readonly List<string> wildlifeObservationEntries = new List<string>();
    private static readonly List<string> riverTransectEntries = new List<string>();
    private static readonly List<string> researcherRescueEntries = new List<string>();
    private static readonly HashSet<string> rescuedResearcherRecordIds = new HashSet<string>();
    private static readonly HashSet<string> recordedRiverTransects = new HashSet<string>();
    private static readonly HashSet<string> expeditionRiverTransectIds = new HashSet<string>();
    private const string FieldJournalSaveKey = "MicroalgaeHunter.FieldJournal.v1";
    private const string ExpeditionGenerationKey = "MicroalgaeHunter.ExpeditionGeneration";
    private static bool fieldJournalLoaded;
    [System.Serializable]
    private class FieldJournalSave
    {
        public int schemaVersion;
        public string[] samples;
        public string[] fieldObservations;
        public string[] wildlifeObservations;
        public string[] riverTransects;
        public string[] researcherRescueRecords;
        public string[] rescuedResearcherRecordIds;
        public string[] collectedSampleNames;
        public string[] collectedSampleKeys;
        public string[] expeditionCollectedSampleKeys;
        public string[] expeditionWildlifeObservationKeys;
        public string[] riverTransectIds;
        public string[] expeditionRiverTransectIds;
    }
    private static readonly HashSet<string> collectedSampleNames = new HashSet<string>();
    private static readonly HashSet<string> collectedSampleKeys = new HashSet<string>();
    private static readonly HashSet<string> expeditionCollectedSampleKeys = new HashSet<string>();
    private static readonly HashSet<string> expeditionWildlifeObservationKeys = new HashSet<string>();
    private static bool fieldJournalOpen;
    private static Vector2 fieldJournalScrollPosition;
    private static Vector2 fallbackCardScrollPosition;
    private static float latestCollectionMessageTime;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private bool collected;
    public bool IsCollected { get { return collected; } }
    private bool measurementOnly;
    private float nextScannerObservationTime;
    private int registrationOrder;
    private static int nextRegistrationOrder;
    private GUIStyle fieldLogPanelStyle;
    private GUIStyle fieldLogMessageStyle;
    private GUIStyle journalHeadingStyle;
    private GUIStyle journalBodyStyle;
    private GUIStyle journalOverviewStyle;
    private GUIStyle habitatGuideTitleStyle;
    private GUIStyle habitatGuideBodyStyle;
    private GUIStyle fallbackPromptStyle;
    private GUIStyle fallbackCardTitleStyle;
    private GUIStyle fallbackCardBodyStyle;
    private GUIStyle fallbackCardButtonStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;


    private static void LoadFieldJournal()
    {
        if (fieldJournalLoaded) return;
        fieldJournalLoaded = true;
        if (!PlayerPrefs.HasKey(FieldJournalSaveKey)) return;
        FieldJournalSave save;
        string json = PlayerPrefs.GetString(FieldJournalSaveKey, "");
        if (string.IsNullOrWhiteSpace(json)) return;
        try
        {
            save = JsonUtility.FromJson<FieldJournalSave>(json);
        }
        catch (System.Exception exception)
        {
            PreserveDamagedFieldJournal(json, "The saved data could not be parsed. " + exception.Message);
            return;
        }
        if (save == null)
        {
            PreserveDamagedFieldJournal(json, "The saved data returned an empty journal object.");
            return;
        }
        RestoreEntries(fieldJournalEntries, save.samples);
        RestoreEntries(fieldObservationEntries, save.fieldObservations);
        RestoreEntries(wildlifeObservationEntries, save.wildlifeObservations);
        RestoreEntries(riverTransectEntries, save.riverTransects);
        RestoreEntries(researcherRescueEntries, save.researcherRescueRecords);
        if (save.rescuedResearcherRecordIds != null)
            foreach (string rescuedId in save.rescuedResearcherRecordIds)
                if (!string.IsNullOrWhiteSpace(rescuedId)) rescuedResearcherRecordIds.Add(rescuedId);
        if (save.collectedSampleNames != null)
            foreach (string savedName in save.collectedSampleNames)
                if (!string.IsNullOrWhiteSpace(savedName))
                {
                    collectedSampleNames.Add(savedName);
                    // Migrate older saves to the legacy-name key without losing collection history.
                    collectedSampleKeys.Add("name:" + savedName);
                }
        if (save.collectedSampleKeys != null)
            foreach (string savedKey in save.collectedSampleKeys)
                if (!string.IsNullOrWhiteSpace(savedKey)) collectedSampleKeys.Add(savedKey);
        bool migrateExpeditionKeys = save.expeditionCollectedSampleKeys == null;
        if (!migrateExpeditionKeys)
        {
            foreach (string savedKey in save.expeditionCollectedSampleKeys)
                if (!string.IsNullOrWhiteSpace(savedKey)) expeditionCollectedSampleKeys.Add(savedKey);
        }
        else
        {
            // Older saves used one permanent collected set. Treat it as the active
            // expedition once, then allow future expeditions to recollect specimens.
            foreach (string savedKey in collectedSampleKeys)
                expeditionCollectedSampleKeys.Add(savedKey);
        }
        if (save.expeditionWildlifeObservationKeys != null)
        {
            foreach (string observationKey in save.expeditionWildlifeObservationKeys)
                if (!string.IsNullOrWhiteSpace(observationKey)) expeditionWildlifeObservationKeys.Add(observationKey);
        }
        else
        {
            // Legacy saves contain lifetime sightings but no reliable expedition boundary.
            // Keep those records in the permanent archive without treating them as fresh
            // observations for this expedition's optional contract.
            expeditionWildlifeObservationKeys.Clear();
        }
        if (save.riverTransectIds != null)
            foreach (string stationId in save.riverTransectIds)
                if (!string.IsNullOrWhiteSpace(stationId)) recordedRiverTransects.Add(stationId);
        if (save.expeditionRiverTransectIds != null)
        {
            foreach (string stationId in save.expeditionRiverTransectIds)
                if (!string.IsNullOrWhiteSpace(stationId)) expeditionRiverTransectIds.Add(stationId);
        }
        else
        {
            // Preserve existing saves as already surveyed for their first loaded expedition.
            foreach (string stationId in recordedRiverTransects)
                expeditionRiverTransectIds.Add(stationId);
        }
        collectedCount = collectedSampleNames.Count;
        if (migrateExpeditionKeys || save.expeditionWildlifeObservationKeys == null || save.expeditionRiverTransectIds == null) SaveFieldJournal();
    }

    private static void PreserveDamagedFieldJournal(string rawSave, string reason)
    {
        const string backupKey = "MicroalgaeHunter.FieldJournal.v1.recovery_backup";
        // Preserve the original bytes before allowing the player to continue with a
        // clean journal. Never replace an earlier recovery copy automatically.
        if (!PlayerPrefs.HasKey(backupKey) || string.IsNullOrWhiteSpace(PlayerPrefs.GetString(backupKey, "")))
            PlayerPrefs.SetString(backupKey, rawSave ?? "");

        fieldJournalEntries.Clear();
        fieldObservationEntries.Clear();
        wildlifeObservationEntries.Clear();
        riverTransectEntries.Clear();
        researcherRescueEntries.Clear();
        rescuedResearcherRecordIds.Clear();
        collectedSampleNames.Clear();
        collectedSampleKeys.Clear();
        expeditionCollectedSampleKeys.Clear();
        expeditionWildlifeObservationKeys.Clear();
        recordedRiverTransects.Clear();
        expeditionRiverTransectIds.Clear();
        collectedCount = 0;

        // The untouched source is retained in the recovery key; the active key is
        // rewritten only after that backup has been stored.
        SaveFieldJournal();
        Debug.LogWarning("Field Journal save recovery: " + reason +
            " A backup of the original value was preserved in PlayerPrefs key '" +
            backupKey + "' and a clean journal was initialized.");
    }

    private static void RestoreEntries(List<string> target, string[] source)
    {
        target.Clear();
        if (source == null) return;
        for (int i = 0; i < source.Length; i++)
            if (!string.IsNullOrWhiteSpace(source[i])) target.Add(source[i]);
    }

    private static void SaveFieldJournal()
    {
        FieldJournalSave save = new FieldJournalSave
        {
            schemaVersion = 6,
            samples = fieldJournalEntries.ToArray(),
            fieldObservations = fieldObservationEntries.ToArray(),
            wildlifeObservations = wildlifeObservationEntries.ToArray(),
            riverTransects = riverTransectEntries.ToArray(),
            researcherRescueRecords = researcherRescueEntries.ToArray(),
            rescuedResearcherRecordIds = new string[rescuedResearcherRecordIds.Count],
            collectedSampleNames = new string[collectedSampleNames.Count],
            collectedSampleKeys = new string[collectedSampleKeys.Count],
            expeditionCollectedSampleKeys = new string[expeditionCollectedSampleKeys.Count],
            expeditionWildlifeObservationKeys = new string[expeditionWildlifeObservationKeys.Count],
            riverTransectIds = new string[recordedRiverTransects.Count],
            expeditionRiverTransectIds = new string[expeditionRiverTransectIds.Count]
        };
        rescuedResearcherRecordIds.CopyTo(save.rescuedResearcherRecordIds);
        collectedSampleNames.CopyTo(save.collectedSampleNames);
        collectedSampleKeys.CopyTo(save.collectedSampleKeys);
        expeditionCollectedSampleKeys.CopyTo(save.expeditionCollectedSampleKeys);
        expeditionWildlifeObservationKeys.CopyTo(save.expeditionWildlifeObservationKeys);
        recordedRiverTransects.CopyTo(save.riverTransectIds);
        expeditionRiverTransectIds.CopyTo(save.expeditionRiverTransectIds);
        PlayerPrefs.SetString(FieldJournalSaveKey, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Clears only this expedition's specimen collection locks. Lifetime Field Journal
    /// records and the permanent collected-specimen archive remain intact.
    /// </summary>
    public static void BeginNewExpedition()
    {
        LoadFieldJournal();
        expeditionCollectedSampleKeys.Clear();
        expeditionWildlifeObservationKeys.Clear();
        expeditionRiverTransectIds.Clear();
        PlayerPrefs.SetInt(ExpeditionGenerationKey, CurrentExpeditionGeneration + 1);
        PlayerPrefs.Save();
        activeSamples.Clear();
        CollectAlgae[] sceneSamples = FindObjectsOfType<CollectAlgae>();
        foreach (CollectAlgae sample in sceneSamples)
        {
            if (sample == null) continue;
            sample.collected = false;
            foreach (Renderer sampleRenderer in sample.GetComponentsInChildren<Renderer>())
                sampleRenderer.enabled = true;
            foreach (Collider sampleCollider in sample.GetComponentsInChildren<Collider>())
                sampleCollider.enabled = true;
            if (activeSamples.Add(sample))
                sample.registrationOrder = nextRegistrationOrder++;
        }
        InvalidateNearestSampleCache();
        SaveFieldJournal();
    }

    public static int CurrentExpeditionGeneration { get { return PlayerPrefs.GetInt(ExpeditionGenerationKey, 0); } }
    public static int CollectedSampleCount { get { LoadFieldJournal(); return collectedCount; } }
    public static int ExpeditionCollectedSampleCount { get { LoadFieldJournal(); return expeditionCollectedSampleKeys.Count; } }
    public static int WildlifeObservationCount { get { LoadFieldJournal(); return wildlifeObservationEntries.Count; } }
    public static int RiverTransectCount { get { LoadFieldJournal(); return riverTransectEntries.Count; } }
    public static int ExpeditionRiverTransectCount { get { LoadFieldJournal(); return expeditionRiverTransectIds.Count; } }

    public static void RecordRiverTransect(string stationId, string stationName, string habitatNote)
    {
        LoadFieldJournal();
        if (string.IsNullOrWhiteSpace(stationId)) return;
        string stableId = stationId.Trim();
        if (!expeditionRiverTransectIds.Add(stableId)) return;
        recordedRiverTransects.Add(stableId);
        string name = string.IsNullOrWhiteSpace(stationName) ? stableId : stationName.Trim();
        string note = string.IsNullOrWhiteSpace(habitatNote) ? "Habitat note not supplied." : habitatNote.Trim();
        riverTransectEntries.Add("EXPEDITION: " + CurrentExpeditionGeneration.ToString("000") +
            "\nSTATION ID: " + stableId + "\n" + name + "\nHABITAT: " + note +
            "\nMETHOD: Boat-based visual transect stop; no specimen collected." +
            "\nDATA STATUS: Training scenario observation only. No real water-quality measurement or species identification is implied.");
        SaveFieldJournal();
        latestCollectionMessage = "RIVER TRANSECT LOGGED — " + name;
        latestCollectionMessageTime = Time.unscaledTime;
    }

    public static string[] GetCollectedSampleRecords()
    {
        LoadFieldJournal();
        return fieldJournalEntries.ToArray();
    }

    /// <summary>
    /// Returns only secured specimen records created during the active expedition.
    /// Lifetime Field Journal history remains available through GetCollectedSampleRecords.
    /// </summary>
    public static string[] GetCurrentExpeditionSampleRecords()
    {
        LoadFieldJournal();
        string prefix = "\nSAMPLE ID: EXP-" + CurrentExpeditionGeneration.ToString("000") + "-";
        List<string> currentRecords = new List<string>();
        foreach (string record in fieldJournalEntries)
            if (!string.IsNullOrEmpty(record) && record.Contains(prefix))
                currentRecords.Add(record);
        return currentRecords.ToArray();
    }

    /// <summary>
    /// Counts distinct habitat labels consistently across campaign systems.
    /// Whitespace and letter casing do not create additional habitats.
    /// </summary>
    public static int CountDistinctHabitats(string[] records)
    {
        if (records == null || records.Length == 0) return 0;
        HashSet<string> habitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        foreach (string record in records)
        {
            if (string.IsNullOrEmpty(record)) continue;
            string[] lines = record.Split('\n');
            foreach (string line in lines)
            {
                if (!line.StartsWith("HABITAT:", System.StringComparison.OrdinalIgnoreCase)) continue;
                string habitat = line.Substring("HABITAT:".Length).Trim();
                if (!string.IsNullOrEmpty(habitat)) habitats.Add(habitat);
                break;
            }
        }
        return habitats.Count;
    }

    public static string[] GetRiverTransectRecords()
    {
        LoadFieldJournal();
        return riverTransectEntries.ToArray();
    }

    /// <summary>
    /// Returns only river transect observations recorded during the active expedition.
    /// The full archive remains available through GetRiverTransectRecords().
    /// </summary>
    public static string[] GetCurrentExpeditionRiverTransectRecords()
    {
        LoadFieldJournal();
        string prefix = "EXPEDITION: " + CurrentExpeditionGeneration.ToString("000");
        List<string> currentRecords = new List<string>();
        foreach (string record in riverTransectEntries)
            if (!string.IsNullOrEmpty(record) && record.StartsWith(prefix, System.StringComparison.Ordinal))
                currentRecords.Add(record);
        return currentRecords.ToArray();
    }

    /// <summary>Stores a permanent, de-duplicated story record when a named researcher is rescued.</summary>
    public static void RecordResearcherRescue(string researcherId, string researcherName, string role, string rescueNote)
    {
        LoadFieldJournal();
        if (string.IsNullOrWhiteSpace(researcherId)) return;
        string stableId = researcherId.Trim();
        if (!rescuedResearcherRecordIds.Add(stableId)) return;
        string name = string.IsNullOrWhiteSpace(researcherName) ? "Researcher" : researcherName.Trim();
        string researcherRole = string.IsNullOrWhiteSpace(role) ? "Research team member" : role.Trim();
        string note = string.IsNullOrWhiteSpace(rescueNote) ? "Returned safely to the research team." : rescueNote.Trim();
        researcherRescueEntries.Add(name + "\nROLE: " + researcherRole +
            "\nRESCUE STATUS: Safe — reunited with the research team." +
            "\nFIELD NOTE: " + note +
            "\nRECORD TYPE: Fictional campaign event; not a real-world personnel or incident report.");
        SaveFieldJournal();
        latestCollectionMessage = "RESEARCHER RESCUE ADDED TO FIELD JOURNAL — " + name.ToUpperInvariant();
        latestCollectionMessageTime = Time.unscaledTime;
    }

    public static string[] GetWildlifeObservationRecords()
    {
        LoadFieldJournal();
        return wildlifeObservationEntries.ToArray();
    }

    /// <summary>
    /// Returns sightings counted for the active expedition only.
    /// The permanent wildlife archive remains available through GetWildlifeObservationRecords().
    /// </summary>
    public static string[] GetCurrentExpeditionWildlifeObservationRecords()
    {
        LoadFieldJournal();
        return new List<string>(expeditionWildlifeObservationKeys).ToArray();
    }

    public static string[] GetFieldObservationRecords()
    {
        LoadFieldJournal();
        return fieldObservationEntries.ToArray();
    }

    /// <summary>
    /// Returns scanner and water-quality observations linked to sample IDs from the active
    /// expedition. The permanent observation archive remains available through
    /// GetFieldObservationRecords().
    /// </summary>
    public static string[] GetCurrentExpeditionFieldObservationRecords()
    {
        LoadFieldJournal();
        string sampleIdPrefix = "\nSAMPLE ID: EXP-" + CurrentExpeditionGeneration.ToString("000") + "-";
        List<string> currentObservations = new List<string>();
        foreach (string observation in fieldObservationEntries)
        {
            if (!string.IsNullOrEmpty(observation) && observation.Contains(sampleIdPrefix))
                currentObservations.Add(observation);
        }
        return currentObservations.ToArray();
    }

    /// <summary>
    /// Returns supporting field-context status for a secured specimen. These observations
    /// are not taxonomic confirmation and are never used to assign a species name.
    /// </summary>
    public static string GetSampleEvidenceSummary(string sampleRecord)
    {
        LoadFieldJournal();
        if (string.IsNullOrWhiteSpace(sampleRecord))
            return "FIELD CONTEXT: No secured specimen record is available.";

        string[] lines = sampleRecord.Split('\n');
        string sampleId = "";
        foreach (string line in lines)
        {
            if (line.StartsWith("SAMPLE ID: ", System.StringComparison.Ordinal))
            {
                sampleId = line.Substring("SAMPLE ID: ".Length).Trim();
                break;
            }
        }
        bool habitatLogged = sampleRecord.Contains("\nHABITAT: ");
        bool scannerLogged = false;
        bool waterContextLogged = false;

        // Expedition-scoped sample IDs prevent two specimens with the same display name
        // from inheriting one another's scanner or water-reading observations.
        if (!string.IsNullOrEmpty(sampleId))
        {
            string sampleIdLine = "\nSAMPLE ID: " + sampleId + "\n";
            foreach (string observation in fieldObservationEntries)
            {
                if (observation.Contains(sampleIdLine))
                {
                    if (observation.StartsWith("BIO-SCANNER SCREENING — ", System.StringComparison.Ordinal))
                        scannerLogged = true;
                    else if (observation.StartsWith("WATER-QUALITY OBSERVATION — ", System.StringComparison.Ordinal))
                        waterContextLogged = true;
                }

                if (scannerLogged && waterContextLogged) break;
            }
        }

        bool slideReviewed = MicroscopeStation.IsSampleRecordAnalysed(sampleRecord);
        string evidenceStage = scannerLogged && waterContextLogged
            ? "MULTI-SOURCE FIELD CONTEXT"
            : scannerLogged || waterContextLogged
                ? "SUPPORTING FIELD CONTEXT"
                : "FIELD RECORD ONLY";

        return "RESEARCH PROGRESS: " + (slideReviewed ? "GREEN LAB REVIEW COMPLETE" : evidenceStage) +
            "\nHabitat: " + (habitatLogged ? "logged" : "not logged") +
            "  |  Bio-scan: " + (scannerLogged ? "logged" : "not logged") +
            "  |  Water reading: " + (waterContextLogged ? "logged" : "not logged") +
            "\nMicroscope slide: " + (slideReviewed ? "reviewed" : "pending") +
            "\nContext and training review do not confirm species identity or toxin status.";
    }

    public static void RecordWildlifeObservation(string entry)
    {
        LoadFieldJournal();
        if (string.IsNullOrWhiteSpace(entry)) return;

        // Lifetime archive and expedition contract progress are deliberately separate:
        // the same valid sighting can count again on a later expedition, but not repeatedly
        // while the player scans the same animal during the current expedition.
        bool newExpeditionObservation = expeditionWildlifeObservationKeys.Add(entry);
        bool newLifetimeRecord = !wildlifeObservationEntries.Contains(entry);
        if (newLifetimeRecord)
            wildlifeObservationEntries.Add(entry);

        if (!newExpeditionObservation && !newLifetimeRecord) return;
        SaveFieldJournal();
        if (newExpeditionObservation)
            SarawakFieldCoordinator.RecordExpeditionWildlifeObservation(entry);
        latestCollectionMessage = newLifetimeRecord
            ? "WILDLIFE OBSERVATION LOGGED"
            : "WILDLIFE SIGHTING RECORDED FOR THIS EXPEDITION";
        latestCollectionMessageTime = Time.unscaledTime;
    }

    private string GetSafeSampleName()
    {
        if (!string.IsNullOrWhiteSpace(sampleName)) return sampleName.Trim();
        if (gameObject != null && !string.IsNullOrWhiteSpace(gameObject.name))
            return gameObject.name.Trim();
        return "Unknown Microalgae";
    }

    private string GetPersistentSampleKey()
    {
        string stableId = string.IsNullOrWhiteSpace(persistentSampleId)
            ? "name:" + GetSafeSampleName()
            : "id:" + persistentSampleId.Trim();
        return stableId;
    }

    private string GetFieldSampleId()
    {
        string specimenIdentity = string.IsNullOrWhiteSpace(persistentSampleId)
            ? "FIELD-" + registrationOrder.ToString("000")
            : persistentSampleId.Trim();
        return "EXP-" + CurrentExpeditionGeneration.ToString("000") + "-" + specimenIdentity;
    }

    private void OnEnable()
    {
        LoadFieldJournal();
        if (activeSamples.Count == 0)
        {
            nextRegistrationOrder = 0;
            latestCollectionMessage = "";
            latestCollectionMessageTime = 0f;
            fieldJournalOpen = false;
        }

        collected = expeditionCollectedSampleKeys.Contains(GetPersistentSampleKey());
        if (!collected && activeSamples.Add(this))
        {
            registrationOrder = nextRegistrationOrder++;
            InvalidateNearestSampleCache();
        }
        else if (collected)
        {
            foreach (Renderer sampleRenderer in GetComponentsInChildren<Renderer>())
                sampleRenderer.enabled = false;
            foreach (Collider sampleCollider in GetComponentsInChildren<Collider>())
                sampleCollider.enabled = false;
        }
    }

    private void Start()
    {
        CachePlayerCamera();
        if (infoCardUI != null) infoCardUI.SetActive(false);
        if (promptTextUI != null) promptTextUI.SetActive(false);
    }

    private void CreateWaypointBeacon()
    {
        if (transform.Find("Sample_Waypoint_Beam") != null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;

        Material beaconMaterial = new Material(shader);
        beaconMaterial.color = new Color(0.08f, 1f, 0.72f);
        if (beaconMaterial.HasProperty("_EmissionColor"))
        {
            beaconMaterial.EnableKeyword("_EMISSION");
            beaconMaterial.SetColor("_EmissionColor", new Color(0.05f, 1f, 0.65f) * 2.5f);
        }

        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "Sample_Waypoint_Beam";
        beam.transform.SetParent(transform, false);
        beam.transform.localPosition = new Vector3(0f, 2.0f, 0f);
        beam.transform.localScale = new Vector3(0.12f, 1.5f, 0.12f);
        Collider beamCollider = beam.GetComponent<Collider>();
        if (beamCollider != null) Destroy(beamCollider);
        beam.GetComponent<Renderer>().material = beaconMaterial;

        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        beacon.name = "Sample_Waypoint_Orb";
        beacon.transform.SetParent(transform, false);
        beacon.transform.localPosition = new Vector3(0f, 3.7f, 0f);
        beacon.transform.localScale = Vector3.one * 0.65f;
        Collider beaconCollider = beacon.GetComponent<Collider>();
        if (beaconCollider != null) Destroy(beaconCollider);
        beacon.GetComponent<Renderer>().material = beaconMaterial;
    }

    private void Update()
    {
        CachePlayerCamera();
        if (playerTransform == null) return;

        if (GetHudOwner() == this && JournalPressed())
            fieldJournalOpen = !fieldJournalOpen;

        if (activeReader != null)
        {
            if (activeReader == this)
            {
                if (InteractPressed())
                    CloseInfoCard();
                else if (CancelPressed())
                    CancelInfoCard();
            }
            SetPromptVisible(false);
            return;
        }

        if (Time.timeScale <= 0f)
        {
            SetPromptVisible(false);
            return;
        }

        bool canInteract = IsAimedAtByPlayer();

        SetPromptVisible(canInteract);

        if (canInteract && InteractPressed())
            OpenInfoCard();
    }

    private bool IsAimedAtByPlayer()
    {
        if (playerCamera == null || collected || Time.timeScale <= 0f)
            return false;

        float range = Mathf.Max(0.1f, interactDistance);
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            return false;

        // Only the specimen under the centre reticle receives E. This prevents a
        // nearby sample from stealing input intended for a door, NPC or lab station.
        return hit.collider.GetComponentInParent<CollectAlgae>() == this;
    }

    private static void InvalidateNearestSampleCache()
    {
        nearestSampleCacheFrame = -1;
        nearestSampleCachePlayer = null;
        cachedNearestSample = null;
        cachedNearestSampleSqrDistance = float.MaxValue;
    }

    private void CachePlayerCamera()
    {
        if (playerCamera != null && playerCamera.gameObject.activeInHierarchy) return;
        if (Time.unscaledTime < nextCameraRetryTime) return;
        nextCameraRetryTime = Time.unscaledTime + 2f;
        playerCamera = Camera.main;
        playerTransform = playerCamera != null ? playerCamera.transform : null;
    }

    private CollectAlgae FindNearestSample()
    {
        if (nearestSampleCacheFrame == Time.frameCount &&
            nearestSampleCachePlayer == playerTransform)
            return cachedNearestSample;

        cachedNearestSample = null;
        cachedNearestSampleSqrDistance = float.MaxValue;
        Vector3 playerPosition = playerTransform.position;

        foreach (CollectAlgae sample in activeSamples)
        {
            if (sample == null || sample.collected) continue;

            float sqrDistance = (sample.transform.position - playerPosition).sqrMagnitude;
            float interactionRange = Mathf.Max(0.1f, sample.interactDistance);
            if (sqrDistance <= interactionRange * interactionRange &&
                sqrDistance < cachedNearestSampleSqrDistance)
            {
                cachedNearestSampleSqrDistance = sqrDistance;
                cachedNearestSample = sample;
            }
        }

        nearestSampleCachePlayer = playerTransform;
        nearestSampleCacheFrame = Time.frameCount;
        return cachedNearestSample;
    }

    private bool JournalPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.J);
#endif
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private bool CancelPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private void SetPromptVisible(bool visible)
    {
        if (promptTextUI != null && promptTextUI.activeSelf != visible)
            promptTextUI.SetActive(visible);
    }

    public void OpenInfoCard()
    {
        if (collected || activeReader != null) return;

        // The bio-scanner is an observation tool, not a physical sampling device.
        // Require a bottle or plankton net before the player can secure a specimen.
        string activeTool = WeaponSwitch.ActiveToolName;
        if (activeTool == "Microalgae_Scanner")
        {
            latestCollectionMessage = "BIO-SCANNER: OBSERVATION ONLY  |  LEFT CLICK / F TO SCAN";
            latestCollectionMessageTime = Time.unscaledTime;
            return;
        }

        measurementOnly = activeTool == "Water_Quality_Meter";
        bool validSamplingTool = activeTool == "Water_Sampling_Bottle" ||
            activeTool == "Plankton_Net";
        if (!measurementOnly && !validSamplingTool)
        {
            latestCollectionMessage = "SELECT WATER BOTTLE OR PLANKTON NET TO COLLECT A SAMPLE";
            latestCollectionMessageTime = Time.unscaledTime;
            return;
        }
        activeReader = this;
        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        SetPromptVisible(false);
        if (infoCardUI != null) infoCardUI.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Escape dismisses the review without collecting the specimen or recording a measurement.
    private void CancelInfoCard()
    {
        if (activeReader != this) return;

        if (infoCardUI != null) infoCardUI.SetActive(false);
        activeReader = null;
        measurementOnly = false;
        latestCollectionMessage = "FIELD REVIEW CANCELLED — NO SAMPLE OR MEASUREMENT RECORDED";
        latestCollectionMessageTime = Time.unscaledTime;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    // The bio-scanner provides a preliminary field observation; it never confirms species identity.
    public void DisplayScannerObservation()
    {
        LoadFieldJournal();
        if (collected || Time.unscaledTime < nextScannerObservationTime) return;

        nextScannerObservationTime = Time.unscaledTime + 1.25f;
        string displayName = GetSafeSampleName();
        string observation = "BIO-SCANNER SCREENING — " + displayName +
            "\nSAMPLE ID: " + GetFieldSampleId() +
            "\nHABITAT: " + habitatType +
            "\nFIELD MORPHOLOGY CLUE: " + fieldMorphologyClue +
            "\nRESULT: Preliminary field observation only. This is not a species identification; confirm morphology with microscopy and suitable references.";
        if (fieldObservationEntries.Contains(observation))
        {
            latestCollectionMessage = "OBSERVATION ALREADY IN FIELD JOURNAL — " + displayName;
        }
        else
        {
            fieldObservationEntries.Add(observation);
            SaveFieldJournal();
            latestCollectionMessage = "BIO-SCANNER OBSERVATION LOGGED — " + displayName;
        }
        latestCollectionMessageTime = Time.unscaledTime;
    }

    // Closing the sample's information card confirms collection in the field log.
    public void CloseInfoCard()
    {
        LoadFieldJournal();
        if (activeReader != this || collected) return;

        if (infoCardUI != null) infoCardUI.SetActive(false);
        activeReader = null;
        if (measurementOnly)
        {
            string displayName = GetSafeSampleName();
            string observation = "WATER-QUALITY OBSERVATION — " + displayName +
                "\nSAMPLE ID: " + GetFieldSampleId() +
                "\nHABITAT: " + habitatType +
                "\nSIMULATED READINGS: " + FormatMeasurements() +
                "\nINTERPRETATION: These readings describe this training scenario only. Compare sites and sampling conditions; do not use pH, salinity or turbidity alone to identify organisms or diagnose pollution.";
            if (fieldObservationEntries.Contains(observation))
            {
                latestCollectionMessage = "WATER-QUALITY OBSERVATION ALREADY LOGGED — " + displayName;
            }
            else
            {
                fieldObservationEntries.Add(observation);
                SaveFieldJournal();
                latestCollectionMessage = "WATER-QUALITY OBSERVATION RECORDED — " + displayName;
            }
            latestCollectionMessageTime = Time.unscaledTime;
            measurementOnly = false;
            Time.timeScale = previousTimeScale;
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisible;
            return;
        }
        collected = true;
        string displaySampleName = GetSafeSampleName();
        collectedSampleNames.Add(displaySampleName);
        collectedSampleKeys.Add(GetPersistentSampleKey());
        expeditionCollectedSampleKeys.Add(GetPersistentSampleKey());
        collectedCount = collectedSampleNames.Count;
        InvalidateNearestSampleCache();
        string collectionTool = WeaponSwitch.ActiveToolName;
        string toolDisplayName = collectionTool == "Plankton_Net" ? "PLANKTON NET" :
            collectionTool == "Microalgae_Scanner" ? "BIO-SCANNER" :
            collectionTool == "Water_Quality_Meter" ? "PORTABLE WATER-QUALITY METER" : "WATER SAMPLING BOTTLE";
        string collectionMethod = collectionTool == "Plankton_Net"
            ? "PLANKTON NET — concentrates plankton from a water sample; mesh size affects what is retained."
            : "WATER SAMPLING BOTTLE — collect a labelled water sample for laboratory processing.";
        string sampleId = GetFieldSampleId();
        string fieldTime = "T+" + Time.timeSinceLevelLoad.ToString("0") + " s (scenario elapsed time)";
        string handlingChecklist = "FIELD HANDLING: Label the container with sample ID, habitat, date/time and collector details in a real survey. Keep samples appropriately preserved for the target analysis, record any deviations, and rinse equipment between sites to reduce cross-contamination.";
        string qualityCaution = collectionTool == "Plankton_Net"
            ? "NET LIMITATION: A net concentrates organisms retained by its mesh; very small cells may pass through. Record mesh size in a real survey and do not treat a net sample as a complete census."
            : "BOTTLE LIMITATION: A bottle captures water from one place and moment. Mix or subsample only according to the laboratory protocol; a single grab sample may not represent the whole habitat.";
        fieldJournalEntries.Add(displaySampleName + "\nSAMPLE ID: " + sampleId + "\nHABITAT: " + habitatType +
            "\nSCENARIO TIME: " + fieldTime +
            "\nCOLLECTION EQUIPMENT: " + toolDisplayName + "\nMETHOD NOTE: " + collectionMethod +
            "\nSAMPLE QUALITY NOTE: " + qualityCaution +
            "\n" + handlingChecklist +
            "\nSIMULATED FIELD READINGS: " + FormatMeasurements() +
            "\nFIELD MORPHOLOGY CLUE: " + fieldMorphologyClue +
            "\nGREEN LAB MICROSCOPY TASK: " + microscopyTask +
            "\nIDENTIFICATION LIMIT: " + identificationCaution +
            "\nLEARNING NOTE: " + learningNote);
        SaveFieldJournal();
        SarawakFieldCoordinator.RecordExpeditionSample(GetPersistentSampleKey());
        bool surveyComplete = ExpeditionCollectedSampleCount >= activeSamples.Count;
        latestCollectionMessage = surveyComplete
            ? "SURVEY COMPLETE: ALL FIELD SAMPLES SECURED"
            : "SAMPLE SECURED: " + displaySampleName;
        latestCollectionMessageTime = Time.unscaledTime;

        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;

        // Hide the specimen but keep this component alive for the shared field-log HUD.
        foreach (Renderer sampleRenderer in GetComponentsInChildren<Renderer>())
            sampleRenderer.enabled = false;
        foreach (Collider sampleCollider in GetComponentsInChildren<Collider>())
            sampleCollider.enabled = false;
    }

    private CollectAlgae GetHudOwner()
    {
        CollectAlgae owner = null;
        foreach (CollectAlgae sample in activeSamples)
        {
            if (sample != null && (owner == null || sample.registrationOrder < owner.registrationOrder))
                owner = sample;
        }
        return owner;
    }

    private void EnsureGuiStyles()
    {
        if (cachedGuiSkin == GUI.skin && cachedGuiWidth == Screen.width &&
            cachedGuiHeight == Screen.height && fieldLogPanelStyle != null)
            return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;

        fieldLogPanelStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.Clamp(Screen.width / 75, 14, 22),
            fontStyle = FontStyle.Bold,
            padding = new RectOffset(14, 14, 8, 8)
        };
        fieldLogPanelStyle.normal.textColor = Color.white;

        fieldLogMessageStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 90, 13, 19),
            fontStyle = FontStyle.Bold
        };
        fieldLogMessageStyle.normal.textColor = new Color(0.45f, 1f, 0.78f);

        journalHeadingStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter, fontSize = 22, fontStyle = FontStyle.Bold
        };
        journalHeadingStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        journalBodyStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true, fontSize = 13, alignment = TextAnchor.UpperLeft
        };
        journalBodyStyle.normal.textColor = Color.white;

        journalOverviewStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.Clamp(Screen.width / 120, 10, 12),
            fontStyle = FontStyle.Bold,
            wordWrap = false
        };
        journalOverviewStyle.normal.textColor = new Color(0.55f, 1f, 0.82f);

        habitatGuideTitleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Screen.width / 85, 13, 18),
            fontStyle = FontStyle.Bold
        };
        habitatGuideTitleStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        habitatGuideBodyStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Screen.width / 105, 11, 15),
            wordWrap = true
        };
        habitatGuideBodyStyle.normal.textColor = Color.white;

        fallbackPromptStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 45, 16, 24),
            fontStyle = FontStyle.Bold,
            padding = new RectOffset(18, 18, 10, 10)
        };
        fallbackPromptStyle.normal.textColor = Color.white;

        fallbackCardTitleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 30, 22, 34),
            fontStyle = FontStyle.Bold
        };
        fallbackCardTitleStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        fallbackCardBodyStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.height / 55, 15, 20)
        };
        fallbackCardBodyStyle.normal.textColor = Color.white;

        fallbackCardButtonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Clamp(Screen.height / 55, 15, 20),
            fontStyle = FontStyle.Bold
        };
    }

    private void OnGUI()
    {
        ExpeditionUITheme.Apply();
        EnsureGuiStyles();
        // Always provide a visible fallback prompt/card when scene UI references
        // have not yet been assigned in the Inspector.
        if (activeReader == this)
        {
            if (infoCardUI == null)
                DrawFallbackInfoCard();
            return;
        }

        if (activeReader == null && promptTextUI == null && IsAimedAtByPlayer())
            DrawFallbackInteractionPrompt();

        if (GetHudOwner() != this) return;

        DrawHabitatFieldGuide();
        if (fieldJournalOpen)
            DrawFieldJournal();

        int totalSamples = activeSamples.Count;
        if (totalSamples <= 0) return;

        float panelWidth = Mathf.Min(310f, Screen.width * 0.42f);
        Rect panel = new Rect(Screen.width - panelWidth - 18f, 18f, panelWidth, 58f);
        string objective;
        int securedSamples = collectedCount;
        if (securedSamples < 3)
        {
            objective = "OBJECTIVE  •  EXPLORE HABITATS & SECURE 3 SAMPLES";
        }
        else if (!MicroscopeStation.ResearchPrerequisitesComplete)
        {
            objective = "OBJECTIVE  •  GREEN LAB: REVIEW 3 SLIDES & COMPARE 3 HABITATS";
        }
        else if (!BlackwaterFacilityDoor.IsOpen)
        {
            objective = "OBJECTIVE  •  RETURN TO BLACKWATER SECURITY DOOR";
        }
        else if (!BlackwaterEvidenceTerminal.EvidenceRecovered)
        {
            objective = "OBJECTIVE  •  ACCESS TERMINAL & RECOVER FIELD LOG";
        }
        else if (!BlackwaterEvidenceTerminal.EvidenceTransmitted)
        {
            objective = "OBJECTIVE  •  TRANSMIT FIELD LOG TO GREEN LAB";
        }
        else
        {
            objective = "MISSION 01 COMPLETE  •  LOWER-ACCESS LEAD: FUTURE CHAPTER";
        }
        GUI.Box(panel, "FIELD LOG   " + collectedCount + " / " + totalSamples + " SAMPLES\n" + objective + "\nPRESS J FOR JOURNAL", fieldLogPanelStyle);

        if (!string.IsNullOrEmpty(latestCollectionMessage) &&
            Time.unscaledTime - latestCollectionMessageTime < 3.5f)
        {
            GUI.Box(new Rect(Screen.width * 0.25f, Screen.height * 0.78f,
                Screen.width * 0.5f, 42f), latestCollectionMessage, fieldLogMessageStyle);
        }
    }

    private void DrawFieldJournal()
    {
        float width = Mathf.Min(620f, Screen.width - 40f);
        float height = Mathf.Min(520f, Screen.height - 60f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.015f, 0.055f, 0.06f, 0.97f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, width - 36f, 34f), "SARAWAK FIELD JOURNAL", journalHeadingStyle);
        int reviewedSampleCount = 0;
        int multiSourceSampleCount = 0;
        for (int i = 0; i < fieldJournalEntries.Count; i++)
        {
            string progress = GetSampleEvidenceSummary(fieldJournalEntries[i]);
            if (progress.Contains("GREEN LAB REVIEW COMPLETE"))
                reviewedSampleCount++;
            else if (progress.Contains("MULTI-SOURCE FIELD CONTEXT"))
                multiSourceSampleCount++;
        }
        GUI.Label(new Rect(panel.x + 22f, panel.y + 44f, width - 44f, 22f),
            "SPECIMENS " + fieldJournalEntries.Count +
            "   |   GREEN LAB REVIEWS " + reviewedSampleCount +
            "   |   MULTI-SOURCE CONTEXT " + multiSourceSampleCount, journalOverviewStyle);
        string content = fieldJournalEntries.Count == 0 && fieldObservationEntries.Count == 0 && wildlifeObservationEntries.Count == 0 && riverTransectEntries.Count == 0 && researcherRescueEntries.Count == 0
            ? "No field records yet. Explore the habitats, use the water-quality meter for observations, and collect with a bottle or plankton net."
            : "";
        for (int i = 0; i < fieldJournalEntries.Count; i++)
            content += "\n\nSAMPLE " + (i + 1) + "\n" + fieldJournalEntries[i] +
                "\n" + GetSampleEvidenceSummary(fieldJournalEntries[i]);
        if (researcherRescueEntries.Count > 0)
        {
            content += "\n\nBLACKWATER RESEARCHER RESCUES";
            for (int i = 0; i < researcherRescueEntries.Count; i++)
                content += "\n\n" + (i + 1) + ". " + researcherRescueEntries[i];
        }
        if (wildlifeObservationEntries.Count > 0)
        {
            content += "\n\nWILDLIFE OBSERVATIONS";
            for (int i = 0; i < wildlifeObservationEntries.Count; i++)
                content += "\n\n" + (i + 1) + ". " + wildlifeObservationEntries[i];
        }
        if (riverTransectEntries.Count > 0)
        {
            content += "\n\nRIVER TRANSECT OBSERVATIONS";
            for (int i = 0; i < riverTransectEntries.Count; i++)
                content += "\n\n" + (i + 1) + ". " + riverTransectEntries[i];
        }
        if (fieldObservationEntries.Count > 0)
        {
            content += "\n\nWATER-QUALITY OBSERVATIONS";
            for (int i = 0; i < fieldObservationEntries.Count; i++)
                content += "\n\n" + (i + 1) + ". " + fieldObservationEntries[i];
        }
        Rect journalArea = new Rect(panel.x + 22f, panel.y + 72f, width - 44f, height - 130f);
        float contentHeight = Mathf.Max(journalArea.height,
            journalBodyStyle.CalcHeight(new GUIContent(content), Mathf.Max(80f, journalArea.width - 24f)) + 16f);
        Rect contentRect = new Rect(0f, 0f, Mathf.Max(80f, journalArea.width - 18f), contentHeight);
        fieldJournalScrollPosition = GUI.BeginScrollView(journalArea, fieldJournalScrollPosition, contentRect);
        GUI.Label(new Rect(6f, 6f, contentRect.width - 12f, contentHeight - 12f), content, journalBodyStyle);
        GUI.EndScrollView();
        if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.y + height - 48f, width * 0.3f, 32f), "CLOSE  [J]"))
            fieldJournalOpen = false;
    }

    // Exploration-first field guide: show habitat clues, never an exact sample marker.
    private static string GetHabitatPlainLanguage(string habitat)
    {
        switch ((habitat ?? "").Trim().ToLowerInvariant())
        {
            case "freshwater":
                return "Water with very little dissolved salt, such as a river or pond.";
            case "brackish":
                return "A place where river water mixes with seawater, often around an estuary.";
            case "marine":
                return "Seawater along the coast or in a marine habitat.";
            case "peat swamp":
            case "peat swamp water":
                return "Dark, naturally stained water that flows through waterlogged peat soil.";
            default:
                return "A natural water environment. Follow the field clue and observe the surroundings.";
        }
    }

    private void DrawHabitatFieldGuide()
    {
        CollectAlgae next = null;
        float nearestDistanceSqr = float.MaxValue;
        foreach (CollectAlgae sample in activeSamples)
        {
            if (sample == null || sample.collected) continue;
            float distanceSqr = (sample.transform.position - playerTransform.position).sqrMagnitude;
            if (distanceSqr < nearestDistanceSqr)
            {
                nearestDistanceSqr = distanceSqr;
                next = sample;
            }
        }
        if (next == null) return;

        float width = Mathf.Min(370f, Screen.width * 0.42f);
        float panelHeight = Mathf.Min(228f, Screen.height * 0.36f);
        Rect panel = new Rect(18f, 18f, width, panelHeight);
        GUI.Box(panel, GUIContent.none);
        GUI.Label(new Rect(panel.x + 12f, panel.y + 8f, width - 24f, 24f),
            "FIELD GUIDE  •  WHERE TO LOOK", habitatGuideTitleStyle);

        string distanceHint = nearestDistanceSqr <= 36f
            ? "VERY CLOSE — look around the nearby water edge."
            : nearestDistanceSqr <= 324f
                ? "IN THIS AREA — follow the riverbank or habitat boundary."
                : nearestDistanceSqr <= 1600f
                    ? "IN THE WIDER AREA — explore the next stretch of this habitat."
                    : "FURTHER AHEAD — continue exploring connected habitat areas.";
        string toolHint = WeaponSwitch.ActiveToolName == "Water_Sampling_Bottle" ||
            WeaponSwitch.ActiveToolName == "Plankton_Net"
                ? "READY: aim at a sample and press E to inspect and collect."
                : WeaponSwitch.ActiveToolName == "Microalgae_Scanner"
                    ? "BIO-SCANNER: left click / F for a preliminary observation only."
                    : WeaponSwitch.ActiveToolName == "Water_Quality_Meter"
                        ? "METER: aim at a sample and press E to read illustrative water conditions."
                        : "Choose the water bottle or plankton net to collect a sample.";

        string guideText = next.habitatType.ToUpperInvariant() +
            " — " + GetHabitatPlainLanguage(next.habitatType) +
            "\nFIELD CLUE: " + next.habitatClue +
            "\n" + distanceHint +
            "\n" + toolHint +
            "\nPRESS K: open the Species Discovery Codex." +
            "\nClues guide exploration; they do not confirm a species identity.";
        GUI.Label(new Rect(panel.x + 12f, panel.y + 34f, width - 24f, panelHeight - 42f),
            guideText, habitatGuideBodyStyle);
    }

    private void DrawFallbackInteractionPrompt()
    {
        float width = Mathf.Min(440f, Screen.width * 0.7f);
        string activeTool = WeaponSwitch.ActiveToolName;
        string prompt = activeTool == "Microalgae_Scanner"
            ? "[LEFT CLICK / F]  SCAN SAMPLE  •  " + sampleName
            : activeTool == "Water_Quality_Meter"
                ? "[E]  AIM + READ WATER CONDITIONS  •  " + sampleName
                : activeTool == "Water_Sampling_Bottle" || activeTool == "Plankton_Net"
                    ? "[E]  AIM + COLLECT FIELD SAMPLE  •  " + sampleName
                    : "SELECT WATER BOTTLE OR PLANKTON NET TO COLLECT";
        GUI.Box(new Rect((Screen.width - width) * 0.5f, Screen.height * 0.72f,
            width, 48f), prompt, fallbackPromptStyle);
    }

    private string FormatMeasurements()
    {
        return "Water " + waterTemperatureC.ToString("0.0") + " C  |  pH " + pH.ToString("0.0") +
            "  |  Salinity " + salinityPsu.ToString("0.0") + " PSU  |  Turbidity " +
            turbidityNtu.ToString("0") + " NTU";
    }

    private void DrawFallbackInfoCard()
    {
        float width = Mathf.Min(560f, Screen.width - 32f);
        float height = Mathf.Min(500f, Screen.height - 40f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);

        GUI.color = new Color(0.015f, 0.055f, 0.06f, 0.96f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        GUI.Label(new Rect(panel.x + 24f, panel.y + 22f, width - 48f, 48f),
            measurementOnly ? "PORTABLE WATER-QUALITY METER" : "FIELD SPECIMEN ANALYSIS", fallbackCardTitleStyle);

        string cardText = sampleName + "\n\nHABITAT: " + habitatType +
            "\n\nSIMULATED FIELD READINGS\n" + FormatMeasurements() +
            "\n\nFIELD MORPHOLOGY CLUE\n" + fieldMorphologyClue +
            "\n\nGREEN LAB TASK\n" + microscopyTask +
            "\n\nIDENTIFICATION LIMIT\n" + identificationCaution +
            "\n\nFIELD NOTE\n" + learningNote +
            (measurementOnly
                ? "\n\nMETER READOUT — illustrative scenario values only; this game does not connect to a real sensor. Record the conditions, then use a labelled bottle or plankton net to secure a sample."
                : "\n\nThese illustrative game values are not real measurements. Field readings alone cannot identify a microalgae species; microscopy and appropriate laboratory methods are needed.");

        Rect viewport = new Rect(panel.x + 32f, panel.y + 78f, width - 64f, height - 158f);
        float contentHeight = fallbackCardBodyStyle.CalcHeight(new GUIContent(cardText), viewport.width - 16f);
        Rect content = new Rect(0f, 0f, viewport.width - 16f, Mathf.Max(viewport.height, contentHeight + 12f));
        fallbackCardScrollPosition = GUI.BeginScrollView(viewport, fallbackCardScrollPosition, content);
        GUI.Label(new Rect(0f, 0f, content.width, contentHeight), cardText, fallbackCardBodyStyle);
        GUI.EndScrollView();

        GUI.Label(new Rect(panel.x + 24f, panel.y + height - 92f, width - 48f, 22f),
            "[ESC] CANCEL WITHOUT RECORDING", fallbackCardBodyStyle);
        if (GUI.Button(new Rect(panel.x + width * 0.2f, panel.y + height - 62f,
            width * 0.6f, 42f), measurementOnly ? "SAVE READOUT  [E]" : "SECURE SAMPLE  [E]", fallbackCardButtonStyle))
        {
            CloseInfoCard();
        }
    }

    private void OnDisable()
    {
        if (activeSamples.Remove(this))
            InvalidateNearestSampleCache();

        if (promptTextUI != null) promptTextUI.SetActive(false);

        if (activeReader == this)
        {
            if (infoCardUI != null) infoCardUI.SetActive(false);
            activeReader = null;
            Time.timeScale = previousTimeScale;
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisible;
        }
    }
}
