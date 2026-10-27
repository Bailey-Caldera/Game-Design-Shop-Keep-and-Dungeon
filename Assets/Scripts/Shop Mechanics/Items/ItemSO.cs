using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "ItemSO/Items")]
public class ItemSO : ScriptableObject
{
    public Sprite itemSprite;
    public string itemName;
    public int price;
}
