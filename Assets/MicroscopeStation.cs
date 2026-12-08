using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Interactive GREEN LAB microscope station. It presents cautious, game-simulated
/// morphology observations for samples already secured by the player.
/// </summary>
public class MicroscopeStation : MonoBehaviour
{
    private static readonly HashSet<string> analysedRecords = new HashSet<string>();
    private const string CampaignSavePrefix = "MicroalgaeHunter.Campaign.v1.";
    [System.Serializable]
    private class AnalysedRecordSave
    {
        public string[] records;
    }
    private static MicroscopeStation activeStation;
    private Camera playerCamera;
    private float nextCameraRetryTime;
    private const float CameraRetryInterval = 2f;
    private bool showStationPrompt;
    private bool panelOpen;
    private bool showFieldCodex;
    private bool showScientificReferences;
    private bool showSamplingProtocol;
    private bool showResearchMissions;
    private bool showFieldReport;
    private bool showRiverTransectReview;
    private bool showStoryDossier;
    private bool showEvidenceInvestigation;
    private int selectedInvestigationIndex;
    private readonly bool[] investigationComplete = new bool[3];
    private string investigationFeedback = "Select an evidence question and choose the conclusion supported by the record.";
    private bool debriefFiled;
    private bool riverRecoveryReportFiled;
    private bool tidalMangroveReportFiled;
    private bool canopyWatchReportFiled;
    private bool waterwayPulseReportFiled;
    private bool riverEstuarySynthesisReportFiled;
    private bool showBloomResponseDrill;
    private bool bloomResponseDrillComplete;
    private bool bloomPreparednessReportFiled;
    private bool showMorphologyCalibration;
    private bool morphologyCalibrationComplete;
    private bool morphologyCalibrationReportFiled;
    private int morphologyCalibrationQuestionIndex;
    private string morphologyCalibrationFeedback = "Choose the interpretation supported by visible cell structure.";
    private bool showTaxonomyPrimer;
    private bool showTaxonomyHint;
    private bool taxonomyMissionComplete;
    private bool taxonomyMissionReportFiled;
    private bool showFieldDiscovery;
    private bool fieldDiscoveryReportFiled;
    private bool showLabEvidenceReview;
    private bool labEvidenceReviewReportFiled;
    private bool showSampleTraceability;
    private bool sampleTraceabilityReportFiled;
    private int taxonomyQuestionIndex;
    private string taxonomyFeedback = "No science background needed — use the clues and take your time.";
    private int bloomResponseQuestionIndex;
    private string bloomResponseFeedback = "Choose the safest evidence-based response.";
    private string activeReviewRecord;
    private string reviewFeedback = "Choose the scientifically sound interpretation.";
    private int reviewQuestionIndex;
    private static Vector2 dossierScrollPosition;
    private static Vector2 reportScrollPosition;
    private static Vector2 transectScrollPosition;
    private static Vector2 missionScrollPosition;
    private static Vector2 protocolScrollPosition;
    private static Vector2 codexScrollPosition;
    private static Vector2 referencesScrollPosition;
    private static Vector2 sampleListScrollPosition;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private string statusMessage = "Secure field samples first, then analyse them here.";

    private GUIStyle headingStyle;
    private GUIStyle bodyStyle;
    private GUIStyle dossierStyle;
    private GUIStyle investigationHeadingStyle;
    private GUIStyle investigationPromptStyle;
    private GUIStyle investigationFeedbackStyle;
    private GUIStyle transectStyle;
    private GUIStyle reportStyle;
    private GUIStyle missionStyle;
    private GUIStyle referencesStyle;
    private GUIStyle protocolStyle;
    private GUIStyle codexStyle;
    private GUIStyle reviewTitleStyle;
    private GUIStyle answerStyle;
    private GUIStyle reviewFeedbackStyle;
    private GUIStyle noteStyle;
    private GUIStyle stationPromptStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;

