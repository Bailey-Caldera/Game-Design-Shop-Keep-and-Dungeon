using Microsoft.Unity.VisualStudio.Editor;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class DisplayItem : MonoBehaviour
{
    [SerializeField]
    private InventorySO shelfInventory;
    private SpriteRenderer[] shelfSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int count = transform.childCount;
        shelfSprite = new SpriteRenderer[count];
        
        // Get all shelf children object sprites
        for (int i=0; i < count; i++)
        {
            shelfSprite[i] = transform.GetChild(i).GetComponent<SpriteRenderer>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Give the sprite from the shelf inventory
        for (int i = 0; i < transform.childCount; i++)
        {

            Sprite inventorySprite = shelfInventory.inventoryItems[i]?.itemImg;

            bool hasSprite = inventorySprite != null;
            if (hasSprite)
            {
                shelfSprite[i].sprite = inventorySprite;
            }
            
            shelfSprite[i].enabled = hasSprite;
        }
    }
}
