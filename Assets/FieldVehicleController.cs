using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight arcade field 4x4 for open-world exploration.
/// G enters/exits; WASD drives, Space brakes. Uses a Rigidbody and a follow camera.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class FieldVehicleController : MonoBehaviour
{
    [Header("Driving")]
    [Min(1f)] public float acceleration = 18f;
    [Min(1f)] public float reverseAcceleration = 9f;
    [Min(2f)] public float maxSpeed = 19f;
    [Min(1f)] public float steeringSpeed = 68f;
    [Min(0f)] public float brakeStrength = 5f;
    [Min(1f)] public float interactionDistance = 4.5f;
    [Range(0.02f, 1f)] public float cameraSensitivity = 0.12f;
    [Range(-5f, 35f)] public float startingCameraPitch = 10f;

    [Header("Seat and Camera")]
    public Transform driverSeat;
    public Transform exitPoint;
    public Transform cameraAnchor;

    private GameObject player;
    private SarawakFirstPersonController firstPerson;
    private CharacterController characterController;
    private Transform playerCamera;
    private Rigidbody body;
    private bool occupied;
    public bool IsOccupied { get { return occupied; } }
    private float throttle;
    private float steering;
    private bool braking;
    private float cameraYaw;
    private float cameraPitch;
    private bool showEntryPrompt;
    private float nextPlayerRetryTime;

    private void CachePlayerIfNeeded()
    {
        if (player != null || Time.time < nextPlayerRetryTime) return;
        nextPlayerRetryTime = Time.time + 2f;
        player = GameObject.Find("Sarawak Field Player");
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = 0.35f;
        body.angularDrag = 2.5f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.centerOfMass = new Vector3(0f, -0.35f, 0f);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (!occupied)
        {
            CachePlayerIfNeeded();
            float interactionDistanceSqr = interactionDistance * interactionDistance;
            showEntryPrompt = player != null &&
                (player.transform.position - transform.position).sqrMagnitude <= interactionDistanceSqr;
            if (showEntryPrompt && InteractPressed()) EnterVehicle();
            return;
        }
        showEntryPrompt = false;

        ReadDrivingInput();
        UpdateDrivingCamera();
        if (InteractPressed()) ExitVehicle();
    }

    private void FixedUpdate()
    {
        if (!occupied) return;

        if (Mathf.Abs(throttle) > 0.01f)
        {
            float force = throttle >= 0f ? acceleration : reverseAcceleration;
            body.AddForce(transform.forward * throttle * force, ForceMode.Acceleration);
        }

        Vector3 horizontalVelocity = body.velocity;
        horizontalVelocity.y = 0f;
        float speed = horizontalVelocity.magnitude;
        float direction = Vector3.Dot(horizontalVelocity, transform.forward) >= 0f ? 1f : -1f;
        float steeringFactor = Mathf.Clamp01(speed / 2.5f);
        if (Mathf.Abs(throttle) > 0.05f && steeringFactor > 0.01f)
        {
            float yaw = steering * steeringSpeed * steeringFactor * direction * Time.fixedDeltaTime;
            body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));
        }

        if (speed > maxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxSpeed;
            body.velocity = new Vector3(horizontalVelocity.x, body.velocity.y, horizontalVelocity.z);
        }

        if (braking)
        {
            Vector3 velocity = body.velocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            horizontal = Vector3.MoveTowards(horizontal, Vector3.zero, brakeStrength * Time.fixedDeltaTime);
            body.velocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }
    }

    private void EnterVehicle()
    {
        if (player == null) return;
        firstPerson = player.GetComponent<SarawakFirstPersonController>();
        characterController = player.GetComponent<CharacterController>();
        if (firstPerson == null || firstPerson.playerCamera == null) return;

        playerCamera = firstPerson.playerCamera;
        if (characterController != null) characterController.enabled = false;
        playerCamera.SetParent(cameraAnchor != null ? cameraAnchor : transform, false);
        playerCamera.localPosition = Vector3.zero;
        playerCamera.localRotation = Quaternion.identity;
        occupied = true;
        showEntryPrompt = false;
        cameraYaw = 0f;
        cameraPitch = startingCameraPitch;
        if (cameraAnchor != null) cameraAnchor.localRotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        playerCamera.localPosition = new Vector3(0f, 0f, -5.1f);
        throttle = steering = 0f;
        braking = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ExitVehicle()
    {
        if (player == null || playerCamera == null) return;
        Vector3 destination = exitPoint != null ? exitPoint.position : transform.position + transform.right * 2f;
        playerCamera.SetParent(player.transform, false);
        playerCamera.localPosition = new Vector3(0f, 1.6f, 0f);
        playerCamera.localRotation = Quaternion.identity;
        if (cameraAnchor != null) cameraAnchor.localRotation = Quaternion.identity;
        player.transform.SetPositionAndRotation(destination, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
        if (characterController != null) characterController.enabled = true;
        if (firstPerson != null) firstPerson.enabled = true;
        occupied = false;
        throttle = steering = 0f;
        braking = false;
    }

    private void UpdateDrivingCamera()
    {
        if (cameraAnchor == null) return;
        Vector2 look = ReadLookInput();
        cameraYaw += look.x * cameraSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch - look.y * cameraSensitivity, -5f, 35f);
        cameraAnchor.localRotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
    }

    private Vector2 ReadLookInput()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
#else
        return new Vector2(Input.GetAxis("Mouse X") * 10f, Input.GetAxis("Mouse Y") * 10f);
#endif
    }

    private void ReadDrivingInput()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) { throttle = steering = 0f; braking = false; return; }
        throttle = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
        steering = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
        braking = keyboard.spaceKey.isPressed;
#else
        throttle = Input.GetAxisRaw("Vertical");
        steering = Input.GetAxisRaw("Horizontal");
        braking = Input.GetKey(KeyCode.Space);
#endif
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.G);
#endif
    }

    private void OnGUI()
    {
        if (occupied)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 145f, Screen.height - 78f, 290f, 52f),
                "FIELD 4x4  |  W/S Drive  •  A/D Steer\nMouse Look  •  SPACE Brake  •  G Exit");
            return;
        }

        if (Time.timeScale > 0f && showEntryPrompt)
            GUI.Box(new Rect(Screen.width * 0.5f - 150f, Screen.height - 78f, 300f, 52f),
                "FIELD 4x4  |  Press G to enter\nResearch transport vehicle");
    }
}
