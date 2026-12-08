using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight keyboard/mouse title menu for Microalgae Hunter.
/// The menu controller persists while switching between the menu and field scenes.
/// </summary>
public class MicroalgaeHunterMenuController : MonoBehaviour
{
    public const string MainMenuSceneName = "MainMenu";
    public const string FieldSceneName = "SarawakFieldScene";
    public const string LaunchFromMainMenuKey = "MicroalgaeHunter.LaunchFromMainMenu";
    private static MicroalgaeHunterMenuController instance;

    private bool isMainMenu = true;
    private Vector2 menuScrollPosition;
    private bool showControls;
    private bool showCharacterSelect;
    private int selectedCharacterIndex;
    private static readonly string[] CharacterNames = { "Dr. Z", "Dr. Ren", "Dr. Aya", "Dr. Sfiso" };
    private static readonly string[] CharacterRoles = { "Lead Researcher", "Field Analyst", "Research Specialist", "Expedition Specialist" };
    private static readonly string[] CharacterDescriptions = { "Leads the investigation and keeps the team focused on the mission.", "Carefully studies field evidence, patterns and environmental data.", "Specialises in microalgae research and laboratory interpretation.", "Brings practical field experience and expedition planning skills." };
    private const string SelectedCharacterKey = "MicroalgaeHunter.SelectedCharacter";
    private bool confirmNewExpedition;
    private string sceneMessage = "";
    private GUIStyle titleStyle;
    private GUIStyle headingStyle;
    private GUIStyle bodyStyle;
    private GUIStyle buttonStyle;
    private GUIStyle panelStyle;
    private GUISkin cachedSkin;
    private int cachedWidth;
    private int cachedHeight;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
        isMainMenu = SceneManager.GetActiveScene().name == MainMenuSceneName;
        selectedCharacterIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedCharacterKey, 0), 0, CharacterNames.Length - 1);
        Time.timeScale = 1f;
        Cursor.visible = isMainMenu;
        Cursor.lockState = isMainMenu ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void OnDestroy()
    {
        if (instance != this) return;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        instance = null;
        Time.timeScale = 1f;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isMainMenu = scene.name == MainMenuSceneName;
        showControls = false;
        confirmNewExpedition = false;
        sceneMessage = "";
        Time.timeScale = 1f;
        Cursor.visible = isMainMenu;
        Cursor.lockState = isMainMenu ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void Update()
    {
        // SarawakFirstPersonController owns the in-field pause menu.
    }

    private void EnsureStyles()
    {
        if (cachedSkin == GUI.skin && cachedWidth == Screen.width && cachedHeight == Screen.height &&
            titleStyle != null) return;

        cachedSkin = GUI.skin;
        cachedWidth = Screen.width;
        cachedHeight = Screen.height;
        int baseSize = Mathf.Clamp(Screen.height / 48, 14, 20);
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 19, 30, 54),
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
        titleStyle.normal.textColor = new Color(0.45f, 1f, 0.79f);
        headingStyle = new GUIStyle(titleStyle) { fontSize = Mathf.Clamp(baseSize + 5, 20, 28) };
        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = baseSize,
            wordWrap = true
        };
        bodyStyle.normal.textColor = new Color(0.88f, 0.94f, 0.92f);
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = baseSize,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            fixedHeight = Mathf.Clamp(Screen.height / 13f, 42f, 58f)
        };
        buttonStyle.normal.textColor = Color.white;
        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.padding = new RectOffset(24, 24, 20, 20);
    }

    private void OnGUI()
    {
        if (!isMainMenu) return;
        EnsureStyles();

        float panelWidth = Mathf.Min(620f, Screen.width - 32f);
        float panelHeight = Mathf.Min(690f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);

        Color previous = GUI.color;
        GUI.color = new Color(0.035f, 0.10f, 0.095f, 0.97f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.color = previous;

        GUILayout.BeginArea(new Rect(panel.x + 28f, panel.y + 20f, panel.width - 56f, panel.height - 40f));
        GUILayout.Space(8f);
        GUILayout.Label("MICROALGAE HUNTER", titleStyle);
        GUILayout.Label("SARAWAK FIELD RESEARCH PROGRAMME", bodyStyle);
        GUILayout.Space(18f);

        menuScrollPosition = GUILayout.BeginScrollView(menuScrollPosition, false, true);
        DrawMainMenu();
        GUILayout.EndScrollView();

        GUILayout.EndArea();
    }

    private void DrawMainMenu()
    {
        GUILayout.Label("A field investigation into the hidden ecology of tropical waters.", bodyStyle);
        GUILayout.Space(10f);

        // Keep the selected researcher visible on the title screen so the avatar
        // choice is part of the player's identity, not hidden in a submenu.
        GUILayout.BeginVertical(panelStyle);
        GUILayout.Label("ACTIVE RESEARCHER", headingStyle);
        GUILayout.Label(CharacterNames[selectedCharacterIndex], titleStyle);
        GUILayout.Label(CharacterRoles[selectedCharacterIndex] + "  •  " + CharacterDescriptions[selectedCharacterIndex], bodyStyle);
        GUILayout.Label("Dr. Z remains the central protagonist of the campaign.", bodyStyle);
        GUILayout.EndVertical();
        GUILayout.Space(14f);

        if (GUILayout.Button("ENTER FIELD", buttonStyle))
            LoadFieldScene();

        if (GUILayout.Button("NEW EXPEDITION", buttonStyle))
            confirmNewExpedition = true;

        if (GUILayout.Button(showCharacterSelect ? "BACK TO MAIN MENU" : "CHOOSE RESEARCHER", buttonStyle))
        {
            showCharacterSelect = !showCharacterSelect;
            showControls = false;
            confirmNewExpedition = false;
        }

        if (GUILayout.Button(showControls ? "BACK" : "HOW TO PLAY", buttonStyle))
        {
            showControls = !showControls;
            showCharacterSelect = false;
        }

        if (GUILayout.Button("QUIT GAME", buttonStyle))
            Application.Quit();

        if (showCharacterSelect)
        {
            GUILayout.Space(10f);
            GUILayout.Label("CHOOSE YOUR RESEARCHER", headingStyle);
            GUILayout.Label("All researchers share the same abilities. Dr. Z remains the central protagonist.", bodyStyle);
            for (int i = 0; i < CharacterNames.Length; i++)
            {
                string label = CharacterNames[i] + " — " + CharacterRoles[i] + (i == selectedCharacterIndex ? "  [SELECTED]" : "");
                if (GUILayout.Button(label, buttonStyle))
                {
                    selectedCharacterIndex = i;
                    PlayerPrefs.SetInt(SelectedCharacterKey, selectedCharacterIndex);
                    PlayerPrefs.Save();
                }
                GUILayout.Label(CharacterDescriptions[i], bodyStyle);
            }
        }

        if (showControls)
        {
            GUILayout.Space(10f);
            GUILayout.Label("MOVEMENT & CAMERA", headingStyle);
            GUILayout.Label("W A S D — Move     •     Mouse — Look / aim camera\nSHIFT — Sprint     •     SPACE — Jump     •     R — Recover to safe ground\nMouse controls camera direction; use WASD to move.", bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label("RESEARCH EQUIPMENT", headingStyle);
            GUILayout.Label("1 — Water Bottle     •     2 — Plankton Net\n3 — Bio-Scanner     •     4 — Water-Quality Meter     •     Q — Cycle tools\nAim at a sample or object and press E. Bottle / net collect specimens; meter records water conditions; scanner records observations and can briefly disrupt BLACKWATER security non-lethally with Left Click or F.", bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label("NAVIGATION & FIELD ACTIVITIES", headingStyle);
            GUILayout.Label("M — World Map     •     F1 — Objective checklist\nJ — Field Journal     •     K — Species Codex\nG — Board / leave river research skiff     •     T — Weather     •     V — Wildlife observation\nAt Coordinator Nara: E — Talk     •     7 — Wildlife survey     •     8 — Sample contract     •     C — Claim rewards\nFollow the next-objective compass and gold map waypoint. Wildlife observation is optional.", bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label("VEHICLES & SAFETY", headingStyle);
            GUILayout.Label("River research skiff: G Board at jetty, W/S Move, A/D Steer, Mouse Look; return to the jetty to disembark. BLACKWATER encounters use non-lethal capture, disable and rescue actions.", bodyStyle);
        }

        if (confirmNewExpedition && !showCharacterSelect && !showControls)
        {
            GUILayout.Space(12f);
            GUILayout.Label("Start a new expedition?", headingStyle);
            GUILayout.Label("Campaign and optional field-contract progress will reset. Your permanent Field Journal and specimen history will be kept.", bodyStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("CONFIRM NEW EXPEDITION", buttonStyle))
            {
                // Never erase the current expedition unless the destination scene
                // is confirmed to be loadable from the active Build Settings.
                if (!Application.CanStreamedLevelBeLoaded(FieldSceneName))
                {
                    sceneMessage = "New Expedition was not started. SarawakFieldScene is not available in Build Settings, so your current progress has been preserved.";
                    confirmNewExpedition = false;
                }
                else
                {
                    MicroscopeStation.BeginNewExpedition();
                    confirmNewExpedition = false;
                    LoadFieldScene();
                }
            }
            if (GUILayout.Button("CANCEL", buttonStyle))
                confirmNewExpedition = false;
            GUILayout.EndHorizontal();
        }

        if (!string.IsNullOrEmpty(sceneMessage))
            GUILayout.Label(sceneMessage, bodyStyle);

        GUILayout.FlexibleSpace();
        GUILayout.Label("FIELD OPERATIONS  /  ECOLOGY • SPECIMEN RESEARCH • CONSERVATION", bodyStyle);
    }

    private void LoadFieldScene()
    {
        if (!Application.CanStreamedLevelBeLoaded(FieldSceneName))
        {
            sceneMessage = "Field scene is not in Build Settings yet. In Unity, build the Sarawak Field Scene and add it to Build Settings.";
            return;
        }
        PlayerPrefs.SetInt(LaunchFromMainMenuKey, 1);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        showCharacterSelect = false;
        showControls = false;
        SceneManager.LoadScene(FieldSceneName);
    }
}
