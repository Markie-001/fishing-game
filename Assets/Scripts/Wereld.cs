using System.Text.RegularExpressions;
using UnityEngine;

// Kleine hulpfuncties om objecten uit de wereld (de eiland-FBX's) terug te vinden.
public static class Wereld
{
    public static Vector3 Midden(Transform t)
    {
        Renderer[] r = t.GetComponentsInChildren<Renderer>();
        if (r.Length == 0) return t.position;
        Bounds b = r[0].bounds;
        for (int i = 1; i < r.Length; i++) b.Encapsulate(r[i].bounds);
        return b.center;
    }

    public static Transform Zoek(string naam)
    {
        GameObject g = GameObject.Find(naam);
        return g != null ? g.transform : null;
    }

    public static string EilandVan(Transform t)
    {
        Transform p = t;
        while (p != null)
        {
            if (p.name.EndsWith("_Island_Root")) return p.name.Split('_')[0];
            p = p.parent;
        }
        return t.name.Split('_')[0];
    }

    // Zoekt de dichtstbijzijnde steiger en geeft een plek in open water vlak voorbij het einde.
    public static Vector3 AanlegPlek(Vector3 nabij)
    {
        Transform beste = null;
        float besteAfstand = float.MaxValue;
        Regex patroon = new Regex("^(Home|Fish|Dealer|Rod|Cave)_(Dock|Marina|Pier|Steiger)[A-Za-z0-9]*$");
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (!patroon.IsMatch(t.name)) continue;
            float a = (Midden(t) - nabij).sqrMagnitude;
            if (a < besteAfstand)
            {
                besteAfstand = a;
                beste = t;
            }
        }
        if (beste == null)
        {
            return new Vector3(nabij.x + 8f, 0.5f, nabij.z + 8f);
        }

        Renderer[] r = beste.GetComponentsInChildren<Renderer>();
        Bounds b = r.Length > 0 ? r[0].bounds : new Bounds(beste.position, Vector3.one);
        for (int i = 1; i < r.Length; i++) b.Encapsulate(r[i].bounds);

        Transform eiland = Zoek(EilandVan(beste) + "_Island_Root");
        Vector3 vanaf = eiland != null ? eiland.position : Vector3.zero;
        Vector3 richting = b.center - vanaf;
        richting.y = 0f;
        if (richting.sqrMagnitude < 0.01f) richting = Vector3.forward;
        richting.Normalize();

        float uitsteek = Mathf.Abs(richting.x) * b.extents.x + Mathf.Abs(richting.z) * b.extents.z;
        Vector3 plek = b.center + richting * (uitsteek + 6f);
        plek.y = 0.5f;
        return plek;
    }
}
