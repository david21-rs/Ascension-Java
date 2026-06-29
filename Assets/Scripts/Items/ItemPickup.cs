// World trigger that adds an item to the player's inventory.
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData itemData;

    public void Configure(ItemData data)
    {
        itemData = data;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory != null && itemData != null)
            inventory.AcquireItem(itemData);

        Destroy(gameObject);
    }
}
