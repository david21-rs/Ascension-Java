// Places Gosling and Bloch NPCs in the first hub room at runtime.
using UnityEngine;

public static class NPCSpawner
{
    public static void SpawnHubNpcs()
    {
        ProceduralDungeonGenerator generator = Object.FindAnyObjectByType<ProceduralDungeonGenerator>();
        if (generator == null || generator.BuiltRooms.Count == 0)
            return;

        Transform roomRoot = generator.BuiltRooms[0].root;
        RoomLayout layout = generator.BuiltRooms[0].layout;

        Vector3 goslingPos = roomRoot.TransformPoint(new Vector3(-layout.halfWidth * 0.55f, 0f, -layout.halfDepth * 0.35f));
        Vector3 blochPos = roomRoot.TransformPoint(new Vector3(layout.halfWidth * 0.55f, 0f, -layout.halfDepth * 0.35f));

        SpawnNpc("Gosling_NPC", goslingPos, NPCVisualBuilder.NpcStyle.Gosling, "hub_gosling_values", "James Gosling");
        SpawnNpc("Bloch_NPC", blochPos, NPCVisualBuilder.NpcStyle.Bloch, "hub_bloch_magic", "Joshua Bloch");
    }

    private static void SpawnNpc(string objectName, Vector3 position, NPCVisualBuilder.NpcStyle style,
        string dialogueId, string displayName)
    {
        GameObject existing = GameObject.Find(objectName);
        if (existing != null)
            Object.Destroy(existing);

        GameObject npc = new GameObject(objectName);
        npc.transform.position = position;

        NPCVisualBuilder.Apply(npc, style);

        NPCInteractable interact = npc.AddComponent<NPCInteractable>();
        interact.Configure(dialogueId, displayName);
    }
}
