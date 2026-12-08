using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public class Regel
{
    public string tekst;
    public string knop;
    public bool actief = true;
    public Action klik;
    public Color kleur = Color.white;
}

// Alle schermen van het spel worden hier in code gebouwd: HUD, meldingen, paneel en de hengel-minigame.
public class Ui : MonoBehaviour
{
    public static Ui Nu;
    public static bool PaneelOpen { get { return Nu != null && Nu.paneel != null; } }

    static readonly Vector2 LinksBoven = new Vector2(0f, 1f);

    Font font;
    Transform canvasT;
    Text hudTekst, questTekst, promptTekst, toastTekst;
    RectTransform brandstofVul;
    float toastTimer;
    List<string> toastWacht = new List<string>();
    string promptNu = "";
    float zoneTimer;
    string zoneNaam = "";

    GameObject paneel;
    string pTitel;
    Func<string> pIntro;
    Func<List<Regel>> pRegels;
    int pPagina;
    const int perPagina = 8;

    GameObject reelRoot;
    RectTransform reelZone, reelVis, reelVoortgang;

    public static void Bouw()
    {
        GameObject g = new GameObject("Ui");
        g.AddComponent<Ui>();
    }

    void Awake()
    {
        Nu = this;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        BouwCanvas();
        BouwHud();
        BouwReel();
        MaakEventSystem();
    }

    // ------------------------------------------------------------ bouwstenen

    void BouwCanvas()
    {
        GameObject c = new GameObject("Canvas");
        c.transform.SetParent(transform, false);
        Canvas canvas = c.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = c.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;
        c.AddComponent<GraphicRaycaster>();
        canvasT = c.transform;
    }

