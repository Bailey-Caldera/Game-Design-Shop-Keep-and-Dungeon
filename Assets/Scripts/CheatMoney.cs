using UnityEngine;
using UnityEngine.SceneManagement;

public class CheatMoney : MonoBehaviour
{
    [SerializeField]
    private ShopStatSO shopStat;
    private void OnAction()
    {
        shopStat.money = shopStat.debt;
    }
}
