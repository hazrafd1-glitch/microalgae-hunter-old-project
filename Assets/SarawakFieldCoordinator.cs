using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Optional field contracts issued by the Sarawak field coordinator.
/// Progress is tied to real sample and wildlife-journal actions.
/// </summary>
public class SarawakFieldCoordinator : MonoBehaviour
{
    [Header("Coordinator")]
    public string coordinatorName = "NARA";
    [Min(1f)] public float interactionDistance = 4f;
    [Tooltip("Optional head transform used for a subtle player-facing idle response.")]
    public Transform headTransform;
    private Quaternion headRestRotation;

    private const string SavePrefix = "MicroalgaeHunter.FieldContracts.v1.";
    private static bool progressLoaded;
    private static bool wildlifeContractAccepted;
    private static bool sampleContractAccepted;
    private static bool wildlifeRewardClaimed;
    private static bool sampleRewardClaimed;
    private static int researchCredits;
    private static int expeditionSampleCount;
    private static int expeditionWildlifeCount;
    private static readonly HashSet<string> recordedSampleIds = new HashSet<string>();
    private static readonly HashSet<string> recordedWildlifeIds = new HashSet<string>();

    [System.Serializable]
    private class ProgressIdData
    {
        public string[] ids;
    }
    private static bool panelOpen;
    private static SarawakFieldCoordinator panelOwner;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private bool showInteractionPrompt;

    private static int WildlifeProgress { get { return expeditionWildlifeCount; } }
    private static int SampleProgress { get { return expeditionSampleCount; } }

    /// <summary>Lifetime research-credit balance, restored from the saved profile.</summary>
    public static int ResearchCreditBalance
    {
        get { LoadProgress(); return researchCredits; }
    }

    public static bool WildlifeContractAccepted
    {
        get { LoadProgress(); return wildlifeContractAccepted; }
    }

    public static bool SampleContractAccepted
    {
        get { LoadProgress(); return sampleContractAccepted; }
    }

    public static bool HasActiveOrCompletedContract
    {
        get
        {
            LoadProgress();
            return wildlifeContractAccepted || sampleContractAccepted;
        }
    }

    public static string GetObjectiveTrackerSummary()
    {
        LoadProgress();
        string summary = "RESEARCH CREDITS  " + researchCredits;
        if (wildlifeContractAccepted)
            summary += "\nOPTIONAL WILDLIFE  " + Mathf.Min(WildlifeProgress, 3) + "/3" +
                (wildlifeRewardClaimed ? "  •  REWARD CLAIMED" :
                 WildlifeProgress >= 3 ? "  •  RETURN TO COORDINATOR TO CLAIM" : "  •  OPTIONAL");
        if (sampleContractAccepted)
            summary += "\nMICROALGAE BASELINE  " + Mathf.Min(SampleProgress, 3) + "/3" +
                (sampleRewardClaimed ? "  •  REWARD CLAIMED" :
                 SampleProgress >= 3 ? "  •  RETURN TO COORDINATOR TO CLAIM" : "  •  ACTIVE");
        return summary;
    }

    public static void RecordExpeditionSample(string sampleId)
    {
        LoadProgress();
        if (string.IsNullOrWhiteSpace(sampleId) || !recordedSampleIds.Add(sampleId.Trim())) return;
        expeditionSampleCount++;
        SaveProgress();
    }

    public static void RecordExpeditionWildlifeObservation(string observationId)
    {
        LoadProgress();
        if (string.IsNullOrWhiteSpace(observationId) || !recordedWildlifeIds.Add(observationId.Trim())) return;
        expeditionWildlifeCount++;
        SaveProgress();
    }

    private static void LoadProgressIds(string key, HashSet<string> destination)
    {
        destination.Clear();
        string json = PlayerPrefs.GetString(SavePrefix + key, "");
        if (string.IsNullOrEmpty(json)) return;
        try
        {
            ProgressIdData data = JsonUtility.FromJson<ProgressIdData>(json);
            if (data == null || data.ids == null)
                throw new System.FormatException("Saved progress ID list is empty or invalid.");

            for (int i = 0; i < data.ids.Length; i++)
                if (!string.IsNullOrWhiteSpace(data.ids[i]))
                    destination.Add(data.ids[i].Trim());
        }
        catch (System.Exception exception)
        {
            // A damaged optional-contract list must not prevent the field scene
            // from loading. Rebuild that list from valid future interactions.
            destination.Clear();
            PlayerPrefs.SetString(SavePrefix + key,
                JsonUtility.ToJson(new ProgressIdData { ids = new string[0] }));
            PlayerPrefs.Save();
            Debug.LogWarning("Field contract save list '" + key +
                "' could not be read and has been reset safely. " + exception.Message);
        }
    }

