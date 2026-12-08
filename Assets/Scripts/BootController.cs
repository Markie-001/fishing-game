using UnityEngine;

// De boot van de speler: drijft met jullie Floater-script en wordt aangedreven met krachten.
public class BootController : MonoBehaviour
{
    public static BootController Nu;

    public Rigidbody rb;
    public BootInfo info;
    public int type;
    public Transform zitplek;
    public float gas;
    public float stuur;
    public float brandstof;
    public bool bestuurd;

    GameObject drijvers;
    GameObject model;
    BoxCollider doos;

    void Awake()
    {
        Nu = this;
        rb = gameObject.AddComponent<Rigidbody>();
        rb.mass = 800f;
        rb.useGravity = false;              // de Floater voegt zelf de zwaartekracht toe
        rb.linearDamping = 0.8f;
        rb.angularDamping = 2.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.centerOfMass = new Vector3(0f, -0.3f, 0f);
    }

    public void Bouw(int nieuwType)
    {
        type = nieuwType;
        info = Uitrusting.boten[type];

        if (model != null)
        {
            model.SetActive(false);
            Destroy(model);
        }
        if (drijvers != null)
        {
            drijvers.SetActive(false);
            Destroy(drijvers);
        }

        model = ModelBouwer.MaakBoot(type);
        model.transform.SetParent(transform, false);
        zitplek = model.transform.Find("Zitplek");

        if (doos == null) doos = gameObject.AddComponent<BoxCollider>();
        doos.center = new Vector3(0f, 0.05f, 0f);
        doos.size = new Vector3(info.breedte, 0.8f, info.lengte);

        // vier drijvers in de hoeken van de romp
        drijvers = new GameObject("Drijvers");
        drijvers.transform.SetParent(transform, false);
        float x = info.breedte * 0.4f;
        float z = info.lengte * 0.36f;
        MaakDrijver(new Vector3(x, 0f, z));
        MaakDrijver(new Vector3(-x, 0f, z));
        MaakDrijver(new Vector3(x, 0f, -z));
        MaakDrijver(new Vector3(-x, 0f, -z));

        if (brandstof > info.tank || brandstof <= 0f) brandstof = info.tank;
    }

    void MaakDrijver(Vector3 plek)
    {
        GameObject g = new GameObject("Drijver");
        g.transform.SetParent(drijvers.transform, false);
        g.transform.localPosition = plek;
        Floater f = g.AddComponent<Floater>();
        f.rigidBody = rb;
        f.floaterCount = 4;
    }

    public void Zet(Vector3 plek, float draaiGraden)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = plek;
        transform.rotation = Quaternion.Euler(0f, draaiGraden, 0f);
    }

    void Update()
    {
        if (!bestuurd || brandstof <= 0f)
        {
            gas = 0f;
            stuur = 0f;
            return;
        }
        Vector2 b = Invoer.Beweging();
        gas = Mathf.Max(b.y, -0.4f);
        stuur = b.x;
        brandstof -= info.verbruik * Mathf.Abs(gas) * Time.deltaTime;
        if (brandstof < 0f) brandstof = 0f;
    }

    void FixedUpdate()
    {
        float golf = WaterManagement.instance.GetWaveHeight(transform.position.x, transform.position.z);
        if (transform.position.y > golf + 0.8f) return;      // boot hangt in de lucht

        Vector3 voor = transform.forward;
        voor.y = 0f;
        voor.Normalize();
        // versnelling = topsnelheid x demping, zodat de boot ongeveer de topsnelheid haalt
        rb.AddForce(voor * gas * info.snelheid * rb.linearDamping, ForceMode.Acceleration);

        float vaart = Mathf.Clamp01(rb.linearVelocity.magnitude / 3f + 0.25f);
        rb.AddTorque(Vector3.up * stuur * info.draai * rb.angularDamping * vaart, ForceMode.Acceleration);
    }
}
