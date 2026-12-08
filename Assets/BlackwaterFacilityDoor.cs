using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BlackwaterFacilityDoor : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    private Vector3 closedPosition;
    private bool opening;
    private string statusMessage = "";
    private float statusMessageUntil;
    private Camera playerCamera;
    private float nextCameraRetryTime;
    private const float CameraRetryInterval = 2f;
    private GUIStyle promptStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;
    private bool showInteractionPrompt;

    private void Awake()
    {
        closedPosition = transform.localPosition;
        IsOpen = false;
        CachePlayerCamera(true);
    }

    public static void ResetCampaignDoorState()
    {
        IsOpen = false;
        BlackwaterFacilityDoor[] doors =
            Object.FindObjectsByType<BlackwaterFacilityDoor>(FindObjectsSortMode.None);
        foreach (BlackwaterFacilityDoor door in doors)
        {
            if (door == null) continue;
            door.opening = false;
            door.transform.localPosition = door.closedPosition;
            door.statusMessage = "";
            door.statusMessageUntil = 0f;
            door.showInteractionPrompt = false;
        }
    }

    private void CachePlayerCamera(bool force = false)
    {
        if (!force && Time.unscaledTime < nextCameraRetryTime)
            return;

        nextCameraRetryTime = Time.unscaledTime + CameraRetryInterval;
        if (playerCamera == null || !playerCamera.gameObject.activeInHierarchy)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
                playerCamera = mainCamera;
        }
    }

    private void EnsurePromptStyle()
    {
        if (promptStyle != null && cachedGuiSkin == GUI.skin &&
            cachedGuiWidth == Screen.width && cachedGuiHeight == Screen.height) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;
        promptStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 85, 13, 17),
            wordWrap = true
        };
    }

    private void Update()
    {
        showInteractionPrompt = false;
        if (opening)
        {
            Vector3 target = closedPosition + Vector3.up * 7f;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition,
                target, 4f * Time.deltaTime);
            if ((transform.localPosition - target).sqrMagnitude < 0.0004f)
                opening = false;
        }

        if (Time.timeScale <= 0f) return;
        CachePlayerCamera();
        if (playerCamera == null) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        showInteractionPrompt =
            Physics.Raycast(ray, out RaycastHit hit, 4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide) &&
            hit.collider.GetComponentInParent<BlackwaterFacilityDoor>() == this;

        if (!showInteractionPrompt || !InteractPressed()) return;

        if (!MicroscopeStation.ResearchPrerequisitesComplete)
        {
            statusMessage = "CLEARANCE DENIED — Complete all three GREEN LAB research objectives.";
            statusMessageUntil = Time.unscaledTime + 3f;
            return;
        }

        if (!IsOpen)
        {
            IsOpen = true;
            opening = true;
            statusMessage = "CLEARANCE ACCEPTED — BLACKWATER security door unlocking.";
            statusMessageUntil = Time.unscaledTime + 3f;
        }
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OnGUI()
    {
        if (!showInteractionPrompt) return;

        EnsurePromptStyle();
        string prompt;
        if (IsOpen)
        {
            prompt = "BLACKWATER SECURITY DOOR OPEN";
        }
        else if (MicroscopeStation.ResearchPrerequisitesComplete)
        {
            prompt = "[E] OPEN BLACKWATER SECURITY DOOR  |  CLEARANCE GRANTED";
        }
        else
        {
            prompt = "SECURITY CLEARANCE LOCKED  |  " +
                MicroscopeStation.GetResearchProgressSummary();
        }

        if (Time.unscaledTime < statusMessageUntil && !string.IsNullOrEmpty(statusMessage))
            prompt += "\n" + statusMessage;

        GUI.Box(new Rect(Screen.width * 0.18f, Screen.height * 0.76f,
            Screen.width * 0.64f, 72f), prompt, promptStyle);
    }

    private void OnDisable()
    {
        showInteractionPrompt = false;
        playerCamera = null;
        nextCameraRetryTime = 0f;
    }
}
