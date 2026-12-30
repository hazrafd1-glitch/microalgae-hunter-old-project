using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// All-ages, fictional Bio-Duel research challenge.
/// The player competes with a simulated research team by making evidence-based
/// field decisions. Microalgae do not physically fight; scores are game feedback,
/// not measured biological properties.
/// </summary>
public class MicroalgaeBioDuelStation : MonoBehaviour
{
    [Header("Interaction")]
    public float interactionDistance = 3.2f;
    public string stationTitle = "BIO-DUEL | RESEARCH CHALLENGE";

    private Transform player;
    private bool panelOpen;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private int selectedSpecies;
    private int selectedLevel;
    private int round;
    private int playerScore;
    private int rivalScore;
    private bool challengeStarted;
    private bool challengeFinished;
    private string feedback = "Choose a specimen profile and learning level to begin.";
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUIStyle smallStyle;
    private Vector2 scroll;

    private readonly string[] species =
    {
        "Spirulina (Arthrospira)",
        "Chlorella vulgaris",
        "Haematococcus pluvialis"
    };

    private readonly string[] profileNotes =
    {
        "A filamentous cyanobacterium studied for its biomass, pigments and potential food applications. Confirm identity using appropriate methods.",
        "A unicellular green microalga studied in biomass research and environmental biotechnology. Strain and growth conditions matter.",
        "A green microalga known for accumulating the red carotenoid astaxanthin under particular stress conditions. Responses depend on strain and conditions."
    };

    private readonly string[] levels = { "EXPLORER", "STUDENT", "RESEARCHER" };

    private readonly string[] scenarioTitles =
    {
        "ROUND 1 | Unexpected nutrient reading",
        "ROUND 2 | Strong midday sunlight",
        "ROUND 3 | Salinity changes along the estuary"
    };

    private readonly string[] scenarioDescriptions =
    {
        "Your field sensor reports unusually low dissolved nutrients at a sampling point. What is the strongest next research action?",
        "Two samples were collected under different light exposure. The team needs to compare their conditions fairly. What should you do?",
        "The river approaches the sea and salinity may change across the site. How should the team investigate this pattern?"
    };

    private readonly string[,] choices =
    {
        {
            "Repeat the measurement, check calibration and collect a replicate sample.",
            "Assume the reading is correct and immediately add nutrients.",
            "Identify the species from the nutrient reading alone."
        },
        {
            "Record time and light conditions, then compare replicate samples.",
            "Assume the brightest site always produces the most biomass.",
            "Ignore light because all microalgae respond identically."
        },
        {
            "Measure salinity at several locations and record tide and sampling time.",
            "Use one measurement to describe the whole estuary.",
            "Assume freshwater and seawater have identical conditions."
        }
    };

    private readonly int[] bestChoice = { 0, 0, 0 };

    private readonly string[] explanations =
    {
        "Good research practice: verify an unexpected reading, check instrument calibration and use replicate samples. A nutrient value alone cannot identify a species.",
        "Good comparison practice: record light exposure and sampling time, and use replicates. Light responses differ among species and conditions.",
        "Good estuary practice: measure multiple locations and record tide and time. Salinity can vary spatially and temporally."
    };

    private readonly string[] rivalFeedback =
    {
        "The rival team used a single unverified reading.",
        "The rival team ignored differences in sampling conditions.",
        "The rival team generalized from one estuary measurement."
    };

    private void Update()
    {
        if (player == null)
        {
            GameObject candidate = GameObject.Find("Sarawak Field Player");
            if (candidate != null) player = candidate.transform;
            else if (Camera.main != null) player = Camera.main.transform;
        }
        if (player == null) return;

        bool nearby = Vector3.Distance(player.position, transform.position) <= interactionDistance;
        if (!nearby)
        {
            if (panelOpen) ClosePanel();
            return;
        }

        if (panelOpen)
        {
            if (EscapePressed()) ClosePanel();
        }
        else if (InteractPressed())
        {
            OpenPanel();
        }
    }

    private void OpenPanel()
    {
        if (panelOpen) return;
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
        if (!panelOpen) return;
        panelOpen = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnDisable()
    {
        if (panelOpen) ClosePanel();
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private void OnGUI()
    {
        if (player == null || Vector3.Distance(player.position, transform.position) > interactionDistance) return;

        if (!panelOpen)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 155f, Screen.height - 92f, 310f, 42f),
                "E  |  START BIO-DUEL RESEARCH");
            return;
        }

        EnsureStyles();
        float width = Mathf.Min(720f, Screen.width - 28f);
        float height = Mathf.Min(650f, Screen.height - 28f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none);
        GUILayout.BeginArea(new Rect(panel.x + 18f, panel.y + 14f, panel.width - 36f, panel.height - 28f));
        scroll = GUILayout.BeginScrollView(scroll);

        GUILayout.Label(stationTitle, titleStyle);
        GUILayout.Label("A friendly research competition. Microalgae do not fight in nature; your team wins by making stronger scientific decisions.", bodyStyle);
        GUILayout.Space(10);

