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

    [SerializeField]
    private TMP_Text debtText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopStats = GetComponent<ShopStats>();
    }

    // Update is called once per frame
    void Update()
    {
        int shopMoney = shopStats.GetMoney();
        moneyText.text = $"$ {shopMoney}";

        int shopDay = shopStats.GetCurrentDay();
        int shopLastDay = shopStats.GetLastDay();
        timeText.text = $"Day: {shopDay} / {shopLastDay}";

        int shopCurrentAction = shopStats.GetCurrentAction();
        actionText.text = $"Actions: {shopCurrentAction}";

        int shopDebt = shopStats.GetDebt();
        debtText.text = $"Debt: {shopDebt}";
    }
}
