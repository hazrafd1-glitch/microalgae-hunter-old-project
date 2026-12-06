using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight research skiff constrained to the generated river corridor.
/// G boards/disembarks at the jetty; WASD steers and drives; mouse orbits the camera.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class SarawakResearchBoatController : MonoBehaviour
{
    [Header("Boat handling")]
    [Min(1f)] public float forwardSpeed = 7.5f;
    [Min(1f)] public float reverseSpeed = 3f;
    [Min(1f)] public float turnSpeed = 55f;
    [Min(1f)] public float boardingDistance = 5.5f;
    [Min(1f)] public float disembarkDockDistance = 12f;
    [Min(0f)] public float waterSurfaceOffset = 0.16f;
    [Min(1f)] public float riverHalfWidth = 17f;
    [Range(0.02f, 1f)] public float cameraSensitivity = 0.12f;

    [Header("Scene links")]
    public Transform cameraAnchor;
    public Transform exitPoint;
    public Transform dockPoint;
    public Vector3[] riverWaypoints;

    private Rigidbody body;
    private Terrain terrain;
    private GameObject player;
    private SarawakFirstPersonController firstPerson;
    private CharacterController characterController;
    private Transform playerCamera;
    private bool occupied;
    private float throttle;
    private float steering;
    private float cameraYaw;
    private float cameraPitch = 12f;
    private bool showBoardPrompt;
    private bool showDisembarkHint;
    private float nextTerrainRetryTime;
    private float nextPlayerRetryTime;

    public bool IsOccupied { get { return occupied; } }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        CacheTerrainIfNeeded();
        if (riverWaypoints == null || riverWaypoints.Length < 2)
            riverWaypoints = new Vector3[] {
                new Vector3(-278f, 0f, -238f), new Vector3(-245f, 0f, -178f),
                new Vector3(-198f, 0f, -126f), new Vector3(-145f, 0f, -112f),
                new Vector3(-98f, 0f, -145f), new Vector3(-52f, 0f, -198f),
                new Vector3(8f, 0f, -205f), new Vector3(62f, 0f, -165f),
                new Vector3(112f, 0f, -104f), new Vector3(126f, 0f, -38f),
                new Vector3(98f, 0f, 22f), new Vector3(45f, 0f, 74f),
                new Vector3(28f, 0f, 132f), new Vector3(72f, 0f, 184f),
                new Vector3(148f, 0f, 218f), new Vector3(232f, 0f, 252f),
                new Vector3(292f, 0f, 278f)
            };
    }

    private void CachePlayerIfNeeded()
    {
        if (player != null || Time.time < nextPlayerRetryTime) return;
        nextPlayerRetryTime = Time.time + 2f;
        player = GameObject.Find("Sarawak Field Player");
    }

    private void CacheTerrainIfNeeded()
    {
        if (terrain != null || Time.time < nextTerrainRetryTime) return;
        nextTerrainRetryTime = Time.time + 2f;
        terrain = Object.FindAnyObjectByType<Terrain>();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        CachePlayerIfNeeded();
        if (terrain == null) CacheTerrainIfNeeded();

        if (!occupied)
        {
            throttle = steering = 0f;
            float boardingDistanceSqr = boardingDistance * boardingDistance;
            showBoardPrompt = player != null &&
                (player.transform.position - transform.position).sqrMagnitude <= boardingDistanceSqr;
            if (showBoardPrompt && InteractPressed())
                EnterBoat();
            return;
        }
        showBoardPrompt = false;

        float disembarkDistanceSqr = disembarkDockDistance * disembarkDockDistance;
        showDisembarkHint = dockPoint != null &&
            (transform.position - dockPoint.position).sqrMagnitude <= disembarkDistanceSqr;
        ReadDrivingInput();
        UpdateBoatCamera();
        if (InteractPressed() && showDisembarkHint)
            ExitBoat();
    }

    private void FixedUpdate()
    {
        if (!occupied) return;

        float speed = throttle >= 0f ? forwardSpeed : reverseSpeed;
        float yaw = steering * turnSpeed * Mathf.Clamp01(Mathf.Abs(throttle)) * Time.fixedDeltaTime;
        Quaternion rotation = body.rotation * Quaternion.Euler(0f, yaw, 0f);

        Vector3 candidate = body.position + rotation * Vector3.forward * (throttle * speed * Time.fixedDeltaTime);
        Vector3 constrained = ConstrainToRiver(candidate);
        float waterY = terrain != null
            ? terrain.SampleHeight(constrained) + terrain.transform.position.y + waterSurfaceOffset
            : body.position.y;
        Vector3 target = new Vector3(constrained.x, waterY, constrained.z);

        body.MoveRotation(rotation);
        body.MovePosition(target);
    }

    private Vector3 ConstrainToRiver(Vector3 candidate)
    {
        float bestDistance = float.MaxValue;
        Vector3 bestPoint = candidate;
        float bestHalfWidth = riverHalfWidth;

        for (int i = 0; i < riverWaypoints.Length - 1; i++)
        {
            Vector3 a = riverWaypoints[i];
            Vector3 b = riverWaypoints[i + 1];
            a.y = b.y = 0f;
            Vector3 segment = b - a;
            float lengthSquared = segment.sqrMagnitude;
            if (lengthSquared < 0.001f) continue;

            float t = Mathf.Clamp01(Vector3.Dot(new Vector3(candidate.x, 0f, candidate.z) - a, segment) / lengthSquared);
            Vector3 point = a + segment * t;
            float distance = (new Vector3(candidate.x, 0f, candidate.z) - point).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestPoint = point;
                float progress = (i + t) / (riverWaypoints.Length - 1f);
                bestHalfWidth = Mathf.Lerp(7.5f, riverHalfWidth, Mathf.SmoothStep(0f, 1f, progress));
            }
        }

        Vector3 offset = new Vector3(candidate.x - bestPoint.x, 0f, candidate.z - bestPoint.z);
        float maxOffset = Mathf.Max(2f, bestHalfWidth - 2.2f);
        float maxOffsetSqr = maxOffset * maxOffset;
        if (offset.sqrMagnitude > maxOffsetSqr)
            offset = offset.normalized * maxOffset;

        return new Vector3(bestPoint.x + offset.x, candidate.y, bestPoint.z + offset.z);
    }

    private void EnterBoat()
    {
        if (player == null) return;
        firstPerson = player.GetComponent<SarawakFirstPersonController>();
        characterController = player.GetComponent<CharacterController>();
        if (firstPerson == null || firstPerson.playerCamera == null) return;

        playerCamera = firstPerson.playerCamera;
        if (characterController != null) characterController.enabled = false;
        playerCamera.SetParent(cameraAnchor != null ? cameraAnchor : transform, false);
        playerCamera.localPosition = new Vector3(0f, 2.4f, -6.2f);
        playerCamera.localRotation = Quaternion.identity;
        occupied = true;
        showBoardPrompt = false;
        showDisembarkHint = false;
        cameraYaw = 0f;
        cameraPitch = 12f;
        if (cameraAnchor != null) cameraAnchor.localRotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ExitBoat()
    {
        if (player == null || playerCamera == null) return;
        Vector3 destination = exitPoint != null ? exitPoint.position :
            (dockPoint != null ? dockPoint.position : transform.position + transform.right * 2f);
        playerCamera.SetParent(player.transform, false);
        playerCamera.localPosition = new Vector3(0f, 1.6f, 0f);
        playerCamera.localRotation = Quaternion.identity;
        if (cameraAnchor != null) cameraAnchor.localRotation = Quaternion.identity;
        player.transform.SetPositionAndRotation(destination,
            Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
        if (characterController != null) characterController.enabled = true;
        if (firstPerson != null) firstPerson.enabled = true;
        occupied = false;
        throttle = steering = 0f;
    }

    private void UpdateBoatCamera()
    {
        if (cameraAnchor == null) return;
        Vector2 look = ReadLookInput();
        cameraYaw += look.x * cameraSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch - look.y * cameraSensitivity, 2f, 32f);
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
        if (keyboard == null) { throttle = steering = 0f; return; }
        throttle = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
        steering = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
#else
        throttle = Input.GetAxisRaw("Vertical");
        steering = Input.GetAxisRaw("Horizontal");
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
            string exitHint = showDisembarkHint ? "G Disembark" : "Return to jetty to disembark";
            GUI.Box(new Rect(Screen.width * 0.5f - 180f, Screen.height - 82f, 360f, 56f),
                "RESEARCH SKIFF  |  W/S Move  •  A/D Steer\nMouse Look  •  " + exitHint);
            return;
        }

        if (Time.timeScale > 0f && showBoardPrompt)
            GUI.Box(new Rect(Screen.width * 0.5f - 170f, Screen.height - 78f, 340f, 52f),
                "RIVER RESEARCH SKIFF  |  Press G to board\nReturn to the jetty before disembarking");
    }
}
