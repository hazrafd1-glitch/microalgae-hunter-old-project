using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Reusable BioVerse main-menu, pause-menu and settings foundation.
/// Add to one active scene object. Assign scene names and optional music/SFX AudioSources.
/// Escape opens/closes the pause/settings overlay during gameplay.
/// </summary>
public class BioVerseGameFlow : MonoBehaviour
{
    public static BioVerseGameFlow Instance { get; private set; }

    [Header("Scene flow")]
    public string mainMenuScene = "MainMenu";
    public string gameplayScene = "BioVerseIsland";
    public bool showMainMenuOnStart;
    [Header("Audio sources (optional)")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    public static float MouseSensitivity { get; private set; } = 2f;
    public static bool InvertMouseY { get; private set; }

    private enum MenuScreen { Hidden, MainMenu, Pause, Settings }
    private MenuScreen currentScreen = MenuScreen.Hidden;
    private MenuScreen previousScreen = MenuScreen.Pause;
    private float masterVolume = 1f;
    private float musicVolume = 0.7f;
    private float sfxVolume = 0.8f;
    private int qualityIndex;
    private int resolutionIndex;
    private bool fullscreen;
    private bool vSync;
    private bool showControls;
    private Resolution[] resolutions;
    private bool wasCursorLocked;
    private string statusMessage = "";

    private const string Prefix = "BioVerse.Settings.";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadSettings();
        if (showMainMenuOnStart) OpenMainMenu();
    }

