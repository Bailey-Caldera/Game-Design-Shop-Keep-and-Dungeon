using UnityEngine;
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

    public static event System.Action<int, int> OnRemoveItem;

    private void Awake()
    {
        Item choosenItem = GetItem();
    }

    // Tries to sell item with given chances
    public void AttemptSell()
    {
        Debug.Log("Attemp sell run before if null");
        Debug.Log($"Chosen Item: {choosenItem}");
        if (choosenItem == null)
            return;
        // Get player input price and attempt selling it
        int itemBasePrice = choosenItem.priceValue;
        string playerInput = playerSellPrice.text;
        if (int.TryParse(playerInput, out int result)) // Success
        {
            sellingItem.SellItem(itemBasePrice, result);
            RemoveItem(removeShelfNumber, removeIndex);
        }
        else // fail
        {
            sellingItem.SellItem(itemBasePrice, itemBasePrice);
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
        int chosenIndex = Random.Range(0, possibleItem.Count);
        var chosenItem = possibleItem[chosenIndex];

        // remove item from shelf
        removeShelfNumber = chosenItem.shelfNum;
        removeIndex = chosenItem.index;

        return chosenItem.item;
    }

    public void RunGetItem()
    {
        choosenItem = GetItem();
    }

    private void RemoveItem(int shelf, int index)
    {
        OnRemoveItem?.Invoke(shelf, index);
    }
}
