using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight, non-combat interaction for a missing BLACKWATER researcher.
/// One active instance owns the shared prompt and performs the single interaction raycast.
/// Rescue is unlocked only after the field log has been transmitted to GREEN LAB.
/// </summary>
public class BlackwaterRescueScientist : MonoBehaviour
{
    [Header("Researcher File")]
    public string researcherName = "Dr. Liyana";
    [Tooltip("Stable save identifier. Keep this unchanged if the display name or role is edited.")]
    public string researcherRecordId = "bw_researcher_01";
    public string researcherRole = "Phycologist";
    [TextArea(2, 4)]
    public string rescueMessage = "Thank you. I have the missing research records.";
    [TextArea(2, 4)]
    public string[] dialogueLines = {
        "I am glad someone reached this facility.",
        "The records must be checked before any culture is moved.",
        "I am ready to help the team document what happened."
    };

    [Header("Interaction")]
    [Min(1f)] public float interactionDistance = 3.5f;
    public bool requiresEvidenceTransmission = true;

    private static readonly HashSet<string> rescuedResearcherIds = new HashSet<string>();
    private const string RescueProgressSaveKey = "MicroalgaeHunter.BlackwaterRescue.v1.ids";
    private static bool rescueProgressLoaded;

    private static void EnsureCampaignProgressLoaded()
    {
        if (rescueProgressLoaded) return;
        rescueProgressLoaded = true;
        rescuedResearcherIds.Clear();
        string savedIds = PlayerPrefs.GetString(RescueProgressSaveKey, "");
        if (string.IsNullOrEmpty(savedIds)) return;
        string[] ids = savedIds.Split('|');
        for (int i = 0; i < ids.Length; i++)
        {
            string id = ids[i].Trim();
            // Retain legacy display-name entries so Awake() can migrate them to
            // stable IDs. Only the four allow-listed IDs count toward completion.
            if (!string.IsNullOrWhiteSpace(id))
                rescuedResearcherIds.Add(id);
        }
    }

    private static void SaveCampaignProgress()
    {
        PlayerPrefs.SetString(RescueProgressSaveKey, string.Join("|", new List<string>(rescuedResearcherIds).ToArray()));
        PlayerPrefs.Save();
    }

    public static void ResetCampaignRescueProgress()
    {
        rescuedResearcherIds.Clear();
        rescueProgressLoaded = true;
        PlayerPrefs.DeleteKey(RescueProgressSaveKey);
        PlayerPrefs.Save();

        // Reset every live researcher proxy, not just the shared save set.
        // This keeps already-loaded scene objects rescuable in the new expedition.
        BlackwaterRescueScientist[] researchers =
            Object.FindObjectsByType<BlackwaterRescueScientist>(FindObjectsSortMode.None);
        foreach (BlackwaterRescueScientist researcher in researchers)
        {
            if (researcher == null) continue;
            researcher.rescued = false;
            researcher.showRescuePrompt = false;
            researcher.cachedRescuePrompt = "";
            researcher.promptedRescueTarget = null;
            if (researcher.activeDialogueTarget != null)
            {
                researcher.activeDialogueTarget = null;
                researcher.activeDialogueLine = 0;
                researcher.RestoreDialogueControl();
            }
        }

        latestRescueMessage = "New expedition — all four researcher rescue points are available again.";
        latestRescueMessageTime = Time.unscaledTime;
    }
    private static string latestRescueMessage = "";
    private static float latestRescueMessageTime;
    private static BlackwaterRescueScientist guiOwner;
    private static Camera cachedPlayerCamera;
    private bool rescued;
    public bool IsRescued { get { return rescued; } }
    private string resolvedResearcherId;
    private bool showRescuePrompt;
    private string cachedRescuePrompt = "";
    private BlackwaterRescueScientist promptedRescueTarget;
    private BlackwaterRescueScientist activeDialogueTarget;
    private int activeDialogueLine;
    private bool dialogueOwnsPause;
    private float previousDialogueTimeScale = 1f;
    private CursorLockMode previousDialogueCursorLock;
    private bool previousDialogueCursorVisible;

    public const int RequiredResearcherCount = 4;
    private static readonly string[] RequiredResearcherIds =
    {
        "bw_researcher_01", "bw_researcher_02",
        "bw_researcher_03", "bw_researcher_04"
    };

    private static bool IsRequiredResearcherId(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        for (int i = 0; i < RequiredResearcherIds.Length; i++)
            if (string.Equals(RequiredResearcherIds[i], id.Trim(), System.StringComparison.Ordinal))
                return true;
        return false;
    }

