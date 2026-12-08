using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Final BLACKWATER director encounter. It is an evidence-led, non-lethal
/// investigation and custody sequence, not a boss fight that requires killing.
/// </summary>
public class BlackwaterDirectorEncounter : MonoBehaviour
{
    private const string SaveKey = "MicroalgaeHunter.BlackwaterDirector.v1.secured";
    private const string ReviewStepSaveKey = "MicroalgaeHunter.BlackwaterDirector.v1.reviewStep";
    private static bool progressLoaded;
    public static bool IsDirectorSecured { get; private set; }

    [Header("Interaction")]
    [Min(1f)] public float interactionDistance = 4f;
    public string directorName = "DR. VIKTOR KADE";
    private Camera playerCamera;
    private bool showPrompt;
    private bool panelOpen;
    private int evidenceStep;
    private string feedback = "Review each record carefully. You may retry any question.";
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUIStyle feedbackStyle;

    private static readonly string[] Questions =
    {
        "CULTURE VESSEL REPORT — The record documents abnormal growth in isolated vessels. What does it establish?",
        "POWER RELAY AUDIT — The audit records a manual shutdown before the alarm. What is still unknown?",
        "LOWER-LEVEL MESSAGE — The message is partial and a witness recalls restricted access. What is the responsible next step?"
    };

    private static readonly string[][] Answers =
    {
        new string[] {
            "It proves the culture was toxic.",
            "It records abnormal growth, but species identity and toxin status remain unconfirmed.",
            "It proves the field samples caused the incident."
        },
        new string[] {
            "It proves the director personally ordered the shutdown.",
            "It proves the facility had no power failure.",
            "Who authorised the shutdown and why it happened still need corroboration."
        },
        new string[] {
            "Treat the director as guilty from the partial message alone.",
            "Cross-check the recollection against access logs and independent records.",
            "Assume the message confirms every witness account."
        }
    };

    private static readonly int[] CorrectAnswers = { 1, 2, 1 };

    private static void LoadProgress()
    {
        if (progressLoaded) return;
        IsDirectorSecured = PlayerPrefs.GetInt(SaveKey, 0) == 1;
        progressLoaded = true;
    }

    public static void ResetCampaignProgress()
    {
        IsDirectorSecured = false;
        progressLoaded = true;
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.DeleteKey(ReviewStepSaveKey);
        PlayerPrefs.Save();

        // Keep any live encounter instance in sync with the cleared campaign save.
        BlackwaterDirectorEncounter[] encounters =
            Object.FindObjectsByType<BlackwaterDirectorEncounter>(FindObjectsSortMode.None);
        foreach (BlackwaterDirectorEncounter encounter in encounters)
        {
            if (encounter == null) continue;
            if (encounter.panelOpen) encounter.ClosePanel();
            encounter.evidenceStep = 0;
            encounter.feedback = "New expedition — review the evidence again when the field objectives are complete.";
            encounter.showPrompt = false;
        }
    }

    private void Awake()
    {
        LoadProgress();
        evidenceStep = Mathf.Clamp(PlayerPrefs.GetInt(ReviewStepSaveKey, 0), 0, Questions.Length);
        if (evidenceStep > 0)
            feedback = "RESTORED REVIEW — Your previously supported conclusions are saved. Continue with the next record.";
    }

    private void Update()
    {
        LoadProgress();
        if (panelOpen)
        {
            if (ClosePressed()) ClosePanel();
            return;
        }

        if (Time.timeScale <= 0f) return;
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        showPrompt = Physics.Raycast(ray, out RaycastHit hit, interactionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide) &&
            hit.collider.GetComponentInParent<BlackwaterDirectorEncounter>() == this;

        if (showPrompt && InteractPressed())
        {
            if (!IsDirectorSecured && !PrerequisitesComplete()) return;
            OpenPanel();
        }
    }

