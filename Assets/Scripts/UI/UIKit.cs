using UnityEngine;

/// <summary>
/// Utilitários de interface (IMGUI) com resolução virtual de 720 px de altura,
/// para o HUD e os menus ficarem do mesmo tamanho em qualquer tela.
/// </summary>
public static class UIKit
{
    public const float VH = 720f;
    public static float Scale => Screen.height / VH;
    public static float VW => Screen.width / Scale;

    public static readonly Color Cyan = new Color(0.24f, 0.9f, 1f);
    public static readonly Color Orange = new Color(1f, 0.61f, 0.24f);
    public static readonly Color Ink = new Color(0.05f, 0.06f, 0.12f);
    public static readonly Color Panel = new Color(0.05f, 0.07f, 0.15f, 0.88f);

    static Texture2D white;
    static Font font;

    public static Texture2D White
    {
        get
        {
            if (white == null)
            {
                white = new Texture2D(1, 1);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
            }
            return white;
        }
    }

    static Font UIFont
    {
        get
        {
            if (font == null)
            {
                try { font = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Cascadia Mono", "Courier New", "Arial" }, 32); }
                catch { font = null; }
            }
            return font;
        }
    }

    public static void Begin()
    {
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Scale, Scale, 1f));
    }

    public static void Fill(Rect r, Color c)
    {
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, White);
        GUI.color = old;
    }

    public static void Frame(Rect r, Color c, float t = 2f)
    {
        Fill(new Rect(r.x, r.y, r.width, t), c);
        Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
        Fill(new Rect(r.x, r.y, t, r.height), c);
        Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
    }

    public static GUIStyle Style(int size, TextAnchor anchor, Color color, bool bold = true)
    {
        var s = new GUIStyle(GUI.skin.label)
        {
            fontSize = size,
            alignment = anchor,
            fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
            wordWrap = true,
            richText = true,
        };
        if (UIFont != null) s.font = UIFont;
        s.normal.textColor = color;
        return s;
    }

    public static void Text(Rect r, string text, int size, TextAnchor anchor, Color color, bool bold = true, bool shadow = true)
    {
        if (shadow)
        {
            var sh = Style(size, anchor, new Color(0, 0, 0, color.a * 0.8f), bold);
            GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, sh);
        }
        GUI.Label(r, text, Style(size, anchor, color, bold));
    }

    /// <summary>Botão desenhado à mão; "selected" vem da navegação por teclado.</summary>
    public static bool Button(Rect r, string text, bool selected, int size = 26)
    {
        Vector2 m = Event.current.mousePosition;
        bool hover = r.Contains(m);
        bool hi = hover || selected;
        Fill(r, hi ? new Color(0.24f, 0.9f, 1f, 0.95f) : new Color(0.08f, 0.12f, 0.22f, 0.92f));
        Frame(r, hi ? Color.white : new Color(0.24f, 0.9f, 1f, 0.6f));
        Text(r, text, size, TextAnchor.MiddleCenter, hi ? Ink : Color.white, true, !hi);
        return GUI.Button(r, GUIContent.none, GUIStyle.none);
    }
}
