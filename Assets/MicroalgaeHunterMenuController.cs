using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight keyboard/mouse main menu and pause overlay for Microalgae Hunter.
/// The menu controller persists while switching between the menu and field scenes.
/// </summary>
public class MicroalgaeHunterMenuController : MonoBehaviour
{
    public const string MainMenuSceneName = "MainMenu";
    public const string FieldSceneName = "SarawakFieldScene";
    private static MicroalgaeHunterMenuController instance;

    private bool isMainMenu = true;
    private bool paused;
    private bool showControls;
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
        paused = false;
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
        paused = false;
        showControls = false;
        confirmNewExpedition = false;
        sceneMessage = "";
        Time.timeScale = 1f;
        Cursor.visible = isMainMenu;
        Cursor.lockState = isMainMenu ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void Update()
    {
        if (isMainMenu) return;
        if (EscapePressed())
        {
            paused = !paused;
            showControls = false;
            Time.timeScale = paused ? 0f : 1f;
            Cursor.visible = paused;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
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
        if (!isMainMenu && !paused) return;
        EnsureStyles();

        float panelWidth = Mathf.Min(620f, Screen.width - 32f);
        float panelHeight = isMainMenu ? Mathf.Min(690f, Screen.height - 32f) : Mathf.Min(560f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);

        Color previous = GUI.color;
        GUI.color = new Color(0.035f, 0.10f, 0.095f, 0.97f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.color = previous;

        GUILayout.BeginArea(new Rect(panel.x + 28f, panel.y + 20f, panel.width - 56f, panel.height - 40f));
        GUILayout.Space(8f);
        GUILayout.Label("MICROALGAE HUNTER", titleStyle);
        GUILayout.Label("FIELD RESEARCH • SARAWAK", bodyStyle);
        GUILayout.Space(18f);

        if (isMainMenu) DrawMainMenu();
        else DrawPauseMenu();

        GUILayout.EndArea();
    }

    private void DrawMainMenu()
    {
        GUILayout.Label("Explore living waters. Discover the microscopic world.", bodyStyle);
        GUILayout.Space(20f);

        if (GUILayout.Button("ENTER FIELD", buttonStyle))
            LoadFieldScene();

        if (GUILayout.Button("NEW EXPEDITION", buttonStyle))
            confirmNewExpedition = true;

        if (GUILayout.Button(showControls ? "BACK" : "HOW TO PLAY", buttonStyle))
            showControls = !showControls;

        if (GUILayout.Button("QUIT GAME", buttonStyle))
            Application.Quit();

        if (showControls)
        {
            GUILayout.Space(10f);
            GUILayout.Label("MOVEMENT  •  WASD", bodyStyle);
            GUILayout.Label("LOOK  •  MOUSE", bodyStyle);
            GUILayout.Label("INTERACT / COLLECT  •  E", bodyStyle);
            GUILayout.Label("FIELD JOURNAL  •  J", bodyStyle);
            GUILayout.Label("FIELD TOOL  •  LEFT MOUSE BUTTON", bodyStyle);
            GUILayout.Label("PAUSE  •  ESC", bodyStyle);
        }

        if (confirmNewExpedition)
        {
            GUILayout.Space(12f);
            GUILayout.Label("Start a new expedition?", headingStyle);
            GUILayout.Label("Campaign and optional field-contract progress will reset. Your permanent Field Journal and specimen history will be kept.", bodyStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("CONFIRM NEW EXPEDITION", buttonStyle))
            {
                MicroscopeStation.BeginNewExpedition();
                confirmNewExpedition = false;
                LoadFieldScene();
            }
            if (GUILayout.Button("CANCEL", buttonStyle))
                confirmNewExpedition = false;
            GUILayout.EndHorizontal();
        }

        if (!string.IsNullOrEmpty(sceneMessage))
            GUILayout.Label(sceneMessage, bodyStyle);

        GUILayout.FlexibleSpace();
        GUILayout.Label("A science adventure for curious minds — no science experience required.", bodyStyle);
    }

    private void DrawPauseMenu()
    {
        GUILayout.Label("EXPEDITION PAUSED", headingStyle);
        GUILayout.Space(16f);
        if (GUILayout.Button("RESUME", buttonStyle))
            SetPaused(false);
        if (GUILayout.Button(showControls ? "HIDE CONTROLS" : "CONTROLS", buttonStyle))
            showControls = !showControls;
        if (showControls)
        {
            GUILayout.Label("WASD — Move    •    Mouse — Look", bodyStyle);
            GUILayout.Label("E — Interact    •    J — Field Journal", bodyStyle);
            GUILayout.Label("Left Mouse — Use selected field tool", bodyStyle);
            GUILayout.Label("ESC — Resume / Pause", bodyStyle);
        }
        if (GUILayout.Button("RETURN TO MAIN MENU", buttonStyle))
        {
            SetPaused(false);
            SceneManager.LoadScene(MainMenuSceneName);
        }
    }

    private void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = value ? 0f : 1f;
        Cursor.visible = value;
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void LoadFieldScene()
    {
        if (!Application.CanStreamedLevelBeLoaded(FieldSceneName))
        {
            sceneMessage = "Field scene is not in Build Settings yet. In Unity, build the Sarawak Field Scene and add it to Build Settings.";
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(FieldSceneName);
    }
}
