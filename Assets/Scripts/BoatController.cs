using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoatController : MonoBehaviour
{
    public float maxSpeed = 14f;
    public float reverseSpeed = 5f;
    public float acceleration = 5f;
    public float braking = 3f;
    public float turnSpeed = 55f;
    public float boardDistance = 6f;
    public float mouseSpeed = 0.1f;

    Rigidbody rb;
    Transform boat;
    GameObject player;
    GameObject playerCamera;

    bool riding = false;
    float direction;
    float lookUp;
    float speed;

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
        if (PauseMenu.Paused) return;

        if (Keyboard.current.eKey.wasPressedThisFrame && !Merchant.UIOpen)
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
        float gas = 0;
        float steer = 0;

        if (riding)
        {
            if (Keyboard.current.wKey.isPressed) gas += 1;
            if (Keyboard.current.sKey.isPressed) gas -= 1;
            if (Keyboard.current.dKey.isPressed) steer += 1;
            if (Keyboard.current.aKey.isPressed) steer -= 1;
        }

        float targetSpeed = 0;
        if (gas > 0) targetSpeed = maxSpeed;
        if (gas < 0) targetSpeed = -reverseSpeed;

        float change = braking;
        if (gas != 0) change = acceleration;
        speed = Mathf.MoveTowards(speed, targetSpeed, change * Time.fixedDeltaTime);

        if (speed > 0 && IsLand(transform.position + BoatFront() * 5)) speed = 0;
        if (speed < 0 && IsLand(transform.position - BoatFront() * 9)) speed = 0;

        float grip = Mathf.Clamp01(Mathf.Abs(speed) / 4f);
        direction += steer * turnSpeed * grip * Mathf.Sign(speed) * Time.fixedDeltaTime;

        Vector3 velocity = rb.linearVelocity;
        Vector3 wanted = BoatFront() * speed;
        velocity.x = Mathf.Lerp(velocity.x, wanted.x, 3 * Time.fixedDeltaTime);
        velocity.z = Mathf.Lerp(velocity.z, wanted.z, 3 * Time.fixedDeltaTime);
        rb.linearVelocity = velocity;

        rb.MoveRotation(Quaternion.Euler(0, direction, 0));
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
            GUI.Label(new Rect(20, 60, 600, 40), "Speed: " + Mathf.Round(Mathf.Abs(speed) * 3.6f) + " km/h");
        }
        else if (PlayerIsClose())
        {
            GUI.Label(new Rect(20, 20, 600, 40), "Press E to ride the boat");
        }
    }
}
