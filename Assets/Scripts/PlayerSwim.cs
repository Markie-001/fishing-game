using System.Reflection;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwim : MonoBehaviour
{
    public float swimSpeed = 2.5f;
    public float diveSpeed = 1.5f;
    public float floatHeight = -1.45f;
    public float enterDepth = 0.9f;
    public float exitDepth = 1.0f;

    FirstPersonController controller;
    CharacterController body;
    FieldInfo verticalVelocity;

    bool swimming;
    float dive;
    float walkSpeed;
    float walkSprint;
    float walkGravity;
    float walkJump;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        GameObject player = GameObject.Find("PlayerCapsule");
        if (player != null && player.GetComponent<PlayerSwim>() == null) player.AddComponent<PlayerSwim>();
    }

    void Awake()
    {
        controller = GetComponent<FirstPersonController>();
        body = GetComponent<CharacterController>();
        verticalVelocity = typeof(FirstPersonController).GetField("_verticalVelocity", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    void LateUpdate()
    {
        if (controller == null || body == null || !controller.enabled || !body.enabled || WaterManagement.instance == null)
        {
            SetSwimming(false);
            return;
        }

        Vector3 pos = transform.position;
        float surface = WaterManagement.instance.GetWaveHeight(pos.x, pos.z);

        if (!swimming && pos.y < surface - enterDepth) SetSwimming(true);
        else if (swimming && controller.Grounded && pos.y > surface - exitDepth) SetSwimming(false);

        if (!swimming) return;

        if (verticalVelocity != null) verticalVelocity.SetValue(controller, 0f);

        float input = 0f;
        if (Keyboard.current.spaceKey.isPressed) input += 1f;
        if (Keyboard.current.leftCtrlKey.isPressed) input -= 1f;
        dive = Mathf.Clamp(dive + input * diveSpeed * Time.deltaTime, -1.5f, 0.8f);

        float targetY = surface + floatHeight + dive;
        float newY = Mathf.MoveTowards(pos.y, targetY, 4f * Time.deltaTime);
        body.Move(new Vector3(0f, newY - pos.y, 0f));
    }

    void SetSwimming(bool value)
    {
        if (swimming == value) return;
        swimming = value;

        if (value)
        {
            walkSpeed = controller.MoveSpeed;
            walkSprint = controller.SprintSpeed;
            walkGravity = controller.Gravity;
            walkJump = controller.JumpHeight;

            controller.MoveSpeed = swimSpeed;
            controller.SprintSpeed = swimSpeed * 1.4f;
            controller.Gravity = 0f;
            controller.JumpHeight = 0f;
            dive = 0f;
        }
        else
        {
            controller.MoveSpeed = walkSpeed;
            controller.SprintSpeed = walkSprint;
            controller.Gravity = walkGravity;
            controller.JumpHeight = walkJump;
        }
    }
}
