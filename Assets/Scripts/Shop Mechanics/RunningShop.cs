using UnityEngine;

public class RunningShop : MonoBehaviour
{
    [SerializeField]
    private ShopMode shopMode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopMode = GetComponent<ShopMode>();
    }

    // Update is called once per frame
    void Update()
    {
        if (shopMode == true)
        {

        }
    }
}
