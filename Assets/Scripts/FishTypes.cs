using UnityEngine;

public class FishType
{
    public string name;
    public string rarity;
    public int value;
    public float chance;
    public float size;
}

public static class FishTypes
{
    public static readonly FishType[] All =
    {
        new FishType { name = "Sand Goby", rarity = "Common", value = 10, chance = 12.5f, size = 1.0f },
        new FishType { name = "Common Bream", rarity = "Common", value = 13, chance = 12.5f, size = 1.0f },
        new FishType { name = "Rock Blenny", rarity = "Common", value = 10, chance = 12.5f, size = 1.0f },
        new FishType { name = "Kelp Bass", rarity = "Common", value = 14, chance = 12.5f, size = 1.0f },
        new FishType { name = "Sand Eel", rarity = "Common", value = 10, chance = 12.5f, size = 1.0f },
        new FishType { name = "Bay Anchovy", rarity = "Common", value = 10, chance = 12.5f, size = 1.0f },
        new FishType { name = "Lesser Weever", rarity = "Common", value = 11, chance = 12.5f, size = 1.0f },
        new FishType { name = "Gilthead Seabream", rarity = "Common", value = 14, chance = 12.5f, size = 1.0f },
        new FishType { name = "Atlantic Cod", rarity = "Uncommon", value = 41, chance = 7.5f, size = 1.1f },
        new FishType { name = "Green Moray", rarity = "Uncommon", value = 41, chance = 7.5f, size = 1.1f },
        new FishType { name = "Parrotfish", rarity = "Uncommon", value = 37, chance = 7.5f, size = 1.1f },
        new FishType { name = "Coney Grouper", rarity = "Uncommon", value = 30, chance = 7.5f, size = 1.1f },
        new FishType { name = "Snook", rarity = "Uncommon", value = 39, chance = 7.5f, size = 1.1f },
        new FishType { name = "Red Drum", rarity = "Uncommon", value = 42, chance = 7.5f, size = 1.1f },
        new FishType { name = "Lionfish", rarity = "Rare", value = 90, chance = 3.0f, size = 1.25f },
        new FishType { name = "Flying Fish", rarity = "Rare", value = 85, chance = 3.0f, size = 1.25f },
        new FishType { name = "Atlantic Wolffish", rarity = "Rare", value = 97, chance = 3.0f, size = 1.25f },
        new FishType { name = "Tarpon", rarity = "Rare", value = 114, chance = 3.0f, size = 1.25f },
        new FishType { name = "Clown Triggerfish", rarity = "Rare", value = 95, chance = 3.0f, size = 1.25f },
        new FishType { name = "Lightfish", rarity = "Epic", value = 272, chance = 1.667f, size = 1.5f },
        new FishType { name = "Opah", rarity = "Epic", value = 296, chance = 1.667f, size = 1.5f },
        new FishType { name = "Ghost Shark", rarity = "Epic", value = 280, chance = 1.667f, size = 1.5f },
        new FishType { name = "Atlantic Bluefin Tuna", rarity = "Legendary", value = 939, chance = 0.6f, size = 1.8f },
        new FishType { name = "Manta Ray", rarity = "Legendary", value = 1024, chance = 0.6f, size = 1.8f },
        new FishType { name = "Serpent's Hatchling", rarity = "Mythical", value = 3120, chance = 0.25f, size = 2.2f },
    };

    public static FishType RandomType()
    {
        float total = 0;
        foreach (FishType type in All)
        {
            total += type.chance;
        }

        float pick = Random.Range(0f, total);
        foreach (FishType type in All)
        {
            pick -= type.chance;
            if (pick <= 0) return type;
        }
        return All[0];
    }
}
