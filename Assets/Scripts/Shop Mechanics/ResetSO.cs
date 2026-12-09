using System;
using UnityEngine;

public class ResetSO : MonoBehaviour
{
    // Shop Stat
    [SerializeField] private ShopStatSO shopStatInfo;

    // Inventory SO
    [SerializeField] private InventorySO playerInventory;
    
    [SerializeField] private InventorySO shelf1;
    
    [SerializeField] private InventorySO shelf2;

    public void ResetToDefault()
    {
        shopStatInfo.money = 0;
        shopStatInfo.currentAction = shopStatInfo.maxAction;
        shopStatInfo.currentDay = 1;

        int playerInvLength = playerInventory.inventoryItems.Length;
        Array.Clear(playerInventory.inventoryItems, 0, playerInvLength);

        int shelf1InvLength = shelf1.inventoryItems.Length;
        Array.Clear(shelf1.inventoryItems, 0, shelf1InvLength);

        int shelf2InvLength = shelf2.inventoryItems.Length;
        Array.Clear(shelf2.inventoryItems, 0, shelf2InvLength);
    }

    public void ResetPlayerInventory()
    {
        int playerInvLength = playerInventory.inventoryItems.Length;
        Array.Clear(playerInventory.inventoryItems, 0, playerInvLength);
    }
}