    private void Update()
    {
        if (currentScreen == MenuScreen.MainMenu) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentScreen == MenuScreen.Hidden) OpenPause();
            else if (currentScreen == MenuScreen.Settings) currentScreen = previousScreen;
            else if (currentScreen == MenuScreen.Pause) Resume();
        }
    }

    public void OpenMainMenu()
    {
        Time.timeScale = 1f;
        currentScreen = MenuScreen.MainMenu;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OpenPause()
    {
        wasCursorLocked = Cursor.lockState == CursorLockMode.Locked;
        Time.timeScale = 0f;
        currentScreen = MenuScreen.Pause;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        currentScreen = MenuScreen.Hidden;
        Time.timeScale = 1f;
        if (wasCursorLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OpenSettings()
    {
        previousScreen = currentScreen;
        currentScreen = MenuScreen.Settings;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void LoadSettings()
    {
        masterVolume = PlayerPrefs.GetFloat(Prefix + "Master", 1f);
        musicVolume = PlayerPrefs.GetFloat(Prefix + "Music", 0.7f);
        sfxVolume = PlayerPrefs.GetFloat(Prefix + "SFX", 0.8f);
        MouseSensitivity = PlayerPrefs.GetFloat(Prefix + "Sensitivity", 2f);
        InvertMouseY = PlayerPrefs.GetInt(Prefix + "InvertY", 0) == 1;
        fullscreen = PlayerPrefs.GetInt(Prefix + "Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        vSync = PlayerPrefs.GetInt(Prefix + "VSync", 1) == 1;
        qualityIndex = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1);
        resolutions = Screen.resolutions;
        resolutionIndex = FindCurrentResolution();
        ApplySettings();
    }

    private int FindCurrentResolution()
    {
        if (resolutions == null || resolutions.Length == 0) return 0;
        for (int i = 0; i < resolutions.Length; i++)
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height) return i;
        return resolutions.Length - 1;
    }

    private void ApplySettings()
    {
        AudioListener.volume = masterVolume;
        if (musicSource != null) musicSource.volume = musicVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume;
        QualitySettings.SetQualityLevel(qualityIndex, true);
        QualitySettings.vSyncCount = vSync ? 1 : 0;
        Screen.fullScreen = fullscreen;
        MouseSensitivity = Mathf.Clamp(MouseSensitivity, 0.2f, 10f);
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat(Prefix + "Master", masterVolume);
        PlayerPrefs.SetFloat(Prefix + "Music", musicVolume);
        PlayerPrefs.SetFloat(Prefix + "SFX", sfxVolume);
        PlayerPrefs.SetFloat(Prefix + "Sensitivity", MouseSensitivity);
        PlayerPrefs.SetInt(Prefix + "InvertY", InvertMouseY ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "Fullscreen", fullscreen ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "VSync", vSync ? 1 : 0);
        PlayerPrefs.SetInt(Prefix + "Quality", qualityIndex);
        PlayerPrefs.Save();
        ApplySettings();
        if (resolutions != null && resolutions.Length > 0)
        {
            Resolution selected = resolutions[Mathf.Clamp(resolutionIndex, 0, resolutions.Length - 1)];
            Screen.SetResolution(selected.width, selected.height, fullscreen);
        }
        statusMessage = "Settings saved.";
    }

    private void OnGUI()
    {
        if (currentScreen == MenuScreen.Hidden) return;
        BioVerseVisualTheme.Apply();
        BioVerseVisualTheme.DrawBackdrop();
        GUI.depth = -100;
        float width = Mathf.Min(650f, Screen.width - 32f);
        float height = currentScreen == MenuScreen.Settings ? 610f : 390f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        BioVerseVisualTheme.DrawPanel(panel);
        GUILayout.BeginArea(new Rect(panel.x + 24, panel.y + 18, panel.width - 48, panel.height - 36));
        GUILayout.Label("<size=27><b>BIOVERSE</b></size>", BioVerseVisualTheme.Title);
        GUILayout.Label("THE MICROALGAE FRONTIER  /  RESEARCH • DISCOVERY • EVOLUTION", BioVerseVisualTheme.Subtitle);
        GUILayout.Space(16);

        if (currentScreen == MenuScreen.MainMenu)
        {
            GUILayout.Label("<size=16>EXPLORE • DISCOVER • CULTIVATE • BATTLE</size>", BioVerseVisualTheme.Body);
            GUILayout.Space(34);
            if (GUILayout.Button("CONTINUE / PLAY", GUILayout.Height(48))) LoadGameplay();
            if (GUILayout.Button("SETTINGS", GUILayout.Height(42))) OpenSettings();
            if (GUILayout.Button("QUIT GAME", GUILayout.Height(42))) Application.Quit();
        }
        else if (currentScreen == MenuScreen.Pause)
        {
            GUILayout.Label("<size=18>GAME PAUSED</size>");
            GUILayout.Space(24);
            if (GUILayout.Button("RESUME", GUILayout.Height(48))) Resume();
            if (GUILayout.Button("SETTINGS", GUILayout.Height(42))) OpenSettings();
            if (GUILayout.Button("RETURN TO MAIN MENU", GUILayout.Height(42))) LoadMainMenu();
        }
        else
        {
            GUILayout.Label("<size=18>SETTINGS</size>");
            GUILayout.Space(8);
            masterVolume = SliderRow("Master volume", masterVolume);
            musicVolume = SliderRow("Music volume", musicVolume);
            sfxVolume = SliderRow("Sound effects", sfxVolume);
            GUILayout.Space(6);
            GUILayout.Label("Graphics quality");
            string[] qualityNames = QualitySettings.names;
            if (qualityNames.Length > 0)
                qualityIndex = GUILayout.SelectionGrid(qualityIndex, qualityNames, Mathf.Min(3, qualityNames.Length));
            fullscreen = GUILayout.Toggle(fullscreen, "Fullscreen");
            vSync = GUILayout.Toggle(vSync, "Vertical sync");
            GUILayout.Space(6);
            GUILayout.Label("Display resolution");
            if (resolutions != null && resolutions.Length > 0)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("◀", GUILayout.Width(48))) resolutionIndex = (resolutionIndex - 1 + resolutions.Length) % resolutions.Length;
                Resolution r = resolutions[Mathf.Clamp(resolutionIndex, 0, resolutions.Length - 1)];
                GUILayout.Label(r.width + " × " + r.height);
                if (GUILayout.Button("▶", GUILayout.Width(48))) resolutionIndex = (resolutionIndex + 1) % resolutions.Length;
                GUILayout.EndHorizontal();
            }
            GUILayout.Space(6);
            GUILayout.Label("Mouse sensitivity: " + MouseSensitivity.ToString("0.0"));
            MouseSensitivity = GUILayout.HorizontalSlider(MouseSensitivity, 0.2f, 10f);
            InvertMouseY = GUILayout.Toggle(InvertMouseY, "Invert mouse Y");
            showControls = GUILayout.Toggle(showControls, "Show controls guide");
            if (showControls)
                GUILayout.Label("WASD: Move   |   Mouse: Look   |   Shift: Sprint\nE: Interact / collect   |   Esc: Pause");
            GUILayout.Space(8);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("SAVE SETTINGS", GUILayout.Height(38))) SaveSettings();
            if (GUILayout.Button("BACK", GUILayout.Height(38))) { ApplySettings(); currentScreen = previousScreen; }
            GUILayout.EndHorizontal();
            if (!string.IsNullOrEmpty(statusMessage)) GUILayout.Label(statusMessage);
        }
        GUILayout.EndArea();
    }

    private float SliderRow(string label, float value)
    {
        GUILayout.Label(label + ": " + Mathf.RoundToInt(value * 100f) + "%");
        return GUILayout.HorizontalSlider(value, 0f, 1f);
    }

    private void LoadGameplay()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(gameplayScene)) SceneManager.LoadScene(gameplayScene);
        else statusMessage = "Set the gameplay scene name in the Inspector.";
        currentScreen = MenuScreen.Hidden;
    }

    private void LoadMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuScene)) SceneManager.LoadScene(mainMenuScene);
        else statusMessage = "Set the main menu scene name in the Inspector.";
        currentScreen = MenuScreen.Hidden;
    }

    private void OnApplicationPause(bool paused) { if (paused) SaveSettings(); }
    private void OnApplicationQuit() { Time.timeScale = 1f; SaveSettings(); }
}
