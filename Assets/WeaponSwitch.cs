using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Selects a weapon from the child objects of this holder.
/// Add each weapon as a child of Weapon_Holder in the Inspector.
/// </summary>
public class WeaponSwitch : MonoBehaviour
{
    [Min(0)] public int selectedWeapon = 0;

    [Header("Fallback Scanner")]
    public bool createScannerIfHolderEmpty = true;
    private bool createdFallbackScanner;

    private void Start()
    {
        if (createScannerIfHolderEmpty && transform.childCount == 0 && gameObject.name == "Weapon_Holder")
            CreateFallbackScanner();

        SelectWeapon();
    }

    private void CreateFallbackScanner()
    {
        // Keeps the existing scene playable even though its weapon holder has no child prefabs.
        GameObject scanner = new GameObject("Microalgae_Scanner");
        scanner.transform.SetParent(transform, false);
        scanner.transform.localPosition = Vector3.zero;
        scanner.transform.localRotation = Quaternion.identity;

        Material dark = CreateMaterial(new Color(0.035f, 0.075f, 0.09f));
        Material teal = CreateMaterial(new Color(0.08f, 0.85f, 0.72f), true);
        Material glass = CreateMaterial(new Color(0.1f, 0.55f, 0.62f));

        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Body", new Vector3(0f, 0f, 0.22f), new Vector3(0.16f, 0.13f, 0.42f), dark);
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Top", new Vector3(0f, 0.09f, 0.24f), new Vector3(0.09f, 0.055f, 0.2f), teal);
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Grip", new Vector3(0f, -0.13f, 0.12f), new Vector3(0.11f, 0.2f, 0.14f), dark);
        CreatePart(scanner.transform, PrimitiveType.Cylinder, "Scanner_Emitter", new Vector3(0f, 0.015f, 0.46f), new Vector3(0.07f, 0.035f, 0.08f), glass, new Vector3(90f, 0f, 0f));
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Side_Light", new Vector3(0.086f, 0.015f, 0.23f), new Vector3(0.012f, 0.035f, 0.18f), teal);

        if (GetComponent<GunShoot>() == null)
            gameObject.AddComponent<GunShoot>();

        createdFallbackScanner = true;
    }

    private Material CreateMaterial(Color color, bool emission = false)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        if (emission && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.8f);
        }
        return material;
    }

    private void CreatePart(Transform parent, PrimitiveType type, string partName, Vector3 position, Vector3 scale, Material material, Vector3 rotation = default)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localEulerAngles = rotation;
        part.transform.localScale = scale;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.material = material;
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f || !createdFallbackScanner) return;
        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;
        GUI.color = new Color(0.35f, 1f, 0.9f, 0.95f);
        GUI.DrawTexture(new Rect(cx - 1f, cy - 9f, 2f, 18f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 9f, cy - 1f, 18f, 2f), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || transform.childCount == 0)
            return;

        int next = selectedWeapon;

        if (KeyPressed(1)) next = 0;
        if (KeyPressed(2) && transform.childCount >= 2) next = 1;
        if (KeyPressed(3) && transform.childCount >= 3) next = 2;

        if (NextWeaponPressed())
            next = (selectedWeapon + 1) % transform.childCount;

        if (next != selectedWeapon)
        {
            selectedWeapon = Mathf.Clamp(next, 0, transform.childCount - 1);
            SelectWeapon();
        }
    }

    private bool KeyPressed(int number)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        if (number == 1) return Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame;
        if (number == 2) return Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame;
        if (number == 3) return Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame;
        return false;
#else
        return Input.GetKeyDown(number == 1 ? KeyCode.Alpha1 : number == 2 ? KeyCode.Alpha2 : KeyCode.Alpha3);
#endif
    }

    private bool NextWeaponPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Q);
#endif
    }

    private void SelectWeapon()
    {
        int count = transform.childCount;
        if (count == 0)
        {
            selectedWeapon = 0;
            return;
        }

        selectedWeapon = Mathf.Clamp(selectedWeapon, 0, count - 1);
        for (int i = 0; i < count; i++)
            transform.GetChild(i).gameObject.SetActive(i == selectedWeapon);
    }
}
