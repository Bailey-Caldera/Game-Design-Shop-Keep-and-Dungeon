using System;
using UnityEngine;


public class SellingItems : MonoBehaviour
{
    private ShopStats shopStat;

    public int maxSellingAttempt = 2;
    private int currentSellingAttempt;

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

    public void SellItem(int basePrice, int sellingPrice)
    {
        // Return when players has no more attempts
        if (currentSellingAttempt < 0)
        {
            Debug.Log("No more attemts");
            OnTransactionComplete?.Invoke();
            return;
        }

        currentSellingAttempt -= 1;
        
        int npcLimit = SetNPCPurchasingLimit(basePrice);
        Debug.Log("Selling item funct is running before if");
        // Sucessfully sell item is added to money in shopStat
        if (sellingPrice <= npcLimit)
        {
            shopStat.AddMoney(sellingPrice);
            OnTransactionComplete?.Invoke();
            Debug.Log("Selling item success work");
            return;
        }
        else
        {
            OnFailedTransaction?.Invoke();
            Debug.Log("failed transaction");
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

        int npcMaxPurchaseLimit = Mathf.RoundToInt(basePrice * (UnityEngine.Random.Range(10, 51) / 100 + 1));
        return npcMaxPurchaseLimit;
    }
}
