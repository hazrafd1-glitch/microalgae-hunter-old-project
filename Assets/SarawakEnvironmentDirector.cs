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
    public float CurrentHour { get { return hour; } }
    public float NightFactor { get { return 1f - Mathf.Clamp01(Mathf.Sin((hour - 6f) / 12f * Mathf.PI)); } }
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
    private GUISkin cachedGuiSkin;
    private int cachedScreenWidth = -1;
    private int cachedScreenHeight = -1;
    private Color originalSunColor;
    private Quaternion originalSunRotation;
    private Color originalAmbientSky;
    private Color originalAmbientEquator;
    private Color originalAmbientGround;
    private float originalAmbientIntensity;
    private float originalReflectionIntensity;
    private Material originalSkybox;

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
        originalAmbientSky = RenderSettings.ambientSkyColor;
        originalAmbientEquator = RenderSettings.ambientEquatorColor;
        originalAmbientGround = RenderSettings.ambientGroundColor;
        originalAmbientIntensity = RenderSettings.ambientIntensity;
        originalReflectionIntensity = RenderSettings.reflectionIntensity;
        originalSkybox = RenderSettings.skybox;
        originalSunIntensity = sun.intensity;
        originalSunColor = sun.color;
        originalSunRotation = transform.rotation;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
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
        float intensity = Mathf.Lerp(0.12f, 1.2f, Mathf.Pow(daylight, 0.65f));
        sun.intensity = intensity;
        sun.color = Color.Lerp(new Color(0.48f, 0.59f, 0.82f), new Color(1f, 0.91f, 0.76f), daylight);
        // Keep the forest readable at night: moonlight and restrained ambient fill
        // prevent near-black gameplay while preserving a clearly nocturnal mood.
        float ambientDaylight = Mathf.Lerp(0.34f, 1f, daylight);
        RenderSettings.ambientSkyColor = Color.Lerp(
            new Color(0.12f, 0.15f, 0.25f),
            new Color(0.52f, 0.63f, 0.61f), ambientDaylight);
        RenderSettings.ambientEquatorColor = Color.Lerp(
            new Color(0.085f, 0.11f, 0.16f),
            new Color(0.38f, 0.46f, 0.37f), ambientDaylight);
        RenderSettings.ambientGroundColor = Color.Lerp(
            new Color(0.045f, 0.06f, 0.075f),
            new Color(0.20f, 0.23f, 0.16f), ambientDaylight);
        Color clearFog = Color.Lerp(new Color(0.045f, 0.065f, 0.12f), new Color(0.63f, 0.72f, 0.64f), daylight);
        Color mistFog = Color.Lerp(new Color(0.10f, 0.13f, 0.19f), new Color(0.70f, 0.77f, 0.72f), daylight);
        RenderSettings.fogColor = mist ? mistFog : clearFog;
        RenderSettings.fogDensity = mist
            ? Mathf.Lerp(mistFogDensity * 0.72f, mistFogDensity, daylight)
            : Mathf.Lerp(clearFogDensity * 0.72f, clearFogDensity, daylight);
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f) return;
        int displayHour = Mathf.FloorToInt(hour);
        int displayMinute = Mathf.FloorToInt((hour - displayHour) * 60f);
        string clock = displayHour.ToString("00") + ":" + displayMinute.ToString("00");
        string phase = hour >= 6f && hour < 18f ? "DAY" : "NIGHT";
        string weather = mist ? "TROPICAL MIST" : "CLEAR";
        EnsureGuiStyles();
        GUI.Box(new Rect(16f, 18f, 166f, 48f), "SARAWAK  " + clock + "\n" + phase + "  |  " + weather, clockStyle);
        GUI.Label(new Rect(20f, 68f, 190f, 18f), "T  Change weather ambience", hintStyle);
    }

    private void EnsureGuiStyles()
    {
        if (clockStyle != null && hintStyle != null &&
            cachedGuiSkin == GUI.skin &&
            cachedScreenWidth == Screen.width &&
            cachedScreenHeight == Screen.height)
            return;

        cachedGuiSkin = GUI.skin;
        cachedScreenWidth = Screen.width;
        cachedScreenHeight = Screen.height;

        clockStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = Mathf.Clamp(Screen.width / 120, 11, 14),
            padding = new RectOffset(10, 10, 5, 5)
        };
        clockStyle.normal.textColor = Color.white;

        hintStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Screen.width / 160, 9, 11)
        };
        hintStyle.normal.textColor = new Color(0.9f, 0.95f, 0.9f);
    }

    private void OnDestroy()
    {
        RenderSettings.fogColor = originalFogColor;
        RenderSettings.ambientLight = originalAmbient;
        RenderSettings.ambientSkyColor = originalAmbientSky;
        RenderSettings.ambientEquatorColor = originalAmbientEquator;
        RenderSettings.ambientGroundColor = originalAmbientGround;
        RenderSettings.ambientIntensity = originalAmbientIntensity;
        RenderSettings.reflectionIntensity = originalReflectionIntensity;
        RenderSettings.skybox = originalSkybox;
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