    private static void SaveProgressIds(string key, HashSet<string> source)
    {
        ProgressIdData data = new ProgressIdData { ids = new string[source.Count] };
        source.CopyTo(data.ids);
        PlayerPrefs.SetString(SavePrefix + key, JsonUtility.ToJson(data));
    }

    private Camera playerCamera;
    private float nextCameraRetryTime;
    private const float CameraRetryInterval = 2f;
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUIStyle contractHeadingStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;

    private static void LoadProgress()
    {
        if (progressLoaded) return;
        progressLoaded = true;
        wildlifeContractAccepted = PlayerPrefs.GetInt(SavePrefix + "wildlifeAccepted", 0) == 1;
        sampleContractAccepted = PlayerPrefs.GetInt(SavePrefix + "sampleAccepted", 0) == 1;
        wildlifeRewardClaimed = PlayerPrefs.GetInt(SavePrefix + "wildlifeClaimed", 0) == 1;
        sampleRewardClaimed = PlayerPrefs.GetInt(SavePrefix + "sampleClaimed", 0) == 1;
        researchCredits = Mathf.Max(0, PlayerPrefs.GetInt(SavePrefix + "credits", 0));
        int savedSampleCount = Mathf.Max(0, PlayerPrefs.GetInt(SavePrefix + "expeditionSamples", 0));
        int savedWildlifeCount = Mathf.Max(0, PlayerPrefs.GetInt(SavePrefix + "expeditionWildlife", 0));
        LoadProgressIds("sampleIds", recordedSampleIds);
        LoadProgressIds("wildlifeIds", recordedWildlifeIds);

        // The unique ID sets are the authoritative record: they prevent duplicate
        // credit for the same field action. Reconcile legacy counters against them
        // so a stale/corrupt count cannot create phantom contract progress.
        expeditionSampleCount = recordedSampleIds.Count;
        expeditionWildlifeCount = recordedWildlifeIds.Count;
        if (savedSampleCount != expeditionSampleCount ||
            savedWildlifeCount != expeditionWildlifeCount)
        {
            Debug.LogWarning("Field contract counters did not match their saved unique-ID records. " +
                "Progress counts have been reconciled to the verified ID lists.");
            SaveProgress();
        }
    }

