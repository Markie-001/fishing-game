using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class vishengel : MonoBehaviour
{
    public Transform hengel;
    public Transform hengelTip;
    public Rigidbody dobber;
    public float worpKracht = 6f;
    public float terugSnelheid = 6f;
    public bool inWater, trektTerug;

    void Start()
    {
        Collider dobberCollider = dobber.GetComponent<Collider>();
        foreach (Collider c in transform.root.GetComponentsInChildren<Collider>())
        {
            if (c != dobberCollider) Physics.IgnoreCollision(dobberCollider, c);
        }
    }

    void Update()
    {
        if (PauseMenu.Paused || Merchant.UIOpen) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && !inWater)
        {
            inWater = true;
            StartCoroutine(Gooien());
        }

        if (inWater && dobber.position.y < 0.5f)
        {
            dobber.isKinematic = true;
        }

        trektTerug = inWater && Mouse.current.rightButton.isPressed;
        if (!trektTerug) return;

        dobber.isKinematic = true;
        float snelheid = terugSnelheid;
        if (GameState.Owns("Sterke lijn")) snelheid = terugSnelheid * 1.5f;
        float stap = snelheid * Time.deltaTime;
        dobber.position = Vector3.MoveTowards(dobber.position, hengelTip.position, stap);

        if (Vector3.Distance(dobber.position, hengelTip.position) < 0.4f)
        {
            inWater = false;
            dobber.transform.SetParent(hengelTip);
            dobber.transform.localPosition = Vector3.zero;
        }
    }

    IEnumerator Gooien()
    {
        yield return Zwaai(-60, 0.3f);
        yield return Zwaai(0, 0.1f);

        dobber.transform.SetParent(null);
        dobber.isKinematic = false;
        dobber.linearVelocity = Vector3.zero;
        dobber.AddForce((hengelTip.forward + Vector3.up) * worpKracht, ForceMode.Impulse);
    }

    IEnumerator Zwaai(float hoek, float tijd)
    {
        Quaternion begin = hengel.localRotation;
        Quaternion eind = Quaternion.Euler(hoek, 0, 0);

        for (float t = 0; t < tijd; t += Time.deltaTime)
        {
            hengel.localRotation = Quaternion.Lerp(begin, eind, t / tijd);
            yield return null;
        }
        hengel.localRotation = eind;
    }
}