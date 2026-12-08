using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

public enum Toets { E, J, Q, Spatie, Escape, Shift, F9, F10, F11, F12 }

// Alle toetsenbord- en muisinvoer van het spel loopt via deze klasse.
// Zo werkt het spel met zowel het oude Input Manager als het nieuwe Input System.
public static class Invoer
{
#if ENABLE_INPUT_SYSTEM
    static KeyControl Zoek(Toets t)
    {
        Keyboard k = Keyboard.current;
        if (k == null) return null;
        switch (t)
        {
            case Toets.E: return k.eKey;
            case Toets.J: return k.jKey;
            case Toets.Q: return k.qKey;
            case Toets.Spatie: return k.spaceKey;
            case Toets.Escape: return k.escapeKey;
            case Toets.Shift: return k.leftShiftKey;
            case Toets.F9: return k.f9Key;
            case Toets.F10: return k.f10Key;
            case Toets.F11: return k.f11Key;
            case Toets.F12: return k.f12Key;
        }
        return null;
    }

    public static bool Neer(Toets t)
    {
        KeyControl c = Zoek(t);
        return c != null && c.wasPressedThisFrame;
    }

    public static bool Vast(Toets t)
    {
        KeyControl c = Zoek(t);
        return c != null && c.isPressed;
    }

    public static Vector2 Beweging()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = 0f;
        float y = 0f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) y += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) y -= 1f;
        return new Vector2(x, y);
    }

    public static Vector2 Muis()
    {
        Mouse m = Mouse.current;
        if (m == null) return Vector2.zero;
        return m.delta.ReadValue() * 0.1f;
    }

    public static bool KlikNeer()
    {
        Mouse m = Mouse.current;
        return m != null && m.leftButton.wasPressedThisFrame;
    }

    public static bool KlikVast()
    {
        Mouse m = Mouse.current;
        return m != null && m.leftButton.isPressed;
    }
#else
    static KeyCode Code(Toets t)
    {
        switch (t)
        {
            case Toets.E: return KeyCode.E;
            case Toets.J: return KeyCode.J;
            case Toets.Q: return KeyCode.Q;
            case Toets.Spatie: return KeyCode.Space;
            case Toets.Escape: return KeyCode.Escape;
            case Toets.Shift: return KeyCode.LeftShift;
            case Toets.F9: return KeyCode.F9;
            case Toets.F10: return KeyCode.F10;
            case Toets.F11: return KeyCode.F11;
            default: return KeyCode.F12;
        }
    }

    public static bool Neer(Toets t) { return Input.GetKeyDown(Code(t)); }
    public static bool Vast(Toets t) { return Input.GetKey(Code(t)); }
    public static Vector2 Beweging() { return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); }
    public static Vector2 Muis() { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); }
    public static bool KlikNeer() { return Input.GetMouseButtonDown(0); }
    public static bool KlikVast() { return Input.GetMouseButton(0); }
#endif
}
