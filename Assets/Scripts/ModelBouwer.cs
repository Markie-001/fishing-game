using System.Collections.Generic;
using UnityEngine;

// Bouwt alle modellen (boten, hengels, vissen, speler) uit eenvoudige vormen: kubussen, cilinders en bollen.
public static class ModelBouwer
{
    static Dictionary<string, Material> materialen = new Dictionary<string, Material>();

    public static Color Hex(string hex)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString(hex, out c)) return c;
        return Color.gray;
    }

    public static Material Mat(Color kleur, float glans = 0.25f)
    {
        string sleutel = ColorUtility.ToHtmlStringRGBA(kleur) + glans;
        Material m;
        if (materialen.TryGetValue(sleutel, out m) && m != null) return m;

        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        m = new Material(s);
        m.color = kleur;
        m.SetFloat("_Smoothness", glans);
        m.SetFloat("_Glossiness", glans);
        materialen[sleutel] = m;
        return m;
    }

    public static Transform Blok(Transform ouder, PrimitiveType soort, Vector3 pos, Vector3 schaal, Color kleur, Vector3 draai = default(Vector3), string naam = "deel")
    {
        GameObject g = GameObject.CreatePrimitive(soort);
        g.name = naam;
        Collider c = g.GetComponent<Collider>();
        if (c != null)
        {
            c.enabled = false;
            Object.Destroy(c);
        }
        g.transform.SetParent(ouder, false);
        g.transform.localPosition = pos;
        g.transform.localEulerAngles = draai;
        g.transform.localScale = schaal;
        g.GetComponent<Renderer>().sharedMaterial = Mat(kleur);
        return g.transform;
    }

    static Transform Kubus(Transform o, Vector3 pos, Vector3 schaal, Color k, Vector3 draai = default(Vector3))
    {
        return Blok(o, PrimitiveType.Cube, pos, schaal, k, draai);
    }

    static Transform Cilinder(Transform o, Vector3 pos, Vector3 schaal, Color k, Vector3 draai = default(Vector3))
    {
        return Blok(o, PrimitiveType.Cylinder, pos, schaal, k, draai);
    }

    // ------------------------------------------------------------ boten

    public static GameObject MaakBoot(int type)
    {
        BootInfo b = Uitrusting.boten[type];
        GameObject root = new GameObject("BootModel");
        Transform t = root.transform;
        float br = b.breedte;
        float le = b.lengte;

        Color wit = Hex("#eeeeee");
        Color donker = Hex("#26262b");
        Color hout = Hex("#7a4e2b");
        Color dek = Hex("#b89462");
        Color glas = Hex("#6fb7d6");

        // romp: een rechte middenbak met een puntige boeg
        float midden = le - br * 0.5f;
        Kubus(t, new Vector3(0, 0.05f, -br * 0.25f), new Vector3(br, 0.8f, midden), b.romp);
        float zijde = br / 1.4142f;
        Kubus(t, new Vector3(0, 0.05f, le * 0.5f - br * 0.5f), new Vector3(zijde, 0.8f, zijde), b.romp, new Vector3(0, 45, 0));
        Kubus(t, new Vector3(0, 0.46f, -br * 0.25f), new Vector3(br * 0.9f, 0.06f, midden * 0.96f), dek);
        Kubus(t, new Vector3(0, 0.46f, le * 0.5f - br * 0.5f), new Vector3(zijde * 0.9f, 0.06f, zijde * 0.9f), dek, new Vector3(0, 45, 0));

        float helmZ = -le * 0.28f;

        switch (type)
        {
            case 0: // roeiboot
                Kubus(t, new Vector3(0, 0.56f, 0.2f), new Vector3(br * 0.9f, 0.08f, 0.35f), hout);
                Kubus(t, new Vector3(0, 0.56f, -le * 0.25f), new Vector3(br * 0.9f, 0.08f, 0.35f), hout);
                Cilinder(t, new Vector3(br * 0.5f + 0.35f, 0.75f, 0.2f), new Vector3(0.04f, 1.0f, 0.04f), hout, new Vector3(0, 0, 65));
                Cilinder(t, new Vector3(-br * 0.5f - 0.35f, 0.75f, 0.2f), new Vector3(0.04f, 1.0f, 0.04f), hout, new Vector3(0, 0, -65));
                helmZ = -le * 0.25f;
                break;

            case 1: // visserssloep
                Kubus(t, new Vector3(0, 1.0f, -le * 0.05f), new Vector3(br * 0.8f, 1.1f, 1.4f), wit);
                Kubus(t, new Vector3(0, 1.62f, -le * 0.05f), new Vector3(br * 0.9f, 0.1f, 1.6f), b.romp);
                Kubus(t, new Vector3(0, 1.1f, -le * 0.05f + 0.72f), new Vector3(br * 0.7f, 0.5f, 0.06f), glas);
                Kubus(t, new Vector3(0, 0.45f, -le * 0.5f - 0.1f), new Vector3(0.3f, 0.7f, 0.3f), donker);
                Cilinder(t, new Vector3(0.5f, 1.8f, -le * 0.05f), new Vector3(0.04f, 0.6f, 0.04f), donker);
                helmZ = -le * 0.36f;
                break;

            case 2: // motorboot
                Kubus(t, new Vector3(0, 0.9f, -le * 0.1f), new Vector3(br * 0.85f, 0.8f, 2.2f), wit);
                Kubus(t, new Vector3(0, 1.36f, -le * 0.1f), new Vector3(br * 0.9f, 0.1f, 2.4f), donker);
                Kubus(t, new Vector3(0, 1.0f, -le * 0.1f + 1.15f), new Vector3(br * 0.75f, 0.55f, 0.06f), glas, new Vector3(-35, 0, 0));
                Kubus(t, new Vector3(br * 0.43f, 0.2f, 0), new Vector3(0.05f, 0.25f, midden * 0.9f), wit);
                Kubus(t, new Vector3(-br * 0.43f, 0.2f, 0), new Vector3(0.05f, 0.25f, midden * 0.9f), wit);
                Kubus(t, new Vector3(0.45f, 0.5f, -le * 0.5f - 0.15f), new Vector3(0.35f, 0.8f, 0.35f), donker);
                Kubus(t, new Vector3(-0.45f, 0.5f, -le * 0.5f - 0.15f), new Vector3(0.35f, 0.8f, 0.35f), donker);
                helmZ = -le * 0.38f;
                break;

            case 3: // kustkotter
                Kubus(t, new Vector3(0, 1.4f, le * 0.12f), new Vector3(br * 0.75f, 1.9f, 2.4f), wit);
                Kubus(t, new Vector3(0, 2.45f, le * 0.12f), new Vector3(br * 0.85f, 0.12f, 2.6f), b.romp);
                Kubus(t, new Vector3(0, 1.8f, le * 0.12f + 1.22f), new Vector3(br * 0.65f, 0.7f, 0.06f), glas);
                Cilinder(t, new Vector3(0, 3.0f, le * 0.05f), new Vector3(0.45f, 0.5f, 0.45f), Hex("#c9382e"));
                Cilinder(t, new Vector3(0, 3.7f, le * 0.2f), new Vector3(0.06f, 1.2f, 0.06f), donker);
                Kubus(t, new Vector3(0, 4.3f, le * 0.2f), new Vector3(1.4f, 0.06f, 0.06f), donker);
                Cilinder(t, new Vector3(br * 0.35f, 1.6f, -le * 0.25f), new Vector3(0.1f, 1.3f, 0.1f), donker);
                Cilinder(t, new Vector3(-br * 0.35f, 1.6f, -le * 0.25f), new Vector3(0.1f, 1.3f, 0.1f), donker);
                Kubus(t, new Vector3(0, 2.75f, -le * 0.25f), new Vector3(br * 0.8f, 0.1f, 0.1f), donker);
                Cilinder(t, new Vector3(0, 0.9f, -le * 0.36f), new Vector3(0.9f, 0.45f, 0.9f), Hex("#e0a040"), new Vector3(0, 0, 90));
                helmZ = -le * 0.12f;
                break;

            default: // luxe jacht
                Kubus(t, new Vector3(0, 1.0f, -le * 0.08f), new Vector3(br * 0.88f, 1.0f, le * 0.45f), wit);
                Kubus(t, new Vector3(0, 1.6f, -le * 0.08f), new Vector3(br * 0.9f, 0.1f, le * 0.47f), Hex("#d8d8d8"));
                Kubus(t, new Vector3(0, 2.1f, -le * 0.14f), new Vector3(br * 0.7f, 0.9f, le * 0.25f), wit);
                Kubus(t, new Vector3(0, 2.6f, -le * 0.14f), new Vector3(br * 0.75f, 0.08f, le * 0.27f), Hex("#2f6fa8"));
                Kubus(t, new Vector3(0, 1.1f, -le * 0.08f + le * 0.226f), new Vector3(br * 0.8f, 0.5f, 0.06f), glas);
                Kubus(t, new Vector3(0, 2.15f, -le * 0.14f + le * 0.126f), new Vector3(br * 0.6f, 0.45f, 0.06f), glas);
                Kubus(t, new Vector3(br * 0.46f, 0.25f, 0), new Vector3(0.05f, 0.14f, midden * 0.95f), Hex("#2f6fa8"));
                Kubus(t, new Vector3(-br * 0.46f, 0.25f, 0), new Vector3(0.05f, 0.14f, midden * 0.95f), Hex("#2f6fa8"));
                Cilinder(t, new Vector3(0, 3.4f, -le * 0.14f), new Vector3(0.05f, 0.8f, 0.05f), donker);
                Kubus(t, new Vector3(0, 0.6f, -le * 0.45f), new Vector3(br * 0.7f, 0.3f, 1.2f), hout);
                helmZ = -le * 0.38f;
                break;
        }

        GameObject zit = new GameObject("Zitplek");
        zit.transform.SetParent(t, false);
        zit.transform.localPosition = new Vector3(0, 0.5f, helmZ);
        return root;
    }

    // ------------------------------------------------------------ hengels

    // De hengel wijst langs de z-as. Het uiteinde is het lege object "Top".
    public static GameObject MaakHengel(int index)
    {
        HengelInfo h = Uitrusting.hengels[index];
        GameObject root = new GameObject("HengelModel");
        Transform t = root.transform;
        Color donker = Hex("#2a2a2e");
        Vector3 liggend = new Vector3(90, 0, 0);

        Cilinder(t, new Vector3(0, 0, 0.1f), new Vector3(0.05f, 0.17f, 0.05f), donker, liggend);
        Cilinder(t, new Vector3(0, 0.0f, 0.85f), new Vector3(0.032f, 0.7f, 0.032f), h.kleur, liggend);
        Cilinder(t, new Vector3(0, 0.0f, 1.95f), new Vector3(0.018f, 0.4f, 0.018f), h.kleur, liggend);
        Cilinder(t, new Vector3(0, -0.08f, 0.3f), new Vector3(0.09f, 0.03f, 0.09f), Hex("#c0c0c0"), new Vector3(0, 0, 90));
        Cilinder(t, new Vector3(0, 0.0f, 0.55f), new Vector3(0.045f, 0.015f, 0.045f), donker, liggend);

        float topZ = 2.35f;
        if (index == Uitrusting.Trident)
        {
            Color metaal = Hex("#27c3b8");
            Cilinder(t, new Vector3(0, 0, 2.5f), new Vector3(0.02f, 0.18f, 0.02f), metaal, liggend);
            Cilinder(t, new Vector3(0.1f, 0, 2.5f), new Vector3(0.015f, 0.17f, 0.015f), metaal, new Vector3(90, 0, 0));
            Cilinder(t, new Vector3(-0.1f, 0, 2.5f), new Vector3(0.015f, 0.17f, 0.015f), metaal, new Vector3(90, 0, 0));
            Kubus(t, new Vector3(0, 0, 2.38f), new Vector3(0.25f, 0.02f, 0.02f), metaal);
            topZ = 2.7f;
        }
        else if (index > 0)
        {
            // hogere hengels krijgen kleurringen en een stralende punt
            Color ring = index == 1 ? Hex("#bfe3ff") : (index == 2 ? Hex("#ffd0a0") : Hex("#e0c8ff"));
            for (int i = 0; i < index; i++)
            {
                Cilinder(t, new Vector3(0, 0, 0.5f + i * 0.45f), new Vector3(0.04f, 0.012f, 0.04f), ring, liggend);
            }
            Blok(t, PrimitiveType.Sphere, new Vector3(0, 0, 2.38f), new Vector3(0.05f, 0.05f, 0.05f), ring);
        }

        GameObject top = new GameObject("Top");
        top.transform.SetParent(t, false);
        top.transform.localPosition = new Vector3(0, 0, topZ);
        return root;
    }

    // ------------------------------------------------------------ vissen

    public static GameObject MaakVis(VisInfo v, float lengteCm)
    {
        float l = Mathf.Clamp(lengteCm / 100f, 0.3f, 2.5f);
        float h = 0.25f;
        float w = 0.18f;
        switch (v.vorm)
        {
            case "flat":
            case "flatfish":
            case "ray":
                h = 0.07f; w = 0.7f; break;
            case "eel":
            case "serpent":
            case "oarfish":
            case "pipefish":
            case "slim":
                h = 0.1f; w = 0.1f; break;
            case "round":
            case "box":
            case "coin":
            case "mola":
            case "compressed":
            case "diamond":
            case "lookdown":
            case "hatchet":
            case "seahorse":
                h = 0.7f; w = 0.14f; break;
            case "shark":
                h = 0.22f; w = 0.22f; break;
        }

        GameObject root = new GameObject("Vis_" + v.naam);
        Transform t = root.transform;
        Blok(t, PrimitiveType.Sphere, Vector3.zero, new Vector3(w * l, h * l, l), v.kleur1);
        Blok(t, PrimitiveType.Sphere, new Vector3(0, -h * l * 0.2f, l * 0.02f), new Vector3(w * l * 0.92f, h * l * 0.55f, l * 0.9f), v.kleur2);
        Kubus(t, new Vector3(0, 0, -l * 0.55f), new Vector3(w * l * 0.12f + 0.01f, h * l * 1.0f, l * 0.2f), v.kleur1);
        if (h > 0.09f)
        {
            Kubus(t, new Vector3(0, h * l * 0.55f, 0), new Vector3(0.02f, h * l * 0.4f, l * 0.3f), v.kleur1);
        }
        float oog = Mathf.Max(0.03f, 0.05f * l);
        Blok(t, PrimitiveType.Sphere, new Vector3(w * l * 0.38f, h * l * 0.12f, l * 0.36f), new Vector3(oog, oog, oog), Color.white);
        Blok(t, PrimitiveType.Sphere, new Vector3(-w * l * 0.38f, h * l * 0.12f, l * 0.36f), new Vector3(oog, oog, oog), Color.white);
        return root;
    }

    // ------------------------------------------------------------ speler

    public static GameObject MaakSpeler(out Transform hand)
    {
        GameObject root = new GameObject("SpelerModel");
        Transform t = root.transform;
        Color huid = Hex("#e0b48a");
        Color shirt = Hex("#d6452f");
        Color broek = Hex("#2d3b57");
        Color pet = Hex("#f2f2f2");

        Kubus(t, new Vector3(0.12f, 0.4f, 0), new Vector3(0.2f, 0.8f, 0.22f), broek);
        Kubus(t, new Vector3(-0.12f, 0.4f, 0), new Vector3(0.2f, 0.8f, 0.22f), broek);
        Kubus(t, new Vector3(0, 1.12f, 0), new Vector3(0.5f, 0.65f, 0.28f), shirt);
        Kubus(t, new Vector3(0.33f, 1.1f, 0.05f), new Vector3(0.14f, 0.55f, 0.16f), shirt, new Vector3(-15, 0, 0));
        Kubus(t, new Vector3(-0.33f, 1.1f, 0.05f), new Vector3(0.14f, 0.55f, 0.16f), shirt, new Vector3(-15, 0, 0));
        Blok(t, PrimitiveType.Sphere, new Vector3(0, 1.65f, 0), new Vector3(0.34f, 0.36f, 0.34f), huid);
        Kubus(t, new Vector3(0, 1.82f, 0.02f), new Vector3(0.36f, 0.08f, 0.38f), pet);
        Kubus(t, new Vector3(0, 1.78f, 0.22f), new Vector3(0.3f, 0.03f, 0.18f), pet);

        GameObject h = new GameObject("Hand");
        h.transform.SetParent(t, false);
        h.transform.localPosition = new Vector3(0.33f, 0.88f, 0.2f);
        hand = h.transform;
        return root;
    }
}
