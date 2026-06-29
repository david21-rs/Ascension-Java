// ScriptableObject describing a collectible item and its effect.
using UnityEngine;

public enum ItemRarity { Common, Uncommon, Rare, Legendary }

[CreateAssetMenu(fileName = "NewItem", menuName = "Syntax Realm/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public ItemRarity rarity = ItemRarity.Common;
    [TextArea(2, 4)] public string flavorDescription;
    [TextArea(2, 4)] public string mechanicalDescription;
    [TextArea(2, 4)] public string javaConceptSummary;
    public string academicSource;
    public Sprite itemSprite;
    public ItemEffect effect;
    public int shopPrice = 25;
}
