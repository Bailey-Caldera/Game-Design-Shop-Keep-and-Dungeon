using UnityEngine;

public class PurchaseSound : MonoBehaviour
{
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();   
    }

    private void OnEnable()
    {
        SellingItems.OnTransactionComplete += SuccessfulPurchase;
    }

    private void OnDisable()
    {
        SellingItems.OnTransactionComplete -= SuccessfulPurchase;
    }

    private void SuccessfulPurchase()
    {
        audioSource.Play();
    }

    
}
