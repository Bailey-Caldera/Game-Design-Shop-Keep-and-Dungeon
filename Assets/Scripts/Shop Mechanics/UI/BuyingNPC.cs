using UnityEngine;

public class BuyingNPC : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();   
    }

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
        spriteRenderer.enabled = true;
    }

    private void TurnOffSprite()
    {
        spriteRenderer.enabled = false;
    }
}
