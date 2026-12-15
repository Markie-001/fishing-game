using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishRespawner : MonoBehaviour
{
    public float respawnTime = 5f;
    public float spread = 4f;

    GameObject template;
    List<GameObject> fish = new List<GameObject>();
    List<Vector3> spots = new List<Vector3>();
    int wanted;
    int waiting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (FindFirstObjectByType<VisAI>() == null) return;
        new GameObject("FishRespawner").AddComponent<FishRespawner>();
    }

    void Start()
    {
        VisAI[] startFish = FindObjectsByType<VisAI>(FindObjectsSortMode.None);

        foreach (VisAI vis in startFish)
        {
            fish.Add(vis.gameObject);
            spots.Add(vis.transform.position);
        }

        wanted = startFish.Length;
        template = Instantiate(startFish[0].gameObject);
        template.SetActive(false);
    }

    void Update()
    {
        fish.RemoveAll(f => f == null);

        int missing = wanted - fish.Count - waiting;
        for (int i = 0; i < missing; i++)
        {
            waiting++;
            StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        Vector3 spot = spots[Random.Range(0, spots.Count)];
        Vector2 offset = Random.insideUnitCircle * spread;
        Vector3 position = spot + new Vector3(offset.x, 0, offset.y);

        GameObject newFish = Instantiate(template, position, template.transform.rotation);
        newFish.SetActive(true);
        fish.Add(newFish);
        waiting--;
    }
}