    private void CachePlayerCamera(bool force = false)
    {
        if (!force && Time.unscaledTime < nextCameraRetryTime)
            return;

        nextCameraRetryTime = Time.unscaledTime + CameraRetryInterval;
        if (playerCamera == null || !playerCamera.gameObject.activeInHierarchy)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
                playerCamera = mainCamera;
        }
    }

    private void EnsureGuiStyles()
    {
        if (bodyStyle != null && cachedGuiSkin == GUI.skin &&
            cachedGuiWidth == Screen.width && cachedGuiHeight == Screen.height) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;

        headingStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 24,
            fontStyle = FontStyle.Bold
        };
        headingStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.width / 100, 12, 16),
            alignment = TextAnchor.UpperLeft
        };
        bodyStyle.normal.textColor = Color.white;

        dossierStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 115, 11, 14) };
        investigationHeadingStyle = new GUIStyle(bodyStyle)
        {
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        investigationHeadingStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        investigationPromptStyle = new GUIStyle(bodyStyle)
        {
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
        investigationFeedbackStyle = new GUIStyle(bodyStyle)
        {
            wordWrap = true,
            fontStyle = FontStyle.Bold
        };
        investigationFeedbackStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        transectStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 120, 11, 14) };
        reportStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 120, 11, 14) };
        missionStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 115, 11, 14) };
        referencesStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 120, 11, 14) };
        protocolStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 120, 11, 14) };
        codexStyle = new GUIStyle(bodyStyle) { fontSize = Mathf.Clamp(Screen.width / 115, 11, 14) };

        reviewTitleStyle = new GUIStyle(bodyStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 75, 16, 22),
            fontStyle = FontStyle.Bold
        };
        reviewTitleStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        answerStyle = new GUIStyle(GUI.skin.button)
        {
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.width / 110, 12, 15)
        };

        reviewFeedbackStyle = new GUIStyle(bodyStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            fontSize = 12
        };
        reviewFeedbackStyle.normal.textColor = new Color(0.65f, 1f, 0.83f);

        noteStyle = new GUIStyle(bodyStyle)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 12,
            wordWrap = true
        };
        noteStyle.normal.textColor = new Color(0.65f, 1f, 0.83f);

        stationPromptStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 17,
            fontStyle = FontStyle.Bold
        };
    }


    private void OnEnable()
    {
        LoadCampaignProgress();
    }

    private void SaveCampaignProgress()
    {
        PlayerPrefs.SetInt(CampaignSavePrefix + "debrief", debriefFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "riverRecovery", riverRecoveryReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "tidalMangrove", tidalMangroveReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "canopyWatch", canopyWatchReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "waterwayPulse", waterwayPulseReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "riverEstuary", riverEstuarySynthesisReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "bloomDrillComplete", bloomResponseDrillComplete ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "bloomReport", bloomPreparednessReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "morphologyComplete", morphologyCalibrationComplete ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "morphologyReport", morphologyCalibrationReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "taxonomyComplete", taxonomyMissionComplete ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "taxonomyReport", taxonomyMissionReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "bloomQuestionIndex", bloomResponseQuestionIndex);
        PlayerPrefs.SetInt(CampaignSavePrefix + "morphologyQuestionIndex", morphologyCalibrationQuestionIndex);
        PlayerPrefs.SetInt(CampaignSavePrefix + "taxonomyQuestionIndex", taxonomyQuestionIndex);
        PlayerPrefs.SetInt(CampaignSavePrefix + "fieldDiscovery", fieldDiscoveryReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "labEvidence", labEvidenceReviewReportFiled ? 1 : 0);
        PlayerPrefs.SetInt(CampaignSavePrefix + "sampleTraceability", sampleTraceabilityReportFiled ? 1 : 0);
        for (int i = 0; i < investigationComplete.Length; i++)
            PlayerPrefs.SetInt(CampaignSavePrefix + "investigation" + i, investigationComplete[i] ? 1 : 0);

        AnalysedRecordSave save = new AnalysedRecordSave();
        save.records = new string[analysedRecords.Count];
        analysedRecords.CopyTo(save.records);
        PlayerPrefs.SetString(CampaignSavePrefix + "analysedRecords", JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    private void LoadCampaignProgress()
    {
        debriefFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "debrief", 0) == 1;
        riverRecoveryReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "riverRecovery", 0) == 1;
        tidalMangroveReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "tidalMangrove", 0) == 1;
        canopyWatchReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "canopyWatch", 0) == 1;
        waterwayPulseReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "waterwayPulse", 0) == 1;
        riverEstuarySynthesisReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "riverEstuary", 0) == 1;
        bloomResponseDrillComplete = PlayerPrefs.GetInt(CampaignSavePrefix + "bloomDrillComplete", 0) == 1;
        bloomPreparednessReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "bloomReport", 0) == 1;
        morphologyCalibrationComplete = PlayerPrefs.GetInt(CampaignSavePrefix + "morphologyComplete", 0) == 1;
        morphologyCalibrationReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "morphologyReport", 0) == 1;
        taxonomyMissionComplete = PlayerPrefs.GetInt(CampaignSavePrefix + "taxonomyComplete", 0) == 1;
        taxonomyMissionReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "taxonomyReport", 0) == 1;
        bloomResponseQuestionIndex = Mathf.Clamp(PlayerPrefs.GetInt(CampaignSavePrefix + "bloomQuestionIndex", bloomResponseDrillComplete ? 3 : 0), 0, 3);
        morphologyCalibrationQuestionIndex = Mathf.Clamp(PlayerPrefs.GetInt(CampaignSavePrefix + "morphologyQuestionIndex", morphologyCalibrationComplete ? 3 : 0), 0, 3);
        taxonomyQuestionIndex = Mathf.Clamp(PlayerPrefs.GetInt(CampaignSavePrefix + "taxonomyQuestionIndex", taxonomyMissionComplete ? 3 : 0), 0, 3);
        fieldDiscoveryReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "fieldDiscovery", 0) == 1;
        labEvidenceReviewReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "labEvidence", 0) == 1;
        sampleTraceabilityReportFiled = PlayerPrefs.GetInt(CampaignSavePrefix + "sampleTraceability", 0) == 1;
        for (int i = 0; i < investigationComplete.Length; i++)
            investigationComplete[i] = PlayerPrefs.GetInt(CampaignSavePrefix + "investigation" + i, 0) == 1;

        // Rebuild this cache from the current save rather than retaining stale records
        // when a campaign is reset or another save is loaded in the same app session.
        analysedRecords.Clear();
        string json = PlayerPrefs.GetString(CampaignSavePrefix + "analysedRecords", "");
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                AnalysedRecordSave save = JsonUtility.FromJson<AnalysedRecordSave>(json);
                if (save == null || save.records == null)
                    throw new System.FormatException("The saved slide-review record list is missing or invalid.");

                string[] collected = CollectAlgae.GetCollectedSampleRecords();
                foreach (string record in save.records)
                    if (!string.IsNullOrEmpty(record) && System.Array.IndexOf(collected, record) >= 0)
                        analysedRecords.Add(record);
            }
            catch (System.Exception exception)
            {
                PreserveDamagedAnalysisSave(json, exception.Message);
            }
        }
    }

    /// <summary>
    /// Preserve a damaged GREEN LAB review archive before replacing it with a valid,
    /// empty archive. The first recovery copy is retained for manual diagnosis.
    /// </summary>
    private static void PreserveDamagedAnalysisSave(string originalJson, string reason)
    {
        const string recoveryKey = CampaignSavePrefix + "analysedRecords.recovery_backup";
        if (!PlayerPrefs.HasKey(recoveryKey) ||
            string.IsNullOrWhiteSpace(PlayerPrefs.GetString(recoveryKey, "")))
        {
            PlayerPrefs.SetString(recoveryKey, originalJson ?? "");
        }

        analysedRecords.Clear();
        AnalysedRecordSave cleanSave = new AnalysedRecordSave
        {
            records = new string[0]
        };
        PlayerPrefs.SetString(CampaignSavePrefix + "analysedRecords", JsonUtility.ToJson(cleanSave));
        PlayerPrefs.Save();
        Debug.LogWarning("GREEN LAB slide-review data was damaged. The original value was preserved at '" +
            recoveryKey + "' and the active review archive was safely reset. " + reason);
    }

    /// <summary>
    /// Starts a clean campaign expedition while preserving the permanent Field Journal,
    /// secured specimen history, wildlife log, river transect archive and lifetime GREEN LAB reviews.
    /// Connect this method to an explicit New Expedition confirmation in the menu.
    /// </summary>
    public static void BeginNewExpedition()
    {
        ClearSavedCampaignProgress();
        CollectAlgae.BeginNewExpedition();
    }

    /// <summary>
    /// Clears active campaign objectives and rescue/contract progress without deleting
    /// lifetime specimen reviews or permanent Field Journal history.
    /// </summary>
    public static void ClearSavedCampaignProgress()
    {
        string[] keys = {
            "debrief", "riverRecovery", "tidalMangrove", "canopyWatch",
            "waterwayPulse", "riverEstuary", "bloomDrillComplete", "bloomReport",
            "morphologyComplete", "morphologyReport", "taxonomyComplete",
            "taxonomyReport", "fieldDiscovery", "labEvidence", "sampleTraceability",
            "bloomQuestionIndex", "morphologyQuestionIndex", "taxonomyQuestionIndex",
            "investigation0", "investigation1", "investigation2"
        };
        foreach (string key in keys)
            PlayerPrefs.DeleteKey(CampaignSavePrefix + key);
        PlayerPrefs.Save();
        // Keep analysedRecords as lifetime GREEN LAB history. Campaign gates intersect
        // that history with current-expedition sample records, so old reviews cannot
        // satisfy new mission objectives but can continue to unlock permanent Codex entries.
        BlackwaterEvidenceTerminal.ResetCampaignEvidence();
        BlackwaterRescueScientist.ResetCampaignRescueProgress();
        BlackwaterDirectorEncounter.ResetCampaignProgress();
        BlackwaterFacilityDoor.ResetCampaignDoorState();
        EnemyHealth.ResetCampaignThreats();
        SarawakFieldCoordinator.ClearSavedContractProgress();

        // Keep any currently loaded microscope panels in sync with the cleared save.
        MicroscopeStation[] stations = FindObjectsOfType<MicroscopeStation>();
        foreach (MicroscopeStation station in stations)
        {
            if (station == null) continue;
            station.ResetCampaignRuntimeState();
        }
        activeStation = null;
    }

    private void ResetCampaignRuntimeState()
    {
        if (panelOpen) ClosePanel();
        debriefFiled = false;
        riverRecoveryReportFiled = false;
        tidalMangroveReportFiled = false;
        canopyWatchReportFiled = false;
        waterwayPulseReportFiled = false;
        riverEstuarySynthesisReportFiled = false;
        bloomResponseDrillComplete = false;
        bloomPreparednessReportFiled = false;
        morphologyCalibrationComplete = false;
        morphologyCalibrationReportFiled = false;
        taxonomyMissionComplete = false;
        taxonomyMissionReportFiled = false;
        bloomResponseQuestionIndex = 0;
        morphologyCalibrationQuestionIndex = 0;
        taxonomyQuestionIndex = 0;
        showTaxonomyHint = false;
        fieldDiscoveryReportFiled = false;
        labEvidenceReviewReportFiled = false;
        sampleTraceabilityReportFiled = false;
        for (int i = 0; i < investigationComplete.Length; i++)
            investigationComplete[i] = false;

        showFieldCodex = false;
        showScientificReferences = false;
        showSamplingProtocol = false;
        showResearchMissions = false;
        showFieldReport = false;
        showRiverTransectReview = false;
        showStoryDossier = false;
        showEvidenceInvestigation = false;
        showBloomResponseDrill = false;
        showMorphologyCalibration = false;
        showTaxonomyPrimer = false;
        showTaxonomyHint = false;
        showFieldDiscovery = false;
        showLabEvidenceReview = false;
        showSampleTraceability = false;
        statusMessage = "New campaign ready. Your Field Journal records remain available.";
    }

    /// <summary>True when the evidence-led campaign debrief has been filed.</summary>
    public static bool CampaignDebriefFiled
    {
        get { return PlayerPrefs.GetInt(CampaignSavePrefix + "debrief", 0) == 1; }
    }

    public static bool ResearchPrerequisitesComplete
    {
        get
        {
            return GetExpeditionAnalysedSampleCount() >= 3 &&
                GetExpeditionAnalysedHabitatCount() >= 3;
        }
    }

    /// <summary>GREEN LAB reviews completed for samples collected in this expedition.</summary>
    public static int GetExpeditionAnalysedSampleCount()
    {
        int count = 0;
        foreach (string record in CollectAlgae.GetCurrentExpeditionSampleRecords())
            if (analysedRecords.Contains(record)) count++;
        return count;
    }

    /// <summary>
    /// Counts distinct, non-empty habitats represented by reviewed samples from the
    /// active expedition. Unreviewed specimens and missing habitat labels never count.
    /// </summary>
    public static int GetExpeditionAnalysedHabitatCount()
    {
        HashSet<string> habitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        foreach (string record in CollectAlgae.GetCurrentExpeditionSampleRecords())
        {
            if (!analysedRecords.Contains(record) || string.IsNullOrEmpty(record))
                continue;

            foreach (string line in record.Split('\\n'))
            {
                if (!line.StartsWith("HABITAT: ", System.StringComparison.Ordinal))
                    continue;

                string habitat = line.Substring("HABITAT: ".Length).Trim();
                if (!string.IsNullOrEmpty(habitat))
                    habitats.Add(habitat);
                break;
            }
        }

        return habitats.Count;
    }

    public static void ResetAnalysisProgress()
    {
        analysedRecords.Clear();
        activeStation = null;
    }

    public static int AnalysedSampleCount
    {
        get
        {
            int count = 0;
            foreach (string record in CollectAlgae.GetCollectedSampleRecords())
                if (analysedRecords.Contains(record)) count++;
            return count;
        }
    }

    /// <summary>
    /// Reports whether this exact secured Field Journal record has completed the
    /// GREEN LAB training review. This is a review milestone, not a species identification.
    /// </summary>
    public static bool IsSampleRecordAnalysed(string record)
    {
        if (string.IsNullOrEmpty(record)) return false;
        if (!analysedRecords.Contains(record) && activeStation != null)
            activeStation.LoadCampaignProgress();
        return analysedRecords.Contains(record);
    }

    public static string GetResearchProgressSummary()
    {
        string[] records = CollectAlgae.GetCurrentExpeditionSampleRecords();
        int distinctHabitats = CollectAlgae.CountDistinctHabitats(records);
        return "FIELD SAMPLES " + Mathf.Min(records.Length, 3) + "/3  |  " +
            "SLIDES REVIEWED " + Mathf.Min(GetExpeditionAnalysedSampleCount(), 3) + "/3  |  " +
            "HABITATS " + Mathf.Min(distinctHabitats, 3) + "/3";
    }

    private void Update()
    {
        showStationPrompt = false;
        if (panelOpen)
        {
            if (InteractPressed() || CancelPressed()) ClosePanel();
            return;
        }
        if (Time.timeScale <= 0f)
            return;

        CachePlayerCamera();
        Camera cam = playerCamera;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        showStationPrompt = Physics.Raycast(ray, out RaycastHit hit, 4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide) &&
            hit.collider.GetComponentInParent<MicroscopeStation>() == this;
        if (showStationPrompt && InteractPressed())
            OpenPanel();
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

    private void OpenPanel()
    {
        if (activeStation != null && activeStation != this)
            activeStation.ClosePanel();

        activeStation = this;
        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        panelOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        panelOpen = false;
        if (activeStation == this)
            activeStation = null;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnGUI()
    {
        ExpeditionUITheme.Apply();
        EnsureGuiStyles();
        if (!panelOpen)
        {
            DrawPrompt();
            return;
        }

        float width = Mathf.Min(680f, Screen.width - 32f);
        float height = Mathf.Min(560f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.015f, 0.055f, 0.065f, 0.98f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        GUIStyle heading = headingStyle;
        GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, width - 36f, 36f),
            "GREEN LAB  |  DIGITAL MICROSCOPE", heading);

        GUIStyle body = bodyStyle;

        string[] records = CollectAlgae.GetCollectedSampleRecords();
        int analysed = 0;
        foreach (string record in records)
            if (analysedRecords.Contains(record)) analysed++;

        bool showDetailPanel = showStoryDossier || showEvidenceInvestigation ||
            showRiverTransectReview || showFieldReport || showResearchMissions ||
            showBloomResponseDrill || showMorphologyCalibration || showTaxonomyPrimer ||
            showFieldDiscovery || showLabEvidenceReview || showSampleTraceability ||
            showScientificReferences || showSamplingProtocol || showFieldCodex ||
            showTaxonomyHint;
        if (!showDetailPanel)
        {
            string summary = "FIELD SAMPLES SECURED: " + records.Length +
                "\nSAMPLES ANALYSED: " + analysed +
                "\n\nChoose a secured sample below. The game presents a simulated morphology exercise, not a verified species identification.";
            GUI.Label(new Rect(panel.x + 24f, panel.y + 58f, width - 48f, 76f), summary, body);
        }

        if (showStoryDossier)
        {
            int rescuedCount = BlackwaterRescueScientist.RescuedResearcherCount;
            bool rescueComplete = BlackwaterRescueScientist.AllResearchersRescued;
            string dossier = "CONFIDENTIAL FIELD INTELLIGENCE | BLACKWATER SIGNAL\n\n" +
                "SOURCE: Recovered telemetry fragment from an unidentified research channel.\n" +
                "STATUS: Fictional story evidence — not a real scientific report.\n\n" +
                "A burst of encrypted data was detected near a restricted facility beyond the peat-swamp blackwater tributary. The signal references an unauthorised experiment involving engineered microalgae cultures and an isolated research team.\n\n" +
                "THE LEAD\nThe fragment mentions a red warning beacon, abandoned sample containers and a backup power relay. Explore the restricted BLACKWATER facility and investigate the source of the transmission. Use terrain, facility signs and environmental clues rather than an exact GPS marker.\n\n" +
                "MISSION 01 | THE BLACKWATER SIGNAL\n1. Reach the restricted facility.\n2. Investigate the facility and follow evidence left by the research team.\n3. Recover the field log and transmit evidence to GREEN LAB.\n4. Locate the lower-access holding bay and assist the four missing researchers.\n\n" +
                "MISSING RESEARCH PERSONNEL — STORY FILE\n" +
                "DR. LIYANA | PHYCOLOGIST\nHer microscopy notes compare samples from several habitats and question a species identification approved by BLACKWATER management.\n\n" +
                "DR. HAFIZ | ENVIRONMENTAL SCIENTIST\nHis monitoring log records a sudden loss of power and an interrupted evacuation message near the remote station.\n\n" +
                "DR. MEI LIN | BIOTECHNOLOGIST\nHer culture-monitoring notebook records concerns about containment decisions and a request to pause the trial pending review.\n\n" +
                "DR. ARMAN | VETERAN ECOLOGIST\nHis field notes warn that the ecological safeguards and downstream monitoring plan were incomplete.\n\n" +
                "PERSON OF INTEREST — DR. VIKTOR KADE\nChief Director of BLACKWATER. Recovered messages place his office in the project approval chain, but the available records do not yet establish who ordered the relay shutdown or prove individual intent.\n\n" +
                "RESCUE STATUS: " + rescuedCount + "/4 researchers assisted.\n\n" +
                (rescueComplete
                    ? "GREEN LAB RESCUE DEBRIEF — WITNESS STATEMENTS\n" +
                      "DR. LIYANA: She says the microscopy discrepancy was raised before the incident; the final approval record does not show whether her objection reached the director.\n\n" +
                      "DR. HAFIZ: He confirms the monitoring station lost power during the evacuation attempt. His log records the outage, not who initiated it.\n\n" +
                      "DR. MEI LIN: She says she requested a containment review and that the culture trial continued afterwards. The notebook supports the request, but does not identify who made the final decision.\n\n" +
                      "DR. ARMAN: He recalls an instruction to restrict lower-level access while the river-monitoring plan was incomplete. His statement needs corroboration against access logs.\n\n" +
                      "INVESTIGATION TASKS\n1. Compare the four accounts with the CULTURE VESSEL REPORT.\n2. Match Hafiz’s outage record against the POWER RELAY AUDIT.\n3. Check Arman’s access recollection against the LOWER-LEVEL MESSAGE and facility access records.\n4. Identify the authorisation chain; do not treat Dr. Kade’s position or any single witness statement as proof of guilt.\n\n" +
                      "EVIDENCE STANDARD\nThe witness accounts are fictional narrative testimony. Separate direct observations, recorded documents and inference. The relay audit may establish an event without identifying its author; further corroboration is required before assigning responsibility.\n\n"
                    : "RESCUE OBJECTIVE — After transmitting the field log to GREEN LAB, locate the lower-access holding bay and assist all four researchers. Current progress: " + rescuedCount + "/4.\n\n") +
                "SCIENCE VS FICTION\nMicroalgae research, environmental monitoring and harmful-bloom safety are grounded in real science. BLACKWATER, its facility, engineered-organism plot and witness statements are fictional. In-game measurements are simulated and are not real Sarawak environmental monitoring data." +
                (debriefFiled ? "\n\nNEXT DEPLOYMENT | MISSION 02 — RIVER RECOVERY\nGREEN LAB has authorised an independent ecological baseline survey downstream of the BLACKWATER site. This is a separate environmental task, not proof that the facility caused a real-world impact.\n\nFIELD OBJECTIVES\n1. Revisit all four marked river transect stations aboard the research skiff and record each observation with B.\n2. Optional: observe wildlife from a respectful distance and add notes to the Field Journal. This is not required to complete the research task.\n3. Return to GREEN LAB and review TRANSECTS and the FIELD REPORT. Compare habitat context without inventing chemical results or assuming contamination.\n\n" +
                (riverRecoveryReportFiled
                    ? "MISSION 02 COMPLETE — GREEN LAB has archived the independent baseline training report.\n\nNEXT DEPLOYMENT | MISSION 03 — TIDAL FRONTIER\nAn optional biodiversity field-guide activity is available at the Tidal Mangrove Reserve. You may observe a Collared Kingfisher, Mudskipper or Little Egret from the boardwalk using V. No wildlife sighting is required for the main research campaign.\n\n" + (tidalMangroveReportFiled
                        ? "MISSION 03 COMPLETE — GREEN LAB has archived the tidal biodiversity training report."
                        : "MISSION 03 STATUS — Wildlife observations are optional. You may close this field-guide activity and continue the main microalgae research.") +
                    "\n\nThe reserve is a game training environment; sightings are not a real Sarawak wildlife census." +
                    (canopyWatchReportFiled
                        ? "\n\nMISSION 04 COMPLETE — GREEN LAB has archived the Canopy Watch rainforest biodiversity training report."
                        : "\n\nNEXT DEPLOYMENT | MISSION 04 — CANOPY WATCH\nYou may observe a Proboscis Monkey, Rhinoceros Hornbill or Asian Water Monitor from a respectful distance and add notes to the Field Journal. These observations are optional and do not gate the main microalgae research campaign.") +
                    (waterwayPulseReportFiled
                        ? "\n\nMISSION 05 COMPLETE — GREEN LAB has archived the Waterway Pulse comparison training report." +
                          (riverEstuarySynthesisReportFiled
                              ? "\n\nMISSION 06 COMPLETE — GREEN LAB has archived the River-to-Estuary Synthesis training report."
                              : "\n\nNEXT DEPLOYMENT | MISSION 06 — RIVER-TO-ESTUARY SYNTHESIS\nReview all four river transect records and at least three analysed sample slides representing three habitat types. Compare field habitat notes with simulated microscope morphology exercises, then submit the integrated report at GREEN LAB. No additional specimen collection is required; these records do not prove species identity, toxins or pollution.")
                        : "\n\nNEXT DEPLOYMENT | MISSION 05 — WATERWAY PULSE\nCompare water-quality context and preliminary bio-scanner observations across at least two habitat types. Record two meter observations and two scanner screenings using the existing field tools, then submit the report at GREEN LAB. These are simulated training values, not real environmental measurements. A meter reading or scanner signal cannot identify a species or prove pollution or toxin presence.")
                    : "The main survey remains open until all four river transects are recorded. Wildlife observations are optional supporting context. Training records are simulated and must never be presented as real Sarawak monitoring data.") : "");
            GUIStyle dossierStyle = this.dossierStyle;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 66f, width - 48f, height - 125f), dossier, dossierStyle, ref dossierScrollPosition);
            if (rescueComplete)
            {
                if (GUI.Button(new Rect(panel.x + 20f, panel.yMax - 38f,
                    width * 0.48f, 30f), "BACK TO MISSIONS"))
                    showStoryDossier = false;
                if (GUI.Button(new Rect(panel.x + width * 0.52f, panel.yMax - 38f,
                    width * 0.45f, 30f), "OPEN EVIDENCE REVIEW"))
                    { showStoryDossier = false; showEvidenceInvestigation = true; }
            }
            else if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f,
                width * 0.3f, 30f), "BACK TO MISSIONS"))
                showStoryDossier = false;
            return;
        }

        if (showEvidenceInvestigation)
        {
            if (!BlackwaterRescueScientist.AllResearchersRescued)
            {
                showEvidenceInvestigation = false;
                showStoryDossier = true;
                return;
            }

            float investigationScale = Mathf.Clamp((height - 32f) / 528f, 0.72f, 1f);
            GUIStyle investigationHeading = investigationHeadingStyle;
            GUI.Label(new Rect(panel.x + 24f, panel.y + 62f * investigationScale, width - 48f, 30f * investigationScale),
                "POST-RESCUE EVIDENCE REVIEW  |  " +
                InvestigationCompletionCount() + "/3 CONCLUSIONS VERIFIED", investigationHeading);

            float tabY = panel.y + 102f * investigationScale;
            float tabWidth = (width - 60f) / 3f;
            string[] investigationTabs = { "CULTURE REPORT", "RELAY AUDIT", "ACCESS MESSAGE" };
            for (int i = 0; i < investigationTabs.Length; i++)
            {
                string tabLabel = investigationTabs[i] +
                    (investigationComplete[i] ? "  ✓" : "");
                if (GUI.Button(new Rect(panel.x + 20f + i * (tabWidth + 10f),
                    tabY, tabWidth, 34f * investigationScale), tabLabel))
                {
                    selectedInvestigationIndex = i;
                    investigationFeedback = "Choose the conclusion supported by this record.";
                }
            }

            string prompt;
            string[] answers;
            int correctAnswer;
            switch (selectedInvestigationIndex)
            {
                case 0:
                    prompt = "DR. LIYANA + CULTURE VESSEL REPORT\nThe report records abnormal growth in isolated vessels. What can the team responsibly conclude?";
                    answers = new string[]
                    {
                        "The report proves the organism was toxic.",
                        "The report records abnormal growth, but species identity and toxin status remain unconfirmed.",
                        "The report proves the field samples caused the incident."
                    };
                    correctAnswer = 1;
                    break;
                case 1:
                    prompt = "DR. HAFIZ + POWER RELAY AUDIT\nThe audit records a manual relay shutdown before the alarm. What remains unknown?";
                    answers = new string[]
                    {
                        "Whether the relay was disabled manually.",
                        "Whether an outage occurred.",
                        "Who authorised the shutdown and why it was done."
                    };
                    correctAnswer = 2;
                    break;
                default:
                    prompt = "DR. ARMAN + LOWER-LEVEL MESSAGE\nThe message is partial and Arman recalls restricted access. What is the sound next step?";
                    answers = new string[]
                    {
                        "Treat the director as guilty based on the message alone.",
                        "Cross-check the recollection against access logs and other independent records.",
                        "Assume the message confirms every missing researcher's condition."
                    };
                    correctAnswer = 1;
                    break;
            }

            GUIStyle promptStyle = investigationPromptStyle;
            GUI.Label(new Rect(panel.x + 26f, panel.y + 151f * investigationScale, width - 52f, 78f * investigationScale),
                prompt, promptStyle);

            float answerY = panel.y + 240f * investigationScale;
            float answerHeight = 48f * investigationScale;
            float answerGap = 8f * investigationScale;
            for (int i = 0; i < answers.Length; i++)
            {
                GUI.enabled = !investigationComplete[selectedInvestigationIndex];
                if (GUI.Button(new Rect(panel.x + 28f,
                    answerY + i * (answerHeight + answerGap), width - 56f, answerHeight), answers[i]))
                {
                    if (i == correctAnswer)
                    {
                        investigationComplete[selectedInvestigationIndex] = true;
                        SaveCampaignProgress();
                        investigationFeedback = "SUPPORTED CONCLUSION — This interpretation matches the limits of the record. Keep the distinction between observation and inference.";
                    }
                    else
                    {
                        investigationFeedback = "NOT SUPPORTED — Re-read the record. Do not infer toxin status, authorisation or personnel condition from incomplete evidence.";
                    }
                }
            }
            GUI.enabled = true;

            GUIStyle feedbackStyle = investigationFeedbackStyle;
            feedbackStyle.normal.textColor = investigationComplete[selectedInvestigationIndex]
                ? new Color(0.35f, 1f, 0.78f)
                : new Color(1f, 0.82f, 0.42f);
            GUI.Label(new Rect(panel.x + 28f, panel.y + 408f * investigationScale, width - 56f, 40f * investigationScale),
                investigationFeedback, feedbackStyle);

            if (InvestigationCompletionCount() == 3)
            {
                bool canFileDebrief = BlackwaterEvidenceTerminal.EvidenceTransmitted &&
                    BlackwaterRescueScientist.AllResearchersRescued;
                string completionText = debriefFiled
                    ? "DEBRIEF FILED — The chapter is closed. Return to BLACKWATER for the final accountability review."
                    : canFileDebrief
                        ? "ALL THREE CONCLUSIONS VERIFIED — File the final debrief to close this chapter."
                        : "FINAL REVIEW LOCKED — Transmit the field log and assist all four researchers first.";
                GUI.Label(new Rect(panel.x + 28f, panel.y + 430f * investigationScale, width - 56f, 44f * investigationScale),
                    completionText, body);

                GUI.enabled = !debriefFiled && canFileDebrief;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 70f,
                    width * 0.60f, 28f), debriefFiled ? "FIELD DEBRIEF FILED" : "FILE FINAL FIELD DEBRIEF"))
                {
                    // Re-check the full story chain at the point of commitment.
                    if (BlackwaterEvidenceTerminal.EvidenceTransmitted &&
                        BlackwaterRescueScientist.AllResearchersRescued &&
                        InvestigationCompletionCount() == 3)
                    {
                        debriefFiled = true;
                        SaveCampaignProgress();
                        statusMessage = "BLACKWATER CHAPTER CLOSED — GREEN LAB has archived the independent evidence review.";
                    }
                }
                GUI.enabled = true;
            }

            if (GUI.Button(new Rect(panel.x + width * 0.28f, panel.yMax - 38f,
                width * 0.44f, 30f), "BACK TO STORY DOSSIER"))
                { showEvidenceInvestigation = false; showStoryDossier = true; }
            return;
        }

        if (showRiverTransectReview)
        {
            string[] transects = CollectAlgae.GetCurrentExpeditionRiverTransectRecords();
            string review = "RIVER TRANSECT REVIEW | CURRENT EXPEDITION\n\n" +
                "Recorded stations: " + transects.Length + " / 4\n\n" +
                "COMPARE THE REACHES\n" +
                "UPPER CANOPY REACH — shaded upper-river setting. Canopy cover and bank vegetation are habitat context, not a measurement of water chemistry.\n\n" +
                "FOREST BEND — flowing freshwater reach. Note channel form, flow conditions and riparian cover consistently between visits.\n\n" +
                "PEATLAND TRANSITION — possible freshwater-to-brackish transition. Do not assume salinity; it must be measured with suitable calibrated equipment.\n\n" +
                "LOWER ESTUARY REACH — tidal and estuarine influence may vary with tide and rainfall. Record sampling time and tide context in a real study.\n\n" +
                "HOW TO INTERPRET THE RECORDS\nCompare habitat descriptions and sampling context across stations. A visual transect does not provide pH, salinity, dissolved oxygen, turbidity, species identity or toxin status. Use calibrated instruments and appropriate laboratory methods for those measurements.\n\n" +
                "TRAINING DATA NOTICE\nThese are in-game training observations, not real Sarawak monitoring data. No specimens were collected at the transect stops.\n\n" +
                "YOUR FIELD RECORDS\n";
            if (transects.Length == 0)
                review += "No transect stations recorded yet. Board the research skiff and press B at a marked river transect buoy.";
            else
                for (int i = 0; i < transects.Length; i++)
                    review += "\n\n" + (i + 1) + ". " + transects[i];

            GUIStyle transectStyle = this.transectStyle;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 74f, width - 48f, height - 132f),
                review, transectStyle, ref transectScrollPosition);
            if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f,
                width * 0.3f, 30f), "BACK TO LAB"))
                showRiverTransectReview = false;
            return;
        }

        if (showFieldReport)
        {
            string report = BuildFieldReport(CollectAlgae.GetCurrentExpeditionSampleRecords());
            GUIStyle reportStyle = this.reportStyle;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 142f, width - 48f, height - 205f), report, reportStyle, ref reportScrollPosition);

            bool recoverySurveyComplete = debriefFiled && CollectAlgae.ExpeditionRiverTransectCount >= 4;
            if (debriefFiled && recoverySurveyComplete)
            {
                GUI.enabled = !riverRecoveryReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.54f, panel.yMax - 38f,
                    width * 0.42f, 30f), riverRecoveryReportFiled ? "REPORT FILED" : "SUBMIT RIVER RECOVERY REPORT"))
                {
                    if (debriefFiled && CollectAlgae.ExpeditionRiverTransectCount >= 4)
                    {
                        riverRecoveryReportFiled = true;
                        SaveCampaignProgress();
                        statusMessage = "RIVER RECOVERY COMPLETE — GREEN LAB has received the independent baseline training report.";
                    }
                }
                GUI.enabled = true;
                if (GUI.Button(new Rect(panel.x + 0.02f * width, panel.yMax - 38f,
                    width * 0.46f, 30f), "BACK TO SAMPLES"))
                    showFieldReport = false;
            }
            else if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f,
                width * 0.3f, 30f), "BACK TO SAMPLES"))
                showFieldReport = false;
            return;
        }

        if (showResearchMissions)
        {
            string[] expeditionRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
            int expeditionAnalysed = GetExpeditionAnalysedSampleCount();
            int habitatCount = CountUniqueHabitats(expeditionRecords);
            int securedTarget = Mathf.Min(expeditionRecords.Length, 3);
            int analysedTarget = Mathf.Min(expeditionAnalysed, 3);
            bool surveyDone = expeditionRecords.Length >= 3;
            bool microscopeDone = expeditionAnalysed >= 3;
            bool diversityDone = habitatCount >= 3;
            int transectCount = CollectAlgae.ExpeditionRiverTransectCount;
            bool transectsDone = transectCount >= 4;
            string missions = "EXPEDITION RESEARCH OBJECTIVES\n\n" +
                (surveyDone ? "[COMPLETE] " : "[IN PROGRESS] ") + "1. FIELD SURVEY\nSecure at least 3 field samples. Progress: " + securedTarget + " / 3\n\n" +
                (microscopeDone ? "[COMPLETE] " : "[IN PROGRESS] ") + "2. MICROSCOPY TRAINING\nReview at least 3 collected slides at the digital microscope. Progress: " + analysedTarget + " / 3\n\n" +
                (diversityDone ? "[COMPLETE] " : "[IN PROGRESS] ") + "3. ECOSYSTEM COMPARISON\nCollect samples from at least 3 different habitat types. Progress: " + habitatCount + " / 3\n\n" +
                (transectsDone ? "[COMPLETE] " : "[OPTIONAL] ") + "4. RIVER TRANSECT SURVEY\nVisit the four marked river stations aboard the research skiff and press B at each buoy. Progress: " + Mathf.Min(transectCount, 4) + " / 4. Review your habitat notes using TRANSECTS in GREEN LAB. This activity is optional and does not gate the story campaign.\n\n" +
                "FIELD SCIENCE CHALLENGE\nCompare freshwater, peat-swamp, brackish and marine conditions. Remember: pH, salinity and water colour provide context, but cannot identify a species or prove pollution by themselves.\n\n" +
                "SAFETY BRIEFING\nIf water changes colour or fish appear distressed, keep your distance, record observations and report the event. Never touch, taste or collect suspected harmful blooms without trained supervision.";
            bool storyUnlocked = surveyDone && microscopeDone && diversityDone;
            missions += "\n\nSTORY CAMPAIGN\n" + (storyUnlocked
                ? "All research prerequisites complete. A confidential field dossier is now available."
                : "Complete all three research objectives to unlock the first story dossier.");
            if (storyUnlocked)
            {
                missions += "\n\nBLACKWATER STORY PROGRESS\n" +
                    (BlackwaterFacilityDoor.IsOpen
                        ? "[COMPLETE] Security door opened"
                        : "[NEXT] Locate the restricted facility and open its security door") + "\n" +
                    (BlackwaterEvidenceTerminal.EvidenceRecovered
                        ? "[COMPLETE] Restricted field log recovered"
                        : "[PENDING] Recover the field log from the facility terminal") + "\n" +
                    (BlackwaterEvidenceTerminal.EvidenceTransmitted
                        ? (BlackwaterRescueScientist.AllResearchersRescued
                            ? (debriefFiled
                                ? "\n[COMPLETE] All four missing researchers assisted (4/4).\n[COMPLETE] Three evidence conclusions verified and final field debrief filed. BLACKWATER chapter closed."
                                : "\n[COMPLETE] All four missing researchers assisted (4/4).\n[NEXT] Review all three post-rescue evidence questions, then file the final field debrief in GREEN LAB.")
                            : "\n[NEXT] Locate the lower-access holding bay and assist the missing researchers. Progress: " + BlackwaterRescueScientist.RescuedResearcherCount + "/4.")
                        : "");
            }
            if (debriefFiled)
            {
                bool recoverySurveyComplete = transectsDone;
                missions += "\n\nMISSION 02 | RIVER RECOVERY\n" +
                    (riverRecoveryReportFiled ? "[COMPLETE] " : recoverySurveyComplete ? "[READY FOR REPORT] " : "[ACTIVE] ") + "Independent ecological baseline survey\n" +
                    (transectsDone ? "[COMPLETE] " : "[NEXT] ") + "1. Record all four river transect stations aboard the research skiff. Progress: " + Mathf.Min(transectCount, 4) + " / 4\n" +
                    "[OPTIONAL] 2. Observe local wildlife from a respectful distance and add notes to the Field Journal if interested. No sightings are required.\n" +
                    "[INFO] 3. Review TRANSECTS and REPORT in GREEN LAB. Existing records count; no new specimen collection is required.\n\n" +
                    (recoverySurveyComplete
                        ? (riverRecoveryReportFiled
                            ? "REPORT FILED — GREEN LAB has archived the independent baseline training report. Mission 02 is complete; the next deployment briefing will follow."
                            : "SURVEY COMPLETE — All four habitat transects are recorded. Open REPORT in GREEN LAB and submit the River Recovery report. Wildlife observations are optional supporting context.")
                        : "GREEN LAB REQUEST — Establish a cautious post-incident baseline. Record all four river transects and compare habitat context. Wildlife sightings are optional; do not infer pollution, species identity or toxin status from visual observations.");

                if (riverRecoveryReportFiled)
                {
                    string[] wildlifeRecords = CollectAlgae.GetCurrentExpeditionWildlifeObservationRecords();
                    bool kingfisherLogged = false;
                    bool mudskipperLogged = false;
                    bool egretLogged = false;
                    foreach (string wildlifeRecord in wildlifeRecords)
                    {
                        if (wildlifeRecord.IndexOf("Collared Kingfisher", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            kingfisherLogged = true;
                        if (wildlifeRecord.IndexOf("Mudskipper", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            mudskipperLogged = true;
                        if (wildlifeRecord.IndexOf("Little Egret", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            egretLogged = true;
                    }

                    missions += "\n\nOPTIONAL FIELD GUIDE | TIDAL FRONTIER\n" +
                        (tidalMangroveReportFiled ? "[OPTIONAL ACTIVITY CLOSED] " : "[OPTIONAL ACTIVITY] ") +
                        "Mangrove and estuary biodiversity observation\n" +
                        (kingfisherLogged ? "[JOURNAL ENTRY] " : "[OPTIONAL] ") +
                        "Collared Kingfisher — observe from the mangrove boardwalk.\n" +
                        (mudskipperLogged ? "[JOURNAL ENTRY] " : "[OPTIONAL] ") +
                        "Mudskipper — observe from the estuary boardwalk.\n" +
                        (egretLogged ? "[JOURNAL ENTRY] " : "[OPTIONAL] ") +
                        "Little Egret — observe near the tidal pool.\n" +
                        "Use V only if you want to add a wildlife note. Never handle animals or leave the boardwalk. Wildlife is not part of the main microalgae mission requirements.\n\n" +
                        (tidalMangroveReportFiled
                            ? "OPTIONAL FIELD GUIDE CLOSED — Main microalgae research progression continues."
                            : "You may record these species for extra Field Journal context, or continue the main research campaign without observing them.");
                    if (tidalMangroveReportFiled)
                    {
                        bool monkeyLogged = false;
                        bool hornbillLogged = false;
                        bool monitorLogged = false;
                        foreach (string wildlifeRecord in wildlifeRecords)
                        {
                            if (wildlifeRecord.IndexOf("Proboscis Monkey", System.StringComparison.OrdinalIgnoreCase) >= 0)
                                monkeyLogged = true;
                            if (wildlifeRecord.IndexOf("Rhinoceros Hornbill", System.StringComparison.OrdinalIgnoreCase) >= 0)
                                hornbillLogged = true;
                            if (wildlifeRecord.IndexOf("Asian Water Monitor", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                                wildlifeRecord.IndexOf("Water Monitor", System.StringComparison.OrdinalIgnoreCase) >= 0)
                                monitorLogged = true;
                        }
                        missions += "\n\nOPTIONAL FIELD GUIDE | CANOPY WATCH\n" +
                            (canopyWatchReportFiled ? "[OPTIONAL ACTIVITY CLOSED] " : "[OPTIONAL ACTIVITY] ") +
                            "Rainforest canopy and river-edge biodiversity observation\n" +
                            (monkeyLogged ? "[JOURNAL ENTRY] " : "[OPTIONAL] ") +
                            "Proboscis Monkey — observe from a respectful distance.\n" +
                            (hornbillLogged ? "[JOURNAL ENTRY] " : "[OPTIONAL] ") +
                            "Rhinoceros Hornbill — observe from a respectful distance; never approach nests.\n" +
                            (monitorLogged ? "[JOURNAL ENTRY] " : "[OPTIONAL] ") +
                            "Asian Water Monitor — observe near the wetland edge.\n" +
                            "Use V only if you want to add a wildlife note. Never feed or handle animals. These sightings are not required for the microalgae campaign.\n\n" +
                            (canopyWatchReportFiled
                                ? "OPTIONAL FIELD GUIDE CLOSED — Continue to the main waterway and microalgae research objectives."
                                : "You may add these species to the Field Journal for extra ecological context, or skip wildlife observation entirely.");
                    }
                    if (canopyWatchReportFiled)
                    {
                        string[] observations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
                        int meterCount = CountObservationType(observations, "WATER-QUALITY OBSERVATION");
                        int scannerCount = CountObservationType(observations, "BIO-SCANNER SCREENING");
                        int habitatCountForPulse = CountUniqueHabitats(observations);
                        bool waterwayPulseSurveyComplete = meterCount >= 2 && scannerCount >= 2 && habitatCountForPulse >= 2;
                        missions += "\n\nMISSION 05 | WATERWAY PULSE\n" +
                            (waterwayPulseReportFiled ? "[COMPLETE] " : waterwayPulseSurveyComplete ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                            "Waterway habitat-context and screening comparison\n" +
                            (meterCount >= 2 ? "[COMPLETE] " : "[NEXT] ") +
                            "1. Record two portable water-quality meter observations. Progress: " + Mathf.Min(meterCount, 2) + " / 2\n" +
                            (scannerCount >= 2 ? "[COMPLETE] " : "[NEXT] ") +
                            "2. Record two preliminary bio-scanner screenings. Progress: " + Mathf.Min(scannerCount, 2) + " / 2\n" +
                            (habitatCountForPulse >= 2 ? "[COMPLETE] " : "[NEXT] ") +
                            "3. Compare at least two distinct habitat contexts. Progress: " + Mathf.Min(habitatCountForPulse, 2) + " / 2\n" +
                            "Use existing field tools at suitable sample points. Meter values and scanner outputs are simulated training data; neither identifies species nor proves pollution or toxin presence.\n\n" +
                            (waterwayPulseReportFiled
                                ? "REPORT FILED — GREEN LAB has archived the waterway comparison training record. Mission 05 is complete."
                                : waterwayPulseSurveyComplete
                                    ? "SURVEY COMPLETE — The required meter and screening records span at least two habitat contexts. Submit the Waterway Pulse report below."
                                    : "NEW DEPLOYMENT — Compare water context and preliminary screening across at least two habitats. You need two meter observations and two scanner screenings; existing records count. This is not a real waterway assessment.");
                        if (waterwayPulseReportFiled)
                        {
                            int synthesisTransects = CollectAlgae.ExpeditionRiverTransectCount;
                            int synthesisSamples = GetExpeditionAnalysedSampleCount();
                            bool synthesisReady = synthesisTransects >= 4 && ResearchPrerequisitesComplete;
                            missions += "\n\nMISSION 06 | RIVER-TO-ESTUARY SYNTHESIS\n" +
                                (riverEstuarySynthesisReportFiled ? "[COMPLETE] " : synthesisReady ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                                "Integrated habitat and microscopy evidence review\n" +
                                (synthesisTransects >= 4 ? "[COMPLETE] " : "[NEXT] ") +
                                "1. Review all four river transect records. Progress: " + Mathf.Min(synthesisTransects, 4) + " / 4\n" +
                                (synthesisSamples >= 3 && ResearchPrerequisitesComplete ? "[COMPLETE] " : "[NEXT] ") +
                                "2. Review at least three analysed sample slides representing three habitat types. Progress: " + Mathf.Min(synthesisSamples, 3) + " / 3\n" +
                                "3. Compare habitat notes with microscope morphology exercises. Keep field observations separate from laboratory interpretation; neither dataset alone confirms species identity, toxins or pollution.\n\n" +
                                (riverEstuarySynthesisReportFiled
                                    ? "REPORT FILED — GREEN LAB has archived the river-to-estuary evidence synthesis training report. Mission 06 is complete."
                                    : synthesisReady
                                        ? "REVIEW COMPLETE — The four transects and three-habitat microscopy prerequisites are available. Submit the synthesis report below."
                                        : "NEW DEPLOYMENT — Revisit GREEN LAB and complete the integrated review using the existing Field Journal and microscope records. No additional specimen collection is required.");
                        }
                        if (riverEstuarySynthesisReportFiled)
                        {
                            missions += "\n\nMISSION 07 | BLOOM RESPONSE READINESS\n" +
                                (bloomPreparednessReportFiled ? "[COMPLETE] " : bloomResponseDrillComplete ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                                "Responsible response to a suspected harmful algal bloom\n" +
                                (bloomResponseQuestionIndex >= 1 ? "[COMPLETE] " : "[NEXT] ") +
                                "1. Protect people and wildlife; do not touch, taste or disturb a suspected bloom.\n" +
                                (bloomResponseQuestionIndex >= 2 ? "[COMPLETE] " : "[NEXT] ") +
                                "2. Treat a field scanner as preliminary screening, not toxin confirmation.\n" +
                                (bloomResponseQuestionIndex >= 3 ? "[COMPLETE] " : "[NEXT] ") +
                                "3. Follow permissions, trained sampling protocols and competent laboratory or authority guidance.\n\n" +
                                (bloomPreparednessReportFiled
                                    ? "REPORT FILED — The responsible bloom-response training drill is complete."
                                    : bloomResponseDrillComplete
                                        ? "DRILL COMPLETE — File the Mission 07 report below."
                                        : "OPEN THE BLOOM RESPONSE DRILL — Complete three short evidence-based decisions. No field collection or contact with a suspected bloom is required.");
                            if (bloomPreparednessReportFiled)
                            {
                                missions += "\n\nMISSION 08 | MICROSCOPE MORPHOLOGY CALIBRATION\n" +
                                    (morphologyCalibrationReportFiled ? "[COMPLETE] " : morphologyCalibrationComplete ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                                    "Describe visible microalgal structures cautiously\n" +
                                    (morphologyCalibrationQuestionIndex >= 1 ? "[COMPLETE] " : "[NEXT] ") + "1. Record chain-like cell arrangement without assigning a species name.\n" +
                                    (morphologyCalibrationQuestionIndex >= 2 ? "[COMPLETE] " : "[NEXT] ") + "2. Recognise a possible silica-containing diatom frustule without inferring toxicity or habitat.\n" +
                                    (morphologyCalibrationQuestionIndex >= 3 ? "[COMPLETE] " : "[NEXT] ") + "3. Use diagnostic references or expert confirmation when basic microscopy is inconclusive.\n\n" +
                                    (morphologyCalibrationReportFiled ? "REPORT FILED — The microscope morphology calibration is complete." : morphologyCalibrationComplete ? "CALIBRATION COMPLETE — File the Mission 08 report below." : "OPEN MORPHOLOGY CALIBRATION — Complete three evidence-based observations; no real species identification is claimed.");
                            }
                        }
                    }
                }
            }
            if (morphologyCalibrationReportFiled)
            {
                missions += "\n\nMISSION 09 | MICROALGAE IDENTIFICATION FOR EVERYONE\n" +
                    (taxonomyMissionReportFiled ? "[COMPLETE] " : taxonomyMissionComplete ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                    "Learn the big groups using simple visual clues — no science background needed\n" +
                    (taxonomyQuestionIndex >= 1 ? "[COMPLETE] " : "[NEXT] ") + "1. Green colour is a clue, not a final species name.\n" +
                    (taxonomyQuestionIndex >= 2 ? "[COMPLETE] " : "[NEXT] ") + "2. A glass-like patterned shell may point to a diatom.\n" +
                    (taxonomyQuestionIndex >= 3 ? "[COMPLETE] " : "[NEXT] ") + "3. Cyanobacteria are photosynthetic bacteria, not true algae.\n\n" +
                    (taxonomyMissionReportFiled ? "REPORT FILED — The beginner-friendly identification lesson is complete." : taxonomyMissionComplete ? "LESSON COMPLETE — File the Mission 09 report below." : "OPEN THE BEGINNER LESSON — Plain-language clues, optional hints and retryable questions.");
            }
            if (taxonomyMissionReportFiled)
            {
                string[] discoveryObservations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
                int discoveryScans = CountObservationType(discoveryObservations, "BIO-SCANNER SCREENING");
                int discoveryScanHabitats = CountUniqueHabitats(discoveryObservations);
                bool discoveryReady = expeditionRecords.Length >= 3 && habitatCount >= 3 && discoveryScans >= 3 && discoveryScanHabitats >= 3;
                missions += "\n\nMISSION 10 | MICROALGAE FIELD DISCOVERY\n" +
                    (fieldDiscoveryReportFiled ? "[COMPLETE] " : discoveryReady ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                    "Explore three habitats and compare field clues\n" +
                    (expeditionRecords.Length >= 3 && habitatCount >= 3 ? "[COMPLETE] " : "[NEXT] ") + "1. Secure samples from at least three different habitat types. Progress: " + Mathf.Min(expeditionRecords.Length, 3) + " samples / " + Mathf.Min(habitatCount, 3) + " habitats\n" +
                    (discoveryScans >= 3 && discoveryScanHabitats >= 3 ? "[COMPLETE] " : "[NEXT] ") + "2. Use the bio-scanner for three preliminary observations across three habitats. Progress: " + Mathf.Min(discoveryScans, 3) + " scans / " + Mathf.Min(discoveryScanHabitats, 3) + " habitats\n" +
                    "3. Compare your notes in the Field Journal. Look for differences; do not guess an exact species from colour or scanner output.\n\n" +
                    (fieldDiscoveryReportFiled ? "REPORT FILED — Your field-discovery comparison is archived." : discoveryReady ? "DISCOVERY COMPLETE — Submit the Mission 10 report in the field-discovery panel." : "NEW DEPLOYMENT — Explore at your own pace. Existing valid field records count; use J to review your Field Journal.");
                if (fieldDiscoveryReportFiled)
                {
                    int reviewedSlides = GetExpeditionAnalysedSampleCount();
                    bool labReviewReady = ResearchPrerequisitesComplete;
                    missions += "\n\nMISSION 11 | MICROSCOPE EVIDENCE REVIEW\n" +
                        (labEvidenceReviewReportFiled ? "[COMPLETE] " : labReviewReady ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                        "Connect field samples with microscope observations\n" +
                        (reviewedSlides >= 3 ? "[COMPLETE] " : "[NEXT] ") + "1. Review at least three collected slides at the digital microscope. Progress: " + Mathf.Min(reviewedSlides, 3) + " / 3\n" +
                        (labReviewReady ? "[COMPLETE] " : "[NEXT] ") + "2. Make sure your reviewed samples represent at least three habitat types.\n" +
                        "3. Compare field records with visible structures on the training slides. Keep observations and interpretations separate.\n\n" +
                        (labEvidenceReviewReportFiled ? "REPORT FILED — GREEN LAB has archived the field-to-microscope evidence review." : labReviewReady ? "REVIEW READY — Open the Mission 11 panel and file the evidence review." : "RETURN TO THE DIGITAL MICROSCOPE — Existing sample records count; no new collection is required.");
                    if (labEvidenceReviewReportFiled)
                    {
                        int traceableSamples = 0;
                        HashSet<string> traceableHabitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
                        foreach (string sampleRecord in expeditionRecords)
                        {
                            bool hasId = sampleRecord.Contains("\nSAMPLE ID: EXP-");
                            bool hasHabitat = sampleRecord.Contains("\nHABITAT: ");
                            bool hasTime = sampleRecord.Contains("\nSCENARIO TIME: ");
                            bool hasEquipment = sampleRecord.Contains("\nCOLLECTION EQUIPMENT: ");
                            bool hasMethod = sampleRecord.Contains("\nMETHOD NOTE: ");
                            bool hasQuality = sampleRecord.Contains("\nSAMPLE QUALITY NOTE: ");
                            if (!(hasId && hasHabitat && hasTime && hasEquipment && hasMethod && hasQuality)) continue;
                            int habitatStart = sampleRecord.IndexOf("\nHABITAT: ") + "\nHABITAT: ".Length;
                            int habitatEnd = sampleRecord.IndexOf('\n', habitatStart);
                            string habitat = habitatEnd >= 0 ? sampleRecord.Substring(habitatStart, habitatEnd - habitatStart) : sampleRecord.Substring(habitatStart);
                            traceableSamples++;
                            traceableHabitats.Add(habitat.Trim());
                        }
                        bool traceabilityReady = traceableSamples >= 3 && traceableHabitats.Count >= 3;
                        missions += "\n\nMISSION 12 | SAMPLE TRACEABILITY & CARE\n" +
                            (sampleTraceabilityReportFiled ? "[COMPLETE] " : traceabilityReady ? "[READY FOR REPORT] " : "[ACTIVE] ") +
                            "Check that field samples carry useful collection records\n" +
                            (traceableSamples >= 3 ? "[COMPLETE] " : "[NEXT] ") + "1. Review three sample records with an ID, habitat, scenario time, equipment and method notes. Progress: " + Mathf.Min(traceableSamples, 3) + " / 3\n" +
                            (traceableHabitats.Count >= 3 ? "[COMPLETE] " : "[NEXT] ") + "2. Make sure those records represent three different habitats. Progress: " + Mathf.Min(traceableHabitats.Count, 3) + " / 3\n" +
                            "3. Read the handling and sample-quality notes. They explain labelling, preservation guidance, equipment rinsing and method limitations.\n\n" +
                            (sampleTraceabilityReportFiled ? "REPORT FILED — The sample traceability training review is archived." : traceabilityReady ? "RECORDS READY — Open Mission 12 and file the traceability review." : "COLLECT AND REVIEW THIS EXPEDITION’S RECORDS — older archive entries remain available but do not count toward this mission.");
                    }
                }
            }
            GUIStyle missionStyle = this.missionStyle;
            float missionScrollHeight = height - 205f;
            if (riverRecoveryReportFiled) missionScrollHeight -= 46f;
            if (tidalMangroveReportFiled) missionScrollHeight -= 46f;
            if (canopyWatchReportFiled) missionScrollHeight -= 46f;
            if (waterwayPulseReportFiled) missionScrollHeight -= 32f;
            if (riverEstuarySynthesisReportFiled) missionScrollHeight -= 32f;
            if (bloomPreparednessReportFiled) missionScrollHeight -= 32f;
            if (morphologyCalibrationReportFiled) missionScrollHeight -= 32f;
            if (taxonomyMissionReportFiled) missionScrollHeight -= 32f;
            if (fieldDiscoveryReportFiled) missionScrollHeight -= 32f;
            if (labEvidenceReviewReportFiled) missionScrollHeight -= 32f;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 142f, width - 48f, missionScrollHeight), missions, missionStyle, ref missionScrollPosition);
            if (riverRecoveryReportFiled)
            {
                GUI.enabled = !tidalMangroveReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 74f,
                    width * 0.60f, 28f), tidalMangroveReportFiled ? "OPTIONAL FIELD GUIDE CLOSED" : "CONTINUE MAIN RESEARCH (WILDLIFE OPTIONAL)"))
                {
                    tidalMangroveReportFiled = true;
                    SaveCampaignProgress();
                    statusMessage = "MAIN RESEARCH CONTINUES — wildlife observations remain optional Field Journal activities.";
                }
                GUI.enabled = true;
            }
            if (tidalMangroveReportFiled)
            {
                GUI.enabled = !canopyWatchReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 106f,
                    width * 0.60f, 28f), canopyWatchReportFiled ? "OPTIONAL FIELD GUIDE CLOSED" : "CONTINUE MAIN RESEARCH (WILDLIFE OPTIONAL)"))
                {
                    canopyWatchReportFiled = true;
                    SaveCampaignProgress();
                    statusMessage = "MAIN RESEARCH CONTINUES — wildlife observations remain optional Field Journal activities.";
                }
                GUI.enabled = true;
            }
            if (canopyWatchReportFiled)
            {
                string[] pulseObservations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
                int meterCount = CountObservationType(pulseObservations, "WATER-QUALITY OBSERVATION");
                int scannerCount = CountObservationType(pulseObservations, "BIO-SCANNER SCREENING");
                int habitatCountForPulse = CountUniqueHabitats(pulseObservations);
                bool pulseReady = meterCount >= 2 && scannerCount >= 2 && habitatCountForPulse >= 2;
                GUI.enabled = pulseReady && !waterwayPulseReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 138f,
                    width * 0.60f, 28f), waterwayPulseReportFiled ? "WATERWAY PULSE REPORT FILED" : "SUBMIT WATERWAY PULSE REPORT"))
                {
                    string[] currentObservations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
                    int currentMeterCount = CountObservationType(currentObservations, "WATER-QUALITY OBSERVATION");
                    int currentScannerCount = CountObservationType(currentObservations, "BIO-SCANNER SCREENING");
                    int currentHabitatCount = CountUniqueHabitats(currentObservations);
                    if (currentMeterCount >= 2 && currentScannerCount >= 2 && currentHabitatCount >= 2)
                    {
                        waterwayPulseReportFiled = true;
                        SaveCampaignProgress();
                        statusMessage = "WATERWAY PULSE COMPLETE — GREEN LAB has received the comparative field training report.";
                    }
                }
                GUI.enabled = true;
            }
            if (waterwayPulseReportFiled)
            {
                int synthesisTransects = CollectAlgae.ExpeditionRiverTransectCount;
                bool synthesisReady = synthesisTransects >= 4 && ResearchPrerequisitesComplete;
                GUI.enabled = synthesisReady && !riverEstuarySynthesisReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 170f,
                    width * 0.60f, 28f), riverEstuarySynthesisReportFiled ? "RIVER-TO-ESTUARY REPORT FILED" : "SUBMIT RIVER-TO-ESTUARY REPORT"))
                {
                    if (CollectAlgae.ExpeditionRiverTransectCount >= 4 && ResearchPrerequisitesComplete && waterwayPulseReportFiled)
                    {
                        riverEstuarySynthesisReportFiled = true;
                        SaveCampaignProgress();
                        statusMessage = "RIVER-TO-ESTUARY SYNTHESIS COMPLETE — GREEN LAB has received the integrated evidence training report.";
                    }
                }
                GUI.enabled = true;
            }
            if (riverEstuarySynthesisReportFiled)
            {
                GUI.enabled = !bloomPreparednessReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 202f,
                    width * 0.60f, 28f), bloomPreparednessReportFiled ? "BLOOM RESPONSE REPORT FILED" : bloomResponseDrillComplete ? "RESUME / FILE BLOOM RESPONSE REPORT" : "OPEN BLOOM RESPONSE DRILL"))
                {
                    showBloomResponseDrill = true;
                    showResearchMissions = false;
                }
                GUI.enabled = true;
            }
            if (bloomPreparednessReportFiled)
            {
                GUI.enabled = !morphologyCalibrationReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 234f,
                    width * 0.60f, 28f), morphologyCalibrationReportFiled ? "MORPHOLOGY REPORT FILED" : morphologyCalibrationComplete ? "RESUME / FILE MORPHOLOGY REPORT" : "OPEN MORPHOLOGY CALIBRATION"))
                {
                    showMorphologyCalibration = true;
                    showResearchMissions = false;
                }
                GUI.enabled = true;
            }
            if (morphologyCalibrationReportFiled)
            {
                GUI.enabled = !taxonomyMissionReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 266f,
                    width * 0.60f, 28f), taxonomyMissionReportFiled ? "MICROALGAE ID REPORT FILED" : taxonomyMissionComplete ? "RESUME / FILE IDENTIFICATION REPORT" : "OPEN MICROALGAE ID FOR EVERYONE"))
                {
                    showTaxonomyPrimer = true;
                    showResearchMissions = false;
                    showTaxonomyHint = false;
                }
                GUI.enabled = true;
            }
            if (taxonomyMissionReportFiled)
            {
                GUI.enabled = !fieldDiscoveryReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 298f,
                    width * 0.60f, 28f), fieldDiscoveryReportFiled ? "FIELD DISCOVERY REPORT FILED" : "OPEN MICROALGAE FIELD DISCOVERY"))
                {
                    showFieldDiscovery = true;
                    showResearchMissions = false;
                }
                GUI.enabled = true;
            }
            if (fieldDiscoveryReportFiled)
            {
                GUI.enabled = !labEvidenceReviewReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 330f,
                    width * 0.60f, 28f), labEvidenceReviewReportFiled ? "MICROSCOPE REVIEW REPORT FILED" : "OPEN MICROSCOPE EVIDENCE REVIEW"))
                {
                    showLabEvidenceReview = true;
                    showResearchMissions = false;
                }
                GUI.enabled = true;
            }
            if (labEvidenceReviewReportFiled)
            {
                GUI.enabled = !sampleTraceabilityReportFiled;
                if (GUI.Button(new Rect(panel.x + width * 0.20f, panel.yMax - 362f,
                    width * 0.60f, 28f), sampleTraceabilityReportFiled ? "SAMPLE TRACEABILITY REPORT FILED" : "OPEN SAMPLE TRACEABILITY REVIEW"))
                {
                    showSampleTraceability = true;
                    showResearchMissions = false;
                }
                GUI.enabled = true;
            }
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f,
                width * 0.42f, 30f), "BACK TO SAMPLES"))
                showResearchMissions = false;
            GUI.enabled = storyUnlocked;
            if (GUI.Button(new Rect(panel.x + width * 0.54f, panel.yMax - 38f,
                width * 0.42f, 30f), storyUnlocked ? "OPEN STORY DOSSIER" : "DOSSIER LOCKED"))
                showStoryDossier = true;
            GUI.enabled = true;
            return;
        }

        if (showBloomResponseDrill)
        {
            GUI.Label(new Rect(panel.x + 22f, panel.y + 64f, width - 44f, 46f),
                "MISSION 07 | BLOOM RESPONSE READINESS", heading);
            string[] questions = {
                "A shoreline has an unusual green surface film and a possible bloom warning. What is the safest first response?",
                "A handheld field scanner reports an elevated screening signal. What can this result establish?",
                "A monitoring team is asked to collect a sample from a suspected bloom. What is the responsible approach?"
            };
            string[,] choices = {
                { "Keep people and animals away; do not touch or taste it; notify the relevant authority.", "Collect a sample immediately with bare hands to identify it.", "Assume the colour proves a toxic cyanobacteria bloom." },
                { "It confirms the toxin concentration and identifies the species.", "It is preliminary screening only; use appropriate laboratory confirmation and expert interpretation.", "It proves the water is safe if the signal is low." },
                { "Collect without permission because the site is public.", "Use any container and release leftover culture at another site.", "Follow permissions, trained protocols, suitable PPE, clean labelled containers and authority/lab guidance." }
            };
            int[] correct = { 0, 1, 2 };
            if (bloomResponseQuestionIndex < 3)
            {
                GUI.Label(new Rect(panel.x + 28f, panel.y + 128f, width - 56f, 96f),
                    "DECISION " + (bloomResponseQuestionIndex + 1) + " / 3\n" + questions[bloomResponseQuestionIndex], body);
                for (int option = 0; option < 3; option++)
                {
                    int capturedOption = option;
                    if (GUI.Button(new Rect(panel.x + 28f, panel.y + 235f + option * 58f,
                        width - 56f, 48f), choices[bloomResponseQuestionIndex, option]))
                    {
                        if (capturedOption == correct[bloomResponseQuestionIndex])
                        {
                            bloomResponseQuestionIndex++;
                            bloomResponseFeedback = bloomResponseQuestionIndex >= 3
                                ? "ALL THREE DECISIONS CORRECT — File the Mission 07 training report."
                                : "CORRECT — The response protects people, wildlife and evidence quality.";
                            if (bloomResponseQuestionIndex >= 3)
                                bloomResponseDrillComplete = true;
                                SaveCampaignProgress();
                        }
                        else
                        {
                            bloomResponseFeedback = "NOT QUITE — Review the safety and evidence limits, then try again.";
                        }
                    }
                }
            }
            else
            {
                GUI.Label(new Rect(panel.x + 28f, panel.y + 150f, width - 56f, 110f),
                    "DRILL COMPLETE\nYou correctly distinguished precautionary response, preliminary screening and responsible sampling. A field signal is not a toxin test or species identification.", body);
                if (!bloomPreparednessReportFiled && GUI.Button(new Rect(panel.x + 70f, panel.y + 300f,
                    width - 140f, 42f), "FILE MISSION 07 REPORT"))
                {
                    if (!bloomResponseDrillComplete || bloomResponseQuestionIndex < 3)
                    {
                        bloomResponseFeedback = "REPORT LOCKED — Complete all three safety decisions first.";
                        return;
                    }
                    bloomPreparednessReportFiled = true;
                    SaveCampaignProgress();
                    statusMessage = "MISSION 07 COMPLETE — GREEN LAB has archived the responsible bloom-response training report.";
                    showBloomResponseDrill = false;
                    showResearchMissions = true;
                }
            }
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 105f, width - 48f, 48f),
                bloomResponseFeedback, noteStyle);
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f, width - 36f, 30f),
                "BACK TO MISSIONS"))
            {
                showBloomResponseDrill = false;
                showResearchMissions = true;
            }
            return;
        }

        if (showMorphologyCalibration)
        {
            GUI.Label(new Rect(panel.x + 22f, panel.y + 64f, width - 44f, 46f),
                "MISSION 08 | MICROSCOPE MORPHOLOGY CALIBRATION", heading);
            string[] questions = {
                "A prepared slide shows long chains of attached cells. Which description is the safest first record?",
                "A sample contains rigid, geometrically patterned cell walls. What can this observation support?",
                "Two organisms look similar under a basic field microscope. What is the best next step before naming either one?"
            };
            string[,] choices = {
                { "Record a filament or chain-like arrangement and note the observed cell shape.", "Name a species from the chain shape alone.", "Assume every chain-forming organism is a cyanobacterium." },
                { "It proves the organism is toxic.", "It may be consistent with a silica-containing diatom frustule; confirm using diagnostic features and references.", "It proves the sample came from seawater." },
                { "Choose the name that looks most familiar.", "Use habitat colour as the deciding test.", "Record uncertainty, compare diagnostic morphology and consult suitable taxonomic references or expert confirmation." }
            };
            int[] correct = { 0, 1, 2 };
            if (morphologyCalibrationQuestionIndex < 3)
            {
                GUI.Label(new Rect(panel.x + 28f, panel.y + 128f, width - 56f, 96f),
                    "OBSERVATION " + (morphologyCalibrationQuestionIndex + 1) + " / 3\n" + questions[morphologyCalibrationQuestionIndex], body);
                for (int option = 0; option < 3; option++)
                {
                    int capturedOption = option;
                    if (GUI.Button(new Rect(panel.x + 28f, panel.y + 235f + option * 58f,
                        width - 56f, 48f), choices[morphologyCalibrationQuestionIndex, option]))
                    {
                        if (capturedOption == correct[morphologyCalibrationQuestionIndex])
                        {
                            morphologyCalibrationQuestionIndex++;
                            morphologyCalibrationFeedback = morphologyCalibrationQuestionIndex >= 3
                                ? "ALL THREE OBSERVATIONS CORRECT — File the Mission 08 training report."
                                : "CORRECT — Describe what is visible before making an identification.";
                            if (morphologyCalibrationQuestionIndex >= 3)
                                morphologyCalibrationComplete = true;
                                SaveCampaignProgress();
                        }
                        else
                        {
                            morphologyCalibrationFeedback = "NOT QUITE — Separate direct morphology observations from assumptions about identity, habitat or toxicity.";
                        }
                    }
                }
            }
            else
            {
                GUI.Label(new Rect(panel.x + 28f, panel.y + 150f, width - 56f, 110f),
                    "CALIBRATION COMPLETE\nYou distinguished cell arrangement, a possible diatom frustule feature and the need for cautious identification. This is a training exercise; it does not identify a real collected organism.", body);
                if (!morphologyCalibrationReportFiled && GUI.Button(new Rect(panel.x + 70f, panel.y + 300f,
                    width - 140f, 42f), "FILE MISSION 08 REPORT"))
                {
                    if (!morphologyCalibrationComplete || morphologyCalibrationQuestionIndex < 3)
                    {
                        morphologyCalibrationFeedback = "REPORT LOCKED — Complete all three morphology observations first.";
                        return;
                    }
                    morphologyCalibrationReportFiled = true;
                    SaveCampaignProgress();
                    statusMessage = "MISSION 08 COMPLETE — GREEN LAB has archived the microscope morphology calibration report.";
                    showMorphologyCalibration = false;
                    showResearchMissions = true;
                }
            }
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 105f, width - 48f, 48f),
                morphologyCalibrationFeedback, noteStyle);
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f, width - 36f, 30f),
                "BACK TO MISSIONS"))
            {
                showMorphologyCalibration = false;
                showResearchMissions = true;
            }
            return;
        }

        if (showTaxonomyPrimer)
        {
            GUI.Label(new Rect(panel.x + 22f, panel.y + 64f, width - 44f, 46f),
                "MISSION 09 | MICROALGAE IDENTIFICATION — NO SCIENCE BACKGROUND NEEDED", heading);
            GUI.Label(new Rect(panel.x + 28f, panel.y + 112f, width - 56f, 88f),
                "QUICK START: Microalgae are tiny living things found in water. Many use sunlight to make their own food. You do not need to memorise names — look for clues, compare them and stay curious.", body);
            if (taxonomyQuestionIndex < 3)
            {
                string[] questions = {
                    "You see tiny green cells in a drop of water. What is the best first conclusion?",
                    "You see tiny cells with a golden-brown look and a hard, glass-like patterned outer shell. Which group is a useful possibility?",
                    "A blue-green patch is seen in the water. Which statement is scientifically careful?"
                };
                string[,] choices = {
                    { "It could be a kind of green microalga. Record its colour and shape, then check more clues.", "Its exact species is confirmed by its green colour alone.", "It must be safe because it is green." },
                    { "A diatom may be present. Its shell-like wall is called a frustule and often contains silica.", "It must be a tiny animal because it has a shell.", "The colour proves it is toxic." },
                    { "Blue-green colour alone proves it is harmless algae.", "It must be a plant because it uses sunlight.", "Some cyanobacteria are photosynthetic bacteria; colour alone cannot confirm what is present." }
                };
                int[] correct = { 0, 0, 2 };
                string[] hints = {
                    "HINT: Green pigment helps many organisms capture sunlight, but several groups can look green. Colour is only one clue.",
                    "HINT: Diatoms often have a detailed, glass-like outer wall. Scientists call this wall a frustule.",
                    "HINT: Cyanobacteria can look blue-green and use sunlight, but they are bacteria — not true algae."
                };
                GUI.Label(new Rect(panel.x + 28f, panel.y + 202f, width - 56f, 34f),
                    "CLUE " + (taxonomyQuestionIndex + 1) + " / 3  |  Choose the best answer", investigationHeadingStyle);
                GUI.Label(new Rect(panel.x + 28f, panel.y + 238f, width - 56f, 54f),
                    questions[taxonomyQuestionIndex], body);
                for (int option = 0; option < 3; option++)
                {
                    int capturedOption = option;
                    if (GUI.Button(new Rect(panel.x + 28f, panel.y + 280f + option * 52f,
                        width - 56f, 46f), choices[taxonomyQuestionIndex, option], answerStyle))
                    {
                        if (capturedOption == correct[taxonomyQuestionIndex])
                        {
                            taxonomyQuestionIndex++;
                            showTaxonomyHint = false;
                            taxonomyFeedback = taxonomyQuestionIndex >= 3
                                ? "GREAT WORK — You used clues carefully. You do not need to know every scientific name to explore this world."
                                : "THAT'S RIGHT — A good scientist starts with clues, not guesses. Keep going!";
                            if (taxonomyQuestionIndex >= 3)
                                taxonomyMissionComplete = true;
                                SaveCampaignProgress();
                        }
                        else
                        {
                            taxonomyFeedback = "GOOD TRY — Not every clue gives a final answer. Read the hint if you want, then try again. There is no penalty.";
                        }
                    }
                }
                if (GUI.Button(new Rect(panel.x + 28f, panel.y + 432f, width - 56f, 26f),
                    showTaxonomyHint ? "HIDE HINT" : "NEED A HINT?  SHOW A SIMPLE CLUE"))
                {
                    showTaxonomyHint = !showTaxonomyHint;
                    taxonomyFeedback = showTaxonomyHint ? hints[taxonomyQuestionIndex] : "No penalty for taking your time — choose when you feel ready.";
                }
            }
            else
            {
                GUI.Label(new Rect(panel.x + 28f, panel.y + 220f, width - 56f, 150f),
                    "LESSON COMPLETE!\nYou explored green microalgae clues, the glass-like shell of a possible diatom, and the difference between algae and cyanobacteria. These clues help narrow possibilities — they do not prove an exact species or whether water is safe.", body);
                if (!taxonomyMissionReportFiled && GUI.Button(new Rect(panel.x + 70f, panel.y + 390f,
                    width - 140f, 42f), "FILE MISSION 09 REPORT"))
                {
                    if (!taxonomyMissionComplete || taxonomyQuestionIndex < 3)
                    {
                        taxonomyFeedback = "REPORT LOCKED — Complete all three identification clues first.";
                        return;
                    }
                    taxonomyMissionReportFiled = true;
                    SaveCampaignProgress();
                    statusMessage = "MISSION 09 COMPLETE — GREEN LAB has archived the beginner-friendly microalgae identification lesson.";
                    showTaxonomyPrimer = false;
                    showResearchMissions = true;
                }
            }
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 72f, width - 48f, 28f),
                taxonomyFeedback, noteStyle);
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f, width - 36f, 30f),
                "BACK TO MISSIONS"))
            {
                showTaxonomyPrimer = false;
                showResearchMissions = true;
            }
            return;
        }

        if (showFieldDiscovery)
        {
            string[] discoveryRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
            string[] discoveryObservations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
            int discoveryHabitats = CountUniqueHabitats(discoveryRecords);
            int discoveryScans = CountObservationType(discoveryObservations, "BIO-SCANNER SCREENING");
            int discoveryScanHabitats = CountUniqueHabitats(discoveryObservations);
            bool samplesReady = discoveryRecords.Length >= 3 && discoveryHabitats >= 3;
            bool scansReady = discoveryScans >= 3 && discoveryScanHabitats >= 3;
            bool discoveryReady = samplesReady && scansReady;
            GUI.Label(new Rect(panel.x + 22f, panel.y + 64f, width - 44f, 46f),
                "MISSION 10 | MICROALGAE FIELD DISCOVERY", heading);
            GUI.Label(new Rect(panel.x + 30f, panel.y + 124f, width - 60f, 230f),
                "YOUR FIELD DISCOVERY\n\n" +
                "1. Explore the Sarawak habitats and secure at least three water samples from three different habitat types. Use the water bottle or plankton net.\n\n" +
                "2. At three habitat types, select the bio-scanner and make a preliminary observation. The scanner is a clue-gathering tool, not a species test.\n\n" +
                "3. Press J to open the Field Journal. Compare habitat notes, sample methods and scanner observations. You do not need to memorise scientific names.\n\n" +
                "SAMPLES: " + Mathf.Min(discoveryRecords.Length, 3) + "/3  |  SAMPLE HABITATS: " + Mathf.Min(discoveryHabitats, 3) + "/3\n" +
                "SCANNER OBSERVATIONS: " + Mathf.Min(discoveryScans, 3) + "/3  |  SCANNED HABITATS: " + Mathf.Min(discoveryScanHabitats, 3) + "/3\n\n" +
                (discoveryReady ? "READY — Your field records cover the required three habitats. Review the Journal, then file the report." : "KEEP EXPLORING — Your existing records count, so you can continue from where you left off."), body);
            GUI.enabled = discoveryReady && !fieldDiscoveryReportFiled;
            if (GUI.Button(new Rect(panel.x + 70f, panel.y + 390f, width - 140f, 42f),
                fieldDiscoveryReportFiled ? "MISSION 10 REPORT FILED" : "FILE MISSION 10 FIELD REPORT"))
            {
                string[] latestSamples = CollectAlgae.GetCurrentExpeditionSampleRecords();
                string[] latestObservations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
                bool latestDiscoveryReady = latestSamples.Length >= 3 &&
                    CountUniqueHabitats(latestSamples) >= 3 &&
                    CountObservationType(latestObservations, "BIO-SCANNER SCREENING") >= 3 &&
                    CountUniqueHabitats(latestObservations) >= 3;
                if (!latestDiscoveryReady || fieldDiscoveryReportFiled)
                {
                    statusMessage = "REPORT NOT FILED — Recheck three samples and three scanner observations across three habitats.";
                    return;
                }
                fieldDiscoveryReportFiled = true;
                SaveCampaignProgress();
                statusMessage = "MISSION 10 COMPLETE — GREEN LAB has archived the three-habitat field-discovery comparison.";
                showFieldDiscovery = false;
                showResearchMissions = true;
            }
            GUI.enabled = true;
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 72f, width - 48f, 28f),
                "Field clues help guide investigation; they do not prove exact identity, toxins or water safety.", noteStyle);
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f, width - 36f, 30f), "BACK TO MISSIONS"))
            {
                showFieldDiscovery = false;
                showResearchMissions = true;
            }
            return;
        }

        if (showLabEvidenceReview)
        {
            string[] labRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
            int reviewedCount = GetExpeditionAnalysedSampleCount();
            bool reviewReady = ResearchPrerequisitesComplete;
            HashSet<string> reviewedHabitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            string evidenceList = "REVIEWED SLIDES\n";
            foreach (string record in labRecords)
            {
                if (!analysedRecords.Contains(record)) continue;
                string[] recordLines = record.Split('\n');
                string sampleTitle = recordLines.Length > 0 ? recordLines[0] : "Unnamed sample";
                string habitatName = "Habitat not recorded";
                foreach (string recordLine in recordLines)
                {
                    if (!recordLine.StartsWith("HABITAT: ")) continue;
                    habitatName = recordLine.Substring("HABITAT: ".Length).Trim();
                    break;
                }
                if (!reviewedHabitats.Add(habitatName)) continue;
                evidenceList += "• " + sampleTitle + " — " + habitatName + "\n";
            }
            GUI.Label(new Rect(panel.x + 22f, panel.y + 64f, width - 44f, 46f),
                "MISSION 11 | MICROSCOPE EVIDENCE REVIEW", heading);
            GUI.Label(new Rect(panel.x + 30f, panel.y + 118f, width - 60f, 265f),
                "FROM FIELD TO MICROSCOPE\n\n" +
                "A field sample tells you where and how water was collected. A microscope slide lets you examine visible structures. The two records answer different questions, so compare them without jumping to an exact species name.\n\n" +
                evidenceList + "\nSLIDES REVIEWED: " + Mathf.Min(reviewedCount, 3) + "/3  |  HABITATS REPRESENTED: " + Mathf.Min(reviewedHabitats.Count, 3) + "/3\n\n" +
                (reviewReady ? "READY — Three or more slides have been reviewed across at least three habitat types." : "NOT READY YET — Visit the digital microscope and review samples from three different habitats. Existing records count."), body);
            GUI.enabled = reviewReady && !labEvidenceReviewReportFiled;
            if (GUI.Button(new Rect(panel.x + 70f, panel.y + 390f, width - 140f, 42f),
                labEvidenceReviewReportFiled ? "MISSION 11 REPORT FILED" : "FILE MISSION 11 REVIEW"))
            {
                string[] latestLabRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
                HashSet<string> latestReviewedHabitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
                foreach (string latestRecord in latestLabRecords)
                {
                    if (!analysedRecords.Contains(latestRecord)) continue;
                    string latestHabitat = "Habitat not recorded";
                    foreach (string latestLine in latestRecord.Split('\n'))
                    {
                        if (latestLine.StartsWith("HABITAT: "))
                        {
                            latestHabitat = latestLine.Substring("HABITAT: ".Length).Trim();
                            break;
                        }
                    }
                    latestReviewedHabitats.Add(latestHabitat);
                }
                if (latestLabRecords.Length < 3 || GetExpeditionAnalysedSampleCount() < 3 ||
                    GetExpeditionAnalysedHabitatCount() < 3 || labEvidenceReviewReportFiled)
                {
                    statusMessage = "REPORT NOT FILED — Review at least three slides from three different habitats.";
                    return;
                }
                labEvidenceReviewReportFiled = true;
                SaveCampaignProgress();
                statusMessage = "MISSION 11 COMPLETE — GREEN LAB has archived the field-to-microscope evidence review.";
                showLabEvidenceReview = false;
                showResearchMissions = true;
            }
            GUI.enabled = true;
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 72f, width - 48f, 28f),
                "A microscope clue is not, by itself, a confirmed species identification.", noteStyle);
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f, width - 36f, 30f), "BACK TO MISSIONS"))
            {
                showLabEvidenceReview = false;
                showResearchMissions = true;
            }
            return;
        }

        if (showSampleTraceability)
        {
            string[] sampleRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
            int traceableSamples = 0;
            HashSet<string> traceableHabitats = new HashSet<string>();
            string traceabilityList = "FIELD RECORD CHECK\n";
            foreach (string sampleRecord in sampleRecords)
            {
                string[] recordLines = sampleRecord.Split('\n');
                string sampleTitle = recordLines.Length > 0 ? recordLines[0] : "Unnamed sample";
                string sampleId = "";
                string habitat = "";
                bool hasTime = false, hasEquipment = false, hasMethod = false, hasQuality = false;
                foreach (string recordLine in recordLines)
                {
                    if (recordLine.StartsWith("SAMPLE ID: ")) sampleId = recordLine.Substring("SAMPLE ID: ".Length).Trim();
                    else if (recordLine.StartsWith("HABITAT: ")) habitat = recordLine.Substring("HABITAT: ".Length).Trim();
                    else if (recordLine.StartsWith("SCENARIO TIME: ")) hasTime = true;
                    else if (recordLine.StartsWith("COLLECTION EQUIPMENT: ")) hasEquipment = true;
                    else if (recordLine.StartsWith("METHOD NOTE: ")) hasMethod = true;
                    else if (recordLine.StartsWith("SAMPLE QUALITY NOTE: ")) hasQuality = true;
                }
                bool complete = !string.IsNullOrEmpty(sampleId) && !string.IsNullOrEmpty(habitat) && hasTime && hasEquipment && hasMethod && hasQuality;
                if (complete)
                {
                    traceableSamples++;
                    traceableHabitats.Add(habitat);
                }
                traceabilityList += (complete ? "[READY] " : "[CHECK] ") + sampleTitle + " — " +
                    (string.IsNullOrEmpty(sampleId) ? "ID missing" : sampleId) + " — " +
                    (string.IsNullOrEmpty(habitat) ? "habitat missing" : habitat) + "\n";
            }
            bool traceabilityReady = traceableSamples >= 3 && traceableHabitats.Count >= 3;
            GUI.Label(new Rect(panel.x + 22f, panel.y + 64f, width - 44f, 46f),
                "MISSION 12 | SAMPLE TRACEABILITY & CARE", heading);
            GUI.Label(new Rect(panel.x + 30f, panel.y + 118f, width - 60f, 265f),
                "WHY KEEP A GOOD FIELD RECORD?\n\n" +
                "A sample is much more useful when the lab can tell where it came from and how it was collected. Check the sample ID, habitat, time, equipment, method and sample-quality note.\n\n" +
                traceabilityList + "\nCOMPLETE RECORDS: " + Mathf.Min(traceableSamples, 3) + "/3  |  DIFFERENT HABITATS: " + Mathf.Min(traceableHabitats.Count, 3) + "/3\n\n" +
                (traceabilityReady ? "READY — Three complete records cover three habitats. Read their handling notes before filing." : "KEEP REVIEWING — You need three complete records from three different habitats in this expedition."), body);
            GUI.enabled = traceabilityReady && !sampleTraceabilityReportFiled;
            if (GUI.Button(new Rect(panel.x + 70f, panel.y + 390f, width - 140f, 42f),
                sampleTraceabilityReportFiled ? "MISSION 12 REPORT FILED" : "FILE MISSION 12 REVIEW"))
            {
                string[] latestTraceRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
                int latestTraceableCount = 0;
                HashSet<string> latestTraceableHabitats = new HashSet<string>();
                foreach (string latestRecord in latestTraceRecords)
                {
                    string[] latestLines = latestRecord.Split('\n');
                    string latestId = "", latestHabitat = "";
                    bool latestTime = false, latestEquipment = false, latestMethod = false, latestQuality = false;
                    foreach (string latestLine in latestLines)
                    {
                        if (latestLine.StartsWith("SAMPLE ID: ")) latestId = latestLine.Substring("SAMPLE ID: ".Length).Trim();
                        else if (latestLine.StartsWith("HABITAT: ")) latestHabitat = latestLine.Substring("HABITAT: ".Length).Trim();
                        else if (latestLine.StartsWith("SCENARIO TIME: ")) latestTime = true;
                        else if (latestLine.StartsWith("COLLECTION EQUIPMENT: ")) latestEquipment = true;
                        else if (latestLine.StartsWith("METHOD NOTE: ")) latestMethod = true;
                        else if (latestLine.StartsWith("SAMPLE QUALITY NOTE: ")) latestQuality = true;
                    }
                    if (!string.IsNullOrEmpty(latestId) && !string.IsNullOrEmpty(latestHabitat) &&
                        latestTime && latestEquipment && latestMethod && latestQuality)
                    {
                        latestTraceableCount++;
                        latestTraceableHabitats.Add(latestHabitat);
                    }
                }
                if (latestTraceableCount < 3 || latestTraceableHabitats.Count < 3 || sampleTraceabilityReportFiled)
                {
                    statusMessage = "REPORT NOT FILED — Check three complete sample records from three different habitats.";
                    return;
                }
                sampleTraceabilityReportFiled = true;
                SaveCampaignProgress();
                statusMessage = "MISSION 12 COMPLETE — GREEN LAB has archived the sample traceability and responsible handling review.";
                showSampleTraceability = false;
                showResearchMissions = true;
            }
            GUI.enabled = true;
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 72f, width - 48f, 28f),
                "Training records are simulated; real sampling requires permission and approved protocols.", noteStyle);
            if (GUI.Button(new Rect(panel.x + 18f, panel.yMax - 38f, width - 36f, 30f), "BACK TO MISSIONS"))
            {
                showSampleTraceability = false;
                showResearchMissions = true;
            }
            return;
        }

        if (showScientificReferences)
        {
            string references = "SCIENTIFIC REFERENCES & RESPONSIBLE RESEARCH\n\n" +
                "These sources support the educational science in Microalgae Hunter. They are provided so players and educators can check the original material.\n\n" +
                "1. UNESCO-IOC / IAEA (2016)\nGuide for Designing and Implementing a Plan to Monitor Toxin-Producing Microalgae, 2nd edition. IOC Manuals and Guides No. 59. Covers monitoring design, sampling sites, plankton nets, water-sampling bottles, preservation and analysis.\nhttps://unesdoc.unesco.org/ark:/48223/pf0000214510_eng\n\n" +
                "2. WORLD HEALTH ORGANIZATION (2021)\nToxic Cyanobacteria in Water, 2nd edition. Guidance on cyanobacteria, toxins, monitoring and public-health risk management.\nhttps://www.who.int/publications/m/item/toxic-cyanobacteria-in-water---second-edition\n\n" +
                "3. IOC-UNESCO HARMFUL ALGAL BLOOM PROGRAMME\nOfficial publication and reference hub for harmful algal bloom science, including the IOC-IAEA microalgae monitoring guide.\nhttps://hab.ioc-unesco.org/publications/\n\n" +
                "4. WORLD REGISTER OF MARINE SPECIES (WoRMS)\nTaxonomic database for checking marine organism names and classification. Taxonomy can change; check the accepted name and cited taxonomic sources.\nhttps://www.marinespecies.org/\n\n" +
                "RESEARCH REVIEWS — MICROALGAE APPLICATIONS\n5. Tiong, I. K. R. et al. (2020). Chlorella vulgaris: a perspective on its potential for combining high biomass with high value bioproducts. Applied Phycology, 1(1). Review of biomass and bioproduct research; outcomes depend on strain and cultivation conditions.\nhttps://doi.org/10.1080/26388081.2020.1715256\n\n" +
                "6. Current challenges of microalgae applications: exploiting the potential of non-conventional microalgae species (2023). Journal of the Science of Food and Agriculture. Review of opportunities and practical limitations across food, feed and environmental applications.\nhttps://doi.org/10.1002/jsfa.13136\n\n" +
                "7. Extracellular Metabolites from Industrial Microalgae and Their Biotechnological Potential (2016). Marine Drugs, 14(10), 191. Review of selected industrial microalgae, products and application areas.\nhttps://pmc.ncbi.nlm.nih.gov/articles/PMC5082339/\n\n" +
                "RESEARCH LIMITATION\nThese are review papers, not instructions to culture, harvest or process organisms. They summarize research; commercial suitability, safety and composition vary by strain, production conditions and regulation. No medical benefit is promised.\n\n" +
                "RESPONSIBLE USE & FIELD ETHICS\n• The game does not authorise collecting organisms from real rivers, wetlands or protected areas. Obtain landowner and relevant authority permission before any real sampling.\n• Never collect from protected habitats or remove more material than an approved study requires. Follow local laws, permits, institutional procedures and trained-supervisor instructions.\n• Do not release cultured organisms, aquarium water or laboratory material into the environment. Prevent transfer of organisms between waterways; clean and decontaminate equipment using an approved protocol.\n• Never touch, taste or take home suspected harmful blooms. Keep a safe distance and report concerns to the appropriate authority.\n• Benefits described in the codex are research or commercial applications, not instructions to harvest wild biomass or medical claims.\n\n" +
                "SCIENCE / FICTION BOUNDARY\nScientific facts and cited guidance are educational. BLACKWATER, its facility and its story events are fictional. In-game measurements are simulated and are not real Sarawak environmental monitoring data.";
            GUIStyle referencesStyle = this.referencesStyle;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 74f, width - 48f, height - 132f), references, referencesStyle, ref referencesScrollPosition);
            if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f,
                width * 0.3f, 30f), "BACK TO LAB"))
                showScientificReferences = false;
            return;
        }

        if (showSamplingProtocol)
        {
            string protocol = "FIELD SAMPLING PROTOCOL | FROM RIVER TO LAB\n\n" +
                "1. PLAN THE SITE\nRecord the habitat, location, date, time, weather and visible water conditions. Compare sites consistently; tide, rainfall and time of day can change estuary conditions.\n\n" +
                "2. CHOOSE THE RIGHT TOOL\nWATER BOTTLE: collect a labelled water sample for later processing.\nPLANKTON NET: concentrate plankton from a known volume or tow; mesh size affects which organisms are retained.\nBIO-SCANNER: use for field observation only. It does not collect or confirm a specimen.\n\n" +
                "3. PREVENT CONTAMINATION\nUse clean, suitable containers. Avoid touching the inside of caps or bottles. Rinse reusable equipment appropriately between sites, and keep each sample clearly labelled. Record the collection method so results can be compared fairly.\n\n" +
                "4. RETURN TO GREEN LAB\nLog the sample, prepare a suitable microscope slide and compare cell shape, size and colony arrangement with reliable references. Field colour and basic water readings are clues, not species identification. Some identifications need expert or molecular confirmation.\n\n" +
                "SAFETY FIRST\nNever taste wild water or handle suspected harmful algal blooms. If water is discoloured or fish appear distressed, keep your distance, record observations and report the event. Follow trained-supervisor and local sampling procedures.\n\n" +
                "GAME DATA NOTE: measurements in this expedition are simulated practice values, not real Sarawak monitoring data.";
            GUIStyle protocolStyle = this.protocolStyle;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 74f, width - 48f, height - 132f), protocol, protocolStyle, ref protocolScrollPosition);
            if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f,
                width * 0.3f, 30f), "BACK TO CODEX"))
                showSamplingProtocol = false;
            return;
        }

        if (showFieldCodex)
        {
            string codex = "MICROALGAE FIELD CODEX — SPECIES & BENEFITS\n\n" +
                "CHLORELLA VULGARIS (green microalga)\nA protein-rich biomass studied and used in some food and feed products. It also has potential in wastewater nutrient removal and biomass production.\n\n" +
                "DUNALIELLA SALINA (green microalga)\nA salt-tolerant alga known for producing beta-carotene, a pigment used in food ingredients and cosmetics.\n\n" +
                "HAEMATOCOCCUS PLUVIALIS (green microalga)\nA major natural source of astaxanthin, a red carotenoid used in supplements, cosmetics and aquaculture feed.\n\n" +
                "PHAEODACTYLUM TRICORNUTUM (diatom)\nStudied for EPA omega-3 fatty acids, fucoxanthin pigment and aquaculture applications.\n\n" +
                "ISOCHRYSIS GALBANA (haptophyte)\nA source of DHA-rich lipids and an important live feed organism in marine hatcheries, supporting the early growth of shellfish and fish larvae.\n\n" +
                "NANNOCHLOROPSIS (genus; e.g. N. oceanica)\nMarine microalgae studied for EPA-rich oils, aquaculture feed and biofuel research. Species and strain determine the actual composition.\n\n" +
                "SCENEDESMUS OBLIQUUS (green microalga)\nOften forms small coenobia (groups of attached cells). It is studied in biomass production and nutrient-removal systems; shape and cell arrangement vary with strain and growth conditions.\n\n" +
                "MICROCYSTIS AERUGINOSA (cyanobacterium)\nA colony-forming freshwater cyanobacterium associated with some harmful algal blooms. Certain strains can produce microcystins, but toxin production cannot be judged by colour or appearance; laboratory toxin testing is required. Never approach, touch or collect a suspected bloom without trained supervision.\n\n" +
                "ARTHROSPIRA PLATENSIS (cyanobacterium; commonly called Spirulina)\nA protein- and phycocyanin-rich photosynthetic bacterium used in some food products and natural blue pigment applications. It is NOT a true alga in strict taxonomy.\n\n" +
                "WHY MICROALGAE MATTER IN NATURE\nPhotosynthetic microalgae form the base of many aquatic food webs, fix carbon and release oxygen. Their growth can also be used in research on nutrient recovery and wastewater treatment, but performance depends on species, strain and controlled conditions.\n\n" +
                "SCIENTIFIC SAFETY NOTE\nThese are representative research or commercial examples, not claims that they were found in the Sarawak samples. Benefits are potential uses, not medical promises. Never eat or handle wild samples as food: some blooms contain harmful organisms or toxins. Real species identification requires microscopy and, where needed, molecular tests and expert verification.\n\n" +
                "SCIENTIFIC REFERENCE BASIS\nField sampling principles: UNESCO-IOC, Guide for Designing and Implementing a Plan to Monitor Toxin-Producing Microalgae (2016).\nCyanobacteria and toxin-risk guidance: World Health Organization, Toxic Cyanobacteria in Water, 2nd edition (2021).\nHarmful microalgae taxonomy: IOC-UNESCO Taxonomic Reference List of Harmful Microalgae, hosted by WoRMS.\nThese references inform educational guidance; the game is not a substitute for laboratory protocols or expert identification.";
            GUIStyle codexStyle = this.codexStyle;
            DrawScrollableText(new Rect(panel.x + 24f, panel.y + 142f, width - 48f, height - 205f), codex, codexStyle, ref codexScrollPosition);
            if (GUI.Button(new Rect(panel.x + width * 0.08f, panel.yMax - 38f,
                width * 0.38f, 30f), "BACK TO SAMPLES"))
                showFieldCodex = false;
            if (GUI.Button(new Rect(panel.x + width * 0.54f, panel.yMax - 38f,
                width * 0.38f, 30f), "FIELD SAMPLING PROTOCOL"))
                showSamplingProtocol = true;
            return;
        }

        if (!string.IsNullOrEmpty(activeReviewRecord))
        {
            string sampleName = activeReviewRecord.Split('\n')[0];
            string[] questions =
            {
                "A field record lists the collection habitat. Can habitat alone confirm the exact microalgae species?",
                "A sample resembles a cyanobacterial bloom. Can colour or appearance alone tell you whether toxin is present?",
                "A bio-scanner reports a preliminary signal. Does that screening result confirm an exact species identification?"
            };
            string[] answerA =
            {
                "YES — habitat is enough to identify the species.",
                "YES — colour and appearance reliably reveal toxin presence.",
                "YES — a preliminary scanner signal is a confirmed species identification."
            };
            string[] answerB =
            {
                "NO — habitat is a clue, not proof. More evidence is needed.",
                "NO — appearance cannot confirm toxins; suitable laboratory testing is needed.",
                "NO — screening is preliminary; use microscopy, references and confirmation where needed."
            };
            // Every question is designed so the cautious, evidence-led answer is option B.
            // In particular, appearance must never be treated as a toxin test.
            int correctAnswer = 1;
            string morphologyClue = GetRecordField(activeReviewRecord, "FIELD MORPHOLOGY CLUE: ",
                "No specific morphology clue was recorded for this sample.");
            string microscopyTask = GetRecordField(activeReviewRecord, "GREEN LAB MICROSCOPY TASK: ",
                "Compare cell shape, arrangement and visible structures under the microscope.");
            string identificationLimit = GetRecordField(activeReviewRecord, "IDENTIFICATION LIMIT: ",
                "Field clues alone cannot confirm an exact species identity.");
            GUIStyle reviewTitle = reviewTitleStyle;
            float reviewScale = Mathf.Clamp((height - 150f) / 380f, 0.72f, 1f);
            GUI.Label(new Rect(panel.x + 28f, panel.y + 140f * reviewScale, width - 56f, 40f * reviewScale),
                "MICROSCOPE TRAINING  |  " + sampleName, reviewTitle);
            GUI.Label(new Rect(panel.x + 38f, panel.y + 184f * reviewScale, width - 76f, 76f * reviewScale),
                "FIELD MORPHOLOGY: " + morphologyClue +
                "\nMICROSCOPE TASK: " + microscopyTask +
                "\nIDENTIFICATION LIMIT: " + identificationLimit, body);
            GUI.Label(new Rect(panel.x + 40f, panel.y + 260f * reviewScale, width - 80f, 30f * reviewScale),
                CollectAlgae.GetSampleEvidenceSummary(activeReviewRecord), dossierStyle);
            GUI.Label(new Rect(panel.x + 42f, panel.y + 292f * reviewScale, width - 84f, 20f * reviewScale),
                "EVIDENCE CHECK " + (reviewQuestionIndex + 1) + " / 3", body);
            GUI.Label(new Rect(panel.x + 42f, panel.y + 314f * reviewScale, width - 84f, 48f * reviewScale),
                questions[reviewQuestionIndex], body);
            GUIStyle answerStyle = this.answerStyle;
            bool choseA = GUI.Button(new Rect(panel.x + 42f, panel.y + 366f * reviewScale, width - 84f, 48f * reviewScale),
                answerA[reviewQuestionIndex], answerStyle);
            bool choseB = GUI.Button(new Rect(panel.x + 42f, panel.y + 418f * reviewScale, width - 84f, 52f * reviewScale),
                answerB[reviewQuestionIndex], answerStyle);
            if (choseA || choseB)
            {
                int selectedAnswer = choseA ? 0 : 1;
                if (selectedAnswer == correctAnswer)
                {
                    reviewQuestionIndex++;
                    if (reviewQuestionIndex >= questions.Length)
                    {
                        analysedRecords.Add(activeReviewRecord);
                        SaveCampaignProgress();
                        statusMessage = BuildMorphologyNote(activeReviewRecord);
                        activeReviewRecord = null;
                        reviewQuestionIndex = 0;
                        reviewFeedback = "All three evidence checks passed. Slide review recorded.";
                    }
                    else
                    {
                        reviewFeedback = "Correct. Continue to the next evidence check.";
                    }
                }
                else
                {
                    reviewFeedback = reviewQuestionIndex == 1
                        ? "NOT QUITE. Toxin production varies; visual appearance cannot replace suitable laboratory testing."
                        : "NOT QUITE. Screening is not definitive identification. Check morphology and use appropriate expert or molecular confirmation.";
                }
            }
            GUIStyle feedbackStyle = reviewFeedbackStyle;
            GUI.Label(new Rect(panel.x + 36f, panel.y + 474f * reviewScale, width - 72f, 40f * reviewScale), reviewFeedback, feedbackStyle);
            if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f, width * 0.3f, 30f), "BACK TO SAMPLES"))
            {
                activeReviewRecord = null;
                reviewQuestionIndex = 0;
            }
            return;
        }

        float listY = panel.y + 140f;
        float rowHeight = 48f;
        float listBottom = panel.y + height - 104f;
        Rect sampleListArea = new Rect(panel.x + 24f, listY, width - 48f,
            Mathf.Max(48f, listBottom - listY));
        float sampleContentHeight = Mathf.Max(sampleListArea.height, records.Length * rowHeight);
        Rect sampleContent = new Rect(0f, 0f, sampleListArea.width - 18f, sampleContentHeight);
        sampleListScrollPosition = GUI.BeginScrollView(sampleListArea,
            sampleListScrollPosition, sampleContent);

        if (records.Length == 0)
        {
            GUI.Label(new Rect(8f, 8f, sampleContent.width - 16f, 48f),
                "NO SECURED SAMPLES YET — Return to the field and collect a sample using the approved sampling tool.", body);
        }

        for (int i = 0; i < records.Length; i++)
        {
            string record = records[i];
            string sampleName = record.Split('\n')[0];
            bool isAnalysed = analysedRecords.Contains(record);
            Rect row = new Rect(0f, i * rowHeight, sampleContent.width, 40f);
            GUI.Box(row, GUIContent.none);
            GUI.Label(new Rect(row.x + 10f, row.y + 5f, row.width - 170f, 30f),
                sampleName + (isAnalysed ? "  [SLIDE REVIEWED]" : "  [READY FOR REVIEW]"), body);
            if (!isAnalysed && GUI.Button(new Rect(row.xMax - 148f, row.y + 4f, 138f, 32f), "VIEW SLIDE"))
            {
                activeReviewRecord = record;
                reviewQuestionIndex = 0;
                reviewFeedback = "Choose the scientifically sound interpretation.";
            }
        }
        GUI.EndScrollView();

        GUIStyle note = noteStyle;
        GUI.Label(new Rect(panel.x + 24f, panel.y + height - 105f, width - 48f, 62f),
            statusMessage, note);

        float buttonY = panel.yMax - 38f;
        float buttonWidth = (width - 54f) / 6f;
        float buttonGap = 6f;
        if (GUI.Button(new Rect(panel.x + 9f, buttonY, buttonWidth, 30f), "CODEX"))
            showFieldCodex = true;
        if (GUI.Button(new Rect(panel.x + 9f + (buttonWidth + buttonGap), buttonY, buttonWidth, 30f), "SOURCES"))
            showScientificReferences = true;
        if (GUI.Button(new Rect(panel.x + 9f + (buttonWidth + buttonGap) * 2f, buttonY, buttonWidth, 30f), "REPORT"))
            showFieldReport = true;
        if (GUI.Button(new Rect(panel.x + 9f + (buttonWidth + buttonGap) * 3f, buttonY, buttonWidth, 30f), "MISSIONS"))
            showResearchMissions = true;
        if (GUI.Button(new Rect(panel.x + 9f + (buttonWidth + buttonGap) * 4f, buttonY, buttonWidth, 30f), "TRANSECTS"))
            showRiverTransectReview = true;
        if (GUI.Button(new Rect(panel.x + 9f + (buttonWidth + buttonGap) * 5f, buttonY, buttonWidth, 30f), "CLOSE"))
            ClosePanel();
    }

    private void DrawScrollableText(Rect area, string content, GUIStyle style, ref Vector2 scrollPosition)
    {
        float contentHeight = Mathf.Max(area.height,
            style.CalcHeight(new GUIContent(content), Mathf.Max(80f, area.width - 24f)) + 12f);
        Rect contentRect = new Rect(0f, 0f, Mathf.Max(80f, area.width - 18f), contentHeight);
        scrollPosition = GUI.BeginScrollView(area, scrollPosition, contentRect);
        GUI.Label(new Rect(6f, 4f, contentRect.width - 12f, contentHeight - 8f), content, style);
        GUI.EndScrollView();
    }

    private string BuildFieldReport(string[] records)
    {
        string[] transects = CollectAlgae.GetCurrentExpeditionRiverTransectRecords();
        string[] wildlife = CollectAlgae.GetCurrentExpeditionWildlifeObservationRecords();
        string[] fieldObservations = CollectAlgae.GetCurrentExpeditionFieldObservationRecords();
        int waterQualityCount = 0;
        int scannerCount = 0;
        foreach (string observation in fieldObservations)
        {
            if (observation.StartsWith("WATER-QUALITY OBSERVATION"))
                waterQualityCount++;
            else if (observation.StartsWith("BIO-SCANNER SCREENING"))
                scannerCount++;
        }

        string report = "SARAWAK EXPEDITION | CONSOLIDATED FIELD REPORT\n" +
            "SECURED SAMPLES: " + records.Length + "\n" +
            "DISTINCT SAMPLE HABITATS: " + CountUniqueHabitats(records) + "\n" +
            "WATER-QUALITY OBSERVATIONS: " + waterQualityCount + "\n" +
            "BIO-SCANNER SCREENINGS: " + scannerCount + "\n" +
            "RIVER TRANSECT STATIONS: " + transects.Length + " / 4\n" +
            "WILDLIFE SIGHTINGS: " + wildlife.Length + "\n\n";

        report += "A. SPECIMEN RECORDS\n";
        if (records.Length == 0)
            report += "No specimens secured during this session. Other observation categories remain available below.\n";
        else
        {
            foreach (string record in records)
            {
                string[] lines = record.Split('\n');
                string sampleName = lines.Length > 0 ? lines[0] : "Unknown sample";
                string sampleId = "ID not recorded";
                string habitat = "Habitat not recorded";
                string equipment = "Equipment not recorded";
                string method = "Collection method not recorded";
                string scenarioTime = "Scenario time not recorded";
                string qualityNote = "No sample-quality note recorded";
                string readings = "No field readings recorded";
                foreach (string line in lines)
                {
                    if (line.StartsWith("SAMPLE ID: ")) sampleId = line.Substring("SAMPLE ID: ".Length);
                    if (line.StartsWith("HABITAT: ")) habitat = line.Substring("HABITAT: ".Length);
                    if (line.StartsWith("COLLECTION EQUIPMENT: ")) equipment = line.Substring("COLLECTION EQUIPMENT: ".Length);
                    if (line.StartsWith("METHOD NOTE: ")) method = line.Substring("METHOD NOTE: ".Length);
                    if (line.StartsWith("SCENARIO TIME: ")) scenarioTime = line.Substring("SCENARIO TIME: ".Length);
                    if (line.StartsWith("SAMPLE QUALITY NOTE: ")) qualityNote = line.Substring("SAMPLE QUALITY NOTE: ".Length);
                    if (line.StartsWith("SIMULATED FIELD READINGS: ")) readings = line.Substring("SIMULATED FIELD READINGS: ".Length);
                }
                report += "\n" + sampleName + "  |  " + sampleId +
                    "\n" + habitat + "  |  " + scenarioTime +
                    "\n" + equipment + " — " + method +
                    "\nSAMPLE QUALITY: " + qualityNote +
                    "\n" + readings + "\n";
            }
        }

        report += "\nB. WATER-QUALITY & BIO-SCANNER OBSERVATIONS\n";
        if (fieldObservations.Length == 0)
            report += "No meter readouts or scanner screenings recorded. Use the appropriate field tool to create a separate observation; these actions do not collect a specimen.\n";
        else
            for (int i = 0; i < fieldObservations.Length; i++)
                report += "\n" + (i + 1) + ". " + fieldObservations[i] + "\n";

        report += "\nC. RIVER TRANSECT OBSERVATIONS\n";
        if (transects.Length == 0)
            report += "No transect stations recorded. Board the research skiff and use B at a marked buoy.\n";
        else
            for (int i = 0; i < transects.Length; i++)
                report += "\n" + (i + 1) + ". " + transects[i] + "\n";

        report += "\nD. WILDLIFE OBSERVATIONS\n";
        if (wildlife.Length == 0)
            report += "No wildlife sightings logged. Observe from a respectful distance and use V near a wildlife prompt.\n";
        else
            for (int i = 0; i < wildlife.Length; i++)
                report += "\n" + (i + 1) + ". " + wildlife[i] + "\n";

        report += "\nE. INTERPRETATION & DATA INTEGRITY\n" +
            "Compare temperature, pH, salinity and turbidity only where a sample or meter record contains those readings. They describe environmental context; they do not identify a microalgae species or prove pollution. Scanner entries are preliminary screening observations, not species identifications. Real monitoring may also require sampling-time and tide context, nutrients, dissolved oxygen, chlorophyll-a, microscopy and, where relevant, toxin tests.\n\n" +
            "All numerical field readings in this game are illustrative scenario values, not real Sarawak measurements. River transects are visual training observations and do not provide water chemistry, species identity or toxin status. Wildlife entries are sightings only; no animal specimen was collected. Do not treat this report as evidence about a real waterway.";
        return report;
    }

    private int CountObservationType(string[] observations, string prefix)
    {
        int count = 0;
        foreach (string observation in observations)
            if (observation.StartsWith(prefix))
                count++;
        return count;
    }

    private int InvestigationCompletionCount()
    {
        int count = 0;
        for (int i = 0; i < investigationComplete.Length; i++)
            if (investigationComplete[i]) count++;
        return count;
    }

    private int CountUniqueHabitats(string[] records)
    {
        return CollectAlgae.CountDistinctHabitats(records);
    }

    private string GetRecordField(string record, string prefix, string fallback)
    {
        if (string.IsNullOrEmpty(record) || string.IsNullOrEmpty(prefix)) return fallback;
        string[] lines = record.Split('\n');
        foreach (string line in lines)
        {
            if (line.StartsWith(prefix))
            {
                string value = line.Substring(prefix.Length).Trim();
                return string.IsNullOrEmpty(value) ? fallback : value;
            }
        }
        return fallback;
    }
    private string BuildMorphologyNote(string record)
    {
        string sampleId = "ID not recorded";
        string habitat = "unknown";
        string equipment = "collection tool not recorded";
        string[] lines = record.Split('\n');
        foreach (string line in lines)
        {
            if (line.StartsWith("SAMPLE ID: ")) sampleId = line.Substring("SAMPLE ID: ".Length);
            else if (line.StartsWith("HABITAT: ")) habitat = line.Substring("HABITAT: ".Length);
            else if (line.StartsWith("COLLECTION EQUIPMENT: ")) equipment = line.Substring("COLLECTION EQUIPMENT: ".Length);
        }

        return "SLIDE REVIEW COMPLETE  |  " + sampleId +
            "\nHabitat: " + habitat + "  |  Collected with: " + equipment +
            "\nTRAINING CHECKLIST: note cell shape, relative size, single cells vs. chains/colonies, pigment or visible structures, and movement only if observable. " +
            "Record what you can actually see; do not infer a species from habitat alone. " +
            "SIMULATED REVIEW — not a real microscope image or confirmed identification. Use reference keys and expert or molecular confirmation when needed.";
    }

    private void DrawPrompt()
    {
        if (Time.timeScale <= 0f || !showStationPrompt) return;
        GUIStyle prompt = stationPromptStyle;
        GUI.Box(new Rect(Screen.width * 0.3f, Screen.height * 0.72f,
            Screen.width * 0.4f, 42f), "[E]  USE DIGITAL MICROSCOPE", prompt);
    }

    private void OnDisable()
    {
        showStationPrompt = false;
        if (panelOpen)
            ClosePanel();
        playerCamera = null;
        nextCameraRetryTime = 0f;
    }
}
