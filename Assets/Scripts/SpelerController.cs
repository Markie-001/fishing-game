using UnityEngine;

// Lopen, zwemmen, springen, in en uit de boot stappen en de camera die meedraait.
public class SpelerController : MonoBehaviour
{
    public static SpelerController Nu;

    public CharacterController cc;
    public Transform hand;
    public BootController boot;
    public bool opBoot;
    public float gevoeligheid = 3f;

    float yaw;
    float pitch = 15f;
    float snelheidY;
    Transform cam;
    Transform model;

    public Vector3 Positie
    {
        get { return opBoot && boot != null ? boot.transform.position : transform.position; }
    }

    void Awake()
    {
        Nu = this;
    }

    public void Opzetten(BootController b, Transform camera)
    {
        boot = b;
        cam = camera;
        cc = gameObject.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.stepOffset = 0.4f;
        cc.skinWidth = 0.05f;

        Transform h;
        GameObject m = ModelBouwer.MaakSpeler(out h);
        m.transform.SetParent(transform, false);
        model = m.transform;
        hand = h;
    }

    void Update()
    {
        bool vrij = Ui.PaneelOpen;
        Cursor.lockState = vrij ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = vrij;

        Vector2 muis = Vector2.zero;
        if (!vrij)
        {
            muis = Invoer.Muis();
            yaw += muis.x * gevoeligheid;
            pitch = Mathf.Clamp(pitch - muis.y * gevoeligheid, -15f, 70f);
        }

        if (opBoot) Varen(vrij, muis);
        else Lopen(vrij);
    }

    void Lopen(bool vrij)
    {
        Vector2 inp = vrij ? Vector2.zero : Invoer.Beweging();
        Vector3 richting = Quaternion.Euler(0f, yaw, 0f) * new Vector3(inp.x, 0f, inp.y);
        if (richting.sqrMagnitude > 1f) richting.Normalize();

        float golf = WaterManagement.instance.GetWaveHeight(transform.position.x, transform.position.z);
        bool zwemt = transform.position.y < golf - 0.6f;

        float snelheid = 4.5f;
        if (Invoer.Vast(Toets.Shift)) snelheid = 7f;
        if (zwemt) snelheid = 2.8f;

        if (zwemt)
        {
            float doelY = golf - 1.0f;
            snelheidY = Mathf.Clamp((doelY - transform.position.y) * 3f, -3f, 3f);
        }
        else
        {
            if (cc.isGrounded && snelheidY < 0f) snelheidY = -2f;
            if (!vrij && cc.isGrounded && Invoer.Neer(Toets.Spatie)) snelheidY = 6f;
            snelheidY -= 20f * Time.deltaTime;
        }

        cc.Move((richting * snelheid + Vector3.up * snelheidY) * Time.deltaTime);

        // het model kijkt de kant op waar je loopt, of naar de camera als je vist
        if (Vissen.Nu != null && Vissen.Nu.LijnUit)
        {
            model.rotation = Quaternion.Slerp(model.rotation, Quaternion.Euler(0f, yaw, 0f), 10f * Time.deltaTime);
        }
        else if (richting.sqrMagnitude > 0.01f)
        {
            Quaternion doel = Quaternion.LookRotation(richting);
            model.rotation = Quaternion.Slerp(model.rotation, doel, 12f * Time.deltaTime);
        }
    }

    void Varen(bool vrij, Vector2 muis)
    {
        boot.bestuurd = !vrij && !(Vissen.Nu != null && Vissen.Nu.LijnUit);
        transform.position = boot.zitplek.position;
        model.rotation = Quaternion.Euler(0f, boot.transform.eulerAngles.y, 0f);

        // de camera draait langzaam mee met de boot als je gas geeft
        if (Mathf.Abs(boot.gas) > 0.1f && muis.sqrMagnitude < 0.01f)
        {
            yaw = Mathf.LerpAngle(yaw, boot.transform.eulerAngles.y, Time.deltaTime * 0.8f);
        }
    }

    public void Instappen()
    {
        if (Vissen.Nu != null) Vissen.Nu.Intrekken();
        cc.enabled = false;
        opBoot = true;
        yaw = boot.transform.eulerAngles.y;
    }

    public void Uitstappen()
    {
        if (Vissen.Nu != null) Vissen.Nu.Intrekken();
        boot.bestuurd = false;
        opBoot = false;
        Vector3 plek = boot.transform.position + boot.transform.right * (boot.info.breedte * 0.5f + 1.2f) + Vector3.up * 2.2f;
        transform.position = plek;
        cc.enabled = true;
        snelheidY = 0f;
    }

    void LateUpdate()
    {
        Vector3 doel = opBoot ? boot.transform.position + Vector3.up * 1.5f : transform.position + Vector3.up * 1.6f;
        float afstand = opBoot ? 3f + boot.info.lengte : 4.5f;
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 gewenst = doel - rot * Vector3.forward * afstand;

        RaycastHit hit;
        if (Physics.Linecast(doel, gewenst, out hit, ~0, QueryTriggerInteraction.Ignore))
        {
            gewenst = hit.point + hit.normal * 0.25f;
        }
        cam.position = gewenst;
        cam.rotation = rot;
    }
}
