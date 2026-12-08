using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopStats : MonoBehaviour
{
    [SerializeField]
    private ShopStatSO shopStatInfo;

    // Money section
    public int GetMoney()
    {
        return shopStatInfo.money;
    }

    public void AddMoney(int amount)
    {
        // Can't add negative values
        if (amount < 0)
            return;

        shopStatInfo.money = shopStatInfo.money + amount;
    }

    public void RemoveMoney(int amount)
    {
        int deltaMoney = shopStatInfo.money - amount;
        if (deltaMoney < 0)
        {
            Debug.Log("Can't pay, don't have enough money");
            return;
        }

        shopStatInfo.money = deltaMoney;
    }

    // Actions section
    public int GetCurrentAction()
    {
        return shopStatInfo.currentAction;
    }

    public void UseAction(int actionConsume)
    {
        int deltaAction = 0;
        deltaAction = shopStatInfo.currentAction - actionConsume;
        
        // Prevent player from consumer more action then they have
        if (deltaAction < 0)
        {
            Debug.Log("Can't Perform Action! Consume more action then player currently have");
            return;
        }
        shopStatInfo.currentAction = deltaAction;

        if (shopStatInfo.currentAction <= 0)
        {
            CompleteDay();
        }
    }

    // Day Section
    public int GetCurrentDay()
    {
        return shopStatInfo.currentDay;
    }

    public int GetLastDay()
    {
        return shopStatInfo.maxDay;
    }


    private void CompleteDay()
    {
        Debug.Log("End Day");
        shopStatInfo.currentDay++;
        shopStatInfo.currentAction = shopStatInfo.maxAction;

        GameEnding();
    }

    public void GameEnding()
    {
        
        if (shopStatInfo.currentDay > shopStatInfo.maxDay)
        {
            Debug.Log("Game Completed");
            if (shopStatInfo.money >= shopStatInfo.debt)
                SceneManager.LoadScene("Win Screen");
            else
                SceneManager.LoadScene("Losing Screen");
        }
    }

    // Debt Section
    public int GetDebt()
    {
        return shopStatInfo.debt;
    }

    

    

    

    
}
