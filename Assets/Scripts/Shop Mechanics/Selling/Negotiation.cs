using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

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

    public static event System.Action<int, int> OnRemoveItem;

    // Tries to sell item with given chances
    public void AttemptSell()
    {
        Item choosenItem = GetItem();
        if (choosenItem == null)
            return;

        // Get player input price and attempt selling it
        int itemBasePrice = choosenItem.priceValue;
        string playerInput = playerSellPrice.text;
        if (int.TryParse(playerInput, out int result))
        {
            sellingItem.SellItem(itemBasePrice, result);
            RemoveItem(removeShelfNumber, removeIndex);
        }
        else
        {
            sellingItem.SellItem(itemBasePrice, itemBasePrice);
        }
    }

    private Item GetItem()
    {
        // Get combine shelf inventory and remove null values
        Item[] possibleItems = shelf1.inventoryItems.Concat(shelf2.inventoryItems).ToArray();
        Item[] cleanPossibleItems = possibleItems.Where(x  => x != null).ToArray();

        // check if the shelf aren't empty
        int choosenIndex = 0;
        if (cleanPossibleItems.Length > 0)
        {
            choosenIndex = Random.Range(0, cleanPossibleItems.Length);
            
            // store info to remove item
            for(int i=0; i<possibleItems.Length; i++)
            {
                if (possibleItems[i].itemID == null)
                    continue;

                if (possibleItems[i].itemID == cleanPossibleItems[choosenIndex].itemID)
                {
                    removeIndex = i;
                    break;
                }
            }

            if (removeIndex <= (possibleItems.Length/2)-1)
            {
                removeShelfNumber = 1;
            }
            else
            {
                removeShelfNumber = 2;
                removeIndex -= (possibleItems.Length / 2) - 1;
            }
        }
        else
            return null;

        return cleanPossibleItems[choosenIndex];
    }

    private void RemoveItem(int shelf, int index)
    {
        if (shelf == 1)
        {
            OnRemoveItem?.Invoke(shelf, index);
        }
        else if (shelf == 2)
        {
            shelf1.inventoryItems[index] = null;
        }
    }
}
