using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BlackwaterEvidenceTerminal : MonoBehaviour
{
    public static bool EvidenceRecovered { get; private set; }
    public static bool EvidenceTransmitted { get; private set; }
    private const string EvidenceSavePrefix = "MicroalgaeHunter.BlackwaterEvidence.v1.";

    private void SaveEvidenceProgress()
    {
        PlayerPrefs.SetInt(EvidenceSavePrefix + "recovered", EvidenceRecovered ? 1 : 0);
        PlayerPrefs.SetInt(EvidenceSavePrefix + "transmitted", EvidenceTransmitted ? 1 : 0);
        for (int i = 0; i < cluesReviewed.Length; i++)
            PlayerPrefs.SetInt(EvidenceSavePrefix + "clue" + i, cluesReviewed[i] ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ResetCampaignEvidence()
    {
        PlayerPrefs.DeleteKey(EvidenceSavePrefix + "recovered");
        PlayerPrefs.DeleteKey(EvidenceSavePrefix + "transmitted");
        for (int i = 0; i < 3; i++)
            PlayerPrefs.DeleteKey(EvidenceSavePrefix + "clue" + i);
        PlayerPrefs.Save();
        EvidenceRecovered = false;
        EvidenceTransmitted = false;

        // Reset live terminal instances as well as PlayerPrefs. Otherwise a panel
        // left open during a campaign reset could retain reviewed clue flags.
        BlackwaterEvidenceTerminal[] terminals =
            Object.FindObjectsByType<BlackwaterEvidenceTerminal>(FindObjectsSortMode.None);
        foreach (BlackwaterEvidenceTerminal terminal in terminals)
        {
            if (terminal == null) continue;
            if (terminal.panelOpen) terminal.ClosePanel();
            terminal.selectedClueIndex = 0;
            terminal.evidenceScrollPosition = Vector2.zero;
            terminal.showInteractionPrompt = false;
            for (int i = 0; i < terminal.cluesReviewed.Length; i++)
                terminal.cluesReviewed[i] = false;
        }
    }
    private bool panelOpen;
    private float previousTimeScale = 1f;
    private CursorLockMode previousLock;
    private bool previousVisible;
    private Vector2 evidenceScrollPosition;
    private int selectedClueIndex;
    private readonly bool[] cluesReviewed = new bool[3];
    private Camera playerCamera;
    private GUIStyle promptStyle;
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUIStyle clueStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;
    private bool showInteractionPrompt;

    private void CachePlayerCamera()
    {
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private void EnsureGuiStyles()
    {
        if (cachedGuiSkin == GUI.skin && cachedGuiWidth == Screen.width &&
            cachedGuiHeight == Screen.height && promptStyle != null &&
            titleStyle != null && bodyStyle != null && clueStyle != null) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;

        promptStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.width / 90, 12, 16)
        };
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 84, 18, 23),
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = new Color(1f, 0.3f, 0.22f);

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.width / 128, 12, 15),
            alignment = TextAnchor.UpperLeft
        };
        clueStyle = new GUIStyle(bodyStyle)
        {
            fontSize = Mathf.Clamp(Screen.width / 148, 11, 13),
            fontStyle = FontStyle.Bold
        };
        clueStyle.normal.textColor = new Color(0.35f, 0.9f, 0.72f);
    }

    private static readonly string[] ClueTitles =
    {
        "CULTURE VESSEL REPORT",
        "POWER RELAY AUDIT",
        "LOWER-LEVEL MESSAGE"
    };

    private static readonly string[] ClueDetails =
    {
        "Three culture vessels were isolated from the main system after abnormal growth was detected. The log does not establish species identity or toxin status. Independent laboratory review is required.",
        "The backup power relay was manually disabled shortly before the containment alarm. The audit records the action but does not identify who authorised it.",
        "A partial message from the lower facility requests assistance for the missing research team. The transmission is incomplete; the exact location and condition of personnel remain unconfirmed."
    };

    private void Awake()
    {
        // Restore campaign evidence across scene reloads and application restarts.
        // New Expedition explicitly clears these keys through ResetCampaignEvidence().
        EvidenceRecovered = PlayerPrefs.GetInt(EvidenceSavePrefix + "recovered", 0) == 1;
        EvidenceTransmitted = PlayerPrefs.GetInt(EvidenceSavePrefix + "transmitted", 0) == 1;
        panelOpen = false;
        selectedClueIndex = 0;
        for (int i = 0; i < cluesReviewed.Length; i++)
            cluesReviewed[i] = PlayerPrefs.GetInt(EvidenceSavePrefix + "clue" + i, 0) == 1;
    }

    private void Update()
    {
        showInteractionPrompt = false;
        if (panelOpen)
        {
            // E or Escape closes the terminal without changing evidence progress.
            if (InteractPressed() || CancelPressed()) ClosePanel();
            return;
        }
        if (Time.timeScale <= 0f || !BlackwaterFacilityDoor.IsOpen)
            return;

        CachePlayerCamera();
        if (playerCamera == null) return;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        showInteractionPrompt =
            Physics.Raycast(ray, out RaycastHit hit, 4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide) &&
            hit.collider.GetComponentInParent<BlackwaterEvidenceTerminal>() == this;

        if (showInteractionPrompt && InteractPressed())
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
        previousTimeScale = Time.timeScale;
        previousLock = Cursor.lockState;
        previousVisible = Cursor.visible;
        panelOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        panelOpen = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousLock;
        Cursor.visible = previousVisible;
    }

    private void OnGUI()
    {
        ExpeditionUITheme.Apply();
        if (!panelOpen)
        {
            if (showInteractionPrompt)
            {
                string prompt = EvidenceTransmitted ? "FIELD LOG TRANSMITTED TO GREEN LAB" :
                    EvidenceRecovered ? "[E] TRANSMIT RECOVERED FIELD LOG" : "[E] ACCESS BLACKWATER FIELD LOG";
                EnsureGuiStyles();
                GUI.Box(new Rect(Screen.width * 0.3f, Screen.height * 0.78f,
                    Screen.width * 0.4f, 42f), prompt, promptStyle);
            }
            return;
        }

        EnsureGuiStyles();
        float width = Mathf.Max(220f, Mathf.Min(650f, Screen.width - 24f));
        float height = Mathf.Max(220f, Mathf.Min(520f, Screen.height - 24f));
        float scale = Mathf.Clamp(Mathf.Min(width / 650f, height / 520f), 0.42f, 1f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none);
        GUI.Label(new Rect(panel.x + 20f * scale, panel.y + 14f * scale, width - 40f * scale, 36f * scale),
            "BLACKWATER  |  RECOVERED FIELD LOG", titleStyle);
        string evidence = @"FILE: BW-07 / RESTRICTED

The research team reported uncontrolled growth in an engineered culture system after a containment and power-management failure. The last transmission requests evacuation and independent review of the facility records.

CURRENT OBJECTIVE
Review all three evidence fragments, recover the field log, then transmit the evidence to GREEN LAB.

NEXT STORY LEAD
The lower-level message points to the BLACKWATER holding bay. After transmitting the field log to GREEN LAB, locate the four researcher interaction points and assist the missing team. The message itself does not establish their exact condition or explain who restricted access.

STORY NOTE
This document and the engineered-culture incident are fictional game narrative. They are not a real Sarawak research record or a claim about actual microalgae facilities. The three fragments establish recorded events and unresolved questions; they do not by themselves identify who authorised the relay shutdown.";
        string reviewProgress = "\n\nEVIDENCE REVIEW: " + ReviewedClueCount() + "/3 fragments examined.";
        string progressNote = EvidenceTransmitted ? "\n\nMISSION UPDATE: Evidence successfully transmitted to GREEN LAB. The Blackwater field-log objective is complete." :
            EvidenceRecovered ? "\n\nMISSION UPDATE: Field log recovered. Transmit it to GREEN LAB to complete this objective." :
            ReviewedClueCount() == 3 ? "\n\nMISSION UPDATE: All evidence reviewed. Recover the field log to proceed." :
            "\n\nMISSION UPDATE: Review all evidence fragments before recovering the field log.";
        Rect evidenceArea = new Rect(panel.x + 20f * scale, panel.y + 174f * scale, width - 40f * scale, Mathf.Max(54f, height - 261f * scale));
        float evidenceHeight = Mathf.Max(evidenceArea.height, bodyStyle.CalcHeight(new GUIContent(evidence + reviewProgress + progressNote), evidenceArea.width - 12f * scale) + 12f * scale);
        Rect evidenceContent = new Rect(0f, 0f, evidenceArea.width - 12f * scale, evidenceHeight);
        evidenceScrollPosition = GUI.BeginScrollView(evidenceArea, evidenceScrollPosition, evidenceContent);
        GUI.Label(new Rect(6f * scale, 4f * scale, evidenceContent.width - 12f * scale, evidenceHeight - 8f * scale), evidence + reviewProgress + progressNote, bodyStyle);
        GUI.EndScrollView();

        float tabY = panel.y + 62f * scale;
        float tabWidth = (width - 64f * scale) / 3f;
        for (int i = 0; i < ClueTitles.Length; i++)
        {
            string tabLabel = ClueTitles[i] + (cluesReviewed[i] ? "  ✓" : "");
            if (GUI.Button(new Rect(panel.x + 20f * scale + i * (tabWidth + 8f * scale), tabY, tabWidth, 34f * scale), tabLabel))
            {
                selectedClueIndex = i;
                cluesReviewed[i] = true;
                SaveEvidenceProgress();
            }
        }

        GUI.Label(new Rect(panel.x + 24f * scale, panel.y + 105f * scale, width - 48f * scale, 64f * scale),
            ClueTitles[selectedClueIndex] + "\n" + ClueDetails[selectedClueIndex], clueStyle);

        string actionLabel = EvidenceTransmitted ? "CLOSE TRANSMITTED LOG" :
            EvidenceRecovered ? "TRANSMIT TO GREEN LAB" :
            ReviewedClueCount() == 3 ? "RECOVER FIELD LOG" : "REVIEW ALL 3 FRAGMENTS";
        GUI.enabled = EvidenceRecovered || EvidenceTransmitted || ReviewedClueCount() == 3;
        if (GUI.Button(new Rect(panel.x + width * 0.22f, panel.yMax - 42f * scale,
            width * 0.56f, 30f * scale), actionLabel))
        {
            if (!EvidenceRecovered) EvidenceRecovered = true;
            else if (!EvidenceTransmitted) EvidenceTransmitted = true;
            else { ClosePanel(); return; }
            SaveEvidenceProgress();
            if (EvidenceTransmitted) ClosePanel();
        }
        GUI.enabled = true;
    }

    private int ReviewedClueCount()
    {
        int count = 0;
        for (int i = 0; i < cluesReviewed.Length; i++)
            if (cluesReviewed[i]) count++;
        return count;
    }

    private void OnDisable()
    {
        showInteractionPrompt = false;
        playerCamera = null;
        if (panelOpen) ClosePanel();
    }
}
