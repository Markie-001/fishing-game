using UnityEngine;

// Hengel uitwerpen, wachten op een beet en de minigame waarmee je de vis binnenhaalt.
public class Vissen : MonoBehaviour
{
    public static Vissen Nu;

    enum Toestand { Rust, Werpen, Wachten, Beet, Reel }

    Toestand toestand = Toestand.Rust;
    SpelerController speler;
    GameObject hengelModel;
    int getoondeHengel = -2;
    Transform top;
    Transform dobber;
    LineRenderer lijn;

    Vector3 startPunt, doelPunt;
    float timer, wachtTijd;
    string zone;
    VisInfo kandidaat;

    // minigame
    float zoneMid, zoneBreed, zoneSnelheid;
    float visPos, visDoel, visWissel, visSnelheid;
    float voortgang;

    public bool LijnUit { get { return toestand != Toestand.Rust; } }

    void Awake()
    {
        Nu = this;
    }

    void Start()
    {
        speler = SpelerController.Nu;

        GameObject d = new GameObject("Dobber");
        ModelBouwer.Blok(d.transform, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.25f, 0.25f, 0.25f), Color.white);
        ModelBouwer.Blok(d.transform, PrimitiveType.Sphere, new Vector3(0f, 0.1f, 0f), new Vector3(0.2f, 0.2f, 0.2f), new Color(0.9f, 0.1f, 0.1f));
        dobber = d.transform;
        d.SetActive(false);

