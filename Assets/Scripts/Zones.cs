using System.Collections.Generic;
using UnityEngine;

// Bepaalt in welke viszone een punt ligt, aan de hand van de FishingZone_* objecten uit FishingZones.fbx.
public static class Zones
{
    class Cirkel
    {
        public string code;
        public float straal;
        public Transform t;
    }

    static List<Cirkel> cirkels = new List<Cirkel>();
    static Transform baken;
    static Transform poel;

    static Dictionary<string, int> prioriteit = new Dictionary<string, int>
    {
        { "HOME", 3 }, { "HARB", 4 }, { "LIGHT", 5 }, { "KELP", 3 }, { "REEF", 4 }, { "OPEN", 1 },
        { "DEEP", 0 }, { "WRECK", 8 }, { "GROTTO", 10 }, { "ABYSS", 9 }, { "TREASURE", 9 }, { "DUCK", 9 }
    };

    static Dictionary<string, string> namen = new Dictionary<string, string>
    {
        { "HOME", "Home Lagoon" }, { "HARB", "Harbor Waters" }, { "LIGHT", "Lighthouse Point" }, { "KELP", "Kelp Rocks" },
        { "REEF", "Sunlit Reefs" }, { "OPEN", "Open Ocean" }, { "DEEP", "The Drop" }, { "WRECK", "Shipwreck Graveyard" },
        { "GROTTO", "Teun's Grotto" }, { "ABYSS", "Serpent's Abyss" }, { "TREASURE", "Treasure Shoal" }, { "DUCK", "Duck Drift" }
    };

    public static void Zoek()
    {
        cirkels.Clear();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (!t.name.StartsWith("FishingZone_")) continue;
            string[] delen = t.name.Split('_');
            if (delen.Length < 4) continue;
            float straal;
            string r = delen[3];
            if (r.Length < 2 || !float.TryParse(r.Substring(1), out straal)) continue;
            Cirkel c = new Cirkel();
            c.code = delen[1];
            c.straal = straal;
            c.t = t;
            cirkels.Add(c);
        }
        GameObject b = GameObject.Find("Sea_Beacon_Center");
        baken = b != null ? b.transform : null;
        GameObject p = GameObject.Find("Cave_Pool_FishingSpot");
        poel = p != null ? p.transform : null;
    }

    static float VlakAfstand(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static bool BijPoel(Vector3 p)
    {
        return poel != null && VlakAfstand(p, poel.position) < 7f;
    }

    public static string ZoneOp(Vector3 p)
    {
        if (BijPoel(p)) return "GROTTO";
        string beste = null;
        int besteGewicht = -1;
        foreach (Cirkel c in cirkels)
        {
            if (VlakAfstand(p, c.t.position) > c.straal) continue;
            int gewicht = prioriteit.ContainsKey(c.code) ? prioriteit[c.code] : 0;
            if (gewicht > besteGewicht)
            {
                besteGewicht = gewicht;
                beste = c.code;
            }
        }
        if (beste != null) return beste;

        Vector3 midden = baken != null ? baken.position : Vector3.zero;
        return VlakAfstand(p, midden) > 330f ? "DEEP" : "OPEN";
    }

    public static string Naam(string code)
    {
        string n;
        if (namen.TryGetValue(code, out n)) return n;
        return code;
    }
}