    void MaakEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        GameObject g = new GameObject("EventSystem");
        g.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        InputSystemUIInputModule module = g.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
#else
        g.AddComponent<StandaloneInputModule>();
#endif
    }

    RectTransform Plaats(Transform ouder, string naam, Vector2 anker, float x, float y, float b, float h)
    {
        GameObject g = new GameObject(naam, typeof(RectTransform));
        RectTransform r = g.GetComponent<RectTransform>();
        r.SetParent(ouder, false);
        r.anchorMin = anker;
        r.anchorMax = anker;
        r.pivot = anker;
        r.anchoredPosition = new Vector2(x, y);
        r.sizeDelta = new Vector2(b, h);
        return r;
    }

    Image Vlak(Transform ouder, Vector2 anker, float x, float y, float b, float h, Color kleur)
    {
        RectTransform r = Plaats(ouder, "Vlak", anker, x, y, b, h);
        Image i = r.gameObject.AddComponent<Image>();
        i.color = kleur;
        return i;
    }

    Text Tekst(Transform ouder, Vector2 anker, float x, float y, float b, float h, string s, int maat, TextAnchor uitlijning, Color kleur)
    {
        RectTransform r = Plaats(ouder, "Tekst", anker, x, y, b, h);
        Text t = r.gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = maat;
        t.text = s;
        t.alignment = uitlijning;
        t.color = kleur;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    Button Knop(Transform ouder, float x, float y, float b, float h, string label, bool actief, Action klik)
    {
        RectTransform r = Plaats(ouder, "Knop", LinksBoven, x, y, b, h);
        Image i = r.gameObject.AddComponent<Image>();
        i.color = actief ? new Color(0.2f, 0.45f, 0.8f, 1f) : new Color(0.3f, 0.3f, 0.34f, 1f);
        Button knop = r.gameObject.AddComponent<Button>();
        knop.targetGraphic = i;
        knop.interactable = actief;
        if (klik != null) knop.onClick.AddListener(() => klik());
        Tekst(r, LinksBoven, 0f, 0f, b, h, label, 20, TextAnchor.MiddleCenter, Color.white);
        return knop;
    }

    // ------------------------------------------------------------ HUD

    void BouwHud()
    {
        Color donker = new Color(0f, 0f, 0f, 0.5f);

        Vlak(canvasT, LinksBoven, 20f, -20f, 520f, 215f, donker);
        hudTekst = Tekst(canvasT, LinksBoven, 32f, -28f, 500f, 170f, "", 22, TextAnchor.UpperLeft, Color.white);
        Vlak(canvasT, LinksBoven, 32f, -198f, 300f, 14f, new Color(0.15f, 0.15f, 0.15f, 1f));
        Image vul = Vlak(canvasT, LinksBoven, 32f, -198f, 300f, 14f, new Color(0.95f, 0.65f, 0.15f, 1f));
        brandstofVul = vul.rectTransform;

        Vector2 rechtsBoven = new Vector2(1f, 1f);
        Vlak(canvasT, rechtsBoven, -20f, -20f, 620f, 130f, donker);
        questTekst = Tekst(canvasT, rechtsBoven, -32f, -28f, 596f, 110f, "", 22, TextAnchor.UpperLeft, new Color(1f, 0.92f, 0.5f));
        questTekst.text = "Doel:\nSpaar 100.000 munten voor de Trident Hengel van Teun (grot-eiland).";

        promptTekst = Tekst(canvasT, new Vector2(0.5f, 0f), 0f, 130f, 900f, 50f, "", 30, TextAnchor.MiddleCenter, Color.white);
        toastTekst = Tekst(canvasT, new Vector2(0.5f, 1f), 0f, -40f, 1100f, 60f, "", 32, TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.6f));
        Tekst(canvasT, new Vector2(0f, 0f), 20f, 20f, 1500f, 34f,
            "WASD lopen | Shift rennen | Spatie springen | E praten/gebruiken | Muisklik hengel | Q lijn binnenhalen | J journaal | Esc menu",
            18, TextAnchor.LowerLeft, new Color(1f, 1f, 1f, 0.7f));
    }

    public static void Toast(string tekst)
    {
        if (Nu == null) return;
        Nu.toastWacht.Add(tekst);
    }

    public static void ZetPrompt(string tekst)
    {
        if (Nu == null) return;
        Nu.promptNu = tekst == null ? "" : tekst;
    }

    void Update()
    {
        // meldingen
        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            if (toastTimer <= 0f) toastTekst.text = "";
        }
        if (toastTimer <= 0f && toastWacht.Count > 0)
        {
            toastTekst.text = toastWacht[0];
            toastWacht.RemoveAt(0);
            toastTimer = 3f;
        }
        promptTekst.text = PaneelOpen ? "" : promptNu;

        // HUD
        SpelData d = SpelData.Nu;
        zoneTimer -= Time.deltaTime;
        if (zoneTimer <= 0f && SpelerController.Nu != null)
        {
            zoneTimer = 0.5f;
            zoneNaam = Zones.Naam(Zones.ZoneOp(SpelerController.Nu.Positie));
        }
        string hengel = d.hengel >= 0 ? Uitrusting.hengels[d.hengel].naam : "geen";
        BootInfo boot = Uitrusting.boten[d.boot];
        float tank = BootController.Nu != null ? BootController.Nu.brandstof : 0f;
        hudTekst.text = "Munten: " + d.munten +
            "\nHengel: " + hengel +
            "\nBoot: " + boot.naam +
            "\nTank: " + Mathf.RoundToInt(tank) + " / " + Mathf.RoundToInt(boot.tank) +
            "\nZone: " + zoneNaam + "   Tijd: " + DagNacht.Tekst() +
            "\nRugzak: " + d.rugzak.Count + " vis   Journaal: " + d.Soorten + "/" + VisCatalogus.vissen.Count;
        brandstofVul.sizeDelta = new Vector2(300f * Mathf.Clamp01(tank / boot.tank), 14f);

        // toetsen voor schermen
        if (Invoer.Neer(Toets.Escape))
        {
            if (PaneelOpen) SluitPaneel();
            else Panelen.Pauze();
        }
        else if (Invoer.Neer(Toets.J))
        {
            if (PaneelOpen && pTitel == "Journaal") SluitPaneel();
            else if (!PaneelOpen) Panelen.Journaal();
        }
    }

    // ------------------------------------------------------------ paneel

    public static void ToonPaneel(string titel, Func<string> intro, Func<List<Regel>> regels)
    {
        if (Nu == null) return;
        Nu.pTitel = titel;
        Nu.pIntro = intro;
        Nu.pRegels = regels;
        Nu.pPagina = 0;
        Nu.BouwPaneel();
    }

    public static void SluitPaneel()
    {
        if (Nu == null || Nu.paneel == null) return;
        Nu.paneel.SetActive(false);
        Destroy(Nu.paneel);
        Nu.paneel = null;
    }

    void BouwPaneel()
    {
        if (paneel != null)
        {
            paneel.SetActive(false);
            Destroy(paneel);
        }
        paneel = new GameObject("Paneel", typeof(RectTransform));
        RectTransform pr = paneel.GetComponent<RectTransform>();
        pr.SetParent(canvasT, false);
        pr.anchorMin = Vector2.zero;
        pr.anchorMax = Vector2.one;
        pr.offsetMin = Vector2.zero;
        pr.offsetMax = Vector2.zero;
        Image dim = paneel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.6f);

        RectTransform doos = Plaats(paneel.transform, "Doos", new Vector2(0.5f, 0.5f), 0f, 0f, 1100f, 800f);
        Image di = doos.gameObject.AddComponent<Image>();
        di.color = new Color(0.08f, 0.1f, 0.16f, 0.98f);

        Tekst(doos, LinksBoven, 30f, -20f, 1040f, 50f, pTitel, 36, TextAnchor.MiddleLeft, new Color(1f, 0.85f, 0.35f));
        Tekst(doos, LinksBoven, 30f, -80f, 1040f, 130f, pIntro != null ? pIntro() : "", 22, TextAnchor.UpperLeft, Color.white);

        List<Regel> regels = pRegels();
        int paginas = Mathf.Max(1, Mathf.CeilToInt(regels.Count / (float)perPagina));
        pPagina = Mathf.Clamp(pPagina, 0, paginas - 1);

        GameObject dit = paneel;
        for (int i = 0; i < perPagina; i++)
        {
            int index = pPagina * perPagina + i;
            if (index >= regels.Count) break;
            Regel r = regels[index];
            float y = -220f - i * 58f;
            Vlak(doos, LinksBoven, 30f, y, 1040f, 52f, new Color(1f, 1f, 1f, i % 2 == 0 ? 0.07f : 0.03f));
            Tekst(doos, LinksBoven, 40f, y, 790f, 52f, r.tekst, 20, TextAnchor.MiddleLeft, r.kleur);
            if (r.knop != null)
            {
                Regel kopie = r;
                Knop(doos, 850f, y - 6f, 210f, 40f, r.knop, r.actief, () =>
                {
                    if (kopie.klik != null) kopie.klik();
                    if (paneel == dit) BouwPaneel();
                });
            }
        }

        Knop(doos, 30f, -730f, 60f, 45f, "<", pPagina > 0, () => { pPagina--; BouwPaneel(); });
        Tekst(doos, LinksBoven, 100f, -730f, 200f, 45f, "Pagina " + (pPagina + 1) + " / " + paginas, 20, TextAnchor.MiddleCenter, Color.white);
        Knop(doos, 310f, -730f, 60f, 45f, ">", pPagina < paginas - 1, () => { pPagina++; BouwPaneel(); });
        Knop(doos, 870f, -730f, 200f, 45f, "Sluiten", true, () => SluitPaneel());
    }

    // ------------------------------------------------------------ hengel-minigame

    void BouwReel()
    {
        Vector2 rechts = new Vector2(1f, 0.5f);
        Image achter = Vlak(canvasT, rechts, -80f, 0f, 150f, 560f, new Color(0f, 0f, 0f, 0.55f));
        reelRoot = achter.gameObject;

        Image baan = Vlak(achter.transform, LinksBoven, 20f, -20f, 70f, 520f, new Color(0.1f, 0.2f, 0.35f, 1f));
        reelZone = Strook(baan.transform, new Color(0.3f, 0.85f, 0.4f, 0.85f));
        reelVis = Strook(baan.transform, new Color(1f, 0.85f, 0.2f, 1f));

        Image baan2 = Vlak(achter.transform, LinksBoven, 105f, -20f, 28f, 520f, new Color(0.2f, 0.2f, 0.2f, 1f));
        reelVoortgang = Strook(baan2.transform, new Color(0.95f, 0.45f, 0.2f, 1f));

        Tekst(achter.transform, LinksBoven, 0f, -545f, 150f, 20f, "Houd klik vast", 14, TextAnchor.MiddleCenter, Color.white);
        reelRoot.SetActive(false);
    }

    RectTransform Strook(Transform ouder, Color kleur)
    {
        GameObject g = new GameObject("Strook", typeof(RectTransform));
        RectTransform r = g.GetComponent<RectTransform>();
        r.SetParent(ouder, false);
        r.anchorMin = new Vector2(0f, 0f);
        r.anchorMax = new Vector2(1f, 0f);
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        Image i = g.AddComponent<Image>();
        i.color = kleur;
        i.raycastTarget = false;
        return r;
    }

    public static void ReelToon(bool aan)
    {
        if (Nu != null) Nu.reelRoot.SetActive(aan);
    }

    public static void ReelZet(float zoneMid, float zoneBreed, float visPos, float voortgang)
    {
        if (Nu == null) return;
        Nu.reelZone.anchorMin = new Vector2(0f, zoneMid - zoneBreed * 0.5f);
        Nu.reelZone.anchorMax = new Vector2(1f, zoneMid + zoneBreed * 0.5f);
        Nu.reelVis.anchorMin = new Vector2(0f, visPos - 0.02f);
        Nu.reelVis.anchorMax = new Vector2(1f, visPos + 0.02f);
        Nu.reelVoortgang.anchorMin = new Vector2(0f, 0f);
        Nu.reelVoortgang.anchorMax = new Vector2(1f, Mathf.Clamp01(voortgang));
    }
}