    public static int RescuedResearcherCount
    {
        get
        {
            EnsureCampaignProgressLoaded();
            int count = 0;
            for (int i = 0; i < RequiredResearcherIds.Length; i++)
                if (rescuedResearcherIds.Contains(RequiredResearcherIds[i])) count++;
            return count;
        }
    }

    public static bool AllResearchersRescued
    {
        get { return RescuedResearcherCount == RequiredResearcherCount; }
    }
    public bool IsRescued { get { return rescued; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSessionProgress()
    {
        rescuedResearcherIds.Clear();
        rescueProgressLoaded = false;
        latestRescueMessage = "";
        latestRescueMessageTime = 0f;
        guiOwner = null;
        cachedPlayerCamera = null;
    }

    private static Camera GetPlayerCamera()
    {
        if (cachedPlayerCamera == null || !cachedPlayerCamera.gameObject.activeInHierarchy)
            cachedPlayerCamera = Camera.main;
        return cachedPlayerCamera;
    }

    private void Awake()
    {
        EnsureCampaignProgressLoaded();
        string legacyNameId = string.IsNullOrWhiteSpace(researcherName) ? gameObject.name : researcherName.Trim();
        resolvedResearcherId = string.IsNullOrWhiteSpace(researcherRecordId)
            ? legacyNameId : researcherRecordId.Trim();

        // Migrate older saves that used the display name as the researcher ID.
        if (!string.Equals(resolvedResearcherId, legacyNameId, System.StringComparison.Ordinal) &&
            rescuedResearcherIds.Contains(legacyNameId))
        {
            rescuedResearcherIds.Add(resolvedResearcherId);
            SaveCampaignProgress();
        }
        rescued = rescuedResearcherIds.Contains(resolvedResearcherId);
        if (guiOwner == null) guiOwner = this;
    }

    private void OnEnable()
    {
        if (guiOwner == null) guiOwner = this;
    }

    private void Update()
    {
        // Only the shared HUD owner performs a camera lookup, raycast and input check.
        if (guiOwner != this) return;

        if (activeDialogueTarget != null)
        {
            if (CancelDialoguePressed())
            {
                // Closing dialogue pauses the conversation; it never counts as a rescue.
                activeDialogueTarget = null;
                activeDialogueLine = 0;
                RestoreDialogueControl();
                RefreshRescuePrompt();
                return;
            }

            if (InteractPressed()) AdvanceDialogue();
            return;
        }

        RefreshRescuePrompt();
        if (promptedRescueTarget != null && InteractPressed())
            TryRescue(promptedRescueTarget);
    }

    private void TryRescue(BlackwaterRescueScientist target)
    {
        if (target == null || target.rescued || Time.timeScale <= 0f)
            return;

        if (!IsRequiredResearcherId(target.resolvedResearcherId))
        {
            latestRescueMessage = "RESCUE RECORD UNAVAILABLE — This researcher has no valid campaign identity. Please report this setup issue.";
            latestRescueMessageTime = Time.unscaledTime;
            return;
        }

        if (target.requiresEvidenceTransmission && !BlackwaterEvidenceTerminal.EvidenceTransmitted)
        {
            latestRescueMessage = "RESEARCHER RESCUE LOCKED — TRANSMIT THE FIELD LOG TO GREEN LAB FIRST.";
            latestRescueMessageTime = Time.unscaledTime;
            return;
        }

        previousDialogueTimeScale = Time.timeScale;
        previousDialogueCursorLock = Cursor.lockState;
        previousDialogueCursorVisible = Cursor.visible;
        dialogueOwnsPause = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        activeDialogueTarget = target;
        activeDialogueLine = 0;
        target.showRescuePrompt = false;
    }

    private void AdvanceDialogue()
    {
        if (activeDialogueTarget == null) return;
        int lineCount = activeDialogueTarget.dialogueLines == null
            ? 0 : activeDialogueTarget.dialogueLines.Length;
        // A missing dialogue asset still receives one clear fallback line.
        lineCount = Mathf.Max(1, lineCount);
        activeDialogueLine++;
        if (activeDialogueLine < lineCount) return;

        BlackwaterRescueScientist target = activeDialogueTarget;
        activeDialogueTarget = null;
        RestoreDialogueControl();
        target.rescued = true;
        rescuedResearcherIds.Add(target.resolvedResearcherId);
        SaveCampaignProgress();
        CollectAlgae.RecordResearcherRescue(target.resolvedResearcherId, target.researcherName,
            target.researcherRole, target.rescueMessage);
        latestRescueMessage = target.researcherName.ToUpper() + " RESCUED — " + target.rescueMessage +
            "  (" + RescuedResearcherCount + " RESEARCHER(S) SAFE)";
        latestRescueMessageTime = Time.unscaledTime;
        RefreshRescuePrompt();
    }

    private void RestoreDialogueControl()
    {
        if (!dialogueOwnsPause) return;

        Time.timeScale = previousDialogueTimeScale;
        Cursor.lockState = previousDialogueCursorLock;
        Cursor.visible = previousDialogueCursorVisible;
        dialogueOwnsPause = false;
    }

    private void RefreshRescuePrompt()
    {
        showRescuePrompt = false;
        cachedRescuePrompt = "";
        promptedRescueTarget = null;
        if (Time.timeScale <= 0f || activeDialogueTarget != null) return;

        Camera cam = GetPlayerCamera();
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide)) return;

        BlackwaterRescueScientist target =
            hit.collider.GetComponentInParent<BlackwaterRescueScientist>();
        if (target == null || target.rescued || hit.distance > target.interactionDistance) return;

        promptedRescueTarget = target;
        cachedRescuePrompt = target.requiresEvidenceTransmission && !BlackwaterEvidenceTerminal.EvidenceTransmitted
            ? target.researcherName.ToUpper() + " — TRANSMIT FIELD LOG TO UNLOCK RESCUE"
            : "[E] ASSIST " + target.researcherName.ToUpper() + "  |  " + target.researcherRole.ToUpper();
        showRescuePrompt = true;
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private bool CancelDialoguePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private void OnGUI()
    {
        if (guiOwner == null && isActiveAndEnabled) guiOwner = this;
        if (guiOwner != this || (Time.timeScale <= 0f && activeDialogueTarget == null)) return;

        float hudWidth = Mathf.Min(420f, Screen.width - 24f);
        float hudHeight = 58f;
        Rect hudRect = new Rect(12f, 12f, hudWidth, hudHeight);
        GUI.Box(hudRect, GUIContent.none);
        string status = AllResearchersRescued
            ? "RESCUE OBJECTIVE COMPLETE\nReturn to the final review and secure an evidence-led resolution."
            : "Locate and assist the remaining researchers";
        GUI.Label(new Rect(hudRect.x + 10f, hudRect.y + 7f, hudWidth - 20f, 20f),
            "BLACKWATER RESCUE TEAM  " + RescuedResearcherCount + "/" + RequiredResearcherCount);
        GUI.Label(new Rect(hudRect.x + 10f, hudRect.y + 29f, hudWidth - 20f, 25f), status);

        if (activeDialogueTarget != null)
        {
            string[] lines = activeDialogueTarget.dialogueLines;
            int lineCount = Mathf.Max(1, lines == null ? 0 : lines.Length);
            string line = lines != null && activeDialogueLine < lines.Length
                ? lines[activeDialogueLine] : "I am ready to help the research team.";
            float dialogueWidth = Mathf.Min(820f, Screen.width - 32f);
            float dialogueHeight = Mathf.Min(180f, Screen.height - 32f);
            Rect dialoguePanel = new Rect((Screen.width - dialogueWidth) * 0.5f,
                Screen.height - dialogueHeight - 16f, dialogueWidth, dialogueHeight);
            GUI.Box(dialoguePanel,
                activeDialogueTarget.researcherName + "  |  " + activeDialogueTarget.researcherRole +
                "     [" + Mathf.Min(activeDialogueLine + 1, lineCount) + "/" + lineCount + "]" +
                "\n\n\"" + line + "\"" +
                "\n\n[E] CONTINUE     [ESC] CLOSE DIALOGUE");
        }
        else if (showRescuePrompt)
        {
            float promptWidth = Mathf.Min(Screen.width - 32f, 760f);
            GUI.Box(new Rect((Screen.width - promptWidth) * 0.5f, Screen.height * 0.78f,
                promptWidth, 48f), cachedRescuePrompt);
        }

        if (!string.IsNullOrEmpty(latestRescueMessage) &&
            Time.unscaledTime - latestRescueMessageTime < 4f)
        {
            float messageWidth = Mathf.Min(Screen.width - 32f, 900f);
            GUI.Box(new Rect((Screen.width - messageWidth) * 0.5f, Screen.height * 0.86f,
                messageWidth, 48f), latestRescueMessage);
        }
    }

    private void OnDisable()
    {
        showRescuePrompt = false;
        cachedRescuePrompt = "";
        promptedRescueTarget = null;
        if (activeDialogueTarget != null)
        {
            activeDialogueTarget = null;
            activeDialogueLine = 0;
            RestoreDialogueControl();
        }
        if (guiOwner != this) return;

        guiOwner = null;
        BlackwaterRescueScientist[] candidates = FindObjectsOfType<BlackwaterRescueScientist>();
        for (int i = 0; i < candidates.Length; i++)
        {
            if (candidates[i] == null || !candidates[i].isActiveAndEnabled) continue;
            guiOwner = candidates[i];
            break;
        }
    }
}