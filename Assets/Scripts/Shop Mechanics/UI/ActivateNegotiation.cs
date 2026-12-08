using UnityEngine;

public class ActivateNegotiation : MonoBehaviour
{

    private void OnEnable()
    {
        RunningShop.OnNPCBuying += TurnOn;
        SellingItems.OnTransactionComplete += TurnOff;
    }

    private void OnDisable()
    {
        RunningShop.OnNPCBuying -= TurnOn;
        SellingItems.OnTransactionComplete -= TurnOff;
    }

    private void TurnOn()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    private void TurnOff()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
}
