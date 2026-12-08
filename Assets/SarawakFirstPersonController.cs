using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight first-person controller for the generated Sarawak field scene.
/// Uses CharacterController and supports both the new and legacy input backends.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class SarawakFirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    [Min(0.1f)] public float walkSpeed = 3.8f;
    [Min(0.1f)] public float sprintSpeed = 5.6f;
    [Min(0.1f)] public float jumpHeight = 1.6f;
    [Min(0.1f)] public float gravity = 22f;

    [Header("Look")]
    public Transform playerCamera;

    [Header("Playable Character Visuals")]
    [Tooltip("Optional parent containing child objects named DrZ, DrRen, DrAya and DrSfiso.")]
    public Transform characterVisualRoot;
    [Min(0.01f)] public float mouseSensitivity = 0.20f;
    [Range(45f, 89f)] public float verticalLimit = 82f;

    private CharacterController characterController;
    private PlayerHealth cachedPlayerHealth;
    private float verticalVelocity;
    private float pitch;
    private bool cursorCaptured;
    private Vector3 lastSafePosition;
    private Vector3 spawnPosition;
    private bool menuOpen = true;
    private bool showControls;
    private bool showCharacterSelect;
    private bool gameStarted;
    private int selectedCharacterIndex;
    private FieldVehicleController cachedFieldVehicle;
    private SarawakResearchBoatController cachedResearchBoat;
    private float nextSceneReferenceRetryTime;
    private const float SceneReferenceRetryInterval = 2f;
    private GUIStyle menuHeadingStyle;
    private GUIStyle menuBodyStyle;
    private GUIStyle gameplayHelpStyle;
    private GUISkin cachedGuiSkin;
    private int cachedScreenWidth;
    private int cachedScreenHeight;

    // Playable roster: Dr. Z remains the story's central protagonist and default choice.
    // Character selection is saved centrally; optional visual rigs can be attached under CharacterVisuals.
    private static readonly string[] CharacterNames = { "Dr. Z", "Dr. Ren", "Dr. Aya", "Dr. Sfiso" };
    private static readonly string[] CharacterRoles =
    {
        "The Lead Researcher",
        "The Field Analyst",
        "The Research Specialist",
        "The Expedition Specialist"
    };
    private static readonly string[] CharacterDescriptions =
    {
        "Pintar, berani dan berempati. Memimpin misi penyelidikan.",
        "Teliti dalam analisis data dan pemerhatian lapangan.",
        "Pakar biokimia dan penyelidikan mikroalga.",
        "Berpengalaman dalam kerja lapangan dan strategi ekspedisi."
    };
    private const string SelectedCharacterKey = "MicroalgaeHunter.SelectedCharacter";

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        cachedPlayerHealth = GetComponent<PlayerHealth>();
        if (playerCamera != null && playerCamera.GetComponent<SarawakFieldHeadlamp>() == null)
            playerCamera.gameObject.AddComponent<SarawakFieldHeadlamp>();
        CacheSceneReferences(true);
        spawnPosition = transform.position;
        lastSafePosition = spawnPosition;
        selectedCharacterIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedCharacterKey, 0), 0, CharacterNames.Length - 1);
        bool launchedFromTitleMenu = PlayerPrefs.GetInt("MicroalgaeHunter.LaunchFromMainMenu", 0) == 1;
        if (launchedFromTitleMenu)
        {
            PlayerPrefs.DeleteKey("MicroalgaeHunter.LaunchFromMainMenu");
            PlayerPrefs.Save();
        }
        menuOpen = !launchedFromTitleMenu;
        gameStarted = launchedFromTitleMenu;
        ApplySelectedCharacterVisual();
        Time.timeScale = launchedFromTitleMenu ? 1f : 0f;
        CaptureCursor(launchedFromTitleMenu);
    }

    private void Update()
    {
        CacheSceneReferences();

        if (EscapePressed())
        {
            // A paused gameplay modal (sample card, microscope, evidence terminal
            // or researcher dialogue) owns Escape while it is open. Do not stack
            // the main pause menu on top of that modal.
            if (gameStarted && !menuOpen && Time.timeScale <= 0f)
                return;

            if (gameStarted) TogglePauseMenu();
            else { menuOpen = true; showControls = false; Time.timeScale = 0f; CaptureCursor(false); }
            return;
        }

        if (menuOpen) return;
        if (IsInTransport()) return;

        if (cachedPlayerHealth != null && cachedPlayerHealth.IsDead) return;

        // Rescue remains available even when the mouse cursor is unlocked.
        if (RescuePressed())
        {
            RescuePlayer();
            return;
        }

        if (!cursorCaptured && PrimaryPressed())
        {
            CaptureCursor(true);
            return;
        }

        if (!cursorCaptured || Time.timeScale <= 0f)
            return;

        UpdateLook();
        UpdateMovement();
    }

    private void UpdateLook()
    {
        Vector2 look = ReadLookInput();
        float yaw = look.x * mouseSensitivity;
        float lookPitch = look.y * mouseSensitivity;

        transform.Rotate(Vector3.up * yaw);
        pitch = Mathf.Clamp(pitch - lookPitch, -verticalLimit, verticalLimit);
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void UpdateMovement()
    {
        Vector2 input = ReadMoveInput();
        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move = Vector3.ClampMagnitude(move, 1f);

        bool grounded = characterController.isGrounded;
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (grounded && JumpPressed())
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);

        verticalVelocity -= gravity * Time.deltaTime;
        float speed = SprintHeld() ? sprintSpeed : walkSpeed;
        Vector3 velocity = move * speed + Vector3.up * verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        if (characterController.isGrounded)
        {
            // Do not save the bottom of a deep terrain/river hole as a checkpoint.
            // Keep the original spawn as a reliable fallback if the player gets trapped.
            if (transform.position.y >= spawnPosition.y - 2.5f)
                lastSafePosition = transform.position;
        }

        // Automatically recover from a missing terrain collider or a deep fall.
        if (transform.position.y < Mathf.Min(lastSafePosition.y, spawnPosition.y) - 10f)
            RescuePlayer();
    }

    public void RecoverFromIncapacitation()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        characterController.enabled = false;
        Vector3 destination = lastSafePosition.y >= spawnPosition.y - 2.5f
            ? lastSafePosition
            : spawnPosition;
        transform.position = destination + Vector3.up * 0.6f;
        characterController.enabled = true;
        verticalVelocity = 0f;

        if (cachedPlayerHealth != null)
            cachedPlayerHealth.RestoreFullHealth();

        gameStarted = true;
        menuOpen = false;
        showControls = false;
        ApplySelectedCharacterVisual();
        Time.timeScale = 1f;
        CaptureCursor(true);
    }

    private void RescuePlayer()
    {
        Vector3 destination = lastSafePosition;
        if (destination.y < spawnPosition.y - 2.5f)
            destination = spawnPosition;

        characterController.enabled = false;
        transform.position = destination + Vector3.up * 0.6f;
        characterController.enabled = true;
        verticalVelocity = 0f;
    }

    private bool RescuePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    private void CaptureCursor(bool capture)
    {
        cursorCaptured = capture;
        Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !capture;
    }

    private Vector2 ReadMoveInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return Vector2.zero;
        float x = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
        float y = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
        return new Vector2(x, y);
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
    }

    private Vector2 ReadLookInput()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
