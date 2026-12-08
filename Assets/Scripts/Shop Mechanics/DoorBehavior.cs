using UnityEngine;

public class DoorBehavior : MonoBehaviour
{
    private SceneChange sceneChange;
    [SerializeField]
    private GameObject inventory;

    [SerializeField]
    private ShopStats stats;
    [SerializeField]
    private int actionConsume = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneChange = GetComponent<SceneChange>();
    }

    public void MoveToScene()
    {
        int currentAction = stats.GetCurrentAction();

        if (currentAction - actionConsume < 0)
            return;

        if (inventory.activeSelf == false)
        {
            stats.UseAction(actionConsume);
            sceneChange.ChagneScene();
        }
    }

}
