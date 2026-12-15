using UnityEngine;

public class VisAI : MonoBehaviour
{
    public float bereik = 5f;
    public float snelheid = 2f;
    public vishengel hengel;
    public float lokAfstand = 3f;

    public static int gevangenVissen = 0;   // how many fish you caught
    static VisAI bijtendeVis;               // the one fish that goes for the bait

    Vector3 start, doel;
    bool gevangen;

    void Start()
    {
        start = transform.position;
        start.y = 0.25f;                    // just under the water
        bijtendeVis = null;
        KiesNieuwDoel();
    }

    // Pick a random spot near the start
    void KiesNieuwDoel()
    {
        doel = start + new Vector3(Random.Range(-bereik, bereik), 0, Random.Range(-bereik, bereik));
    }

    void Update()
    {
        if (gevangen) { AanDeHaak(); return; }

        // You and the bait, at the same height as the fish
        Vector3 speler = new Vector3(hengel.hengelTip.position.x, start.y, hengel.hengelTip.position.z);
        Vector3 aas = new Vector3(hengel.dobber.position.x, start.y, hengel.dobber.position.z);

        // 1. Too far from you? Move to the water near you
        if (Vector3.Distance(start, speler) > 25f) Verhuis(speler);

        // 2. Bait lies still AND is close AND no other fish is going for it
        bool aasLigtStil = hengel.inWater && !hengel.trektTerug && hengel.dobber.isKinematic;
        if (aasLigtStil && Vector3.Distance(transform.position, aas) < lokAfstand
            && (bijtendeVis == null || bijtendeVis == this))
        {
            bijtendeVis = this;
            doel = aas;
            if (Vector3.Distance(transform.position, aas) < 0.5f) { Bijt(); return; }
        }
        else
        {
            if (bijtendeVis == this) bijtendeVis = null;                      // bait is gone
            if (Vector3.Distance(transform.position, doel) < 0.3f) KiesNieuwDoel();
        }

        // 3. Swim to the target, with a tail wiggle
        transform.LookAt(doel);
        transform.position = Vector3.MoveTowards(transform.position, doel, snelheid * Time.deltaTime);
        transform.GetChild(0).localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time * 10f) * 12f, 0);
    }

    // Bite! The fish hangs on the bobber
    void Bijt()
    {
        gevangen = true;
        transform.SetParent(hengel.dobber.transform);
        transform.position = hengel.dobber.position + Vector3.down * 0.25f;
        Debug.Log("Beet! Hold right click to reel it in.");
    }

    // On the hook: shake the bobber until you reel it in
    void AanDeHaak()
    {
        if (!hengel.inWater)                // bobber is back at the rod: caught!
        {
            gevangenVissen++;
            Debug.Log("Gevangen! Je hebt nu " + gevangenVissen + " vissen.");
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

    // Jump to a random spot 8 to 15 meters from you
    void Verhuis(Vector3 speler)
    {
        Vector3 plek = speler + Quaternion.Euler(0, Random.Range(0f, 360f), 0) * Vector3.forward * Random.Range(8f, 15f);

        // Ray down from the sky: hits nothing above the water? Then it's water
        if (!Physics.Raycast(plek + Vector3.up * 30, Vector3.down, 30))
        {
            start = plek;
            transform.position = plek;
            KiesNieuwDoel();
        }
    }
}