using UnityEngine;

public static class UiKit
{
    static readonly System.Collections.Generic.Dictionary<Color, Texture2D> textures = new System.Collections.Generic.Dictionary<Color, Texture2D>();

    public static Texture2D Solid(Color c)
    {
        if (!textures.TryGetValue(c, out Texture2D t) || t == null)
        {
            t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            t.hideFlags = HideFlags.HideAndDontSave;
            textures[c] = t;
        }
        return t;
    }

    public static void Fill(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    public static GUIStyle Label(int size, Color color, TextAnchor anchor, bool bold)
    {
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = size;
        s.alignment = anchor;
        s.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        s.normal.textColor = color;
        s.wordWrap = false;
        return s;
    }

    public static GUIStyle Button(int size, Color normal, Color hover)
    {
        GUIStyle s = new GUIStyle(GUI.skin.button);
        s.fontSize = size;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleCenter;
        s.normal.background = Solid(normal);
        s.hover.background = Solid(hover);
        s.active.background = Solid(hover);
        s.normal.textColor = Color.white;
        s.hover.textColor = Color.white;
        s.active.textColor = Color.white;
        s.border = new RectOffset(0, 0, 0, 0);
        return s;
    }
}
