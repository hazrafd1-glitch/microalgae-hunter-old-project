using UnityEngine;

/// <summary>Shared elegant dark-ocean UI treatment for BioVerse runtime panels.</summary>
public static class BioVerseVisualTheme
{
    private static bool ready;
    private static Texture2D panelTexture, backdropTexture, accentTexture, buttonTexture, hoverTexture, pressedTexture;
    private static GUIStyle panelStyle, titleStyle, subtitleStyle, bodyStyle, buttonStyle, boxStyle;
    private static readonly Color Ink = new Color(0.018f, 0.055f, 0.068f, 0.98f);
    private static readonly Color Deep = new Color(0.008f, 0.025f, 0.038f, 0.88f);
    private static readonly Color Teal = new Color(0.20f, 0.83f, 0.72f, 1f);
    private static readonly Color Muted = new Color(0.66f, 0.79f, 0.80f, 1f);

    private static Texture2D Pixel(Color color)
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.hideFlags = HideFlags.HideAndDontSave;
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    public static void Apply()
    {
        if (!ready)
        {
            panelTexture = Pixel(Ink);
            backdropTexture = Pixel(Deep);
            accentTexture = Pixel(Teal);
            buttonTexture = Pixel(new Color(0.035f, 0.16f, 0.17f, 1f));
            hoverTexture = Pixel(new Color(0.07f, 0.29f, 0.28f, 1f));
            pressedTexture = Pixel(new Color(0.12f, 0.38f, 0.34f, 1f));
            ready = true;
        }

        GUI.skin.label.normal.textColor = Color.white;
        GUI.skin.label.richText = true;
        GUI.skin.button.fontSize = 13;
        GUI.skin.button.fontStyle = FontStyle.Bold;
        GUI.skin.button.normal.background = buttonTexture;
        GUI.skin.button.hover.background = hoverTexture;
        GUI.skin.button.active.background = pressedTexture;
        GUI.skin.button.focused.background = hoverTexture;
        GUI.skin.button.normal.textColor = new Color(0.91f, 0.98f, 0.96f);
        GUI.skin.button.hover.textColor = Color.white;
        GUI.skin.button.border = new RectOffset(10, 10, 8, 8);
        GUI.skin.box.normal.background = panelTexture;
        GUI.skin.box.normal.textColor = Muted;
        GUI.skin.horizontalSlider.fixedHeight = 14;
        GUI.skin.horizontalSliderThumb.fixedWidth = 18;
        GUI.skin.horizontalSliderThumb.fixedHeight = 18;
    }

    public static void DrawBackdrop()
    {
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backdropTexture);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, 3), accentTexture);
        GUI.DrawTexture(new Rect(0, Screen.height - 3, Screen.width, 3), accentTexture);
    }

    public static void DrawPanel(Rect rect)
    {
        GUI.DrawTexture(rect, panelTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 2), accentTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1, rect.width, 1), accentTexture);
    }

    public static GUIStyle Title
    {
        get
        {
            if (titleStyle == null) titleStyle = new GUIStyle(GUI.skin.label)
            { fontSize = 23, fontStyle = FontStyle.Bold, richText = true, wordWrap = true };
            titleStyle.normal.textColor = Teal;
            return titleStyle;
        }
    }

    public static GUIStyle Subtitle
    {
        get
        {
            if (subtitleStyle == null) subtitleStyle = new GUIStyle(GUI.skin.label)
            { fontSize = 12, fontStyle = FontStyle.Bold, richText = true, wordWrap = true };
            subtitleStyle.normal.textColor = Muted;
            return subtitleStyle;
        }
    }

    public static GUIStyle Body
    {
        get
        {
            if (bodyStyle == null) bodyStyle = new GUIStyle(GUI.skin.label)
            { fontSize = 13, richText = true, wordWrap = true, padding = new RectOffset(2, 2, 2, 2) };
            bodyStyle.normal.textColor = new Color(0.91f, 0.95f, 0.94f);
            return bodyStyle;
        }
    }
}
