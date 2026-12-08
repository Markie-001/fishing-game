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

    void Update()
    {
        // 1. Uitgooien (linker muisknop)
        if (Mouse.current.leftButton.wasPressedThisFrame && !inWater)
        {
            inWater = true;
            StartCoroutine(Gooien());
        }

        // 2. Drijven: de dobber stopt op het water
        if (inWater && dobber.position.y < 0.5f)
        {
            dobber.isKinematic = true;
        }

        // 3. Terughalen (rechter muisknop ingedrukt houden)
        trektTerug = inWater && Mouse.current.rightButton.isPressed;
        if (!trektTerug) return;

        dobber.isKinematic = true;
        float stap = terugSnelheid * Time.deltaTime;
        dobber.position = Vector3.MoveTowards(dobber.position, hengelTip.position, stap);

        // Is de dobber bij de hengel? Dan zit hij weer vast
        if (Vector3.Distance(dobber.position, hengelTip.position) < 0.4f)
        {
            inWater = false;
            dobber.transform.SetParent(hengelTip);
            dobber.transform.localPosition = Vector3.zero;
        }
    }

    // De werp-animatie
    IEnumerator Gooien()
    {
        yield return Zwaai(-60, 0.3f);   // hengel naar achteren
        yield return Zwaai(0, 0.1f);     // hengel snel naar voren

        // Laat de dobber los en gooi hem weg
        dobber.transform.SetParent(null);
        dobber.isKinematic = false;
        dobber.linearVelocity = Vector3.zero;
        dobber.AddForce((hengelTip.forward + Vector3.up) * worpKracht, ForceMode.Impulse);
    }

    // Draait de hengel elk frame een klein stukje
    IEnumerator Zwaai(float hoek, float tijd)
    {
        Quaternion begin = hengel.localRotation;
        Quaternion eind = Quaternion.Euler(hoek, 0, 0);

        for (float t = 0; t < tijd; t += Time.deltaTime)
        {
            hengel.localRotation = Quaternion.Lerp(begin, eind, t / tijd);
            yield return null;   // wacht op het volgende frame
        }
        hengel.localRotation = eind;
    }
}
