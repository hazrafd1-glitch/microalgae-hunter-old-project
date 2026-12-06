using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight Sarawak tropical day/night and weather ambience controller.
/// Uses one directional light and RenderSettings; no heavy skybox or post-processing dependency.
/// </summary>
[RequireComponent(typeof(Light))]
public class SarawakEnvironmentDirector : MonoBehaviour
{
    [Header("World Clock")]
    [Range(0f, 24f)] public float startingHour = 8.5f;
    [Min(60f)] public float fullDayDurationSeconds = 1200f;
    public bool timeFlows = true;

    [Header("Tropical Weather")]
    public bool startWithMist;
    [Min(0.0001f)] public float clearFogDensity = 0.0018f;
    [Min(0.0001f)] public float mistFogDensity = 0.0065f;

    private Light sun;
    private float hour;
    private bool mist;
    private Color originalFogColor;
    private Color originalAmbient;
    private bool originalFogEnabled;
    private float originalFogDensity;
    private FogMode originalFogMode;
    private UnityEngine.Rendering.AmbientMode originalAmbientMode;
    private float originalSunIntensity;
    private GUIStyle clockStyle;
    private GUIStyle hintStyle;
    private Color originalSunColor;
    private Quaternion originalSunRotation;

    private void Awake()
    {
        sun = GetComponent<Light>();
        hour = Mathf.Repeat(startingHour, 24f);
        mist = startWithMist;
        originalFogColor = RenderSettings.fogColor;
        originalAmbient = RenderSettings.ambientLight;
        originalFogEnabled = RenderSettings.fog;
        originalFogDensity = RenderSettings.fogDensity;
        originalFogMode = RenderSettings.fogMode;
        originalAmbientMode = RenderSettings.ambientMode;
        originalSunIntensity = sun.intensity;
        originalSunColor = sun.color;
        originalSunRotation = transform.rotation;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        ApplyEnvironment();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (timeFlows)
        {
            float safeDayDuration = Mathf.Max(60f, fullDayDurationSeconds);
            hour = Mathf.Repeat(hour + Time.deltaTime * 24f / safeDayDuration, 24f);
        }
        if (WeatherPressed())
        {
            mist = !mist;
            ApplyEnvironment();
        }
        UpdateSunAndAtmosphere();
    }

    private bool WeatherPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.T);
#endif
    }

    private void ApplyEnvironment()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = mist ? mistFogDensity : clearFogDensity;
    }

    private void UpdateSunAndAtmosphere()
    {
        float sunAngle = hour * 15f - 90f;
        transform.rotation = Quaternion.Euler(sunAngle, -32f, 0f);

        float daylight = Mathf.Clamp01(Mathf.Sin((hour - 6f) / 12f * Mathf.PI));
        float intensity = Mathf.Lerp(0.035f, 1.2f, Mathf.Pow(daylight, 0.65f));
        sun.intensity = intensity;
        sun.color = Color.Lerp(new Color(0.30f, 0.38f, 0.58f), new Color(1f, 0.91f, 0.76f), daylight);
        RenderSettings.ambientLight = Color.Lerp(
            new Color(0.075f, 0.09f, 0.15f),
            new Color(0.42f, 0.48f, 0.39f), Mathf.Lerp(0.15f, 1f, daylight));
        Color clearFog = Color.Lerp(new Color(0.045f, 0.065f, 0.12f), new Color(0.63f, 0.72f, 0.64f), daylight);
        Color mistFog = Color.Lerp(new Color(0.10f, 0.13f, 0.19f), new Color(0.70f, 0.77f, 0.72f), daylight);
        RenderSettings.fogColor = mist ? mistFog : clearFog;
        RenderSettings.fogDensity = mist ? Mathf.Lerp(mistFogDensity * 1.15f, mistFogDensity, daylight) : clearFogDensity;
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f) return;
        int displayHour = Mathf.FloorToInt(hour);
        int displayMinute = Mathf.FloorToInt((hour - displayHour) * 60f);
        string clock = displayHour.ToString("00") + ":" + displayMinute.ToString("00");
        string phase = hour >= 6f && hour < 18f ? "DAY" : "NIGHT";
        string weather = mist ? "TROPICAL MIST" : "CLEAR";
        // Cache IMGUI styles because OnGUI can execute multiple times per frame.
        if (clockStyle == null)
        {
            clockStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 12,
                padding = new RectOffset(10, 10, 5, 5)
            };
            clockStyle.normal.textColor = Color.white;
        }
        if (hintStyle == null)
        {
            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 10 };
            hintStyle.normal.textColor = new Color(0.9f, 0.95f, 0.9f);
        }
        GUI.Box(new Rect(16f, 18f, 166f, 48f), "SARAWAK  " + clock + "\\n" + phase + "  |  " + weather, clockStyle);
        GUI.Label(new Rect(20f, 68f, 190f, 18f), "T  Change weather ambience", hintStyle);
    }

    private void OnDestroy()
    {
        RenderSettings.fogColor = originalFogColor;
        RenderSettings.ambientLight = originalAmbient;
        RenderSettings.fog = originalFogEnabled;
        RenderSettings.fogDensity = originalFogDensity;
        RenderSettings.fogMode = originalFogMode;
        RenderSettings.ambientMode = originalAmbientMode;
        if (sun != null)
        {
            sun.intensity = originalSunIntensity;
            sun.color = originalSunColor;
            transform.rotation = originalSunRotation;
        }
    }
}
