using UnityEngine;

public static class MerchantSpawner
{
    struct Spec
    {
        public string name;
        public string marker;
        public MerchantKind kind;
        public ShopItem[] items;
        public Color body;
        public Color hat;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Spawn()
    {
        GameObject player = GameObject.Find("PlayerCapsule");
        if (player == null) return;

        Spec[] specs =
        {
            new Spec
            {
                name = "Ruben", marker = "NPC_Ruben_Spot", kind = MerchantKind.FishBuyer,
                items = new ShopItem[0],
                body = new Color(0.95f, 0.8f, 0.15f), hat = new Color(0.15f, 0.3f, 0.7f)
            },
            new Spec
            {
                name = "Mark", marker = "NPC_Mark_Spot", kind = MerchantKind.Shop,
                items = new[]
                {
                    new ShopItem { name = "Bamboe hengel", price = 50 },
                    new ShopItem { name = "Sterke lijn", price = 120 }
                },
                body = new Color(0.4f, 0.5f, 0.2f), hat = new Color(0.15f, 0.5f, 0.2f)
            },
            new Spec
            {
                name = "Emre", marker = "NPC_Emre_Spot", kind = MerchantKind.Shop,
                items = new[]
                {
                    new ShopItem { name = "Motorboot", price = 400 }
                },
                body = new Color(0.1f, 0.15f, 0.35f), hat = new Color(0.08f, 0.08f, 0.1f)
            }
        };

        for (int i = 0; i < specs.Length; i++)
        {
            Spec spec = specs[i];
            GameObject marker = GameObject.Find(spec.marker);
            GameObject root;

            if (marker != null)
            {
                root = marker;
                if (GameObject.Find("NPC_" + spec.name) == null) BuildNpc(root.transform, spec.body, spec.hat);
            }
            else
            {
                root = new GameObject("NPC_" + spec.name + "_Spot");
                root.transform.position = FallbackPosition(player.transform, i);
                BuildNpc(root.transform, spec.body, spec.hat);
            }

            Vector3 look = player.transform.position - root.transform.position;
            look.y = 0;
            if (marker == null && look.sqrMagnitude > 0.01f) root.transform.rotation = Quaternion.LookRotation(look);

            Merchant merchant = root.AddComponent<Merchant>();
            merchant.merchantName = spec.name;
            merchant.kind = spec.kind;
            merchant.items = spec.items;
        }
    }

    static Vector3 FallbackPosition(Transform player, int index)
    {
        Vector3 forward = player.forward;
        forward.y = 0;
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 pos = player.position + forward * 7f + Vector3.Cross(Vector3.up, forward) * (index - 1) * 4f;

        if (Physics.Raycast(pos + Vector3.up * 30f, Vector3.down, out RaycastHit hit, 80f)) pos.y = hit.point.y;
        else pos.y = player.position.y;
        return pos;
    }

    static void BuildNpc(Transform parent, Color body, Color hat)
    {
        Part(parent, "Counter", new Vector3(0, 0.5f, 0.9f), new Vector3(2.2f, 1f, 0.7f), new Color(0.45f, 0.3f, 0.18f), true);
        Part(parent, "Legs", new Vector3(0, 0.45f, 0), new Vector3(0.5f, 0.9f, 0.3f), new Color(0.2f, 0.2f, 0.25f), false);
        Part(parent, "Body", new Vector3(0, 1.2f, 0), new Vector3(0.7f, 0.8f, 0.4f), body, false);
        Part(parent, "Head", new Vector3(0, 1.8f, 0), new Vector3(0.4f, 0.4f, 0.4f), new Color(0.95f, 0.75f, 0.6f), false);
        Part(parent, "Hat", new Vector3(0, 2.07f, 0), new Vector3(0.46f, 0.14f, 0.46f), hat, false);
    }

    static void Part(Transform parent, string name, Vector3 localPos, Vector3 scale, Color color, bool collide)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;

        Renderer r = part.GetComponent<Renderer>();
        r.material = new Material(r.sharedMaterial) { color = color };

        if (!collide) Object.Destroy(part.GetComponent<Collider>());
    }
}
