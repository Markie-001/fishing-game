using UnityEngine;

public class VisAI : MonoBehaviour
{
    public float bereik = 5f;
    public float snelheid = 2f;
    public vishengel hengel;
    public float lokAfstand = 3f;
    public string soortNaam = "";
    public string zeldzaamheid = "";
    public int waarde;

    static VisAI bijtendeVis;

    Vector3 start, doel;
    Transform model;
    Quaternion modelRotatie;
    public bool gevangen;

    void Start()
    {
        start = transform.position;
        start.y = 0.25f;
        bijtendeVis = null;
        KiesSoort();
        ZetModel();
        KiesNieuwDoel();
    }

    void KiesSoort()
    {
        if (soortNaam != "") return;

        FishType soort = FishTypes.RandomType();
        soortNaam = soort.name;
        zeldzaamheid = soort.rarity;
        waarde = soort.value;
        transform.localScale *= soort.size;
    }

    void ZetModel()
    {
        model = transform.GetChild(0);
        modelRotatie = model.localRotation;

        GameObject voorbeeld = FishModels.Get(soortNaam);
        if (voorbeeld == null) return;

        Transform nieuw = Instantiate(voorbeeld).transform;
        nieuw.SetParent(transform, false);
        nieuw.localPosition = Vector3.zero;

        Renderer[] delen = nieuw.GetComponentsInChildren<Renderer>();
        if (delen.Length == 0) { Destroy(nieuw.gameObject); return; }

        Bounds grens = delen[0].bounds;
        foreach (Renderer r in delen) grens.Encapsulate(r.bounds);

        float lengte = Mathf.Max(grens.size.x, grens.size.z);
        float schaal = 1.2f / lengte / transform.localScale.x;
        nieuw.localScale = Vector3.one * schaal;

        grens = delen[0].bounds;
        foreach (Renderer r in delen) grens.Encapsulate(r.bounds);
        nieuw.position += transform.position - grens.center;

        model.gameObject.SetActive(false);
        Destroy(model.gameObject);
        model = nieuw;
        modelRotatie = nieuw.localRotation;
    }

    void KiesNieuwDoel()
    {
        doel = start + new Vector3(Random.Range(-bereik, bereik), 0, Random.Range(-bereik, bereik));
    }

    void Update()
    {
        if (gevangen) { AanDeHaak(); return; }

        Vector3 aas = new Vector3(hengel.dobber.position.x, start.y, hengel.dobber.position.z);
        bool aasLigtStil = hengel.inWater && !hengel.trektTerug && hengel.dobber.isKinematic;

        if (aasLigtStil && bijtendeVis == null && Vector3.Distance(transform.position, aas) > 15f)
            KomNaarAas(aas);

        if (aasLigtStil && Vector3.Distance(transform.position, aas) < LokAfstand()
            && (bijtendeVis == null || bijtendeVis == this))
        {
            bijtendeVis = this;
            doel = aas;
            if (Vector3.Distance(transform.position, aas) < 0.5f) { Bijt(); return; }
        }
        else
        {
            if (bijtendeVis == this) bijtendeVis = null;
            if (Vector3.Distance(transform.position, doel) < 0.3f) KiesNieuwDoel();
        }

        transform.LookAt(doel);
        transform.position = Vector3.MoveTowards(transform.position, doel, snelheid * Time.deltaTime);
        model.localRotation = modelRotatie * Quaternion.Euler(0, Mathf.Sin(Time.time * 10f) * 12f, 0);
    }

    float LokAfstand()
    {
        if (GameState.Owns("Bamboe hengel")) return lokAfstand + 2f;
        return lokAfstand;
    }

    void KomNaarAas(Vector3 aas)
    {
        Vector3 weg = aas - hengel.hengelTip.position;
        weg.y = 0;
        start = aas + weg.normalized * (LokAfstand() - 0.5f);
        transform.position = start;
        bijtendeVis = this;
    }

    void Bijt()
    {
        gevangen = true;
        transform.SetParent(hengel.dobber.transform);
        transform.position = hengel.dobber.position + Vector3.down * 0.25f;
        FishHUD.Show("Beet! Houd rechtermuisknop ingedrukt");
    }

    void AanDeHaak()
    {
        if (!hengel.inWater)
        {
            GameState.AddFish(soortNaam, waarde);
            FishHUD.Show(soortNaam + " (" + zeldzaamheid + ")  waarde \u20ac" + waarde);
            bijtendeVis = null;
            Destroy(gameObject);
        }
        else if (!hengel.trektTerug)
        {
            Vector3 d = hengel.dobber.position;
            d.y = 0.3f + Mathf.Sin(Time.time * 15f) * 0.08f;
            hengel.dobber.position = d;
        }
    }
}
