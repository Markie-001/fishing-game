using UnityEngine;

// Part 1 (VisAI) + Part 3 (Happen) from lesson 4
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

        // Where is the bait? (at the same height as the fish)
        Vector3 aas = new Vector3(hengel.dobber.position.x, start.y, hengel.dobber.position.z);
        bool aasLigtStil = hengel.inWater && !hengel.trektTerug && hengel.dobber.isKinematic;

        // 1. Bait landed far away from all fish? This fish swims in from behind the bobber
        if (aasLigtStil && bijtendeVis == null && Vector3.Distance(transform.position, aas) > 15f)
            KomNaarAas(aas);

        // 2. Bait lies still AND is close AND no other fish is going for it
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

    // Put the fish a bit behind the bobber (seen from you), so it can swim to it
    void KomNaarAas(Vector3 aas)
    {
        Vector3 weg = aas - hengel.hengelTip.position;   // direction from you to the bobber
        weg.y = 0;
        start = aas + weg.normalized * (lokAfstand - 0.5f);
        transform.position = start;
        bijtendeVis = this;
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
}
