using System;
using UnityEngine;

public class DefaultUI : MonoBehaviour
{
    [SerializeField]
    private ShopMode shopMode;

    public static event Action OnResetUI;

    public Transform[] canvasObject = new Transform[4];

    private void Start()
    {
        
    }

    private void OnClose()
    {
        if (shopMode.activeShopMode == true)
            return;
        
        Debug.Log("Closed Object");
        canvasObject[0].gameObject.SetActive(false);
        canvasObject[1].gameObject.SetActive(false);
        canvasObject[2].gameObject.SetActive(false);
        canvasObject[3].gameObject.SetActive(true);

    }
}
