// Presents three random unowned items after room clears.
using System.Collections.Generic;
using UnityEngine;

public static class BoonChoiceManager
{
    private static GameDatabase database;
    private static readonly List<ItemData> choiceBuffer = new List<ItemData>(3);

    public static void Initialize(GameDatabase db)
    {
        database = db;
    }

    public static void OfferBoonChoice(System.Action<ItemData> onSelected)
    {
        if (ProceduralDungeonGenerator.IsBusy)
        {
            onSelected?.Invoke(null);
            return;
        }

        if (database == null || database.items == null || database.items.Length == 0)
        {
            onSelected?.Invoke(null);
            return;
        }

        choiceBuffer.Clear();
        HashSet<string> ownedNames = new HashSet<string>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                foreach (ItemData owned in inventory.Items)
                {
                    if (owned != null)
                        ownedNames.Add(owned.itemName);
                }
            }
        }

        List<ItemData> pool = new List<ItemData>();
        foreach (ItemData item in database.items)
        {
            if (item != null && !ownedNames.Contains(item.itemName))
                pool.Add(item);
        }

        if (pool.Count == 0)
            pool.AddRange(database.items);

        int pickCount = Mathf.Min(3, pool.Count);
        for (int i = 0; i < pickCount; i++)
        {
            int idx = Random.Range(0, pool.Count);
            choiceBuffer.Add(pool[idx]);
            pool.RemoveAt(idx);
        }

        if (BoonChoiceUI.Instance == null)
        {
            GameObject obj = new GameObject("BoonChoiceUI");
            obj.AddComponent<BoonChoiceUI>();
        }

        if (BoonChoiceUI.Instance == null)
        {
            onSelected?.Invoke(null);
            return;
        }

        BoonChoiceUI.Instance.PresentChoices(choiceBuffer, onSelected);
    }
}
