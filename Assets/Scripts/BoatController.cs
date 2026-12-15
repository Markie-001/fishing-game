using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoatController : MonoBehaviour
{

    public float enginePower = 350f;
    public float turnSpeed = 45f;
    public float boardDistance = 6f;
    public float mouseSpeed = 0.1f;

    Rigidbody rb;
    Transform boat;
    GameObject player;
    GameObject playerCamera;

    bool riding = false;
    float direction;
    float lookUp;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = Vector3.zero;
        boat = transform.Find("Boat");
        player = GameObject.Find("PlayerCapsule");
        playerCamera = GameObject.Find("PlayerCameraRoot");
        direction = transform.eulerAngles.y;
    }

    void Update()
    {

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (riding)
            {
                GetOff();
            }
            else if (PlayerIsClose())
            {
                GetOn();
            }
        }

        if (riding)
        {
            LookAround();
        }
    }

    void FixedUpdate()
    {
        if (riding)
        {
            Sail();
        }

        rb.MoveRotation(Quaternion.Euler(0, direction, 0));
    }

    void Sail()
    {

        if (Keyboard.current.wKey.isPressed && !IsLand(transform.position + BoatFront() * 5))
        {
            rb.AddForce(BoatFront() * enginePower, ForceMode.Acceleration);
        }
        if (Keyboard.current.sKey.isPressed && !IsLand(transform.position - BoatFront() * 9))
        {
            rb.AddForce(-BoatFront() * enginePower, ForceMode.Acceleration);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            direction -= turnSpeed * Time.deltaTime;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            direction += turnSpeed * Time.deltaTime;
        }
    }

    void GetOn()
    {
        riding = true;
        lookUp = 0;

        player.GetComponent<FirstPersonController>().enabled = false;
        player.GetComponent<CharacterController>().enabled = false;

        player.transform.SetParent(transform);
        player.transform.position = transform.position + Vector3.up * 1.2f;
        player.transform.rotation = Quaternion.LookRotation(BoatFront());
    }

    void GetOff()
    {
        riding = false;

        player.transform.SetParent(null);

        player.GetComponent<CharacterController>().enabled = true;
        player.GetComponent<FirstPersonController>().enabled = true;
    }

    void LookAround()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseSpeed;

        player.transform.Rotate(0, mouse.x, 0);

        lookUp = Mathf.Clamp(lookUp - mouse.y, -80, 80);
        playerCamera.transform.localRotation = Quaternion.Euler(lookUp, 0, 0);
    }

    bool PlayerIsClose()
    {
        return Vector3.Distance(player.transform.position, transform.position) < boardDistance;
    }

    Vector3 BoatFront()
    {
        return -boat.up;
    }

    bool IsLand(Vector3 spot)
    {
        RaycastHit hit;
        if (Physics.Raycast(spot + Vector3.up * 20, Vector3.down, out hit, 40))
        {
            return hit.point.y > 0;
        }
        return false;
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;

        if (riding)
        {
            GUI.Label(new Rect(20, 20, 600, 40), "W/S = sail   A/D = turn   E = get off");
        }
        else if (PlayerIsClose())
        {
            GUI.Label(new Rect(20, 20, 600, 40), "Press E to ride the boat");
        }
    }
}