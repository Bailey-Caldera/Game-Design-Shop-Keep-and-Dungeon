using System;
using UnityEngine;


public class SellingItems : MonoBehaviour
{
    private ShopStats shopStat;

    public int maxSellingAttempt = 2;
    private int currentSellingAttempt;
    private int npcLimit;

    public static event Action OnTransactionComplete;
    public static event Action OnFailedTransaction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopStat = GetComponent<ShopStats>();
        currentSellingAttempt = maxSellingAttempt;
    }

    private void OnEnable()
    {
        OnTransactionComplete += ResetAttempts;
    }

    private void OnDisable()
    {
        OnTransactionComplete -= ResetAttempts;
    }

    public bool SellItem(int basePrice, int sellingPrice)
    {
        Debug.Log("working");
        // Return when players has no more attempts
        if (currentSellingAttempt <= 0)
        {
            Debug.Log("No more attemts");
            OnTransactionComplete?.Invoke();
            return false;
        }

        if (currentSellingAttempt == maxSellingAttempt)
            npcLimit = SetNPCPurchasingLimit(basePrice);

        currentSellingAttempt -= 1;

        Debug.Log("never got a chance");
        // Sucessfully sell item is added to money in shopStat
        if (sellingPrice <= npcLimit)
        {
            Debug.Log("Sucess");
            shopStat.AddMoney(sellingPrice);
            OnTransactionComplete?.Invoke();
            return true;
        }
        else
        {
            Debug.Log("failed");
            OnFailedTransaction?.Invoke();
            Debug.Log("failed transaction");
            return false;
        }
    }

    public void ResetAttempts()
    {
        currentSellingAttempt = maxSellingAttempt;
    }

    // Determine NPC purchasing limit
    private int SetNPCPurchasingLimit(int basePrice)
    {
        // Prevent same NPC from changing their prices limit after first attempt
        if (currentSellingAttempt != maxSellingAttempt)
            return basePrice;

        float multiplyer = (UnityEngine.Random.Range(10, 51) / 100f + 1f);
        return Mathf.RoundToInt(basePrice * multiplyer);
    }
}
