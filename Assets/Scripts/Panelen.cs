using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// De inhoud van alle schermen: journaal, pauze, Teun, Mark, Ruben, Emre en de pomp.
public static class Panelen
{
    static Regel R(string tekst, string knop, bool actief, System.Action klik)
    {
        Regel r = new Regel();
        r.tekst = tekst;
        r.knop = knop;
        r.actief = actief;
        r.klik = klik;
        return r;
    }

    static string HengelTekst(int i)
    {
        HengelInfo h = Uitrusting.hengels[i];
        return h.naam + " - kracht " + h.kracht + ", geluk " + h.geluk + ", bonus +" + Mathf.RoundToInt(h.bonus * 100f) + "%";
    }

    // Regel voor een hengel die je al hebt: gebruiken of al in gebruik
    static Regel GebruikRegel(int i)
    {
        SpelData d = SpelData.Nu;
        bool inGebruik = d.hengel == i;
        return R(HengelTekst(i), inGebruik ? "In gebruik" : "Gebruiken", !inGebruik, () =>
        {
            d.hengel = i;
            SpelData.Melden();
            Ui.Toast(Uitrusting.hengels[i].naam + " in je hand.");
        });
    }

    // Regel voor een hengel die je kunt kopen
    static Regel KoopRegel(int i)
    {
        SpelData d = SpelData.Nu;
        HengelInfo h = Uitrusting.hengels[i];
        return R(HengelTekst(i) + " - " + h.prijs + " munten", "Koop", d.munten >= h.prijs, () =>
        {
            if (d.Betaal(h.prijs))
            {
                d.GeefHengel(i);
                d.hengel = i;
                SpelData.Melden();
                Ui.Toast(h.naam + " gekocht!");
            }
        });
    }

    // ------------------------------------------------------------ journaal en pauze

    public static void Journaal()
    {
        Ui.ToonPaneel("Journaal",
            () => "Gevangen soorten: " + SpelData.Nu.Soorten + " / " + VisCatalogus.vissen.Count,
            () =>
            {
                SpelData d = SpelData.Nu;
                List<Regel> lijst = new List<Regel>();
                foreach (VisInfo v in VisCatalogus.vissen)
                {
                    int aantal = d.Aantal(v.id);
                    Regel r = new Regel();
                    if (aantal > 0)
                    {
                        r.tekst = v.naam + "  (" + VisCatalogus.namen[v.zeldzaam] + ", " + v.waarde + " munten)  x" + aantal;
                        r.kleur = VisCatalogus.kleuren[v.zeldzaam];
                    }
                    else
                    {
                        r.tekst = "???";
                        r.kleur = new Color(0.5f, 0.5f, 0.5f);
                    }
                    lijst.Add(r);
                }
                return lijst;
            });
    }

    public static void Pauze()
    {
        Ui.ToonPaneel("Pauze", () => "Het spel wordt automatisch bewaard.",
            () =>
            {
                List<Regel> lijst = new List<Regel>();
                lijst.Add(R("Verder spelen", "Doorgaan", true, () => Ui.SluitPaneel()));
                lijst.Add(R("Voortgang opslaan", "Opslaan", true, () =>
                {
                    SpelData.Opslaan();
                    Ui.Toast("Opgeslagen.");
                }));
                lijst.Add(R("Nieuw spel starten (wist je voortgang)", "Nieuw spel", true, () =>
                {
                    SpelData.NieuwSpel();
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }));
                lijst.Add(R("Spel afsluiten", "Afsluiten", true, () =>
                {
                    SpelData.Opslaan();
                    Application.Quit();
                }));
                return lijst;
            });
    }

    // ------------------------------------------------------------ Teun: de Trident Hengel

    public static void Teun()
    {
        Ui.ToonPaneel("Teun - Trident Hengel",
            () => "Teun: \"Heb je 100.000 munten? Dan verkoop ik je mijn beste hengel.\"",
            () =>
            {
                SpelData d = SpelData.Nu;
                List<Regel> lijst = new List<Regel>();
                if (d.HeeftHengel(Uitrusting.Trident)) lijst.Add(GebruikRegel(Uitrusting.Trident));
                else lijst.Add(KoopRegel(Uitrusting.Trident));
                return lijst;
            });
    }

    // ------------------------------------------------------------ Mark: gewone hengels

