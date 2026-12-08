using UnityEngine;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GunShoot : MonoBehaviour
{
    [Header("Bio-Scanner")]
    [Min(1f)] public float range = 100f;
    [Min(0f)] public float disruptionDuration = 3f;
    [Min(0.1f)] public float pulseCooldown = 2f;
    private float nextPulseTime;
    public GameObject muzzleFlash;
    [Min(0.01f)] public float muzzleFlashDuration = 0.05f;

    private Coroutine muzzleFlashRoutine;
    private WeaponSwitch cachedWeaponSwitch;
    private Camera cachedPlayerCamera;

    private void Awake()
    {
        CacheScannerReferences();
    }

    private void CacheScannerReferences()
    {
        if (cachedWeaponSwitch == null)
            cachedWeaponSwitch = GetComponentInParent<WeaponSwitch>();
        if (cachedPlayerCamera == null)
            cachedPlayerCamera = Camera.main;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        CacheScannerReferences();
        if (!IsBioScannerSelected() || !ShootPressed() || Time.time < nextPulseTime)
            return;

        nextPulseTime = Time.time + Mathf.Max(0.1f, pulseCooldown);
        Shoot();
    }

    private bool IsBioScannerSelected()
    {
        WeaponSwitch switcher = cachedWeaponSwitch;
        if (switcher == null || switcher.transform.childCount == 0)
            return false;

        Transform holder = switcher.transform;
        int index = Mathf.Clamp(switcher.selectedWeapon, 0, holder.childCount - 1);
        return holder.GetChild(index).name == "Microalgae_Scanner";
    }

    private bool ShootPressed()
    {
#if ENABLE_INPUT_SYSTEM
        bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool keyboardPressed = Keyboard.current != null &&
            (Keyboard.current.fKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame);
        return mousePressed || keyboardPressed;
#else
        return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return);
#endif
    }

    private void Shoot()
    {
        if (muzzleFlash != null)
        {
            if (muzzleFlashRoutine != null)
                StopCoroutine(muzzleFlashRoutine);

            muzzleFlashRoutine = StartCoroutine(FlashEffect());
        }

        CacheScannerReferences();
        Camera cam = cachedPlayerCamera;
        if (cam == null) return;

        // Fire from the centre of the camera so the shot follows the crosshair.
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
        {
            // Outside restricted combat areas, the scanner can inspect a field sample.
            CollectAlgae sample = hit.collider.GetComponentInParent<CollectAlgae>();
            if (sample != null)
                sample.DisplayScannerObservation();

            // The bio-scanner is a defensive field instrument, not a firearm.
            // Its pulse creates a short, non-injurious window to approach and capture/disable the threat.
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
                enemy.ApplyScannerDisruption(disruptionDuration);
        }
    }

    private GUIStyle scannerHudStyle;
    private int cachedHudWidth = -1;
    private int cachedHudHeight = -1;

    private void OnGUI()
    {
        if (!IsBioScannerSelected() || Time.timeScale <= 0f)
            return;

        if (cachedHudWidth != Screen.width || cachedHudHeight != Screen.height)
        {
            cachedHudWidth = Screen.width;
            cachedHudHeight = Screen.height;
            scannerHudStyle = null;
        }

        if (scannerHudStyle == null)
        {
            scannerHudStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = Mathf.Clamp(Screen.width / 115, 11, 15),
                fontStyle = FontStyle.Bold
            };
            scannerHudStyle.normal.textColor = new Color(0.78f, 1f, 0.94f);
        }

        float remaining = Mathf.Max(0f, nextPulseTime - Time.time);
        string status = remaining <= 0f
            ? "BIO-SCANNER PULSE READY  [LEFT CLICK / F]"
            : "BIO-SCANNER RECHARGING  " + remaining.ToString("0.0") + "s";
        float hudWidth = Mathf.Max(190f, Mathf.Min(360f, Screen.width - 36f));
        float hudHeight = 36f;
        GUI.Box(new Rect(18f, Mathf.Max(8f, Screen.height - hudHeight - 18f),
            hudWidth, hudHeight), status, scannerHudStyle);
    }

    private IEnumerator FlashEffect()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(muzzleFlashDuration);

        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);

        muzzleFlashRoutine = null;
    }
}
