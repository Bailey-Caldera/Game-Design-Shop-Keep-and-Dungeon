using UnityEngine;

public class UpdateScriptableInventory : MonoBehaviour
{
    [SerializeField]
    private InventorySO inventory;

    [SerializeField]
    private GameObject inventoryGrid;
    
    public int inventoryID = 0;

    private void Awake()
    {

        for (int i = 0; i < inventoryGrid.transform.childCount; i++)
        {
            Transform slot = inventoryGrid.transform.GetChild(i);
            UISlotHandler slotHandler = slot.GetComponent<UISlotHandler>();

            slotHandler.item = inventory.inventoryItems[i];
        }
    }

    private void OnEnable()
    {
        Negotiation.OnRemoveItem += RemoveItem;
    }

    private void OnDisable()
    {
        Negotiation.OnRemoveItem -= RemoveItem;
    }

    // Update the inventory every frame (temporarly)
    void Update()
    {
        UpdateInventory();
    }

    
    private void UpdateInventory()
    {
        for (int i = 0; i < inventoryGrid.transform.childCount; i++)
        {
            Transform slot = inventoryGrid.transform.GetChild(i);
            UISlotHandler slotHandler = slot.GetComponent<UISlotHandler>();

            // This code being in update is preventing items from being deleted
            inventory.inventoryItems[i] = slotHandler.item;
        }
    }

    private void RemoveItem(int id, int index)
    {
        // Ensure the right inventory remove the item
        if (inventoryID != id)
            return;

        Transform slot = inventoryGrid.transform.GetChild(index);
        UISlotHandler slotHandler = slot.GetComponent<UISlotHandler>();
        slotHandler.item = null;
    }


}
