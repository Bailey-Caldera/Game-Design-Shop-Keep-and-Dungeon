using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "Inventory", menuName = "InventorySO/Inventory")]
public class InventorySO : ScriptableObject
{
    public Item[] inventoryItems;

}
