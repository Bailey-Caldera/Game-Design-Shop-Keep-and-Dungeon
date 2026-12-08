using UnityEngine;
using System;
using TMPro;
using System.Collections.Generic;

public class Negotiation : MonoBehaviour
{
    [SerializeField]
    private InventorySO shelf1;
    [SerializeField]
    private InventorySO shelf2;
    [SerializeField]
    private TMP_InputField playerSellPrice;
    [SerializeField]
    private SellingItems sellingItem;

    // Info to remove Item
    private int removeShelfNumber = 0;
    private int removeIndex = 0;

    // Item
    private Item choosenItem;

    public static event Action<int, int> OnRemoveItem;
    public static event Action<int> OnItemPrice;

    private void OnEnable()
    {
        choosenItem = GetItem();
        Debug.Log($"Chosen Item {choosenItem}");
        if (choosenItem != null)
            OnItemPrice?.Invoke(choosenItem.priceValue);
    }

    // Tries to sell item with given chances
    public void AttemptSell()
    {
        
        if (choosenItem == null)
            return;

        // Get player input price and base price
        int itemBasePrice = choosenItem.priceValue;
        string playerInput = playerSellPrice.text;

        // If player enter invalid input, it default to the base price
        int playerPrice = int.TryParse(playerInput, out int result) ? result : itemBasePrice;

        if (sellingItem.SellItem(itemBasePrice, playerPrice))
        {
            RemoveItem(removeShelfNumber, removeIndex);
            choosenItem = null;
        }
    }

    private Item GetItem()
    {
        // Get combine shelf inventory
        var possibleItem = new List<(Item item, int shelfNum, int index)>();

        // Filter shelf 1 for non null values
        for (int i=0; i < shelf1.inventoryItems.Length; i++)
        {
            if (shelf1.inventoryItems[i] != null && shelf1.inventoryItems[i].itemID != null)
                possibleItem.Add((shelf1.inventoryItems[i], 1, i));
        }

        // Filter shelf 2 for non null values
        for (int i = 0; i < shelf2.inventoryItems.Length; i++)
        {
            if (shelf2.inventoryItems[i] != null && shelf2.inventoryItems[i].itemID != null)
                possibleItem.Add((shelf2.inventoryItems[i], 2, i));
        }

        // If both shelf is empty then return null
        if (possibleItem.Count == 0)
            return null;

        // pick a random item on shelf
        int chosenIndex = UnityEngine.Random.Range(0, possibleItem.Count);
        var chosenItem = possibleItem[chosenIndex];

        // remove item from shelf
        removeShelfNumber = chosenItem.shelfNum;
        removeIndex = chosenItem.index;

        return chosenItem.item;
    }


    private void RemoveItem(int shelf, int index)
    {
        OnRemoveItem?.Invoke(shelf, index);
    }
}