    public static void Mark()
    {
        Ui.ToonPaneel("Mark - Bait & Tackle",
            () => "Mark: \"Hengels kopen of wisselen? Zeg het maar.\"",
            () =>
            {
                SpelData d = SpelData.Nu;
                List<Regel> lijst = new List<Regel>();
                for (int i = 0; i < Uitrusting.Trident; i++)
                {
                    if (d.HeeftHengel(i)) lijst.Add(GebruikRegel(i));
                    else lijst.Add(KoopRegel(i));
                }
                if (d.HeeftHengel(Uitrusting.Trident)) lijst.Add(GebruikRegel(Uitrusting.Trident));
                return lijst;
            });
    }

    // ------------------------------------------------------------ Ruben

    public static void Ruben()
    {
        Ui.ToonPaneel("Ruben - Vishandel",
            () => "Ruben: \"Verse vis! Daar geef ik je een eerlijke prijs voor. Nou ja, bijna eerlijk.\"",
            () =>
            {
                SpelData d = SpelData.Nu;
                List<Regel> lijst = new List<Regel>();
                int totaal = 0;
                foreach (Vangst v in d.rugzak) totaal += v.waarde;
                lijst.Add(R("Alles verkopen: " + d.rugzak.Count + " vis voor " + totaal + " munten", "Verkoop alles", d.rugzak.Count > 0, () =>
                {
                    d.Verdien(totaal);
                    d.rugzak.Clear();
                    Ui.Toast("Verkocht voor " + totaal + " munten.");
                }));

                for (int i = 0; i < d.rugzak.Count; i++)
                {
                    Vangst gekozen = d.rugzak[i];
                    VisInfo info = VisCatalogus.Zoek(gekozen.visId);
                    Regel r = new Regel();
                    r.tekst = info.naam + " - " + Mathf.RoundToInt(gekozen.lengte) + " cm, " + gekozen.gewicht.ToString("0.00") + " kg - " + gekozen.waarde + " munten";
                    r.kleur = VisCatalogus.kleuren[info.zeldzaam];
                    r.knop = "Verkoop";
                    r.klik = () =>
                    {
                        d.rugzak.Remove(gekozen);
                        d.Verdien(gekozen.waarde);
                    };
                    lijst.Add(r);
                }
                return lijst;
            });
    }

    // ------------------------------------------------------------ Emre

    public static void Emre()
    {
        Ui.ToonPaneel("Emre - Island Boats",
            () => "Emre: \"Die oude roeiboot van jou? Kom op. Voor een klein bedrag vaar je in stijl!\"\nEen boot die je kiest ligt klaar bij de dichtstbijzijnde steiger.",
            () =>
            {
                SpelData d = SpelData.Nu;
                List<Regel> lijst = new List<Regel>();
                for (int i = 0; i < Uitrusting.boten.Length; i++)
                {
                    int nr = i;
                    BootInfo b = Uitrusting.boten[i];
                    string stats = b.naam + " - snelheid " + b.snelheid + ", tank " + b.tank + " L";
                    if (d.HeeftBoot(i))
                    {
                        bool actief = d.boot == i;
                        lijst.Add(R(stats, actief ? "In gebruik" : "Gebruiken", !actief, () => KiesBoot(nr)));
                    }
                    else
                    {
                        lijst.Add(R(stats + " - " + b.prijs + " munten", "Koop", d.munten >= b.prijs, () =>
                        {
                            if (d.Betaal(b.prijs))
                            {
                                d.boten.Add(nr);
                                KiesBoot(nr);
                                Ui.Toast(b.naam + " gekocht!");
                            }
                        }));
                    }
                }
                return lijst;
            });
    }

    static void KiesBoot(int nr)
    {
        SpelData d = SpelData.Nu;
        BootController boot = BootController.Nu;
        if (SpelerController.Nu.opBoot) SpelerController.Nu.Uitstappen();
        d.boot = nr;
        boot.Bouw(nr);
        Vector3 plek = Wereld.AanlegPlek(SpelerController.Nu.Positie);
        boot.Zet(plek, 0f);
        boot.brandstof = boot.info.tank;
        SpelData.Melden();
    }

    // ------------------------------------------------------------ pomp

    public static void Tanken(Transform pomp)
    {
        SpelData d = SpelData.Nu;
        BootController b = BootController.Nu;
        float leeg = b.info.tank - b.brandstof;
        if (leeg < 1f)
        {
            Ui.Toast("Je tank is al vol.");
            return;
        }
        float literPrijs = 0.5f;
        float liters = Mathf.Min(leeg, d.munten / literPrijs);
        int prijs = Mathf.CeilToInt(liters * literPrijs);
        if (liters < 1f)
        {
            Ui.Toast("Je hebt te weinig munten om te tanken.");
            return;
        }
        d.Betaal(prijs);
        b.brandstof += liters;
        Ui.Toast("Getankt: " + Mathf.RoundToInt(liters) + " liter voor " + prijs + " munten.");
    }
}
