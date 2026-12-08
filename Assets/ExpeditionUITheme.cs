using UnityEngine;

/// <summary>
/// Shared visual theme for the Microalgae Hunter in-game interface.
/// Uses Unity IMGUI styles so menus remain readable at different Game view sizes.
/// </summary>
public static class ExpeditionUITheme
{
    private static readonly Color TextMain = new Color(0.91f, 0.97f, 0.94f, 1f);
    private static readonly Color Accent = new Color(0.38f, 1f, 0.79f, 1f);
    private static readonly Color TextMuted = new Color(0.70f, 0.82f, 0.79f, 1f);

    public static void Apply()
    {
        if (GUI.skin == null) return;

        GUIStyle button = GUI.skin.button;
        button.alignment = TextAnchor.MiddleCenter;
        button.fontStyle = FontStyle.Bold;
        button.fontSize = Mathf.Clamp(Screen.height / 58, 13, 18);
        button.wordWrap = true;
        button.padding = new RectOffset(12, 12, 8, 8);
        button.margin = new RectOffset(4, 4, 4, 4);
        button.normal.textColor = TextMain;
        button.hover.textColor = Accent;
        button.active.textColor = Color.white;
        button.focused.textColor = Accent;

        GUIStyle box = GUI.skin.box;
        box.fontStyle = FontStyle.Bold;
        box.normal.textColor = TextMain;
        box.padding = new RectOffset(12, 12, 8, 8);

        GUIStyle label = GUI.skin.label;
        label.normal.textColor = TextMain;
        label.richText = true;
    }

    public static GUIStyle Heading(int size)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = Mathf.Clamp(size, 18, 34);
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Accent;
        style.wordWrap = true;
        return style;
    }

    public static GUIStyle Body(int size)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.UpperLeft;
        style.fontSize = Mathf.Clamp(size, 12, 18);
        style.wordWrap = true;
        style.richText = true;
        style.normal.textColor = TextMain;
        return style;
    }

    public static GUIStyle Muted(int size)
    {
        GUIStyle style = Body(size);
        style.normal.textColor = TextMuted;
        return style;
    }
}
