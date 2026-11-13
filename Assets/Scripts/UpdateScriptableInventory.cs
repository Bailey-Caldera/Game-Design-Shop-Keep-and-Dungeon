using UnityEngine;

public class UpdateScriptableInventory : MonoBehaviour
{
    [SerializeField]
    private InventorySO inventory;

    private GameObject inventoryGrid;

    private void Awake()
    {
        inventoryGrid = gameObject;

        for (int i = 0; i < inventoryGrid.transform.childCount; i++)
        {
            Transform slot = inventoryGrid.transform.GetChild(i);
            UISlotHandler slotHandler = slot.GetComponent<UISlotHandler>();

            slotHandler.item = inventory.inventoryItems[i];
        }
    }


    // Update the inventory every frame (temporarly)
    void Update()
    {
        for (int i = 0; i < inventoryGrid.transform.childCount; i++)
        {
            Transform slot = inventoryGrid.transform.GetChild(i);
            UISlotHandler slotHandler = slot.GetComponent<UISlotHandler>();

            inventory.inventoryItems[i] = slotHandler.item;
        }
    }
}
