using System.Reflection;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSwim : MonoBehaviour
{
    public float swimSpeed = 3f;
    public float diveSpeed = 3f;
    public float floatHeight = -1.45f;
    public float maxDepth = -25f;
    public float enterDepth = 0.9f;
    public float exitDepth = 1.0f;

    FirstPersonController controller;
    CharacterController body;
    FieldInfo verticalVelocity;

    bool swimming;
    bool underwater;
    float depth;

    float walkSpeed;
    float walkSprint;
    float walkGravity;
    float walkJump;

    Color waterColor = new Color(0.1f, 0.45f, 0.55f);
    CameraClearFlags oldClearFlags;
    Color oldBackground;
    bool oldFog;
    Color oldFogColor;
    float oldFogDensity;
    FogMode oldFogMode;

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
            SetUnderwater(false);
            return;
        }

        Vector3 pos = transform.position;
        float surface = WaterManagement.instance.GetWaveHeight(pos.x, pos.z);

        if (!swimming && pos.y < surface - enterDepth) SetSwimming(true);
        else if (swimming && controller.Grounded && pos.y > surface - exitDepth) SetSwimming(false);

        CheckUnderwater();

        if (!swimming) return;

        if (verticalVelocity != null) verticalVelocity.SetValue(controller, 0f);

        float input = 0f;
        if (Keyboard.current.spaceKey.isPressed) input += 1f;
        if (Keyboard.current.leftCtrlKey.isPressed) input -= 1f;
        if (Keyboard.current.wKey.isPressed && Camera.main != null) input += Camera.main.transform.forward.y;

        depth = Mathf.Clamp(depth + input * diveSpeed * Time.deltaTime, maxDepth, 0.8f);

        float targetY = surface + floatHeight + depth;
        float newY = Mathf.MoveTowards(pos.y, targetY, 6f * Time.deltaTime);
        body.Move(new Vector3(0f, newY - pos.y, 0f));
    }

    void CheckUnderwater()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 eye = cam.transform.position;
        float surface = WaterManagement.instance.GetWaveHeight(eye.x, eye.z);
        SetUnderwater(eye.y < surface);
    }

    void SetUnderwater(bool value)
    {
        if (underwater == value) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        underwater = value;

        if (value)
        {
            oldClearFlags = cam.clearFlags;
            oldBackground = cam.backgroundColor;
            oldFog = RenderSettings.fog;
            oldFogColor = RenderSettings.fogColor;
            oldFogDensity = RenderSettings.fogDensity;
            oldFogMode = RenderSettings.fogMode;

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = waterColor;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = waterColor;
            RenderSettings.fogDensity = 0.03f;
        }
        else
        {
            cam.clearFlags = oldClearFlags;
            cam.backgroundColor = oldBackground;
            RenderSettings.fog = oldFog;
            RenderSettings.fogMode = oldFogMode;
            RenderSettings.fogColor = oldFogColor;
            RenderSettings.fogDensity = oldFogDensity;
        }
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
            depth = 0f;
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
