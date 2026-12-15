using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class FishRespawner : MonoBehaviour
{
    public int extraSpots = 40;
    public float worldRadius = 350f;
    public float loadDistance = 70f;
    public float unloadDistance = 90f;
    public int maxActiveFish = 25;
    public float respawnTime = 5f;

    class Spot
    {
        public Vector3 position;
        public GameObject fish;
        public bool hasFish;
        public float respawnAt;
    }

    List<Spot> spots = new List<Spot>();
    GameObject template;
    Transform player;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (FindFirstObjectByType<VisAI>() == null) return;
        new GameObject("FishRespawner").AddComponent<FishRespawner>();
    }

    void Start()
    {
        VisAI[] startFish = FindObjectsByType<VisAI>(FindObjectsSortMode.None);
        Vector3 center = Vector3.zero;

        foreach (VisAI vis in startFish)
        {
            Spot spot = new Spot();
            spot.position = vis.transform.position;
            spot.fish = vis.gameObject;
            spot.hasFish = true;
            spots.Add(spot);
            center += spot.position;
        }
        center /= startFish.Length;

        template = Instantiate(startFish[0].gameObject);
        template.SetActive(false);

        AddWaterSpots(center);
        InvokeRepeating(nameof(CheckSpots), 0.5f, 0.5f);
    }

    void AddWaterSpots(Vector3 center)
    {
        int added = 0;
        for (int tries = 0; tries < extraSpots * 10 && added < extraSpots; tries++)
        {
            Vector2 offset = Random.insideUnitCircle * worldRadius;
            Vector3 position = new Vector3(center.x + offset.x, 0.25f, center.z + offset.y);

            if (IsLand(position)) continue;

            Spot spot = new Spot();
            spot.position = position;
            spots.Add(spot);
            added++;
        }
    }

    bool IsLand(Vector3 position)
    {
        RaycastHit hit;
        if (Physics.Raycast(position + Vector3.up * 50, Vector3.down, out hit, 100))
        {
            return hit.point.y > 1f;
        }
        return false;
    }

    void CheckSpots()
    {
        if (player == null)
        {
            GameObject found = GameObject.Find("PlayerCapsule");
            if (found == null) return;
            player = found.transform;
        }

        int active = 0;
        foreach (Spot spot in spots)
        {
            if (spot.hasFish && spot.fish != null) active++;
        }

        foreach (Spot spot in spots)
        {
            if (spot.hasFish && spot.fish == null)
            {
                spot.hasFish = false;
                spot.respawnAt = Time.time + respawnTime;
                continue;
            }

            Vector3 away = player.position - spot.position;
            away.y = 0;
            float distance = away.magnitude;

            if (spot.hasFish)
            {
                bool onHook = spot.fish.GetComponent<VisAI>().gevangen;
                if (distance > unloadDistance && !onHook)
                {
                    Destroy(spot.fish);
                    spot.hasFish = false;
                    active--;
                }
            }
            else if (distance < loadDistance && Time.time >= spot.respawnAt && active < maxActiveFish)
            {
                spot.fish = Instantiate(template, spot.position, template.transform.rotation);
                spot.fish.SetActive(true);
                spot.hasFish = true;
                active++;
            }
        }
    }
}
