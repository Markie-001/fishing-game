using UnityEngine;

// Zet het hele spel in elkaar zodra de scene start: water, licht, speler, boot, menu's en interactiepunten.
public class SpelStarter : MonoBehaviour
{
    Camera cam;
    BootController boot;
    float opslagTimer;

    void Start()
    {
        SpelData.Laad();
        VisCatalogus.Laad();
        DagNacht.uur = SpelData.Nu.uur;
        SpelData.Veranderd += SpelData.Opslaan;

        ZetCameraEnLicht();
        Zones.Zoek();
        WaterBouwer.Bouw(cam.transform);
        Ui.Bouw();
        MaakBoot();
        MaakSpeler();
        Interactiepunten();
    }

    void OnDestroy()
    {
        SpelData.Veranderd -= SpelData.Opslaan;
    }

    void ZetCameraEnLicht()
    {
        cam = Camera.main;
        if (cam == null)
        {
            GameObject c = new GameObject("Main Camera");
            c.tag = "MainCamera";
            cam = c.AddComponent<Camera>();
            c.AddComponent<AudioListener>();
        }
        cam.farClipPlane = 1500f;

        Light zon = null;
        foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional)
            {
                zon = l;
                break;
            }
        }
        if (zon == null)
        {
            GameObject g = new GameObject("Zon");
            zon = g.AddComponent<Light>();
            zon.type = LightType.Directional;
        }
        RenderSettings.sun = zon;
        DagNacht dn = gameObject.AddComponent<DagNacht>();
        dn.zon = zon;
    }

    void MaakBoot()
    {
        GameObject g = new GameObject("Boot");
        boot = g.AddComponent<BootController>();
        SpelData d = SpelData.Nu;
        boot.Bouw(d.boot);
        if (d.brandstof >= 0f) boot.brandstof = Mathf.Min(d.brandstof, boot.info.tank);
        boot.Zet(Wereld.AanlegPlek(StartPlek()), 0f);
    }

    Vector3 StartPlek()
    {
        Transform sp = Wereld.Zoek("Player_Spawn");
        return sp != null ? sp.position : new Vector3(0f, 3f, 0f);
    }

    void MaakSpeler()
    {
        Transform oud = Wereld.Zoek("Player_Model");
        if (oud != null) oud.gameObject.SetActive(false);

        GameObject g = new GameObject("Speler");
        g.transform.position = StartPlek() + Vector3.up * 0.3f;
        SpelerController sc = g.AddComponent<SpelerController>();
        sc.Opzetten(boot, cam.transform);
        g.AddComponent<Vissen>();
        g.AddComponent<Interactie>();
    }

    void Interactiepunten()
    {
        Interactie.Wis();
        // de vier NPC's
        Persoon("NPC_Teun_Spot", "E - Praat met Teun", Panelen.Teun);
        Persoon("NPC_Mark_Spot", "E - Praat met Mark (hengels)", Panelen.Mark);
        Persoon("NPC_Ruben_Spot", "E - Praat met Ruben (vis verkopen)", Panelen.Ruben);
        Persoon("NPC_Emre_Spot", "E - Praat met Emre (boten)", Panelen.Emre);

        // brandstofpompen
        foreach (Transform t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (!t.name.Contains("FuelPump")) continue;
            if (t.parent != null && t.parent.name.Contains("FuelPump")) continue;
            Transform pomp = t;
            Interactie.Registreer(pomp, "E - Tanken (0,5 munten per liter)", null, () => Panelen.Tanken(pomp), 9f, 1);
        }

        // in en uit de boot
        Interactie.Registreer(boot.transform, "E - Stap in de boot", () => !SpelerController.Nu.opBoot, () => SpelerController.Nu.Instappen(), 9f, 0);
        Interactie.Registreer(boot.transform, "E - Stap uit de boot", () => SpelerController.Nu.opBoot, () => SpelerController.Nu.Uitstappen(), 999f, 0);
    }

    void Persoon(string spot, string tekst, System.Action open)
    {
        Transform t = Wereld.Zoek(spot);
        if (t == null)
        {
            Debug.LogWarning("Object niet gevonden: " + spot);
            return;
        }
        Interactie.Registreer(t, tekst, null, open, 6f);
    }

    void Update()
    {
        opslagTimer += Time.deltaTime;
        if (opslagTimer > 20f)
        {
            opslagTimer = 0f;
            SpelData.Nu.brandstof = boot.brandstof;
            SpelData.Opslaan();
        }

#if UNITY_EDITOR
        // testtoetsen voor tijdens het bouwen
        SpelData d = SpelData.Nu;
        if (Invoer.Neer(Toets.F9)) { d.Verdien(10000); }
                if (Invoer.Neer(Toets.F11))
        {
            foreach (VisInfo v in VisCatalogus.vissen) d.Registreer(v.id);
            SpelData.Melden();
        }
        if (Invoer.Neer(Toets.F12)) { d.uur = 22f; DagNacht.uur = 22f; }
#endif
    }

    void OnApplicationQuit()
    {
        if (boot != null) SpelData.Nu.brandstof = boot.brandstof;
        SpelData.Opslaan();
    }
}