        lijn = gameObject.AddComponent<LineRenderer>();
        lijn.positionCount = 3;
        lijn.startWidth = 0.02f;
        lijn.endWidth = 0.02f;
        lijn.material = new Material(Shader.Find("Sprites/Default"));
        lijn.startColor = Color.white;
        lijn.endColor = Color.white;
        lijn.enabled = false;
    }

    void ToonHengel()
    {
        int nu = SpelData.Nu.hengel;
        if (nu == getoondeHengel) return;
        getoondeHengel = nu;
        if (hengelModel != null) Destroy(hengelModel);
        top = null;
        if (nu < 0) return;
        hengelModel = ModelBouwer.MaakHengel(nu);
        hengelModel.transform.SetParent(speler.hand, false);
        hengelModel.transform.localPosition = Vector3.zero;
        hengelModel.transform.localRotation = Quaternion.Euler(-35f, 0f, 0f);
        top = hengelModel.transform.Find("Top");
    }

    void Update()
    {
        ToonHengel();
        if (Ui.PaneelOpen) return;
        SpelData d = SpelData.Nu;
        if (d.hengel < 0) return;
        HengelInfo hengel = Uitrusting.hengels[d.hengel];

        if (toestand == Toestand.Rust)
        {
            if (Invoer.KlikNeer()) Werp(hengel);
            return;
        }

        if (Invoer.Neer(Toets.Q) || Vector3.Distance(speler.Positie, dobber.position) > 45f)
        {
            Intrekken();
            return;
        }

        switch (toestand)
        {
            case Toestand.Werpen: UpdateWerpen(hengel); break;
            case Toestand.Wachten: UpdateWachten(hengel); break;
            case Toestand.Beet: UpdateBeet(); break;
            case Toestand.Reel: UpdateReel(hengel); break;
        }
    }

    bool IsWater(Vector3 p)
    {
        if (Zones.BijPoel(p)) return true;
        RaycastHit hit;
        Vector3 boven = new Vector3(p.x, 30f, p.z);
        if (Physics.Raycast(boven, Vector3.down, out hit, 60f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<BootController>() != null) return true;
            return hit.point.y < -0.5f;
        }
        return true;
    }

    void Werp(HengelInfo hengel)
    {
        Vector3 voor = Camera.main.transform.forward;
        voor.y = 0f;
        voor.Normalize();
        float afstand = 10f + hengel.kracht * 0.1f;
        Vector3 punt = speler.Positie + voor * afstand;
        punt.y = 0f;
        if (!IsWater(punt))
        {
            Ui.Toast("Gooi je lijn in het water.");
            return;
        }
        startPunt = top != null ? top.position : speler.Positie + Vector3.up * 1.5f;
        doelPunt = punt;
        timer = 0f;
        toestand = Toestand.Werpen;
        dobber.gameObject.SetActive(true);
        lijn.enabled = true;
    }

    void UpdateWerpen(HengelInfo hengel)
    {
        timer += Time.deltaTime / 0.7f;
        float t = Mathf.Clamp01(timer);
        Vector3 p = Vector3.Lerp(startPunt, doelPunt, t);
        p.y += Mathf.Sin(t * Mathf.PI) * 3f;
        dobber.position = p;
        if (t >= 1f)
        {
            toestand = Toestand.Wachten;
            timer = 0f;
            wachtTijd = Random.Range(2.5f, 8f) / (1f + hengel.geluk / 100f);
            zone = Zones.ZoneOp(doelPunt);
        }
    }

    float Golf(Vector3 p)
    {
        return WaterManagement.instance.GetWaveHeight(p.x, p.z);
    }

    void UpdateWachten(HengelInfo hengel)
    {
        Vector3 p = doelPunt;
        p.y = Golf(p) + 0.05f;
        dobber.position = p;
        timer += Time.deltaTime;
        if (timer < wachtTijd) return;

        kandidaat = VisCatalogus.Kies(zone, hengel);
        if (kandidaat == null)
        {
            Ui.Toast("Er bijt hier niets. Probeer een andere plek of een sterkere hengel.");
            Intrekken();
            return;
        }
        toestand = Toestand.Beet;
        timer = 0f;
        Ui.Toast("Beet! Klik snel!");
    }

    void UpdateBeet()
    {
        Vector3 p = doelPunt;
        p.y = Golf(p) - 0.2f + Mathf.Sin(Time.time * 30f) * 0.08f;
        dobber.position = p;
        timer += Time.deltaTime;
        if (Invoer.KlikNeer())
        {
            StartReel();
        }
        else if (timer > 1.6f)
        {
            Ui.Toast("Te laat, de vis is ontsnapt.");
            Intrekken();
        }
    }

    void StartReel()
    {
        HengelInfo h = Uitrusting.hengels[SpelData.Nu.hengel];
        float extra = Mathf.Max(0, kandidaat.moeilijkheid - h.kracht) * 0.04f;
        zoneBreed = Mathf.Clamp(0.32f - kandidaat.moeilijkheid * 0.0025f, 0.12f, 0.32f) / (1f + extra);
        visSnelheid = (0.35f + kandidaat.moeilijkheid * 0.008f) * (1f + extra);
        zoneMid = 0.5f;
        zoneSnelheid = 0f;
        visPos = 0.5f;
        visDoel = 0.5f;
        visWissel = 0f;
        voortgang = 0.3f;
        toestand = Toestand.Reel;
        Ui.ReelToon(true);
    }

    void UpdateReel(HengelInfo hengel)
    {
        float dt = Time.deltaTime;
        bool omhoog = Invoer.KlikVast() || Invoer.Vast(Toets.Spatie);
        zoneSnelheid = Mathf.MoveTowards(zoneSnelheid, omhoog ? 1.1f : -1.1f, 5f * dt);
        zoneMid += zoneSnelheid * dt;
        float min = zoneBreed * 0.5f;
        float max = 1f - zoneBreed * 0.5f;
        if (zoneMid < min) { zoneMid = min; zoneSnelheid = 0f; }
        if (zoneMid > max) { zoneMid = max; zoneSnelheid = 0f; }

        visWissel -= dt;
        if (visWissel <= 0f)
        {
            visDoel = Random.value;
            visWissel = Random.Range(0.5f, 1.3f);
        }
        visPos = Mathf.MoveTowards(visPos, visDoel, visSnelheid * dt);

        bool erin = Mathf.Abs(visPos - zoneMid) <= zoneBreed * 0.5f;
        voortgang += (erin ? 0.25f : -0.18f) * dt;
        Ui.ReelZet(zoneMid, zoneBreed, visPos, voortgang);

        Vector3 p = doelPunt;
        p.y = Golf(p) + Mathf.Sin(Time.time * 20f) * 0.1f;
        dobber.position = p;

        if (voortgang >= 1f) Gevangen(hengel);
        else if (voortgang <= 0f)
        {
            Ui.Toast("De lijn knapt! De vis is weg.");
            Intrekken();
        }
    }

    void Gevangen(HengelInfo hengel)
    {
        SpelData d = SpelData.Nu;
        VisInfo v = kandidaat;

        float u = Random.value;
        if (Random.value < hengel.geluk / 200f) u = 0.5f + u * 0.5f;
        Vangst vangst = new Vangst();
        vangst.visId = v.id;
        vangst.lengte = Mathf.Lerp(v.lengteMin, v.lengteMax, u);
        vangst.gewicht = Mathf.Lerp(v.gewichtMin, v.gewichtMax, u);
        vangst.waarde = Mathf.Max(1, Mathf.RoundToInt(v.waarde * (0.75f + 0.5f * u)));
        d.rugzak.Add(vangst);
        bool nieuw = d.Registreer(v.id);

        string melding = v.naam + " (" + VisCatalogus.namen[v.zeldzaam] + ") - " + Mathf.RoundToInt(vangst.lengte) + " cm";
        if (nieuw) melding += "  NIEUW in je journaal!";
        Ui.Toast(melding);

        GameObject tonen = ModelBouwer.MaakVis(v, vangst.lengte);
        tonen.transform.position = speler.Positie + Vector3.up * 3f;
        tonen.AddComponent<Roteren>();
        Destroy(tonen, 3f);

        d.totaalGevangen++;
        SpelData.Melden();
        Intrekken();
    }

    public void Intrekken()
    {
        if (Ui.Nu != null) Ui.ReelToon(false);
        toestand = Toestand.Rust;
        if (dobber != null) dobber.gameObject.SetActive(false);
        if (lijn != null) lijn.enabled = false;
    }

    void LateUpdate()
    {
        if (toestand == Toestand.Rust || dobber == null) return;
        Vector3 begin = top != null ? top.position : speler.Positie + Vector3.up * 1.5f;
        Vector3 eind = dobber.position;
        Vector3 midden = (begin + eind) * 0.5f + Vector3.down * 0.8f;
        lijn.SetPosition(0, begin);
        lijn.SetPosition(1, midden);
        lijn.SetPosition(2, eind);
    }
}
