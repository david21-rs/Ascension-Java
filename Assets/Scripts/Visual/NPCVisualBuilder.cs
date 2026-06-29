// Builds primitive mesh rigs for Gosling, Bloch, and Liskov NPCs.
using UnityEngine;

public static class NPCVisualBuilder
{
    public enum NpcStyle { Gosling, Bloch, Liskov }

    public static void Apply(GameObject npc, NpcStyle style)
    {
        Renderer capsule = npc.GetComponent<Renderer>();
        if (capsule != null)
            Object.Destroy(capsule);

        Object.Destroy(npc.GetComponent<CapsuleCollider>());

        CapsuleCollider col = npc.AddComponent<CapsuleCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0f, 0.9f, 0f);
        col.height = 1.8f;
        col.radius = 0.45f;

        GameObject model = new GameObject("NpcModel");
        model.transform.SetParent(npc.transform, false);

        switch (style)
        {
            case NpcStyle.Gosling:
                BuildGosling(model.transform);
                break;
            case NpcStyle.Bloch:
                BuildBloch(model.transform);
                break;
            case NpcStyle.Liskov:
                BuildLiskov(model.transform);
                break;
        }

        npc.AddComponent<NpcIdleAnim>().modelRoot = model.transform;
    }

    private static void BuildGosling(Transform root)
    {
        Material skin = MaterialFactory.CreateCharacterMaterial(new Color(0.88f, 0.74f, 0.62f));
        Material hoodie = MaterialFactory.CreateCharacterMaterial(new Color(0.22f, 0.42f, 0.78f));
        Material hair = MaterialFactory.CreateCharacterMaterial(new Color(0.55f, 0.55f, 0.58f));
        Material pants = MaterialFactory.CreateCharacterMaterial(new Color(0.18f, 0.2f, 0.28f));

        CreatePart(root, "Torso", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0f), new Vector3(0.62f, 0.72f, 0.38f), hoodie);
        CreatePart(root, "Hood", PrimitiveType.Sphere, new Vector3(0f, 1.35f, -0.05f), new Vector3(0.5f, 0.42f, 0.48f), hoodie);
        CreatePart(root, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.42f, 0.05f), new Vector3(0.34f, 0.36f, 0.34f), skin);
        CreatePart(root, "Hair", PrimitiveType.Cube, new Vector3(0f, 1.58f, -0.04f), new Vector3(0.38f, 0.12f, 0.32f), hair);
        CreatePart(root, "Leg_L", PrimitiveType.Cylinder, new Vector3(-0.16f, 0.35f, 0f), new Vector3(0.18f, 0.35f, 0.18f), pants);
        CreatePart(root, "Leg_R", PrimitiveType.Cylinder, new Vector3(0.16f, 0.35f, 0f), new Vector3(0.18f, 0.35f, 0.18f), pants);
        CreatePart(root, "CoffeeMug", PrimitiveType.Cylinder, new Vector3(0.35f, 1.05f, 0.15f),
            new Vector3(0.1f, 0.12f, 0.1f), MaterialFactory.CreateCharacterMaterial(new Color(0.95f, 0.95f, 0.98f)));
    }

    private static void BuildLiskov(Transform root)
    {
        Material skin = MaterialFactory.CreateCharacterMaterial(new Color(0.9f, 0.78f, 0.68f));
        Material coat = MaterialFactory.CreateCharacterMaterial(new Color(0.45f, 0.28f, 0.62f));
        Material accent = MaterialFactory.CreateCharacterMaterial(new Color(0.85f, 0.65f, 1f));

        CreatePart(root, "Torso", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0f), new Vector3(0.58f, 0.74f, 0.34f), coat);
        CreatePart(root, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.45f, 0f), new Vector3(0.36f, 0.38f, 0.36f), skin);
        CreatePart(root, "Hair", PrimitiveType.Cube, new Vector3(0f, 1.6f, -0.02f), new Vector3(0.4f, 0.14f, 0.36f),
            MaterialFactory.CreateCharacterMaterial(new Color(0.72f, 0.62f, 0.48f)));
        CreatePart(root, "Badge", PrimitiveType.Cube, new Vector3(0f, 1.05f, 0.16f), new Vector3(0.18f, 0.18f, 0.04f), accent);
        CreatePart(root, "Leg_L", PrimitiveType.Cylinder, new Vector3(-0.14f, 0.32f, 0f), new Vector3(0.16f, 0.32f, 0.16f), coat);
        CreatePart(root, "Leg_R", PrimitiveType.Cylinder, new Vector3(0.14f, 0.32f, 0f), new Vector3(0.16f, 0.32f, 0.16f), coat);
    }

    private static void BuildBloch(Transform root)
    {
        Material skin = MaterialFactory.CreateCharacterMaterial(new Color(0.86f, 0.72f, 0.6f));
        Material robe = MaterialFactory.CreateCharacterMaterial(new Color(0.82f, 0.48f, 0.14f));
        Material apron = MaterialFactory.CreateCharacterMaterial(new Color(0.92f, 0.9f, 0.82f));

        CreatePart(root, "Body", PrimitiveType.Cylinder, new Vector3(0f, 0.85f, 0f), new Vector3(0.72f, 0.85f, 0.72f), robe);
        CreatePart(root, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.55f, 0f), new Vector3(0.38f, 0.4f, 0.38f), skin);
        CreatePart(root, "Hat", PrimitiveType.Cylinder, new Vector3(0f, 1.82f, 0f), new Vector3(0.5f, 0.08f, 0.5f),
            MaterialFactory.CreateCharacterMaterial(new Color(0.35f, 0.22f, 0.12f)));
        CreatePart(root, "Apron", PrimitiveType.Cube, new Vector3(0f, 0.75f, 0.22f), new Vector3(0.48f, 0.55f, 0.08f), apron);

        GameObject counter = GameObject.CreatePrimitive(PrimitiveType.Cube);
        counter.name = "ShopCounter";
        counter.transform.SetParent(root, false);
        counter.transform.localPosition = new Vector3(0f, 0.55f, 0.75f);
        counter.transform.localScale = new Vector3(1.4f, 0.9f, 0.5f);
        counter.GetComponent<Renderer>().sharedMaterial = MaterialFactory.CreateWallMaterial(new Color(0.35f, 0.25f, 0.15f));
        Object.Destroy(counter.GetComponent<Collider>());
    }

    private static void CreatePart(Transform parent, string name, PrimitiveType type, Vector3 localPos,
        Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = scale;
        Object.Destroy(part.GetComponent<Collider>());
        part.GetComponent<Renderer>().sharedMaterial = material;
    }
}
