using UnityEngine;

public class DagNacht : MonoBehaviour
{
    public static float uur = 9f;
    public static bool Nacht { get { return uur < 6f || uur >= 20f; } }

    public Light zon;
    public float dagDuur = 720f;       // seconden voor een volledige dag

    Color dagLucht = new Color(0.55f, 0.62f, 0.72f);
    Color nachtLucht = new Color(0.04f, 0.05f, 0.11f);
    Color dagMist = new Color(0.62f, 0.76f, 0.88f);
    Color nachtMist = new Color(0.03f, 0.05f, 0.1f);

    public static string Tekst()
    {
        int u = Mathf.FloorToInt(uur);
        int m = Mathf.FloorToInt((uur - u) * 60f);
        return u.ToString("00") + ":" + m.ToString("00");
    }

    void Update()
    {
        uur += 24f * Time.deltaTime / dagDuur;
        if (uur >= 24f) uur -= 24f;

        float hoek = (uur - 6f) / 12f * 180f;
        float hoogte = Mathf.Sin(hoek * Mathf.Deg2Rad);
        float licht = Mathf.Clamp01(hoogte * 2f + 0.1f);

        if (zon != null)
        {
            zon.transform.rotation = Quaternion.Euler(hoek, 30f, 0f);
            zon.intensity = Mathf.Clamp01(hoogte * 2f) * 1.1f;
        }
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.Lerp(nachtLucht, dagLucht, licht);
        RenderSettings.fogColor = Color.Lerp(nachtMist, dagMist, licht);
    }
}