#else
        return new Vector2(Input.GetAxis("Mouse X") * 10f, Input.GetAxis("Mouse Y") * 10f);
#endif
    }

    private bool JumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private bool SprintHeld()
    {
#if ENABLE_INPUT_SYSTEM
        bool keyboardSprint = Keyboard.current != null &&
            (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
        bool mouseSprint = Mouse.current != null && Mouse.current.rightButton.isPressed;
        return keyboardSprint || mouseSprint;
#else
        return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ||
            Input.GetMouseButton(1);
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

    private bool PrimaryPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private void TogglePauseMenu()
    {
        menuOpen = !menuOpen;
        showControls = false;
        Time.timeScale = menuOpen ? 0f : 1f;
        CaptureCursor(!menuOpen);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void StartGame()
    {
        gameStarted = true;
        menuOpen = false;
        showControls = false;
        ApplySelectedCharacterVisual();
        Time.timeScale = 1f;
        CaptureCursor(true);
    }

    private void OnGUI()
    {
        ExpeditionUITheme.Apply();
        EnsureGuiStyles();
        if (menuOpen)
        {
            float panelWidth = Mathf.Min(610f, Screen.width - 40f);
            float panelHeight = showControls ? Mathf.Min(560f, Screen.height - 32f) : (showCharacterSelect ? Mathf.Min(640f, Screen.height - 32f) : 470f);
            Rect panel = new Rect((Screen.width - panelWidth) * 0.5f,
                (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);
            Color previousPanelColor = GUI.color;
            GUI.color = new Color(0.018f, 0.045f, 0.048f, 0.96f);
            GUI.Box(panel, GUIContent.none);
            GUI.color = new Color(0.28f, 0.78f, 0.66f, 0.9f);
            GUI.DrawTexture(new Rect(panel.x + 18f, panel.y + 9f, panel.width - 36f, 2f), Texture2D.whiteTexture);
            GUI.color = previousPanelColor;
            GUILayout.BeginArea(new Rect(panel.x + 24f, panel.y + 18f, panel.width - 48f, panel.height - 36f));
            GUILayout.Label("MICROALGAE HUNTER", menuHeadingStyle, GUILayout.Height(42));
            GUILayout.Label("SARAWAK FIELD RESEARCH PROGRAMME  /  01", menuBodyStyle, GUILayout.Height(28));
            GUILayout.Space(14);
            if (showCharacterSelect)
            {
                GUILayout.Label("CHOOSE YOUR RESEARCHER", menuHeadingStyle, GUILayout.Height(38));
                GUILayout.Label("Pilih watak untuk ekspedisi. Dr. Z ialah protagonis utama cerita.", menuBodyStyle, GUILayout.Height(34));
                GUILayout.Space(8);
                for (int i = 0; i < CharacterNames.Length; i++)
                {
                    string choiceLabel = CharacterNames[i] + "  —  " + CharacterRoles[i] +
                        (i == selectedCharacterIndex ? "  [SELECTED]" : "");
                    if (GUILayout.Button(choiceLabel, GUILayout.Height(48)))
                    {
                        selectedCharacterIndex = i;
                        PlayerPrefs.SetInt(SelectedCharacterKey, selectedCharacterIndex);
                        PlayerPrefs.Save();
                        ApplySelectedCharacterVisual();
                    }
                    GUILayout.Label(CharacterDescriptions[i], menuBodyStyle, GUILayout.Height(24));
                }
                GUILayout.Space(8);
                GUILayout.Label("Selected: " + CharacterNames[selectedCharacterIndex], menuBodyStyle, GUILayout.Height(24));
                if (GUILayout.Button("BACK TO MENU", GUILayout.Height(42)))
                    showCharacterSelect = false;
            }
            else if (showControls)
            {
                GUILayout.Label("MOVEMENT & CAMERA", menuHeadingStyle, GUILayout.Height(30));
                GUILayout.Label("W A S D — Move     |     Mouse — Look / aim camera\nMouse movement controls the camera; hold SHIFT to sprint.\nSHIFT — Sprint     |     SPACE — Jump     |     R — Recover to safe ground\nESC — Pause / Menu", menuBodyStyle, GUILayout.Height(92));
                GUILayout.Space(6);
                GUILayout.Label("RESEARCH EQUIPMENT", menuHeadingStyle, GUILayout.Height(30));
                GUILayout.Label("1 — Water Bottle     |     2 — Plankton Net\n3 — Bio-Scanner     |     4 — Water-Quality Meter     |     Q — Cycle tools\nAim at a sample or object and press E to interact. The bottle and net collect samples; the meter records water conditions; the scanner records observations and can briefly disrupt BLACKWATER security non-lethally with Left Click or F.", menuBodyStyle, GUILayout.Height(112));
                GUILayout.Space(6);
                GUILayout.Label("NAVIGATION & FIELD ACTIVITIES", menuHeadingStyle, GUILayout.Height(30));
                GUILayout.Label("M — World Map     |     F1 — Objective checklist\nJ — Field Journal     |     K — Species Codex\nG — Board / leave river research skiff     |     T — Weather     |     V — Wildlife observation\nAt Coordinator Nara: E — Talk     |     7 — Wildlife survey     |     8 — Sample contract     |     C — Claim rewards\nWildlife observation is optional. Follow the next-objective direction and map markers; no science background is needed.", menuBodyStyle, GUILayout.Height(132));
                GUILayout.Space(6);
                GUILayout.Label("VEHICLES & SAFETY", menuHeadingStyle, GUILayout.Height(30));
                GUILayout.Label("River research skiff: G Board at jetty, W/S Move, A/D Steer, Mouse Look; return to jetty to disembark. BLACKWATER encounters use non-lethal capture, disable and rescue actions.", menuBodyStyle, GUILayout.Height(82));
                if (GUILayout.Button("BACK", GUILayout.Height(42))) showControls = false;
            }
            else
            {
                GUILayout.Label("ACTIVE RESEARCHER  /  " + CharacterNames[selectedCharacterIndex], menuBodyStyle, GUILayout.Height(28));
                if (GUILayout.Button("SELECT RESEARCHER", GUILayout.Height(44)))
                {
                    showCharacterSelect = true;
                    showControls = false;
                }
                if (GUILayout.Button(gameStarted ? "RESUME EXPEDITION" : "BEGIN EXPEDITION", GUILayout.Height(48))) StartGame();
                if (GUILayout.Button("FIELD GUIDE  /  CONTROLS", GUILayout.Height(42))) showControls = true;
                if (gameStarted && GUILayout.Button("RETURN TO TITLE MENU", GUILayout.Height(42)))
                {
                    gameStarted = false;
                    showControls = false;
                    showCharacterSelect = false;
                    Time.timeScale = 0f;
                    CaptureCursor(false);
                }
                if (!gameStarted && GUILayout.Button("EXIT TO DESKTOP", GUILayout.Height(38))) QuitGame();
                GUILayout.Space(6);
                GUILayout.Label("A field investigation into the hidden ecology of tropical waters.", menuBodyStyle, GUILayout.Height(38));
            }
            GUILayout.EndArea();
            return;
        }

        if (IsInTransport()) return;

        GUI.Box(new Rect(18f, Screen.height - 70f, 560f, 52f),
            "RESEARCHER: " + CharacterNames[selectedCharacterIndex] +
            "  |  WASD Move | E Interact | 1 Bottle | 2 Net | 3 Scanner | 4 Meter\nJ Journal | R Recover | G Research Skiff | M Map | T Weather | V Observe | Nara: E / 7 / 8 / C | ESC Menu", gameplayHelpStyle);
    }


    private void EnsureGuiStyles()
    {
        if (menuHeadingStyle != null &&
            menuBodyStyle != null &&
            gameplayHelpStyle != null &&
            cachedGuiSkin == GUI.skin &&
            cachedScreenWidth == Screen.width &&
            cachedScreenHeight == Screen.height)
            return;

        cachedGuiSkin = GUI.skin;
        cachedScreenWidth = Screen.width;
        cachedScreenHeight = Screen.height;

        menuHeadingStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 58, 20, 27),
            fontStyle = FontStyle.Bold
        };

        menuHeadingStyle.normal.textColor = new Color(0.50f, 0.91f, 0.80f);

        menuBodyStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 110, 12, 15),
            wordWrap = true
        };

        gameplayHelpStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.Clamp(Screen.width / 115, 11, 14),
            padding = new RectOffset(10, 10, 6, 6),
            wordWrap = true
        };
        menuBodyStyle.normal.textColor = new Color(0.78f, 0.86f, 0.84f);
        gameplayHelpStyle.normal.textColor = Color.white;
    }

    private void CacheSceneReferences(bool force = false)
    {
        if (!force && Time.unscaledTime < nextSceneReferenceRetryTime)
            return;

        nextSceneReferenceRetryTime = Time.unscaledTime + SceneReferenceRetryInterval;

        // Cameras and transport controllers may be created after this player in generated scenes.
        // Reacquire only missing/inactive references, not on every frame.
        if (playerCamera == null || !playerCamera.gameObject.activeInHierarchy)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
                playerCamera = mainCamera.transform;
        }

        if (cachedFieldVehicle == null)
            cachedFieldVehicle = FindFirstObjectByType<FieldVehicleController>();

        if (cachedResearchBoat == null)
            cachedResearchBoat = FindFirstObjectByType<SarawakResearchBoatController>();
    }

    private bool IsInTransport()
    {
        CacheSceneReferences();
        return (cachedFieldVehicle != null && cachedFieldVehicle.IsOccupied) ||
            (cachedResearchBoat != null && cachedResearchBoat.IsOccupied);
    }

    private void ApplySelectedCharacterVisual()
    {
        if (characterVisualRoot == null)
            characterVisualRoot = transform.Find("CharacterVisuals");

        if (characterVisualRoot == null)
            return;

        string[] visualNames = { "DrZ", "DrRen", "DrAya", "DrSfiso" };
        for (int i = 0; i < visualNames.Length; i++)
        {
            Transform visual = characterVisualRoot.Find(visualNames[i]);
            if (visual != null)
                visual.gameObject.SetActive(i == selectedCharacterIndex);
        }
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
