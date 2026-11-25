using UnityEngine;

public class AddAction : MonoBehaviour
{
    [SerializeField]
    private ShopStats shopStat;

    private void OnAction()
    {
        Debug.Log("Added actions");
        shopStat.currentActionAmount += 1;
    }
}
