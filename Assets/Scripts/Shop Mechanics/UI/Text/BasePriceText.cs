using TMPro;
using UnityEngine;

public class BasePriceText : MonoBehaviour
{
    private TMP_Text baseText;

    private void Awake()
    {
        baseText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        Negotiation.OnItemPrice += PriceText;
    }

    private void OnDisable()
    {
        Negotiation.OnItemPrice -= PriceText;
    }

    private void PriceText(int price)
    {
        baseText.text = $"Base Price: {price}";
    }
}