    private static void SaveProgress()
    {
        PlayerPrefs.SetInt(SavePrefix + "wildlifeAccepted", wildlifeContractAccepted ? 1 : 0);
        PlayerPrefs.SetInt(SavePrefix + "sampleAccepted", sampleContractAccepted ? 1 : 0);
        PlayerPrefs.SetInt(SavePrefix + "wildlifeClaimed", wildlifeRewardClaimed ? 1 : 0);
        PlayerPrefs.SetInt(SavePrefix + "sampleClaimed", sampleRewardClaimed ? 1 : 0);
        PlayerPrefs.SetInt(SavePrefix + "credits", Mathf.Max(0, researchCredits));
        PlayerPrefs.SetInt(SavePrefix + "expeditionSamples", Mathf.Max(0, expeditionSampleCount));
        PlayerPrefs.SetInt(SavePrefix + "expeditionWildlife", Mathf.Max(0, expeditionWildlifeCount));
        SaveProgressIds("sampleIds", recordedSampleIds);
        SaveProgressIds("wildlifeIds", recordedWildlifeIds);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Resets optional contract acceptance, claims and active-expedition counters while
    /// preserving research credits already earned across previous expeditions.
    /// </summary>
    public static void ClearSavedContractProgress()
    {
        // A New Expedition can be requested before this component's OnEnable runs.
        // Load the saved wallet first so a session reset never erases earned credits.
        LoadProgress();
        if (panelOwner != null) panelOwner.ClosePanel();

        wildlifeContractAccepted = false;
        sampleContractAccepted = false;
        wildlifeRewardClaimed = false;
        sampleRewardClaimed = false;
        expeditionSampleCount = 0;
        expeditionWildlifeCount = 0;
        recordedSampleIds.Clear();
        recordedWildlifeIds.Clear();

        // researchCredits is a lifetime reward balance, not expedition evidence.
        SaveProgress();
    }

    private void OnEnable()
    {
        LoadProgress();
    }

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
        if (titleStyle != null && bodyStyle != null && contractHeadingStyle != null &&
            cachedGuiSkin == GUI.skin && cachedGuiWidth == Screen.width &&
            cachedGuiHeight == Screen.height) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 85, 18, 22),
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = new Color(0.35f, 1f, 0.78f);

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.width / 125, 12, 14)
        };
        bodyStyle.normal.textColor = Color.white;

        contractHeadingStyle = new GUIStyle(bodyStyle) { fontStyle = FontStyle.Bold };
        contractHeadingStyle.normal.textColor = new Color(0.45f, 0.95f, 0.82f);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetMissionSession()
    {
        wildlifeContractAccepted = false;
        sampleContractAccepted = false;
        wildlifeRewardClaimed = false;
        sampleRewardClaimed = false;
        researchCredits = 0;
        expeditionSampleCount = 0;
        expeditionWildlifeCount = 0;
        recordedSampleIds.Clear();
        recordedWildlifeIds.Clear();
        panelOpen = false;
        panelOwner = null;
        progressLoaded = false;
    }

    private void Update()
    {
        showInteractionPrompt = false;
        UpdateHeadAttention();
        if (Time.timeScale <= 0f) return;

        if (panelOpen)
        {
            if (panelOwner != this) return;
            if (InteractPressed())
            {
                ClosePanel();
                return;
            }
            if (FirstContractPressed() && !wildlifeContractAccepted)
            {
                wildlifeContractAccepted = true;
                SaveProgress();
            }
            if (SecondContractPressed() && !sampleContractAccepted)
            {
                sampleContractAccepted = true;
                SaveProgress();
            }
            if (ClaimPressed()) ClaimCompletedRewards();
            return;
        }

        CachePlayerCamera();
        Camera cam = playerCamera;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        showInteractionPrompt =
            Physics.Raycast(ray, out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide) &&
            hit.collider.GetComponentInParent<SarawakFieldCoordinator>() == this;

        if (showInteractionPrompt && InteractPressed())
            OpenPanel();
    }

    private void OpenPanel()
    {
        if (panelOpen) return;
        panelOwner = this;
        panelOpen = true;
        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        if (panelOwner != this) return;
        panelOpen = false;
        panelOwner = null;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnDisable()
    {
        if (panelOwner == this)
            ClosePanel();
        playerCamera = null;
        nextCameraRetryTime = 0f;
        showInteractionPrompt = false;
    }

    private void UpdateHeadAttention()
    {
        if (headTransform == null) return;
        CachePlayerCamera();
        Camera cam = playerCamera;
        if (cam == null) return;

        Vector3 direction = cam.transform.position - headTransform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;

        Transform parent = headTransform.parent;
        if (parent == null) return;
        Vector3 localDirection = parent.InverseTransformDirection(direction.normalized);
        float yaw = Mathf.Clamp(Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg, -32f, 32f);
        Quaternion target = Quaternion.Euler(0f, yaw, 0f);
        headTransform.localRotation = Quaternion.Slerp(headTransform.localRotation, target, Time.deltaTime * 3f);
    }

    private string GetPersonalBriefing()
    {
        bool wildlifeDone = WildlifeProgress >= 3;
        bool samplesDone = SampleProgress >= 3;
        if (wildlifeContractAccepted && sampleContractAccepted && wildlifeDone && samplesDone &&
            wildlifeRewardClaimed && sampleRewardClaimed)
            return "Both survey rewards are secured. Good work — keep the river records clean and traceable.";
        if (wildlifeContractAccepted && sampleContractAccepted && wildlifeDone && samplesDone)
            return "Both surveys are complete. Return here and press C to collect your research credits.";
        if (wildlifeContractAccepted && wildlifeDone && !wildlifeRewardClaimed)
            return "Your wildlife log is complete. Check the journal, then press C here to claim the survey reward.";
        if (sampleContractAccepted && samplesDone && !sampleRewardClaimed)
            return "Three samples are secured. Bring your field notes back and press C to claim the baseline reward.";
        if (wildlifeContractAccepted && sampleContractAccepted)
            return "You have two active assignments. Observe wildlife with V and collect specimens with approved tools.";
        if (wildlifeContractAccepted)
            return "Your optional ecology contract is active. Record three different animals with V, or skip it and continue the main microalgae research.";
        if (sampleContractAccepted)
            return "The baseline survey is active. Secure three samples and record the collection method carefully.";
        if (WildlifeProgress > 0 || SampleProgress > 0)
            return "You already have field records. Accept a contract and your existing progress will count.";
        return "Welcome to the outpost. Choose a survey and help us build a careful baseline of this river system.";
    }

    private static void ClaimCompletedRewards()
    {
        if (wildlifeContractAccepted && !wildlifeRewardClaimed && WildlifeProgress >= 3)
        {
            wildlifeRewardClaimed = true;
            researchCredits += 30;
        }
        if (sampleContractAccepted && !sampleRewardClaimed && SampleProgress >= 3)
        {
            sampleRewardClaimed = true;
            researchCredits += 25;
        }
        SaveProgress();
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private bool FirstContractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.digit7Key.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Alpha7);
#endif
    }

    private bool SecondContractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.digit8Key.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Alpha8);
