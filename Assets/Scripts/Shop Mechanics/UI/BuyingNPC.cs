using UnityEngine;

public class BuyingNPC : MonoBehaviour
{

    private void OnEnable()
    {
        RunningShop.OnNPCBuying += TurnOnSprite;
        SellingItems.OnTransactionComplete += TurnOffSprite;
    }

    private void OnDisable()
    {
        RunningShop.OnNPCBuying -= TurnOnSprite;
        SellingItems.OnTransactionComplete -= TurnOffSprite;
    }

    private void TurnOnSprite()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    private void TurnOffSprite()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
}
