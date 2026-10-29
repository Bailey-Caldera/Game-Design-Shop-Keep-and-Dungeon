using UnityEngine;
using UnityEngine.InputSystem;

public class ShopMode : MonoBehaviour
{
    public bool activeShopMode = false;

    public void ChangeShopMode()
    {
        activeShopMode = !activeShopMode;
    }
    
}
