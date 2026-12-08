using UnityEngine;

public class CheckEndingCondition : MonoBehaviour
{
    [SerializeField]
    private ShopStats stats;

    private void Awake()
    {
        stats.GameEnding();
    }
}