    private bool PrerequisitesComplete()
    {
        // The final encounter follows the complete GREEN LAB investigation:
        // transmit the evidence, assist all four researchers, review three
        // habitat-diverse samples, and formally file the field debrief.
        return BlackwaterEvidenceTerminal.EvidenceTransmitted &&
            BlackwaterRescueScientist.AllResearchersRescued &&
            MicroscopeStation.ResearchPrerequisitesComplete &&
            MicroscopeStation.CampaignDebriefFiled;
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private bool ClosePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
            (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OpenPanel()
    {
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
        panelOpen = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnDisable()
    {
        showPrompt = false;
        if (panelOpen) ClosePanel();
    }

    private void EnsureStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 65, 18, 26),
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
        titleStyle.normal.textColor = new Color(1f, 0.48f, 0.28f);
        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 105, 13, 18),
            wordWrap = true
        };
        bodyStyle.normal.textColor = Color.white;
        feedbackStyle = new GUIStyle(bodyStyle) { fontStyle = FontStyle.Bold };
    }

    private void OnGUI()
    {
        if (!panelOpen)
        {
            if (showPrompt)
            {
                string prompt = IsDirectorSecured
                    ? "[E] REVIEW FINAL BLACKWATER CASE FILE"
                    : PrerequisitesComplete()
                        ? "[E] CONFRONT BLACKWATER DIRECTOR — EVIDENCE REVIEW"
                        : "DIRECTOR ACCESS LOCKED  |  TRANSMIT FIELD LOG, RESCUE 4 RESEARCHERS, COMPLETE 3-HABITAT LAB REVIEW AND FILE THE GREEN LAB DEBRIEF";
                GUI.Box(new Rect(Screen.width * 0.12f, Screen.height * 0.78f,
                    Screen.width * 0.76f, 58f), prompt);
            }
            return;
        }

        EnsureStyles();
        float width = Mathf.Min(680f, Screen.width - 32f);
        float height = Mathf.Min(540f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.025f, 0.045f, 0.055f, 0.98f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x + 24f, panel.y + 16f, width - 48f, 40f),
            "BLACKWATER FINAL REVIEW  |  " + directorName, titleStyle);

        if (IsDirectorSecured)
        {
            GUI.Label(new Rect(panel.x + 42f, panel.y + 100f, width - 84f, 220f),
                "CASE RESOLUTION CONFIRMED\n\nDr. Viktor Kade has been placed in non-lethal custody pending an independent investigation. The research team, original records and facility evidence have been secured.\n\nThe evidence supports further investigation; it does not justify claims beyond the verified records.", bodyStyle);
        }
        else
        {
            GUI.Label(new Rect(panel.x + 34f, panel.y + 68f, width - 68f, 44f),
                "EVIDENCE REVIEW  |  " + evidenceStep + "/3 conclusions supported", bodyStyle);
            if (evidenceStep < Questions.Length)
            {
                GUI.Label(new Rect(panel.x + 38f, panel.y + 124f, width - 76f, 88f),
                    Questions[evidenceStep], bodyStyle);

                float answerY = panel.y + 228f;
                for (int i = 0; i < Answers[evidenceStep].Length; i++)
                {
                    if (GUI.Button(new Rect(panel.x + 44f, answerY + i * 58f,
                        width - 88f, 50f), Answers[evidenceStep][i]))
                    {
                        if (i == CorrectAnswers[evidenceStep])
                        {
                            evidenceStep = Mathf.Min(evidenceStep + 1, Questions.Length);
                            PlayerPrefs.SetInt(ReviewStepSaveKey, evidenceStep);
                            PlayerPrefs.Save();
                            feedback = evidenceStep >= 3
                                ? "ALL THREE RECORDS REVIEWED — You have enough corroborated evidence to request non-lethal custody."
                                : "SUPPORTED CONCLUSION — The interpretation matches the limits of this record. Continue.";
                        }
                        else
                        {
                            feedback = "NOT SUPPORTED — Reconsider what the record proves and what remains unknown. You can retry.";
                        }
                    }
                }
            }
        }

        GUI.Label(new Rect(panel.x + 32f, panel.y + height - 112f,
            width - 64f, 54f), IsDirectorSecured ? "Independent review and due process remain required." : feedback, feedbackStyle);

        if (!IsDirectorSecured && evidenceStep >= 3)
        {
            if (GUI.Button(new Rect(panel.x + width * 0.16f, panel.yMax - 52f,
                width * 0.68f, 34f), "ISSUE NON-LETHAL CUSTODY ORDER"))
            {
                if (PrerequisitesComplete() && evidenceStep >= 3)
                {
                    IsDirectorSecured = true;
                    PlayerPrefs.SetInt(SaveKey, 1);
                    PlayerPrefs.Save();
                    feedback = "DIRECTOR SECURED — NO LETHAL FORCE USED.";
                }
            }
        }
        else if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 52f,
            width * 0.3f, 34f), IsDirectorSecured ? "CLOSE CASE FILE" : "CLOSE"))
        {
            ClosePanel();
        }

        if (!IsDirectorSecured)
            GUI.Label(new Rect(panel.x + 24f, panel.yMax - 18f, width - 48f, 16f),
                "No science background required • Incorrect answers can be retried • ESC to close", bodyStyle);
    }
}
