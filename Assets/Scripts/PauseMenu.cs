using StarterAssets;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static bool Paused;

    FirstPersonController controller;
    BoatController boat;
    CinemachineCamera playerCamera;

    float baseLook;
    float baseBoatLook;
    float sensitivity = 1f;
    float volume = 1f;
    float fov = 60f;
    bool controllerWasOn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        Paused = false;
        Time.timeScale = 1f;
        if (GameObject.Find("PlayerCapsule") == null) return;
        new GameObject("PauseMenu").AddComponent<PauseMenu>();
    }

    void Start()
    {
        controller = FindFirstObjectByType<FirstPersonController>();
        boat = FindFirstObjectByType<BoatController>();
        playerCamera = FindFirstObjectByType<CinemachineCamera>();

        baseLook = controller.RotationSpeed;
        if (boat != null) baseBoatLook = boat.mouseSpeed;
        if (playerCamera != null) fov = playerCamera.Lens.FieldOfView;

        sensitivity = PlayerPrefs.GetFloat("sensitivity", 1f);
        volume = PlayerPrefs.GetFloat("volume", 1f);
        fov = PlayerPrefs.GetFloat("fov", fov);
        ApplySettings();
    }

    void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (Merchant.UIOpen || Merchant.JustClosed) return;

        if (Paused) Resume();
        else Pause();
    }

    void Pause()
    {
        Paused = true;
        Time.timeScale = 0f;
        controllerWasOn = controller.enabled;
        controller.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Resume()
    {
        Paused = false;
        Time.timeScale = 1f;
        controller.enabled = controllerWasOn;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        PlayerPrefs.SetFloat("sensitivity", sensitivity);
        PlayerPrefs.SetFloat("volume", volume);
        PlayerPrefs.SetFloat("fov", fov);
    }

    void ApplySettings()
    {
        controller.RotationSpeed = baseLook * sensitivity;
        if (boat != null) boat.mouseSpeed = baseBoatLook * sensitivity;

        AudioListener.volume = volume;

        if (playerCamera != null)
        {
            LensSettings lens = playerCamera.Lens;
            lens.FieldOfView = fov;
            playerCamera.Lens = lens;
        }
    }

    float DrawSlider(Rect window, float s, string name, string value, float current, float min, float max, float y)
    {
        GUI.Label(new Rect(window.x + 30 * s, window.y + y * s, window.width - 60 * s, 36 * s),
            name + ": " + value,
            UiKit.Label(Mathf.RoundToInt(26 * s), Color.white, TextAnchor.MiddleLeft, true));

        return GUI.HorizontalSlider(new Rect(window.x + 30 * s, window.y + (y + 44) * s, window.width - 60 * s, 30 * s), current, min, max);
    }

    void OnGUI()
    {
        if (!Paused) return;

        float s = Screen.height / 1080f;
        UiKit.Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.6f));

        float w = 560 * s;
        float h = 640 * s;
        Rect window = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);
        UiKit.Fill(window, new Color(0.06f, 0.1f, 0.18f, 0.97f));
        UiKit.Fill(new Rect(window.x, window.y, w, 70 * s), new Color(0.12f, 0.2f, 0.32f));

        GUI.Label(new Rect(window.x + 30 * s, window.y, w, 70 * s), "PAUZE",
            UiKit.Label(Mathf.RoundToInt(36 * s), Color.white, TextAnchor.MiddleLeft, true));

        sensitivity = DrawSlider(window, s, "Gevoeligheid", sensitivity.ToString("0.0") + "x", sensitivity, 0.2f, 3f, 90);
        volume = DrawSlider(window, s, "Volume", Mathf.RoundToInt(volume * 100) + "%", volume, 0f, 1f, 190);
        if (playerCamera != null)
        {
            fov = DrawSlider(window, s, "Gezichtsveld", Mathf.RoundToInt(fov).ToString(), fov, 40f, 100f, 290);
        }
        ApplySettings();

        GUIStyle button = UiKit.Button(Mathf.RoundToInt(28 * s), new Color(0.15f, 0.45f, 0.6f), new Color(0.2f, 0.6f, 0.75f));

        if (GUI.Button(new Rect(window.x + 30 * s, window.y + 400 * s, w - 60 * s, 66 * s), "Verder", button))
        {
            Resume();
        }

        if (GUI.Button(new Rect(window.x + 30 * s, window.y + 490 * s, w - 60 * s, 66 * s), "Afsluiten", button))
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
