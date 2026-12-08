using TMPro;
using UnityEngine;

public class TooExpensive : MonoBehaviour
{
    private TMP_Text text;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        SellingItems.OnFailedTransaction += ShowText;
    }

    private void OnDisable()
    {
        SellingItems.OnFailedTransaction -= ShowText;
        text.enabled = false;

    }

    private void ShowText()
    {
        text.enabled = true;
    }
}
