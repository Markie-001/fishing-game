using UnityEngine;

public static class MerchantSpawner
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Spawn()
    {
        AddMerchant("NPC_Ruben_Spot", "Ruben", MerchantKind.FishBuyer, new ShopItem[0]);

        AddMerchant("NPC_Mark_Spot", "Mark", MerchantKind.Shop, new[]
        {
            new ShopItem { name = "Bamboe hengel", price = 50 },
            new ShopItem { name = "Sterke lijn", price = 120 }
        });

        AddMerchant("NPC_Emre_Spot", "Emre", MerchantKind.Shop, new[]
        {
            new ShopItem { name = "Motorboot", price = 400 }
        });
    }

    static void AddMerchant(string spotName, string merchantName, MerchantKind kind, ShopItem[] items)
    {
        GameObject spot = GameObject.Find(spotName);
        if (spot == null) return;

        Merchant merchant = spot.AddComponent<Merchant>();
        merchant.merchantName = merchantName;
        merchant.kind = kind;
        merchant.items = items;
    }
}
