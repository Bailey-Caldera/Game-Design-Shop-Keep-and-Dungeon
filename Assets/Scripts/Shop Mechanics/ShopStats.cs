using Unity.XR.GoogleVr;
using UnityEngine;

public class ShopStats : MonoBehaviour
{
    public int money = 0;

    // Varibles for time
    public int currentActionAmount;
    public int deltaAction = 0;
    public int maxActions = 4;
    public int currentDay = 1;
    public int lastDay = 5;

    private void Start()
    {
        currentActionAmount = maxActions;
    }

    public void GameEnding()
    {
        if (currentDay >= lastDay)
        {
            Debug.Log("Game Completed");
        }
    }

    public void AddDay()
    {
        currentDay++;
    }

    public void UseAction(int actionConsume)
    {
        deltaAction = currentActionAmount - actionConsume;
        if (deltaAction < 0)
        {
            Debug.Log("Can't Perform Action! Consume more action then player currently have");
            return;
        }
        currentActionAmount = deltaAction;
    }

    private void CompleteDay()
    {
        if (currentActionAmount <= 0)
        {
            Debug.Log("End Day");
            AddDay();
            currentActionAmount = maxActions;
        }
    }

    public void AddMoney(int amount)
    {
        money = money + amount;
    }

    public void RemoveMoney(int amount)
    {
        int deltaMoney = money - amount;
        if (deltaMoney < 0)
        {
            Debug.Log("Can't pay, don't have enough money");
            return;
        }

        money = deltaMoney;
    }
}
