using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameState
{
    public const int FishValue = 10;

    public static int Fish { get; private set; }
    public static int Money { get; private set; }
    public static event Action Changed;

    static readonly HashSet<string> owned = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        Fish = 0;
        Money = 0;
        owned.Clear();
        Changed = null;
    }

    public static void AddFish()
    {
        Fish++;
        Changed?.Invoke();
    }

    public static int SellFish(int amount)
    {
        int sold = Mathf.Clamp(amount, 0, Fish);
        Fish -= sold;
        Money += sold * FishValue;
        Changed?.Invoke();
        return sold * FishValue;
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
