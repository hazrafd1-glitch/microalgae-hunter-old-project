using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Handles one collectible microalgae sample. Only the closest sample can
/// display the interaction prompt or respond to the interact key.
/// </summary>
public class CollectAlgae : MonoBehaviour
{
    [Header("UI")]
    public GameObject infoCardUI;
    public GameObject promptTextUI;

    [Header("Interaction")]
    [Min(0.1f)] public float interactDistance = 3.5f;

    private Transform playerTransform;
    private static CollectAlgae activeReader;
    private static readonly HashSet<CollectAlgae> activeSamples = new HashSet<CollectAlgae>();
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;

    private void OnEnable()
    {
        activeSamples.Add(this);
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

        // The open card owns the interaction until it is closed.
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

        // Only the nearest sample controls the shared prompt, preventing
        // other sample components from hiding it later in the same frame.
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
            if (sample == null) continue;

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
        if (activeReader != null && activeReader != this) return;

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

    // Can also be connected to the Info Card's Close button in the Inspector.
    public void CloseInfoCard()
    {
        if (activeReader != this) return;

        if (infoCardUI != null) infoCardUI.SetActive(false);
        activeReader = null;

        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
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
