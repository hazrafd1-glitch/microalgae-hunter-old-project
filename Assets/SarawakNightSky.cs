using UnityEngine;

/// <summary>
/// Lightweight tropical night sky: a camera-following star field and occasional
/// short shooting stars. It uses one particle system and one line renderer.
/// </summary>
public class SarawakNightSky : MonoBehaviour
{
    [Min(40)] public int starCount = 360;
    [Min(80f)] public float starRadius = 850f;
    public SarawakEnvironmentDirector environment;

    private ParticleSystem stars;
    private ParticleSystem.Particle[] starBuffer;
    private ParticleSystemRenderer starRenderer;
    private LineRenderer meteorTrail;
    private Material starMaterial;
    private Material meteorMaterial;
    private float nextMeteorTime;
    private float meteorProgress = -1f;
    private Vector3 meteorStart;
    private Vector3 meteorDirection;

    private void Awake()
    {
        BuildStars();
        BuildMeteorTrail();
        nextMeteorTime = Time.time + Random.Range(10f, 20f);
    }

    private void LateUpdate()
    {
        Camera cameraToFollow = Camera.main;
        if (cameraToFollow != null)
            // Follow camera position only. Rotating the star sphere with the
            // player makes every star sweep across the sky and can draw stars
            // down over the tree line. World-space sky directions stay fixed.
            transform.position = cameraToFollow.transform.position;

        float night = environment != null ? environment.NightFactor : 1f;
        UpdateStarVisibility(night);
        UpdateMeteor(night);
    }

    private void BuildStars()
    {
        GameObject starObject = new GameObject("Tropical Night Stars");
        starObject.transform.SetParent(transform, false);
        stars = starObject.AddComponent<ParticleSystem>();
        var main = stars.main;
        main.loop = false;
        main.playOnAwake = false;
        main.maxParticles = starCount;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime = 100000f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
        main.startColor = new Color(0.78f, 0.86f, 1f, 0f);

        var emission = stars.emission;
        emission.enabled = false;
        var shape = stars.shape;
        shape.enabled = false;

        starRenderer = stars.GetComponent<ParticleSystemRenderer>();
        starRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        Shader particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (particleShader == null) particleShader = Shader.Find("Particles/Standard Unlit");
        if (particleShader == null) particleShader = Shader.Find("Unlit/Color");
        if (particleShader != null)
        {
            starMaterial = new Material(particleShader);
            starMaterial.name = "Sarawak Night Sky Stars";
            if (starMaterial.HasProperty("_BaseColor"))
                starMaterial.SetColor("_BaseColor", Color.white);
            if (starMaterial.HasProperty("_Color"))
                starMaterial.SetColor("_Color", Color.white);
            if (starMaterial.HasProperty("_EmissionColor"))
            {
                starMaterial.EnableKeyword("_EMISSION");
                starMaterial.SetColor("_EmissionColor", new Color(0.48f, 0.62f, 1f) * 1.4f);
            }
            starRenderer.sharedMaterial = starMaterial;
        }

        starBuffer = new ParticleSystem.Particle[starCount];
        for (int i = 0; i < starCount; i++)
        {
            Vector3 direction = Random.onUnitSphere;
            // Keep most stars above the horizon; a few lower stars create depth.
            if (direction.y < 0.10f) direction.y = Random.Range(0.10f, 0.42f);
            direction.Normalize();
            ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams
            {
                position = direction * starRadius,
                startLifetime = 100000f,
                startSize = Random.Range(0.35f, 0.75f),
                startColor = new Color(0.78f, 0.86f, 1f, 0f)
            };
            stars.Emit(emit, 1);
        }
        stars.Play();
    }

    private void BuildMeteorTrail()
    {
        GameObject meteorObject = new GameObject("Occasional Shooting Star");
        meteorObject.transform.SetParent(transform, false);
        meteorTrail = meteorObject.AddComponent<LineRenderer>();
        meteorTrail.positionCount = 3;
        meteorTrail.useWorldSpace = false;
        meteorTrail.startWidth = 0.75f;
        meteorTrail.endWidth = 0.04f;
        meteorTrail.numCapVertices = 2;
        meteorTrail.enabled = false;

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader != null)
        {
            meteorMaterial = new Material(shader);
            meteorMaterial.name = "Shooting Star Cool White";
            if (meteorMaterial.HasProperty("_BaseColor"))
                meteorMaterial.SetColor("_BaseColor", new Color(0.72f, 0.88f, 1f));
            if (meteorMaterial.HasProperty("_Color"))
                meteorMaterial.SetColor("_Color", new Color(0.72f, 0.88f, 1f));
            meteorTrail.sharedMaterial = meteorMaterial;
        }
        meteorTrail.startColor = new Color(0.75f, 0.9f, 1f, 0.95f);
        meteorTrail.endColor = new Color(0.4f, 0.65f, 1f, 0f);
    }

    private void UpdateStarVisibility(float night)
    {
        if (stars == null) return;
        int count = stars.GetParticles(starBuffer);
        float alpha = Mathf.Clamp01((night - 0.58f) / 0.38f);
        Color tint = new Color(0.78f, 0.86f, 1f, alpha);
        for (int i = 0; i < count; i++)
            starBuffer[i].startColor = tint;
        stars.SetParticles(starBuffer, count);
    }

    private void UpdateMeteor(float night)
    {
        if (meteorTrail == null) return;
        if (night < 0.55f)
        {
            meteorTrail.enabled = false;
            meteorProgress = -1f;
            return;
        }

        if (meteorProgress < 0f && Time.time >= nextMeteorTime)
        {
            meteorProgress = 0f;
            meteorStart = new Vector3(Random.Range(55f, 135f),
                Random.Range(65f, 115f), starRadius * 0.72f);
            meteorDirection = new Vector3(Random.Range(-1.8f, -1.1f),
                Random.Range(-0.85f, -0.45f), -0.12f).normalized;
            meteorTrail.enabled = true;
        }

        if (meteorProgress < 0f) return;
        meteorProgress += Time.deltaTime / 0.95f;
        Vector3 head = meteorStart + meteorDirection * (meteorProgress * 115f);
        Vector3 tail = head - meteorDirection * 13f;
        Vector3 middle = Vector3.Lerp(head, tail, 0.5f);
        meteorTrail.SetPosition(0, head);
        meteorTrail.SetPosition(1, middle);
        meteorTrail.SetPosition(2, tail);

        if (meteorProgress >= 1f)
        {
            meteorTrail.enabled = false;
            meteorProgress = -1f;
            nextMeteorTime = Time.time + Random.Range(16f, 34f);
        }
    }

    private void OnDestroy()
    {
        if (starMaterial != null) Destroy(starMaterial);
        if (meteorMaterial != null) Destroy(meteorMaterial);
    }
}
