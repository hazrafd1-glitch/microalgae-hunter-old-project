using UnityEngine;

/// <summary>
/// A restrained camera-mounted field lamp that activates after dusk so
/// nighttime exploration stays readable without washing out the atmosphere.
/// </summary>
[RequireComponent(typeof(Camera))]
public class SarawakFieldHeadlamp : MonoBehaviour
{
    [Min(1f)] public float range = 26f;
    [Range(20f, 85f)] public float beamAngle = 52f;
    [Min(0.1f)] public float intensity = 2.3f;

    private Light lamp;
    private SarawakEnvironmentDirector environment;
    private float nextEnvironmentLookup;

    private void Awake()
    {
        lamp = GetComponent<Light>();
        if (lamp == null) lamp = gameObject.AddComponent<Light>();
        lamp.type = LightType.Spot;
        lamp.color = new Color(0.78f, 0.86f, 1f);
        lamp.intensity = intensity;
        lamp.range = range;
        lamp.spotAngle = beamAngle;
        lamp.shadows = LightShadows.None;
        lamp.enabled = false;
    }

    private void LateUpdate()
    {
        if (environment == null && Time.unscaledTime >= nextEnvironmentLookup)
        {
            environment = FindFirstObjectByType<SarawakEnvironmentDirector>();
            nextEnvironmentLookup = Time.unscaledTime + 2f;
        }

        if (lamp == null) return;
        bool night = environment != null && environment.NightFactor > 0.18f;
        lamp.enabled = night;
    }
}
