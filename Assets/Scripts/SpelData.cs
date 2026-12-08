using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Vangst
{
    public int visId;
    public float lengte;
    public float gewicht;
    public int waarde;
}

// Alle voortgang van de speler. Wordt als JSON in PlayerPrefs bewaard.
[Serializable]
public class SpelData
{
    public int munten = 150;
    public int hengel = 0;           // de Bamboe Hengel krijg je bij de start
    public int boot = 0;
    public List<int> hengels = new List<int> { 0 };
    public List<int> boten = new List<int> { 0 };

    public List<int> indexIds = new List<int>();
    public List<int> indexAantal = new List<int>();
    public List<Vangst> rugzak = new List<Vangst>();

    public int totaalGevangen = 0;

    public float brandstof = -1f;    // -1 = vol bij de start
    public float uur = 9f;

    const string opslagNaam = "FisherGameOpslag2";
    static SpelData nu;
    public static event Action Veranderd;

    public static SpelData Nu
    {
        get
        {
            if (nu == null) Laad();
            return nu;
        }
    }

    public static void Laad()
    {
        string json = PlayerPrefs.GetString(opslagNaam, "");
        if (json != "")
        {
            nu = JsonUtility.FromJson<SpelData>(json);
        }
        if (nu == null) nu = new SpelData();
    }

    public static void Opslaan()
    {
        if (nu == null) return;
        nu.uur = DagNacht.uur;
        if (BootController.Nu != null) nu.brandstof = BootController.Nu.brandstof;
        PlayerPrefs.SetString(opslagNaam, JsonUtility.ToJson(nu));
        PlayerPrefs.Save();
    }

    public static void NieuwSpel()
    {
        PlayerPrefs.DeleteKey(opslagNaam);
        nu = new SpelData();
        Melden();
    }

    public static void Melden()
    {
        if (Veranderd != null) Veranderd();
    }

    public int Soorten { get { return indexIds.Count; } }

    public bool HeeftHengel(int i) { return hengels.Contains(i); }
    public bool HeeftBoot(int i) { return boten.Contains(i); }

    public void GeefHengel(int i)
    {
        if (!hengels.Contains(i)) hengels.Add(i);
        Melden();
    }

    public bool Betaal(int bedrag)
    {
        if (munten < bedrag) return false;
        munten -= bedrag;
        Melden();
        return true;
    }

    public void Verdien(int bedrag)
    {
        munten += bedrag;
        Melden();
    }

    // Geeft true terug als de soort nieuw is in het journaal.
    public bool Registreer(int id)
    {
        int i = indexIds.IndexOf(id);
        if (i < 0)
        {
            indexIds.Add(id);
            indexAantal.Add(1);
            return true;
        }
        indexAantal[i]++;
        return false;
    }

    public int Aantal(int id)
    {
        int i = indexIds.IndexOf(id);
        if (i < 0) return 0;
        return indexAantal[i];
    }
}
