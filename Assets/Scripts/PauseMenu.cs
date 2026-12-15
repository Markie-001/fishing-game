using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static bool Paused;

    FirstPersonController controller;
    BoatController boat;
    float baseLook;
    float baseBoatLook;
    float sensitivity = 1f;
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

        baseLook = controller.RotationSpeed;
        if (boat != null) baseBoatLook = boat.mouseSpeed;

        sensitivity = PlayerPrefs.GetFloat("sensitivity", 1f);
        ApplySensitivity();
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
    }

    void ApplySensitivity()
    {
        controller.RotationSpeed = baseLook * sensitivity;
        if (boat != null) boat.mouseSpeed = baseBoatLook * sensitivity;
    }

    void OnGUI()
    {
        if (!Paused) return;

        float s = Screen.height / 1080f;
        UiKit.Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.6f));

        float w = 560 * s;
        float h = 420 * s;
        Rect window = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);
        UiKit.Fill(window, new Color(0.06f, 0.1f, 0.18f, 0.97f));
        UiKit.Fill(new Rect(window.x, window.y, w, 70 * s), new Color(0.12f, 0.2f, 0.32f));

        GUI.Label(new Rect(window.x + 30 * s, window.y, w, 70 * s), "PAUZE",
            UiKit.Label(Mathf.RoundToInt(36 * s), Color.white, TextAnchor.MiddleLeft, true));

        GUI.Label(new Rect(window.x + 30 * s, window.y + 90 * s, w - 60 * s, 40 * s),
            "Gevoeligheid: " + sensitivity.ToString("0.0") + "x",
            UiKit.Label(Mathf.RoundToInt(28 * s), Color.white, TextAnchor.MiddleLeft, true));

        float newValue = GUI.HorizontalSlider(new Rect(window.x + 30 * s, window.y + 145 * s, w - 60 * s, 30 * s), sensitivity, 0.2f, 3f);
        if (newValue != sensitivity)
        {
            sensitivity = newValue;
            ApplySensitivity();
        }

        GUIStyle button = UiKit.Button(Mathf.RoundToInt(28 * s), new Color(0.15f, 0.45f, 0.6f), new Color(0.2f, 0.6f, 0.75f));

        if (GUI.Button(new Rect(window.x + 30 * s, window.y + 220 * s, w - 60 * s, 66 * s), "Verder", button))
        {
            Resume();
        }

        if (GUI.Button(new Rect(window.x + 30 * s, window.y + 310 * s, w - 60 * s, 66 * s), "Afsluiten", button))
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
