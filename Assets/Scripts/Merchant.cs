using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public enum MerchantKind
{
    FishBuyer,
    Shop
}

[System.Serializable]
public class ShopItem
{
    public string name;
    public int price;
}

public class Merchant : MonoBehaviour
{
    public string merchantName = "Ruben";
    public MerchantKind kind = MerchantKind.FishBuyer;
    public ShopItem[] items = new ShopItem[0];
    public float talkDistance = 3.5f;

    static Merchant current;
    static int closeFrame = -1;
    public static bool UIOpen { get { return current != null; } }
    public static bool JustClosed { get { return closeFrame == Time.frameCount; } }

    static readonly Color panel = new Color(0.06f, 0.1f, 0.18f, 0.95f);
    static readonly Color bar = new Color(0.12f, 0.2f, 0.32f);
    static readonly Color teal = new Color(0.25f, 0.85f, 0.8f);
    static readonly Color gold = new Color(1f, 0.8f, 0.25f);
    static readonly Color muted = new Color(0.7f, 0.8f, 0.9f);

    GameObject player;
    FirstPersonController controller;
    bool near;
    string message = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        current = null;
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.Find("PlayerCapsule");
            if (player == null) return;
            controller = player.GetComponent<FirstPersonController>();
        }

        Vector3 flat = player.transform.position - transform.position;
        flat.y = 0;
        float distance = flat.magnitude;
        near = distance < talkDistance;

        if (current == this)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame || distance > talkDistance + 2f) Close();
            return;
        }

        if (current == null && near && controller != null && controller.enabled && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Open();
        }
    }

    void Open()
    {
        current = this;
        message = "";
        controller.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Close()
    {
        current = null;
        closeFrame = Time.frameCount;
        if (controller != null) controller.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        if (current == this) Close();
    }

    void OnGUI()
    {
        if (current == this) DrawWindow();
        else if (current == null && near) DrawPrompt();
    }

    void DrawPrompt()
    {
        float s = Screen.height / 1080f;
        Rect r = new Rect(Screen.width * 0.5f - 200 * s, Screen.height - 150 * s, 400 * s, 56 * s);
        UiKit.Fill(r, panel);
        UiKit.Fill(new Rect(r.x, r.y, 8 * s, r.height), teal);
        GUI.Label(r, "E  -  Praat met " + merchantName, UiKit.Label(Mathf.RoundToInt(26 * s), Color.white, TextAnchor.MiddleCenter, true));
    }

    void DrawWindow()
    {
        float s = Screen.height / 1080f;
        int rows = kind == MerchantKind.FishBuyer ? 2 : Mathf.Max(items.Length, 1);
        float w = 640 * s;
        float h = (230 + rows * 74) * s;
        Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

        UiKit.Fill(win, panel);
        UiKit.Fill(new Rect(win.x, win.y, w, 64 * s), bar);
        UiKit.Fill(new Rect(win.x, win.y, 10 * s, h), teal);

        GUI.Label(new Rect(win.x + 30 * s, win.y, w - 60 * s, 64 * s), merchantName,
            UiKit.Label(Mathf.RoundToInt(34 * s), Color.white, TextAnchor.MiddleLeft, true));

        GUI.Label(new Rect(win.x + 30 * s, win.y + 74 * s, w - 60 * s, 34 * s),
            "Vissen: " + GameState.Fish + "      Geld: € " + GameState.Money,
            UiKit.Label(Mathf.RoundToInt(26 * s), gold, TextAnchor.MiddleLeft, true));

        GUIStyle button = UiKit.Button(Mathf.RoundToInt(26 * s), new Color(0.15f, 0.45f, 0.6f), new Color(0.2f, 0.6f, 0.75f));
        float y = win.y + 124 * s;

        if (kind == MerchantKind.FishBuyer) DrawFishBuyer(win, button, s, ref y);
        else DrawShop(win, button, s, ref y);

        GUI.Label(new Rect(win.x + 30 * s, win.yMax - 112 * s, w - 60 * s, 30 * s), message,
            UiKit.Label(Mathf.RoundToInt(22 * s), muted, TextAnchor.MiddleLeft, false));

        if (GUI.Button(new Rect(win.x + 30 * s, win.yMax - 70 * s, w - 60 * s, 52 * s), "Sluiten (Esc)",
            UiKit.Button(Mathf.RoundToInt(24 * s), new Color(0.3f, 0.35f, 0.45f), new Color(0.4f, 0.45f, 0.55f))))
        {
            Close();
        }
    }

    void DrawFishBuyer(Rect win, GUIStyle button, float s, ref float y)
    {
        float w = win.width - 60 * s;
        GUI.enabled = GameState.Fish > 0;

        if (GUI.Button(new Rect(win.x + 30 * s, y, w, 62 * s), "Verkoop 1 vis  (+€ " + GameState.FishValue + ")", button))
        {
            int gain = GameState.SellFish(1);
            message = "Verkocht voor € " + gain + ".";
        }
        y += 74 * s;

        int total = GameState.Fish * GameState.FishValue;
        if (GUI.Button(new Rect(win.x + 30 * s, y, w, 62 * s), "Verkoop alle vissen  (+€ " + total + ")", button))
        {
            int gain = GameState.SellFish(GameState.Fish);
            message = "Verkocht voor € " + gain + ".";
        }
        GUI.enabled = true;

        if (GameState.Fish == 0 && message == "") message = "Je hebt geen vissen om te verkopen.";
    }

    void DrawShop(Rect win, GUIStyle button, float s, ref float y)
    {
        float w = win.width - 60 * s;

        if (items.Length == 0)
        {
            message = "Niets te koop.";
            return;
        }

        foreach (ShopItem item in items)
        {
            bool owned = GameState.Owns(item.name);
            GUI.enabled = !owned && GameState.Money >= item.price;
            string label = owned ? item.name + "  (gekocht)" : item.name + "  € " + item.price;

            if (GUI.Button(new Rect(win.x + 30 * s, y, w, 62 * s), label, button))
            {
                if (GameState.TryBuy(item.name, item.price)) message = item.name + " gekocht.";
            }
            y += 74 * s;
        }
        GUI.enabled = true;
    }
}
