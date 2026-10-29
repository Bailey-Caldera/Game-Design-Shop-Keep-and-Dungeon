using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{

    [SerializeField] private GameObject inventoryBackground;
    public GameObject inventoryGrid;
    public bool messyInventory;

    private void Awake()
    {
        ConfigureInventory();
    }

    public void PlaceInInventory(UISlotHandler activeSlot, Item item)
    {
        activeSlot.item = item;
        activeSlot.slotImg.sprite = item.itemImg;
        activeSlot.itemCount.text = item.itemAmt.ToString();
        activeSlot.slotImg.gameObject.SetActive(true);
        ConfigureInventory();
    }

    public void StackInInventory(UISlotHandler activeSlot, Item item)
    {
        if(activeSlot.item.itemID != item.itemID) { return; }

        activeSlot.item.itemAmt += item.itemAmt;
        activeSlot.itemCount.text = activeSlot.item.itemAmt.ToString();
        ConfigureInventory();
    }

    public void ClearItemSlot(UISlotHandler activeSlot)
    {
        activeSlot.slotImg.sprite = null;
        activeSlot.slotImg.gameObject.SetActive(false);
        activeSlot.itemCount.text = string.Empty;
        activeSlot.item = null;
    }

    public void AddItem(Item item)
    {
        // Loop through inventory until empty slot is found
        for (int i = 0; i < inventoryGrid.transform.childCount; i++)
        {
            // Store the current index inventory slot
            Transform slot = inventoryGrid.transform.GetChild(i);

            // Get the UISlotHandler component (it handles the slots of the inventory)
            UISlotHandler slotHandler = slot.GetComponent<UISlotHandler>();

            //Check if the slot is empty
            if (slotHandler.item == null)
            {
                // If slot is empty then call PlaceInInventory() and make a copy of the in chest item
                PlaceInInventory(slotHandler, item.Clone());

                // Exit loop empty slot found and put inside inventory
                return;
            }
        }

        // if no empty slot is found then inventory is full (Possibly we can make inventory infinite)
        Debug.Log("Inventory is full!");
    }

    public void ConfigureInventory()
    {
        if (messyInventory) { return; }

        //Loop through each child of inventory grid
        //Rearrange by populated items

        List<Transform> uiSlots = new List<Transform>();
        for(int i = 0; i < inventoryGrid.transform.childCount; i++)
        {
            uiSlots.Add(inventoryGrid.transform.GetChild(i));
        }

        uiSlots.Sort((a, b) =>
        {
            UISlotHandler itemA = a.GetComponent<UISlotHandler>();
            UISlotHandler itemB = b.GetComponent<UISlotHandler>();

            bool hasItemA = itemA.item != null;
            bool hasItemB = itemB.item != null;

            return hasItemB.CompareTo(hasItemA);
        });

        for(int i = 0; i < uiSlots.Count; i++)
        {
            uiSlots[i].SetSiblingIndex(i);
        }
    }

    public void ToggleInventory()
    {
        // Toggle inventory visibility on and off
        inventoryBackground.SetActive(!inventoryBackground.activeSelf);

        // Pause game when inventory is open
        if (inventoryBackground.activeSelf)
        {
            Time.timeScale = 0f;
        }
        else
        {
            // Resume play when inventory menu closed
            Time.timeScale = 1f;
        }
    }
}