using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameState
{
    public static int Fish { get; private set; }
    public static int FishWorth { get; private set; }
    public static int Money { get; private set; }
    public static event Action Changed;

    static readonly HashSet<string> owned = new HashSet<string>();
    static readonly Dictionary<string, int> caught = new Dictionary<string, int>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        Fish = 0;
        FishWorth = 0;
        Money = 0;
        owned.Clear();
        caught.Clear();
        Changed = null;
    }

    public static void AddFish(string name, int value)
    {
        Fish++;
        FishWorth += value;

        if (caught.ContainsKey(name)) caught[name]++;
        else caught[name] = 1;

        Changed?.Invoke();
    }

    public static int SellAllFish()
    {
        int gain = FishWorth;
        Money += gain;
        Fish = 0;
        FishWorth = 0;
        caught.Clear();
        Changed?.Invoke();
        return gain;
    }

    public static string Summary()
    {
        if (caught.Count == 0) return "Je hebt geen vissen.";

        string text = "";
        foreach (KeyValuePair<string, int> pair in caught)
        {
            text += pair.Key + " x" + pair.Value + "    ";
        }
        return text;
    }

    public static bool Owns(string item)
    {
        return owned.Contains(item);
    }

    public static bool TryBuy(string item, int price)
    {
        if (owned.Contains(item) || Money < price) return false;
        Money -= price;
        owned.Add(item);
        Changed?.Invoke();
        return true;
    }
}
