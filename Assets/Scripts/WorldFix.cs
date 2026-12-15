using UnityEngine;
using UnityEngine.Rendering;

public static class WorldFix
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Fix()
    {
        RenderSettings.ambientMode = AmbientMode.Trilinear;
        RenderSettings.ambientSkyColor = new Color(0.6f, 0.7f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.5f, 0.55f, 0.6f);
        RenderSettings.ambientGroundColor = new Color(0.3f, 0.3f, 0.3f);

        Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null && material.HasProperty("_Metallic"))
                {
                    material.SetFloat("_Metallic", 0f);
                }
            }
        }

        Light[] lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Light light in lights)
        {
            if (light.type != LightType.Directional)
            {
                light.intensity = Mathf.Min(light.intensity, 5f);
            }
        }
    }
}