#endif
    }

    private bool ClaimPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.C);
#endif
    }

    private void OnGUI()
    {
        if (!panelOpen)
        {
            if (showInteractionPrompt)
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 170f, Screen.height * 0.72f, 340f, 48f),
                    "[E] SPEAK TO " + coordinatorName);
            }
            return;
        }

        if (panelOwner != this) return;
        float width = Mathf.Min(600f, Screen.width - 36f);
        float height = Mathf.Min(430f, Screen.height - 36f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none);

        EnsureGuiStyles();
        GUIStyle title = titleStyle;
        GUI.Label(new Rect(panel.x + 18f, panel.y + 14f, width - 36f, 34f),
            "SARAWAK FIELD CONTRACTS  |  " + coordinatorName, title);

        GUIStyle body = bodyStyle;
        float y = panel.y + 58f;
        GUI.Label(new Rect(panel.x + 24f, y, width - 48f, 42f),
            "NARA: " + GetPersonalBriefing(), body);
        y += 45f;
        GUI.Label(new Rect(panel.x + 24f, y, width - 48f, 34f),
            "RESEARCH CREDITS: " + researchCredits +
            "   |   Accept either or both optional contracts; press C to claim.", body);
        y += 42f;

        DrawContract(body, panel.x + 24f, y, width - 48f,
            "1  OPTIONAL ECOLOGY NOTES  |  +30 CREDITS",
            "Optional side contract: record three distinct wildlife sightings with V. These notes add habitat context only; they do not identify microalgae or prove water quality.",
            WildlifeProgress, 3, wildlifeContractAccepted, wildlifeRewardClaimed);
        y += 112f;
        DrawContract(body, panel.x + 24f, y, width - 48f,
            "2  MICROALGAE BASELINE  |  +25 CREDITS",
            "Core research activity: collect three field samples using the approved sampling tools.",
            SampleProgress, 3, sampleContractAccepted, sampleRewardClaimed);

        float buttonY = panel.y + height - 48f;
        float buttonGap = 8f;
        float buttonWidth = (width - 48f - buttonGap * 2f) / 3f;
        if (GUI.Button(new Rect(panel.x + 24f, buttonY, buttonWidth, 30f),
            wildlifeContractAccepted ? "WILDLIFE ACCEPTED" : "ACCEPT WILDLIFE") &&
            !wildlifeContractAccepted)
        {
            wildlifeContractAccepted = true;
            SaveProgress();
        }
        if (GUI.Button(new Rect(panel.x + 24f + buttonWidth + buttonGap, buttonY,
            buttonWidth, 30f),
            sampleContractAccepted ? "SAMPLES ACCEPTED" : "ACCEPT SAMPLES") &&
            !sampleContractAccepted)
        {
            sampleContractAccepted = true;
            SaveProgress();
        }
        if (GUI.Button(new Rect(panel.x + 24f + (buttonWidth + buttonGap) * 2f,
            buttonY, buttonWidth, 30f), "CLAIM / CLOSE"))
        {
            ClaimCompletedRewards();
            ClosePanel();
        }

        GUI.Label(new Rect(panel.x + 24f, panel.y + height - 17f, width - 48f, 16f),
            "Keyboard shortcuts: 7 / 8 accept   •   C claim   •   E close", body);
    }

    private static void DrawContract(GUIStyle body, float x, float y, float width,
        string heading, string description, int progress, int required, bool accepted, bool claimed)
    {
        GUIStyle headingStyle = contractHeadingStyle;
        GUI.Label(new Rect(x, y, width, 22f), heading, headingStyle);
        GUI.Label(new Rect(x, y + 24f, width, 38f), description, body);
        string status = claimed ? "REWARD CLAIMED" :
            !accepted ? "NOT ACCEPTED — PRESS THE CONTRACT NUMBER" :
            progress >= required ? "COMPLETE — PRESS C TO CLAIM" :
            "IN PROGRESS";
        GUI.Label(new Rect(x, y + 65f, width, 22f),
            "PROGRESS: " + Mathf.Min(progress, required) + "/" + required + "   |   " + status, body);
    }
}
