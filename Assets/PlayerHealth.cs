using UnityEngine;

/// <summary>Lightweight player health and damage feedback for the Terminal survival loop.</summary>
public class PlayerHealth : MonoBehaviour
{
    [Min(1f)] public float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [Min(0f)] public float damageFlashDuration = 0.18f;
    private float damageFlashUntil;
    private bool isDead;
    private GUIStyle incapacitationStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;

    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    public void RestoreFullHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        damageFlashUntil = 0f;
    }

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth <= 0f ? maxHealth : currentHealth, 0f, maxHealth);
    }

    private void EnsureIncapacitationStyle()
    {
        if (incapacitationStyle != null && cachedGuiSkin == GUI.skin &&
            cachedGuiWidth == Screen.width && cachedGuiHeight == Screen.height) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;
        incapacitationStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 22, 22, 42),
            fontStyle = FontStyle.Bold,
            wordWrap = true
        };
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;
        currentHealth = Mathf.Max(0f, currentHealth - amount);
        damageFlashUntil = Time.unscaledTime + damageFlashDuration;
        if (currentHealth <= 0f)
        {
            isDead = true;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Debug.Log("Microalgae Hunter: Player incapacitated. Use the recovery prompt to return to safe ground.");
        }
    }

    private void OnGUI()
    {
        const float width = 210f;
        const float height = 18f;
        float x = 18f;
        float y = Screen.height - 42f;
        GUI.color = new Color(0.015f, 0.04f, 0.05f, 0.8f);
        GUI.DrawTexture(new Rect(x - 3f, y - 3f, width + 6f, height + 6f), Texture2D.whiteTexture);
        GUI.color = new Color(0.12f, 0.18f, 0.19f, 1f);
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
        GUI.color = currentHealth > maxHealth * 0.3f ? new Color(0.12f, 0.85f, 0.67f) : new Color(1f, 0.25f, 0.18f);
        GUI.DrawTexture(new Rect(x, y, width * Mathf.Clamp01(currentHealth / maxHealth), height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(x + 6f, y - 1f, width - 12f, height + 2f), "VITALITY  " + Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(maxHealth));

        if (Time.unscaledTime < damageFlashUntil)
        {
            GUI.color = new Color(1f, 0.08f, 0.04f, 0.18f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        if (isDead)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.78f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            EnsureIncapacitationStyle();
            GUI.Label(new Rect(0f, Screen.height * 0.35f, Screen.width, 70f),
                "YOU WERE OVERRUN\nRecover at your last safe field position", incapacitationStyle);
            if (GUI.Button(new Rect(Screen.width * 0.38f, Screen.height * 0.55f,
                Screen.width * 0.24f, 42f), "RECOVER EXPEDITION"))
            {
                SarawakFirstPersonController controller = GetComponent<SarawakFirstPersonController>();
                if (controller != null)
                    controller.RecoverFromIncapacitation();
                else
                    RestoreFullHealth();
            }
        }
    }
}
