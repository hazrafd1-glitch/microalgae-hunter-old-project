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
    [Min(0.1f)] public float walkSpeed = 5f;
    [Min(0.1f)] public float sprintSpeed = 8f;
    [Min(0.1f)] public float jumpHeight = 1.6f;
    [Min(0.1f)] public float gravity = 22f;

    [Header("Look")]
    public Transform playerCamera;
    [Min(10f)] public float mouseSensitivity = 0.12f;
    [Range(45f, 89f)] public float verticalLimit = 82f;

    private CharacterController characterController;
    private float verticalVelocity;
    private float pitch;
    private bool cursorCaptured;
    private Vector3 lastSafePosition;
    private Vector3 spawnPosition;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        spawnPosition = transform.position;
        lastSafePosition = spawnPosition;
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
        CaptureCursor(true);
    }

    private void Update()
    {
        if (EscapePressed())
        {
            CaptureCursor(false);
            return;
        }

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
        return Keyboard.current != null &&
            (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
#else
        return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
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

    private void OnGUI()
    {
        GUIStyle help = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.Clamp(Screen.width / 95, 12, 16),
            padding = new RectOffset(10, 10, 6, 6)
        };
        help.normal.textColor = Color.white;
        GUI.Box(new Rect(18f, Screen.height - 58f, 300f, 38f),
            "WASD Move  |  Space Jump  |  Shift Sprint  |  R Rescue", help);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