        if (!challengeStarted)
        {
            GUILayout.Label("1. CHOOSE A SPECIMEN PROFILE", titleStyle);
            for (int i = 0; i < species.Length; i++)
            {
                GUI.backgroundColor = selectedSpecies == i ? new Color(0.35f, 0.72f, 0.55f) : Color.white;
                if (GUILayout.Button(species[i], GUILayout.Height(32f))) selectedSpecies = i;
            }
            GUI.backgroundColor = Color.white;
            GUILayout.Label(profileNotes[selectedSpecies], bodyStyle);
            GUILayout.Space(10);
            GUILayout.Label("2. CHOOSE YOUR LEARNING LEVEL", titleStyle);
            for (int i = 0; i < levels.Length; i++)
            {
                GUI.backgroundColor = selectedLevel == i ? new Color(0.35f, 0.72f, 0.55f) : Color.white;
                if (GUILayout.Button(levels[i], GUILayout.Height(30f))) selectedLevel = i;
            }
            GUI.backgroundColor = Color.white;
            GUILayout.Label(LevelDescription(), smallStyle);
            GUILayout.Space(12);
            if (GUILayout.Button("START 3-ROUND CHALLENGE", GUILayout.Height(42f))) StartChallenge();
        }
        else
        {
            GUILayout.Label("YOUR PROFILE: " + species[selectedSpecies], titleStyle);
            GUILayout.Label("LEVEL: " + levels[selectedLevel] + "     ROUND: " + Mathf.Min(round + (challengeFinished ? 0 : 1), 3) + " / 3", bodyStyle);
            GUILayout.Label("YOUR TEAM: " + playerScore + "     RIVAL TEAM: " + rivalScore, titleStyle);
            DrawScoreBar();
            GUILayout.Space(6);
            if (round > 0) GUILayout.Label("LAST ROUND FEEDBACK: " + feedback, bodyStyle);
            GUILayout.Space(10);

            if (!challengeFinished)
            {
                GUILayout.Label(scenarioTitles[round], titleStyle);
                GUILayout.Label(scenarioDescriptions[round], bodyStyle);
                GUILayout.Space(8);
                if (selectedLevel == 0)
                    GUILayout.Label("TIP: Choose the action that checks evidence before making a conclusion.", smallStyle);
                else if (selectedLevel == 2)
                    GUILayout.Label("RESEARCHER CHALLENGE: consider replication, measurement uncertainty and whether the conclusion is supported by the sampling design.", smallStyle);

                for (int i = 0; i < 3; i++)
                {
                    int choice = i;
                    if (GUILayout.Button((char)('A' + i) + ". " + choices[round, i], GUILayout.Height(selectedLevel == 0 ? 48f : 56f)))
                        SubmitChoice(choice);
                }
            }
            else
            {
                GUILayout.Label("CHALLENGE COMPLETE", titleStyle);
                GUILayout.Label(playerScore > rivalScore ? "YOUR RESEARCH TEAM WINS!" :
                    playerScore == rivalScore ? "A DRAW — BOTH TEAMS CAN IMPROVE." : "THE RIVAL TEAM SCORES HIGHER THIS TIME.", titleStyle);
                GUILayout.Label(feedback, bodyStyle);
                if (GUILayout.Button("PLAY AGAIN", GUILayout.Height(40f))) ResetChallenge();
            }
        }

        GUILayout.Space(8);
        if (GUILayout.Button("CLOSE  [ESC]", GUILayout.Height(30f))) ClosePanel();
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private string LevelDescription()
    {
        if (selectedLevel == 0) return "Guided explanations and simple language. No time pressure.";
        if (selectedLevel == 1) return "Scientific vocabulary and evidence-based comparisons.";
        return "Advanced prompts: consider replication, uncertainty and limitations.";
    }

    private void SubmitChoice(int choice)
    {
        if (choice == bestChoice[round])
        {
            playerScore += 2;
            feedback = "STRONG EVIDENCE-BASED DECISION. " + explanations[round];
        }
        else
        {
            playerScore += 0;
            feedback = "REVIEW THE EVIDENCE. " + explanations[round];
        }

        // The rival is a fictional game opponent. Its score is explicitly a game mechanic.
        rivalScore += 1;
        round++;

        if (round >= 3)
        {
            challengeFinished = true;
            feedback += " Final score: your team " + playerScore + ", rival team " + rivalScore +
                ". Scores are for this learning game only, not biological measurements or species rankings.";
            int best = PlayerPrefs.GetInt("MicroalgaeHunter.BioDuel.BestScore", 0);
            if (playerScore > best)
            {
                PlayerPrefs.SetInt("MicroalgaeHunter.BioDuel.BestScore", playerScore);
                PlayerPrefs.Save();
            }
        }
        else if (selectedLevel == 2)
        {
            feedback += " Advanced reflection: identify one limitation in the sampling design before making a general claim.";
        }
    }

    private void StartChallenge()
    {
        round = 0;
        playerScore = 0;
        rivalScore = 0;
        challengeStarted = true;
        challengeFinished = false;
        feedback = "Challenge started. Read each scenario and select the strongest evidence-based action.";
    }

    private void ResetChallenge()
    {
        challengeStarted = false;
        challengeFinished = false;
        round = 0;
        playerScore = 0;
        rivalScore = 0;
        feedback = "Choose a specimen profile and learning level to begin.";
    }

    private void DrawScoreBar()
    {
        Rect r = GUILayoutUtility.GetRect(10f, 16f, GUILayout.ExpandWidth(true));
        GUI.Box(r, GUIContent.none);
        float total = Mathf.Max(1f, playerScore + rivalScore);
        Rect playerRect = r;
        playerRect.width *= playerScore / total;
        GUI.color = new Color(0.20f, 0.72f, 0.48f);
        GUI.Box(playerRect, GUIContent.none);
        GUI.color = new Color(0.80f, 0.55f, 0.22f);
        Rect rivalRect = r;
        rivalRect.x += playerRect.width;
        rivalRect.width -= playerRect.width;
        GUI.Box(rivalRect, GUIContent.none);
        GUI.color = Color.white;
    }

    private void EnsureStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, wordWrap = true };
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
        smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true, fontStyle = FontStyle.Italic };
    }
}
