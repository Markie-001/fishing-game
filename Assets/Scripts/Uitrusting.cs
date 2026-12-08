using UnityEngine;

public class HengelInfo
{
    public string naam;
    public int kracht;
    public int geluk;
    public float bonus;
    public int prijs;
    public Color kleur;
    public string tekst;

    public HengelInfo(string naam, int kracht, int geluk, float bonus, int prijs, string kleur, string tekst)
    {
        this.naam = naam;
        this.kracht = kracht;
        this.geluk = geluk;
        this.bonus = bonus;
        this.prijs = prijs;
        this.kleur = ModelBouwer.Hex(kleur);
        this.tekst = tekst;
    }
}

public class BootInfo
{
    public string naam;
    public float snelheid;
    public float draai;
    public float tank;
    public float verbruik;
    public int prijs;
    public float breedte;
    public float lengte;
    public Color romp;
    public string tekst;

    public BootInfo(string naam, float snelheid, float draai, float tank, float verbruik, int prijs, float breedte, float lengte, string romp, string tekst)
    {
        this.naam = naam;
        this.snelheid = snelheid;
        this.draai = draai;
        this.tank = tank;
        this.verbruik = verbruik;
        this.prijs = prijs;
        this.breedte = breedte;
        this.lengte = lengte;
        this.romp = ModelBouwer.Hex(romp);
        this.tekst = tekst;
    }
}

// Alle hengels en boten van het spel. Cijfers komen uit fish_catalog.md.
public static class Uitrusting
{
    public const int Bamboe = 0;
    public const int Trident = 4;

    // Mark verkoopt 0 t/m 3, Teun verkoopt de Trident Hengel
    public static readonly HengelInfo[] hengels = new HengelInfo[]
    {
        new HengelInfo("Bamboe Hengel", 25, 0, 0f, 0, "#c9a24d", "Je eerste hengel."),
        new HengelInfo("Coastline Hengel", 42, 5, 0.10f, 450, "#3d8bd9", "Alle ongewone vis langs de kust."),
        new HengelInfo("Reefrunner Hengel", 60, 12, 0.25f, 2500, "#e0603a", "Zeldzame vis en lichte epische vis."),
        new HengelInfo("Stormcaller Hengel", 78, 20, 0.45f, 7500, "#7a4fd0", "Epische en legendarische vis."),
        new HengelInfo("Trident Hengel", 88, 28, 0.60f, 100000, "#27c3b8", "De beste hengel. Alleen bij Teun."),
    };

    public static readonly BootInfo[] boten = new BootInfo[]
    {
        new BootInfo("Roeiboot", 6f, 1.4f, 60f, 0.25f, 0, 1.5f, 3.4f, "#8a5a33", "Je oude schuit. Traag maar betrouwbaar."),
        new BootInfo("Visserssloep", 11f, 1.2f, 100f, 0.5f, 1500, 2.1f, 5.0f, "#2f6fa8", "Kleine cabine en een buitenboordmotor."),
        new BootInfo("Motorboot", 17f, 1.1f, 160f, 0.9f, 6000, 2.5f, 6.6f, "#c9382e", "Snel en wendbaar."),
        new BootInfo("Kustkotter", 12f, 0.8f, 300f, 1.2f, 15000, 3.6f, 9.0f, "#2e5e4e", "Zware trawler met grote tank."),
        new BootInfo("Luxe Jacht", 24f, 0.9f, 420f, 1.8f, 40000, 3.8f, 11.5f, "#f2f2f2", "De snelste boot van Emre."),
    };
}
