using UnityEngine;

public class FishHUD : MonoBehaviour
{
    static readonly Color panel = new Color(0.06f, 0.1f, 0.18f, 0.9f);
    static readonly Color teal = new Color(0.25f, 0.85f, 0.8f);
    static readonly Color gold = new Color(1f, 0.8f, 0.25f);

    static string message = "";
    static float messageUntil;

    public static void Show(string text)
    {
        message = text;
        messageUntil = Time.time + 2.5f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (FindFirstObjectByType<FishHUD>() != null) return;
        new GameObject("FishHUD").AddComponent<FishHUD>();
    }

    void OnGUI()
    {
        float s = Screen.height / 1080f;
        float w = 260 * s;
        float h = 84 * s;
        float margin = 24 * s;
        float x = Screen.width - w - margin;

        DrawStat(new Rect(x, margin, w, h), "VISSEN", GameState.Fish.ToString(), teal, s);
        DrawStat(new Rect(x, margin + h + 12 * s, w, h), "GELD", "€ " + GameState.Money, gold, s);

        if (Time.time < messageUntil) DrawMessage(s);
    }

    void DrawMessage(float s)
    {
        Rect r = new Rect(Screen.width * 0.5f - 280 * s, 90 * s, 560 * s, 64 * s);
        UiKit.Fill(r, panel);
        UiKit.Fill(new Rect(r.x, r.y, 8 * s, r.height), gold);
        GUI.Label(r, message, UiKit.Label(Mathf.RoundToInt(30 * s), Color.white, TextAnchor.MiddleCenter, true));
    }

    void DrawStat(Rect r, string title, string value, Color accent, float s)
    {
        UiKit.Fill(r, panel);
        UiKit.Fill(new Rect(r.x, r.y, 8 * s, r.height), accent);

        GUI.Label(new Rect(r.x + 28 * s, r.y + 6 * s, r.width - 40 * s, 26 * s),
            title, UiKit.Label(Mathf.RoundToInt(20 * s), new Color(0.7f, 0.8f, 0.9f), TextAnchor.MiddleLeft, true));
        GUI.Label(new Rect(r.x + 28 * s, r.y + 30 * s, r.width - 40 * s, 50 * s),
            value, UiKit.Label(Mathf.RoundToInt(42 * s), accent, TextAnchor.MiddleLeft, true));
    }
}
