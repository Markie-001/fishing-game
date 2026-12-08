using UnityEngine;

// Houdt het water-vlak onder de camera, afgerond op de rastergrootte zodat de golven niet schuiven.
public class WaterVolgt : MonoBehaviour
{
    public Transform doel;
    public float cel = 4f;
    public float hoogte = 0f;

    void LateUpdate()
    {
        if (doel == null) return;
        float x = Mathf.Round(doel.position.x / cel) * cel;
        float z = Mathf.Round(doel.position.z / cel) * cel;
        transform.position = new Vector3(x, hoogte, z);
    }
}

// Maakt de zee: een vlak raster met jullie WaterManager (golven) en een groot vlak naar de horizon.
public static class WaterBouwer
{
    public static void Bouw(Transform volg)
    {
        GameObject golven = new GameObject("Golven");
        golven.AddComponent<WaterManagement>();

        int n = 60;
        float cel = 4f;
        float helft = n * cel * 0.5f;

        Vector3[] punten = new Vector3[(n + 1) * (n + 1)];
        for (int z = 0; z <= n; z++)
        {
            for (int x = 0; x <= n; x++)
            {
                punten[z * (n + 1) + x] = new Vector3(x * cel - helft, 0f, z * cel - helft);
            }
        }
        int[] driehoeken = new int[n * n * 6];
        int k = 0;
        for (int z = 0; z < n; z++)
        {
            for (int x = 0; x < n; x++)
            {
                int a = z * (n + 1) + x;
                int b = a + n + 1;
                int c = a + 1;
                int d = b + 1;
                driehoeken[k++] = a; driehoeken[k++] = b; driehoeken[k++] = c;
                driehoeken[k++] = c; driehoeken[k++] = b; driehoeken[k++] = d;
            }
        }
        Mesh mesh = new Mesh();
        mesh.name = "Zee";
        mesh.vertices = punten;
        mesh.triangles = driehoeken;
        mesh.RecalculateNormals();

        GameObject water = new GameObject("Water");
        MeshFilter mf = water.AddComponent<MeshFilter>();
        MeshRenderer mr = water.AddComponent<MeshRenderer>();
        mf.mesh = mesh;
        Material zee = ModelBouwer.Mat(new Color(0.08f, 0.42f, 0.72f, 1f), 0.8f);
        zee.SetFloat("_Cull", 0f);
        mr.sharedMaterial = zee;
        water.AddComponent<WaterManager>();

        WaterVolgt wv = water.AddComponent<WaterVolgt>();
        wv.doel = volg;
        wv.cel = cel;

        // ver vlak tot aan de horizon, net onder de laagste golf
        GameObject ver = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ver.name = "ZeeVer";
        Object.Destroy(ver.GetComponent<Collider>());
        ver.transform.localScale = new Vector3(300f, 1f, 300f);
        ver.transform.position = new Vector3(0f, -1.2f, 0f);
        ver.GetComponent<Renderer>().sharedMaterial = ModelBouwer.Mat(new Color(0.06f, 0.33f, 0.58f, 1f), 0.5f);
        WaterVolgt wv2 = ver.AddComponent<WaterVolgt>();
        wv2.doel = volg;
        wv2.cel = 1f;
        wv2.hoogte = -1.2f;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0035f;
    }
}
