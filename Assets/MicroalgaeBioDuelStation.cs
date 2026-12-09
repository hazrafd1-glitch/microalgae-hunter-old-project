using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight, fictional turn-based Bio-Duel training station.
/// The duel is a game simulation, not a claim that microalgae fight in nature.
/// </summary>
public class MicroalgaeBioDuelStation : MonoBehaviour
{
    [Header("Interaction")]
    public float interactionDistance = 3.2f;
    public string stationTitle = "BIO-DUEL TRAINING SIMULATION";
    private Transform player;
    private bool panelOpen;
    private int selectedSpecies;
    private int playerEnergy = 100;
    private int rivalEnergy = 100;
    private int round;
    private string status = "Select a research profile, then begin the simulation.";
    private bool duelStarted;
    private bool duelFinished;
    private GUIStyle titleStyle, bodyStyle, panelStyle;

    private readonly string[] species =
    {
        "Spirulina (Arthrospira)",
        "Chlorella vulgaris",
        "Haematococcus pluvialis"
    };
    private readonly string[] scienceNotes =
    {
        "A cyanobacterium studied for its protein-rich biomass and potential food applications.",
        "A green microalga researched for biomass, nutrients and environmental biotechnology.",
        "A green microalga that can accumulate astaxanthin, a red carotenoid pigment."
    };
    private readonly string[] tactics =
    {
        "Nutrient Pulse",
        "Cell-Wall Defence",
        "Antioxidant Burst"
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
        if (!nearby) { panelOpen = false; return; }

        if (InteractPressed()) panelOpen = !panelOpen;
        if (panelOpen && (EscapePressed())) panelOpen = false;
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
        if (player == null) return;
        bool nearby = Vector3.Distance(player.position, transform.position) <= interactionDistance;
        if (!nearby) return;

        if (!panelOpen)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 145, Screen.height - 92, 290, 42),
                "E  |  OPEN BIO-DUEL SIMULATOR");
            return;
        }

        float width = Mathf.Min(620f, Screen.width - 32f);
        float height = Mathf.Min(540f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none);
        GUILayout.BeginArea(new Rect(panel.x + 20, panel.y + 16, panel.width - 40, panel.height - 32));
        EnsureStyles();
        GUILayout.Label(stationTitle, titleStyle);
        GUILayout.Label("A fictional strategy exercise inspired by real microalgal research. No biological combat occurs in nature.", bodyStyle);
        GUILayout.Space(10);

        if (!duelStarted)
        {
            GUILayout.Label("SELECT RESEARCH PROFILE", titleStyle);
            for (int i = 0; i < species.Length; i++)
            {
                GUI.backgroundColor = selectedSpecies == i ? new Color(0.30f, 0.65f, 0.48f) : Color.white;
                if (GUILayout.Button(species[i], GUILayout.Height(34))) selectedSpecies = i;
            }
            GUI.backgroundColor = Color.white;
            GUILayout.Space(8);
            GUILayout.Label(scienceNotes[selectedSpecies], bodyStyle);
            GUILayout.Label("Simulation tactic: " + tactics[selectedSpecies], bodyStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("START SIMULATION", GUILayout.Height(42))) StartDuel();
        }
        else
        {
            GUILayout.Label("ROUND " + Mathf.Max(1, round), titleStyle);
            DrawEnergyBar("YOUR PROFILE", playerEnergy);
            DrawEnergyBar("SIMULATED RIVAL", rivalEnergy);
            GUILayout.Space(10);
            GUILayout.Label(status, bodyStyle);
            GUILayout.FlexibleSpace();
            if (!duelFinished)
            {
                if (GUILayout.Button(tactics[selectedSpecies] + "  |  EXECUTE TURN", GUILayout.Height(46))) PlayTurn();
            }
            else
            {
                GUILayout.Label(playerEnergy > 0 ? "SIMULATION COMPLETE — PROFILE SUCCESS" : "SIMULATION COMPLETE — RETRY AVAILABLE", titleStyle);
                if (GUILayout.Button("RUN AGAIN", GUILayout.Height(42))) ResetDuel();
            }
        }

        GUILayout.Space(8);
        if (GUILayout.Button("CLOSE  [ESC]", GUILayout.Height(30))) panelOpen = false;
        GUILayout.EndArea();
    }

    private void DrawEnergyBar(string label, int value)
    {
        GUILayout.Label(label + "  " + Mathf.Max(0, value) + " / 100");
        Rect r = GUILayoutUtility.GetRect(10, 18, GUILayout.ExpandWidth(true));
        GUI.Box(r, GUIContent.none);
        r.width *= Mathf.Clamp01(value / 100f);
        GUI.color = new Color(0.25f, 0.72f, 0.48f);
        GUI.Box(r, GUIContent.none);
        GUI.color = Color.white;
    }

    private void StartDuel()
    {
        duelStarted = true;
        duelFinished = false;
        round = 0;
        playerEnergy = 100;
        rivalEnergy = 100;
        status = "Training simulation initialized. Choose your timing and review the research profile.";
    }

    private void PlayTurn()
    {
        if (duelFinished) return;
        round++;
        int[] playerPower = { 23, 18, 21 };
        int[] rivalPower = { 17, 20, 19 };
        int damage = playerPower[selectedSpecies] + Random.Range(-3, 5);
        int counter = rivalPower[(selectedSpecies + round) % rivalPower.Length] + Random.Range(-2, 5);
        rivalEnergy = Mathf.Max(0, rivalEnergy - damage);
        if (rivalEnergy > 0) playerEnergy = Mathf.Max(0, playerEnergy - counter);
        status = tactics[selectedSpecies] + " applied. The simulation compares strategy profiles; real species do not perform these attacks.";
        if (rivalEnergy <= 0 || playerEnergy <= 0)
        {
            duelFinished = true;
            status = rivalEnergy <= 0
                ? "Profile performance target reached. Review the scientific note before leaving."
                : "The simulated rival outperformed this profile. Review the profile notes and try another strategy.";
        }
    }

    private void ResetDuel()
    {
        duelStarted = false;
        duelFinished = false;
        playerEnergy = 100;
        rivalEnergy = 100;
        round = 0;
        status = "Select a research profile, then begin the simulation.";
    }

    private void EnsureStyles()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, wordWrap = true };
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
        }
    }
}
