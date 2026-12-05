using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Handles one collectible microalgae sample and tracks field collection progress.
/// </summary>
public class CollectAlgae : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoCardUI;
    public GameObject promptTextUI;

    [Header("Sample")]
    public string sampleName = "Unknown Microalgae";
    [Min(0.1f)] public float interactDistance = 3.5f;

    private Transform playerTransform;
    private static CollectAlgae activeReader;
    private static readonly HashSet<CollectAlgae> activeSamples = new HashSet<CollectAlgae>();
    private static int collectedCount;
    private static string latestCollectionMessage = "";
    private static float latestCollectionMessageTime;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private bool collected;
    private int registrationOrder;
    private static int nextRegistrationOrder;

    private void OnEnable()
    {
        // A fresh scene/session starts a fresh field survey.
        if (activeSamples.Count == 0)
        {
            collectedCount = 0;
            nextRegistrationOrder = 0;
            latestCollectionMessage = "";
            latestCollectionMessageTime = 0f;
        }

        if (!collected && activeSamples.Add(this))
            registrationOrder = nextRegistrationOrder++;
    }

    private void Start()
    {
        CachePlayerCamera();
        CreateWaypointBeacon();
        if (infoCardUI != null) infoCardUI.SetActive(false);
        if (promptTextUI != null) promptTextUI.SetActive(false);
    }

    private void CreateWaypointBeacon()
    {
        if (transform.Find("Sample_Waypoint_Beam") != null) return;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return;

        Material beaconMaterial = new Material(shader);
        beaconMaterial.color = new Color(0.08f, 1f, 0.72f);
        if (beaconMaterial.HasProperty("_EmissionColor"))
        {
            beaconMaterial.EnableKeyword("_EMISSION");
            beaconMaterial.SetColor("_EmissionColor", new Color(0.05f, 1f, 0.65f) * 2.5f);
        }

        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "Sample_Waypoint_Beam";
        beam.transform.SetParent(transform, false);
        beam.transform.localPosition = new Vector3(0f, 2.0f, 0f);
        beam.transform.localScale = new Vector3(0.12f, 1.5f, 0.12f);
        Collider beamCollider = beam.GetComponent<Collider>();
        if (beamCollider != null) Destroy(beamCollider);
        beam.GetComponent<Renderer>().material = beaconMaterial;

        GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        beacon.name = "Sample_Waypoint_Orb";
        beacon.transform.SetParent(transform, false);
        beacon.transform.localPosition = new Vector3(0f, 3.7f, 0f);
        beacon.transform.localScale = Vector3.one * 0.65f;
        Collider beaconCollider = beacon.GetComponent<Collider>();
        if (beaconCollider != null) Destroy(beaconCollider);
        beacon.GetComponent<Renderer>().material = beaconMaterial;
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            CachePlayerCamera();
            if (playerTransform == null) return;
        }

        if (activeReader != null)
        {
            if (activeReader == this && InteractPressed())
                CloseInfoCard();
            SetPromptVisible(false);
            return;
        }

        CollectAlgae nearest = FindNearestSample();
        bool isNearest = nearest == this;
        bool inRange = Vector3.Distance(transform.position, playerTransform.position) <= interactDistance;
        bool canInteract = isNearest && inRange;

        if (isNearest || nearest == null)
            SetPromptVisible(canInteract);

        if (canInteract && InteractPressed())
            OpenInfoCard();
    }

    private void CachePlayerCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
            playerTransform = mainCamera.transform;
    }

    private CollectAlgae FindNearestSample()
    {
        CollectAlgae nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (CollectAlgae sample in activeSamples)
        {
            if (sample == null || sample.collected) continue;

            float distance = Vector3.Distance(sample.transform.position, playerTransform.position);
            if (distance <= sample.interactDistance && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = sample;
            }
        }

        return nearest;
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void SetPromptVisible(bool visible)
    {
        if (promptTextUI != null && promptTextUI.activeSelf != visible)
            promptTextUI.SetActive(visible);
    }

    public void OpenInfoCard()
    {
        if (collected || activeReader != null) return;

        activeReader = this;
        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        SetPromptVisible(false);
        if (infoCardUI != null) infoCardUI.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Closing the sample's information card confirms collection in the field log.
    public void CloseInfoCard()
    {
        if (activeReader != this || collected) return;

        if (infoCardUI != null) infoCardUI.SetActive(false);
        activeReader = null;
        collected = true;
        collectedCount++;
        bool surveyComplete = collectedCount >= activeSamples.Count;
        latestCollectionMessage = surveyComplete
            ? "SURVEY COMPLETE: ALL FIELD SAMPLES SECURED"
            : "SAMPLE SECURED: " + sampleName;
        latestCollectionMessageTime = Time.unscaledTime;

        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;

        // Hide the specimen but keep this component alive for the shared field-log HUD.
        foreach (Renderer sampleRenderer in GetComponentsInChildren<Renderer>())
            sampleRenderer.enabled = false;
        foreach (Collider sampleCollider in GetComponentsInChildren<Collider>())
            sampleCollider.enabled = false;
    }

    private CollectAlgae GetHudOwner()
    {
        CollectAlgae owner = null;
        foreach (CollectAlgae sample in activeSamples)
        {
            if (sample != null && (owner == null || sample.registrationOrder < owner.registrationOrder))
                owner = sample;
        }
        return owner;
    }

    private void OnGUI()
    {
        // Always provide a visible fallback prompt/card when scene UI references
        // have not yet been assigned in the Inspector.
        if (activeReader == this)
        {
            if (infoCardUI == null)
                DrawFallbackInfoCard();
            return;
        }

        if (activeReader == null && promptTextUI == null && playerTransform != null)
        {
            CollectAlgae nearest = FindNearestSample();
            if (nearest == this &&
                Vector3.Distance(transform.position, playerTransform.position) <= interactDistance)
            {
                DrawFallbackInteractionPrompt();
            }
        }

        if (GetHudOwner() != this) return;

        DrawNextSampleWaypoint();

        int totalSamples = activeSamples.Count;
        if (totalSamples <= 0) return;

        GUIStyle panelStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.Clamp(Screen.width / 75, 14, 22),
            fontStyle = FontStyle.Bold,
            padding = new RectOffset(14, 14, 8, 8)
        };
        panelStyle.normal.textColor = Color.white;

        float panelWidth = Mathf.Min(310f, Screen.width * 0.42f);
        Rect panel = new Rect(Screen.width - panelWidth - 18f, 18f, panelWidth, 58f);
        string objective = collectedCount >= totalSamples
            ? "SURVEY COMPLETE  •  RETURN TO LAB"
            : "OBJECTIVE  •  SECURE ALL FIELD SAMPLES";
        GUI.Box(panel, "FIELD LOG   " + collectedCount + " / " + totalSamples + " SAMPLES\n" + objective, panelStyle);

        if (!string.IsNullOrEmpty(latestCollectionMessage) &&
            Time.unscaledTime - latestCollectionMessageTime < 3.5f)
        {
            GUIStyle messageStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.width / 90, 13, 19),
                fontStyle = FontStyle.Bold
            };
            messageStyle.normal.textColor = new Color(0.45f, 1f, 0.78f);
            GUI.Box(new Rect(Screen.width * 0.25f, Screen.height * 0.78f,
                Screen.width * 0.5f, 42f), latestCollectionMessage, messageStyle);
        }
    }

    private void DrawNextSampleWaypoint()
    {
        CollectAlgae nearest = null;
        float nearestDistance = float.MaxValue;
        foreach (CollectAlgae sample in activeSamples)
        {
            if (sample == null || sample.collected) continue;
            float distance = Vector3.Distance(sample.transform.position, playerTransform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = sample;
            }
        }

        Camera cam = Camera.main;
        if (nearest == null || cam == null) return;

        Vector3 worldTarget = nearest.transform.position + Vector3.up * 3.8f;
        Vector3 screen = cam.WorldToScreenPoint(worldTarget);
        Vector2 direction = new Vector2(screen.x - Screen.width * 0.5f,
            screen.y - Screen.height * 0.5f);

        // Reverse the direction for targets behind the camera so the marker
        // points toward the correct side of the screen.
        if (screen.z < 0f)
            direction = -direction;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector2.up;
        direction.Normalize();

        bool offscreen = screen.z <= 0f ||
            screen.x < 70f || screen.x > Screen.width - 70f ||
            screen.y < 55f || screen.y > Screen.height - 55f;

        Vector2 marker;
        if (offscreen)
        {
            // Intersect the target direction with a safe rectangle so the
            // GPS marker stays visible even when a sample is far away.
            float halfWidth = Mathf.Max(100f, Screen.width * 0.5f - 135f);
            float halfHeight = Mathf.Max(55f, Screen.height * 0.5f - 42f);
            float scaleX = Mathf.Abs(direction.x) > 0.001f
                ? halfWidth / Mathf.Abs(direction.x) : float.MaxValue;
            float scaleY = Mathf.Abs(direction.y) > 0.001f
                ? halfHeight / Mathf.Abs(direction.y) : float.MaxValue;
            float scale = Mathf.Min(scaleX, scaleY);
            marker = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) + direction * scale;
        }
        else
        {
            marker = new Vector2(screen.x, screen.y);
        }

        float guiX = Mathf.Clamp(marker.x, 120f, Screen.width - 120f);
        float guiY = Mathf.Clamp(Screen.height - marker.y, 42f, Screen.height - 42f);

        string[] arrows = { "↑", "↗", "→", "↘", "↓", "↙", "←", "↖" };
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        int arrowIndex = Mathf.RoundToInt(Mathf.Repeat(angle, 360f) / 45f) % 8;
        string arrow = offscreen ? arrows[arrowIndex] : "◆";

        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 58, 14, 20),
            fontStyle = FontStyle.Bold,
            padding = new RectOffset(10, 10, 6, 6)
        };
        style.normal.textColor = new Color(0.45f, 1f, 0.78f);

        string label = arrow + "  NEXT SAMPLE  •  " + nearestDistance.ToString("0") + " m";
        GUI.Box(new Rect(guiX - 115f, guiY - 21f, 230f, 42f), label, style);
    }

    private void DrawFallbackInteractionPrompt()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 45, 16, 24),
            fontStyle = FontStyle.Bold,
            padding = new RectOffset(18, 18, 10, 10)
        };
        style.normal.textColor = Color.white;
        float width = Mathf.Min(440f, Screen.width * 0.7f);
        GUI.Box(new Rect((Screen.width - width) * 0.5f, Screen.height * 0.72f,
            width, 48f), "[E]  ANALYZE MICROALGAE SAMPLE  •  " + sampleName, style);
    }

    private void DrawFallbackInfoCard()
    {
        float width = Mathf.Min(560f, Screen.width - 32f);
        float height = 250f;
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);

        GUI.color = new Color(0.015f, 0.055f, 0.06f, 0.96f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 30, 22, 34),
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = new Color(0.35f, 1f, 0.78f);

        GUIStyle body = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.height / 55, 15, 20)
        };
        body.normal.textColor = Color.white;

        GUI.Label(new Rect(panel.x + 24f, panel.y + 22f, width - 48f, 48f),
            "FIELD SPECIMEN ANALYSIS", title);
        GUI.Label(new Rect(panel.x + 32f, panel.y + 82f, width - 64f, 70f),
            sampleName + "\n\nSample detected. Secure this specimen for the Sarawak field survey.",
            body);

        GUIStyle button = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Clamp(Screen.height / 55, 15, 20),
            fontStyle = FontStyle.Bold
        };
        if (GUI.Button(new Rect(panel.x + width * 0.2f, panel.y + height - 62f,
            width * 0.6f, 42f), "SECURE SAMPLE  [E]", button))
        {
            CloseInfoCard();
        }
    }

    private void OnDisable()
    {
        activeSamples.Remove(this);

        if (promptTextUI != null) promptTextUI.SetActive(false);

        if (activeReader == this)
        {
            if (infoCardUI != null) infoCardUI.SetActive(false);
            activeReader = null;
            Time.timeScale = previousTimeScale;
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisible;
        }
    }
}
