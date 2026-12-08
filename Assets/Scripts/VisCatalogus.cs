using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class VisInfo
{
    public int id;
    public string naam;
    public int zeldzaam;          // 0 = Common ... 5 = Mythical
    public float lengteMin, lengteMax;
    public float gewichtMin, gewichtMax;
    public int waarde;
    public int moeilijkheid;
    public float kans;
    public string[] zones;
    public Color kleur1, kleur2;
    public string vorm;
    public string beschrijving;
}

// Leest Resources/vissen.csv (122 vissen) en kiest welke vis er bijt.
public static class VisCatalogus
{
    public static List<VisInfo> vissen = new List<VisInfo>();
    static Dictionary<int, VisInfo> opId = new Dictionary<int, VisInfo>();

    static readonly string[] engels = { "Common", "Uncommon", "Rare", "Epic", "Legendary", "Mythical" };
    public static readonly string[] namen = { "Gewoon", "Ongewoon", "Zeldzaam", "Episch", "Legendarisch", "Mythisch" };
    public static readonly Color[] kleuren =
    {
        new Color(0.60f, 0.64f, 0.68f), new Color(0.35f, 0.70f, 0.40f), new Color(0.24f, 0.55f, 0.85f),
        new Color(0.61f, 0.35f, 0.82f), new Color(0.94f, 0.63f, 0.13f), new Color(0.91f, 0.27f, 0.48f)
    };

    public static void Laad()
    {
        if (vissen.Count > 0) return;
        TextAsset ta = Resources.Load<TextAsset>("vissen");
        if (ta == null)
        {
            Debug.LogError("vissen.csv niet gevonden in Assets/Resources");
            return;
        }
        string[] regels = ta.text.Split('\n');
        for (int i = 1; i < regels.Length; i++)
        {
            string r = regels[i].Trim();
            if (r == "") continue;
            string[] d = r.Split('|');
            if (d.Length < 15) continue;
            VisInfo v = new VisInfo();
            v.id = int.Parse(d[0]);
            v.naam = d[1];
            v.zeldzaam = System.Array.IndexOf(engels, d[2]);
            v.lengteMin = Kommagetal(d[3]);
            v.lengteMax = Kommagetal(d[4]);
            v.gewichtMin = Kommagetal(d[5]);
            v.gewichtMax = Kommagetal(d[6]);
            v.waarde = int.Parse(d[7]);
            v.moeilijkheid = int.Parse(d[8]);
            v.kans = Kommagetal(d[9]);
            v.zones = d[10].Split(';');
            v.kleur1 = ModelBouwer.Hex(d[11]);
            v.kleur2 = ModelBouwer.Hex(d[12]);
            v.vorm = d[13];
            v.beschrijving = d[14];
            vissen.Add(v);
            opId[v.id] = v;
        }
    }

    static float Kommagetal(string s)
    {
        return float.Parse(s, CultureInfo.InvariantCulture);
    }

    public static VisInfo Zoek(int id)
    {
        VisInfo v;
        opId.TryGetValue(id, out v);
        return v;
    }

    // Kiest een vis uit de zone, gewogen op kans. Geeft null als er niets kan bijten.
    public static VisInfo Kies(string zone, HengelInfo hengel)
    {
        List<VisInfo> kandidaten = new List<VisInfo>();
        List<float> gewichten = new List<float>();
        float totaal = 0f;
        foreach (VisInfo v in vissen)
        {
            if (System.Array.IndexOf(v.zones, zone) < 0) continue;
            if (v.moeilijkheid > hengel.kracht + 8) continue;
            if (v.id == 91 && !DagNacht.Nacht) continue;      // Lightfish alleen 's nachts
            float w = v.kans;
            if (v.zeldzaam >= 2) w *= 1f + hengel.bonus;
            kandidaten.Add(v);
            gewichten.Add(w);
            totaal += w;
        }
        if (kandidaten.Count == 0) return null;

        float worp = Random.value * totaal;
        for (int i = 0; i < kandidaten.Count; i++)
        {
            worp -= gewichten[i];
            if (worp <= 0f) return kandidaten[i];
        }
        return kandidaten[kandidaten.Count - 1];
    }
}
