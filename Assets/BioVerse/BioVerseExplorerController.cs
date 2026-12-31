using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class BioVerseExplorerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float sprintSpeed = 10f;
    public float mouseSensitivity = 2f;
    public float jumpHeight = 1.4f;
    public Transform cameraPivot;
    private CharacterController motor;
    private float pitch;
    private float verticalVelocity;

    private void Awake()
    {
        motor = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main != null) cameraPivot = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (cameraPivot == null) return;
        float mouseX = 0f, mouseY = 0f;
        float horizontal = 0f, vertical = 0f;
        bool sprint = false, jump = false;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            horizontal = (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f);
            vertical = (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f);
            sprint = Keyboard.current.leftShiftKey.isPressed;
            jump = Keyboard.current.spaceKey.wasPressedThisFrame;
        }
        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue() * (mouseSensitivity * 0.04f);
            mouseX = delta.x;
            mouseY = delta.y;
        }
#else
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
        sprint = Input.GetKey(KeyCode.LeftShift);
        jump = Input.GetKeyDown(KeyCode.Space);
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
#endif
        transform.Rotate(0f, mouseX, 0f);
        pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        Vector3 move = (transform.right * horizontal + transform.forward * vertical).normalized;
        motor.Move(move * (sprint ? sprintSpeed : moveSpeed) * Time.deltaTime);
        if (motor.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (motor.isGrounded && jump) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y);
        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        motor.Move(Vector3.up * verticalVelocity * Time.deltaTime);
        if (InputEscapePressed())
        {
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = locked;
        }
    }

    private bool InputEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
