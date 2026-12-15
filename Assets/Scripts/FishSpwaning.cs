using UnityEngine;

public class TimedSpawner : MonoBehaviour
{
    public GameObject fbx;        // sleep je vissen-FBX hierin
    public float interval = 2f;
    public float radius = 5f;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 1f, interval);
    }

    void Spawn()
    {
        Transform vis = fbx.transform.GetChild(Random.Range(0, fbx.transform.childCount));

        Vector2 offset = Random.insideUnitCircle * radius;
        Vector3 pos = transform.position + new Vector3(offset.x, 0, offset.y);
        Quaternion rot = Quaternion.Euler(0, Random.Range(0f, 360f), 0) * vis.localRotation;

        Instantiate(vis.gameObject, pos, rot);
    }
}