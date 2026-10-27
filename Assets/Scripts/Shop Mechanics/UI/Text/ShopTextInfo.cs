using TMPro;
using UnityEngine;

public class ShopTextInfo : MonoBehaviour
{
    private ShopStats shopStats;

    // UI Text
    [SerializeField]
    private TMP_Text moneyText;

    [SerializeField]
    private TMP_Text timeText;

    [SerializeField]
    private TMP_Text actionText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopStats = GetComponent<ShopStats>();
    }

    // Update is called once per frame
    void Update()
    {
        moneyText.text = shopStats.money.ToString();

        timeText.text = $"Day: {shopStats.currentDay} / {shopStats.lastDay}";

        actionText.text = $"Actions: {shopStats.currentActionAmount}";
    }
}
