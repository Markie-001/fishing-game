using System.Collections.Generic;
using UnityEngine;

public static class FishModels
{
    static Dictionary<string, GameObject> models;

    static void Load()
    {
        models = new Dictionary<string, GameObject>();
        GameObject all = Resources.Load<GameObject>("Vissen");
        if (all == null) return;

        foreach (Transform t in all.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.StartsWith("Fish_") && t.name.Length > 9 && char.IsDigit(t.name[5]))
                models[t.name.Substring(9)] = t.gameObject;
        }
    }

    public static GameObject Get(string fishName)
    {
        if (models == null) Load();
        GameObject model;
        models.TryGetValue(fishName.Replace(' ', '_'), out model);
        return model;
    }
}
