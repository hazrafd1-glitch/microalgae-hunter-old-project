using UnityEngine;
using System.Collections.Generic;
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

    public static string ActiveToolName { get; private set; } = "Water_Sampling_Bottle";

    private GUIStyle kitStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;
    private readonly List<Material> runtimeMaterials = new List<Material>(4);

    private void Start()
    {
        if (createScannerIfHolderEmpty && transform.childCount == 0 && gameObject.name == "Weapon_Holder")
            CreateFieldResearchKit();

        // Keep first-person research props comfortably inside the lower-right view.
        // The generated fallback models are intentionally lightweight and need a smaller presentation scale.
        if (transform.localScale == Vector3.one)
            transform.localScale = Vector3.one * 0.68f;

        // Authored equipment holders need the scanner behaviour too; do not rely
        // on the fallback-kit creation path to attach the pulse component.
        if (GetComponent<GunShoot>() == null)
            gameObject.AddComponent<GunShoot>();

        SelectWeapon();
    }

    private void CreateFieldResearchKit()
    {
        // Lightweight first-person research props; the field kit replaces a weapon outdoors.
        Material dark = CreateMaterial(new Color(0.035f, 0.075f, 0.09f));
        Material teal = CreateMaterial(new Color(0.08f, 0.85f, 0.72f), true);
        Material glass = CreateMaterial(new Color(0.22f, 0.72f, 0.78f));
        Material metal = CreateMaterial(new Color(0.48f, 0.58f, 0.58f));

        GameObject bottle = NewTool("Water_Sampling_Bottle");
        CreatePart(bottle.transform, PrimitiveType.Cylinder, "Bottle_Glass", new Vector3(0f, 0f, 0.22f), new Vector3(0.09f, 0.16f, 0.09f), glass);
        CreatePart(bottle.transform, PrimitiveType.Cylinder, "Bottle_Cap", new Vector3(0f, 0.17f, 0.22f), new Vector3(0.045f, 0.035f, 0.045f), teal);
        CreatePart(bottle.transform, PrimitiveType.Cube, "Bottle_Label", new Vector3(0f, 0f, 0.31f), new Vector3(0.085f, 0.07f, 0.012f), dark);

        GameObject net = NewTool("Plankton_Net");
        CreatePart(net.transform, PrimitiveType.Cylinder, "Net_Handle", new Vector3(0f, -0.02f, 0.16f), new Vector3(0.025f, 0.25f, 0.025f), metal, new Vector3(90f, 0f, 0f));
        CreatePart(net.transform, PrimitiveType.Cylinder, "Net_Rim", new Vector3(0f, 0.14f, 0.42f), new Vector3(0.19f, 0.018f, 0.19f), teal);
        CreatePart(net.transform, PrimitiveType.Sphere, "Net_Mesh", new Vector3(0f, 0.12f, 0.42f), new Vector3(0.15f, 0.13f, 0.15f), glass);

        GameObject scanner = NewTool("Microalgae_Scanner");
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Body", new Vector3(0f, 0f, 0.22f), new Vector3(0.16f, 0.13f, 0.42f), dark);
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Top", new Vector3(0f, 0.09f, 0.24f), new Vector3(0.09f, 0.055f, 0.2f), teal);
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Grip", new Vector3(0f, -0.13f, 0.12f), new Vector3(0.11f, 0.2f, 0.14f), dark);
        CreatePart(scanner.transform, PrimitiveType.Cylinder, "Scanner_Emitter", new Vector3(0f, 0.015f, 0.46f), new Vector3(0.07f, 0.035f, 0.08f), glass, new Vector3(90f, 0f, 0f));
        CreatePart(scanner.transform, PrimitiveType.Cube, "Scanner_Side_Light", new Vector3(0.086f, 0.015f, 0.23f), new Vector3(0.012f, 0.035f, 0.18f), teal);

        // Portable meter for illustrative field readings; it does not collect samples.
        GameObject meter = NewTool("Water_Quality_Meter");
        CreatePart(meter.transform, PrimitiveType.Cube, "Meter_Body", new Vector3(0f, 0f, 0.22f), new Vector3(0.17f, 0.24f, 0.32f), dark);
        CreatePart(meter.transform, PrimitiveType.Cube, "Meter_Display", new Vector3(0f, 0.075f, 0.39f), new Vector3(0.125f, 0.075f, 0.018f), teal);
        CreatePart(meter.transform, PrimitiveType.Cube, "Meter_Button_Left", new Vector3(-0.045f, -0.075f, 0.39f), new Vector3(0.035f, 0.025f, 0.018f), metal);
        CreatePart(meter.transform, PrimitiveType.Cube, "Meter_Button_Right", new Vector3(0.045f, -0.075f, 0.39f), new Vector3(0.035f, 0.025f, 0.018f), metal);
        CreatePart(meter.transform, PrimitiveType.Cylinder, "Meter_Probe", new Vector3(0f, -0.18f, 0.08f), new Vector3(0.018f, 0.11f, 0.018f), metal, new Vector3(90f, 0f, 0f));

    }

    private GameObject NewTool(string toolName)
    {
        GameObject tool = new GameObject(toolName);
        tool.transform.SetParent(transform, false);
        tool.transform.localPosition = Vector3.zero;
        tool.transform.localRotation = Quaternion.identity;
        return tool;
    }

    private Material CreateMaterial(Color color, bool emission = false)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null)
        {
            Debug.LogError("Microalgae Hunter: No supported shader found for the generated field kit material.", this);
            return null;
        }

        Material material = new Material(shader);
        material.color = color;
        runtimeMaterials.Add(material);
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
        if (renderer != null && material != null) renderer.material = material;
    }

    private void OnDestroy()
    {
        for (int i = 0; i < runtimeMaterials.Count; i++)
        {
            Material material = runtimeMaterials[i];
            if (material == null) continue;
            if (Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
        runtimeMaterials.Clear();
    }

    private void EnsureKitStyle()
    {
        if (kitStyle != null && cachedGuiSkin == GUI.skin &&
            cachedGuiWidth == Screen.width && cachedGuiHeight == Screen.height) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;
        kitStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 105, 11, 15),
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
        kitStyle.normal.textColor = new Color(0.82f, 1f, 0.94f);
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f || transform.childCount == 0) return;

        // Keep the HUD safe if equipment children are changed during Play Mode.
        selectedWeapon = Mathf.Clamp(selectedWeapon, 0, transform.childCount - 1);

        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;
        GUI.color = new Color(0.35f, 1f, 0.9f, 0.95f);
        GUI.DrawTexture(new Rect(cx - 1f, cy - 9f, 2f, 18f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 9f, cy - 1f, 18f, 2f), Texture2D.whiteTexture);
        GUI.color = Color.white;

        EnsureKitStyle();
        string toolName = transform.GetChild(selectedWeapon).name;
        string active = FormatToolName(toolName);
        string controls = transform.childCount >= 4
            ? "1 / 2 / 3 / 4 SWITCH  •  Q CYCLE"
            : "NUMBER KEYS / Q TO SWITCH";
        GUI.Box(new Rect(Screen.width * 0.5f - 210f, Screen.height - 58f, 420f, 34f),
            active + "     |     " + controls, kitStyle);
    }

    private string FormatToolName(string toolName)
    {
        switch (toolName)
        {
            case "Water_Sampling_Bottle": return "WATER SAMPLING BOTTLE";
            case "Plankton_Net": return "PLANKTON NET";
            case "Microalgae_Scanner": return "BIO-SCANNER";
            case "Water_Quality_Meter": return "WATER-QUALITY METER";
            default: return toolName.Replace("_", " ").ToUpper();
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || transform.childCount == 0)
            return;

        int next = selectedWeapon;

        if (KeyPressed(1)) next = 0;
        if (KeyPressed(2) && transform.childCount >= 2) next = 1;
        if (KeyPressed(3) && transform.childCount >= 3) next = 2;
        if (KeyPressed(4) && transform.childCount >= 4) next = 3;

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
        if (number == 4) return Keyboard.current.digit4Key.wasPressedThisFrame || Keyboard.current.numpad4Key.wasPressedThisFrame;
        return false;
#else
        return Input.GetKeyDown(number == 1 ? KeyCode.Alpha1 : number == 2 ? KeyCode.Alpha2 : number == 3 ? KeyCode.Alpha3 : KeyCode.Alpha4);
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

        ActiveToolName = transform.GetChild(selectedWeapon).name;
    }
}
