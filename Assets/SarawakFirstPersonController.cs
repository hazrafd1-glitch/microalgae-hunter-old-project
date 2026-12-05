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
    [Min(0.1f)] public float jumpHeight = 1.1f;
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

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        lastSafePosition = transform.position;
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
            lastSafePosition = transform.position;
        }
        else if (transform.position.y < lastSafePosition.y - 8f)
        {
            // Recover the player if the terrain or river mesh has a hole.
            characterController.enabled = false;
            transform.position = lastSafePosition + Vector3.up * 0.35f;
            characterController.enabled = true;
            verticalVelocity = 0f;
        }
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

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
