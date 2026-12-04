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

    private void OnEnable()
    {
        // A fresh scene/session starts a fresh field survey.
        if (activeSamples.Count == 0)
        {
            collectedCount = 0;
            latestCollectionMessage = "";
            latestCollectionMessageTime = 0f;
        }

        if (!collected) activeSamples.Add(this);
    }

    private void Start()
    {
        CachePlayerCamera();
        if (infoCardUI != null) infoCardUI.SetActive(false);
        if (promptTextUI != null) promptTextUI.SetActive(false);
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
            if (sample != null && (owner == null || sample.GetInstanceID() < owner.GetInstanceID()))
                owner = sample;
        }
        return owner;
    }

    private void OnGUI()
    {
        if (GetHudOwner() != this) return;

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
