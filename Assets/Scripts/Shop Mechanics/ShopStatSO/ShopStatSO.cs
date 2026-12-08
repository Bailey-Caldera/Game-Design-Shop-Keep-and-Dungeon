using UnityEngine;

[CreateAssetMenu(fileName = "ShopStat", menuName="ShopStatSO/Stat")]
public class ShopStatSO : ScriptableObject
{
    // Currency
    public int money = 0;

    // Actions
    public int maxAction = 4;
    public int currentAction = 4;

    // Days
    public int maxDay = 3;
    public int currentDay = 1;

    // Debt
    public int debt = 5000;

}
