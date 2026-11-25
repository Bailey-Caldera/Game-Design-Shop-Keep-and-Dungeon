using UnityEngine;
using UnityEngine.InputSystem;

public class ShopMode : MonoBehaviour
{
    public bool activeShopMode = false;
    private ShopStats shopStats;
    public int actionConsume;

    private void Start()
    {
        shopStats = GetComponent<ShopStats>();
    }

    public void ShopModeOn()
    {
        activeShopMode = true;
        shopStats.UseAction(actionConsume);
    }

    public void ShopModeOff()
    {
        activeShopMode = false;
    }
    
}
