using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractiePunt
{
    public Transform doel;
    public Func<string> tekst;
    public Func<bool> actief;
    public Action actie;
    public float straal = 5f;
    public int voorrang = 1;
}

// Kijkt welk punt (NPC, pomp, kist...) het dichtstbij is en voert het uit als je op E drukt.
public class Interactie : MonoBehaviour
{
    static List<InteractiePunt> punten = new List<InteractiePunt>();

    public static void Wis()
    {
        punten.Clear();
    }

    public static void Registreer(Transform doel, string tekst, Func<bool> actief, Action actie, float straal = 5f, int voorrang = 1)
    {
        Registreer(doel, () => tekst, actief, actie, straal, voorrang);
    }

    public static void Registreer(Transform doel, Func<string> tekst, Func<bool> actief, Action actie, float straal = 5f, int voorrang = 1)
    {
        InteractiePunt p = new InteractiePunt();
        p.doel = doel;
        p.tekst = tekst;
        p.actief = actief;
        p.actie = actie;
        p.straal = straal;
        p.voorrang = voorrang;
        punten.Add(p);
    }

    void Update()
    {
        if (Ui.PaneelOpen)
        {
            Ui.ZetPrompt(null);
            return;
        }

        Vector3 speler = SpelerController.Nu.Positie;
        InteractiePunt beste = null;
        float besteAfstand = float.MaxValue;
        foreach (InteractiePunt p in punten)
        {
            if (p.doel == null || !p.doel.gameObject.activeInHierarchy) continue;
            if (p.actief != null && !p.actief()) continue;
            float a = Vector3.Distance(speler, Wereld.Midden(p.doel));
            if (a > p.straal) continue;
            if (beste == null || p.voorrang > beste.voorrang || (p.voorrang == beste.voorrang && a < besteAfstand))
            {
                beste = p;
                besteAfstand = a;
            }
        }

        if (beste == null)
        {
            Ui.ZetPrompt(null);
            return;
        }
        Ui.ZetPrompt(beste.tekst());
        if (Invoer.Neer(Toets.E)) beste.actie();
    }
}
