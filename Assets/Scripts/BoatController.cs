using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

// This script goes on BoatRoot
public class BoatController : MonoBehaviour
{
    // You can change these numbers in the Inspector
    public float enginePower = 350f;   // how fast the boat sails
    public float turnSpeed = 45f;      // how fast the boat turns
    public float boardDistance = 6f;   // how close you must be to get on
    public float mouseSpeed = 0.1f;    // how fast you look around

    Rigidbody rb;             // makes the boat move
    Transform boat;           // the boat model
    GameObject player;        // you
    GameObject playerCamera;  // your eyes

    bool riding = false;      // are you on the boat?
    float direction;          // which way the boat points (in degrees)
    float lookUp;             // how far you look up or down

    // Runs once, when the game starts
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = Vector3.zero;   // keeps the boat from drifting away
        boat = transform.Find("Boat");
        player = GameObject.Find("PlayerCapsule");
        playerCamera = GameObject.Find("PlayerCameraRoot");
        direction = transform.eulerAngles.y;
    }

    // Runs every frame
    void Update()
    {
        // Press E to get on or off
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

    // Runs at a steady speed. Use this one for physics (moving a Rigidbody)
    void FixedUpdate()
    {
        if (riding)
        {
            Sail();
        }

        // Point the boat the right way and keep it flat, so it can't tip over
        rb.MoveRotation(Quaternion.Euler(0, direction, 0));
    }

    void Sail()
    {
        // W and S push the boat, but not onto land
        if (Keyboard.current.wKey.isPressed && !IsLand(transform.position + BoatFront() * 5))
        {
            rb.AddForce(BoatFront() * enginePower, ForceMode.Acceleration);
        }
        if (Keyboard.current.sKey.isPressed && !IsLand(transform.position - BoatFront() * 9))
        {
            rb.AddForce(-BoatFront() * enginePower, ForceMode.Acceleration);
        }

        // A and D turn the boat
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

        // Turn off walking
        player.GetComponent<FirstPersonController>().enabled = false;
        player.GetComponent<CharacterController>().enabled = false;

        // Stick the player to the boat, so they move together
        player.transform.SetParent(transform);
        player.transform.position = transform.position + Vector3.up * 1.2f;
        player.transform.rotation = Quaternion.LookRotation(BoatFront());
    }

    void GetOff()
    {
        riding = false;

        // Let go of the boat
        player.transform.SetParent(null);

        // Turn walking back on
        player.GetComponent<CharacterController>().enabled = true;
        player.GetComponent<FirstPersonController>().enabled = true;
    }

    void LookAround()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseSpeed;

        // Left and right
        player.transform.Rotate(0, mouse.x, 0);

        // Up and down (Clamp stops you from looking too far)
        lookUp = Mathf.Clamp(lookUp - mouse.y, -80, 80);
        playerCamera.transform.localRotation = Quaternion.Euler(lookUp, 0, 0);
    }

    // Is the player near the boat?
    bool PlayerIsClose()
    {
        return Vector3.Distance(player.transform.position, transform.position) < boardDistance;
    }

    // Where is the front of the boat?
    // (The model was imported sideways, so its "down" is the front)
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

    // Shows text on the screen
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