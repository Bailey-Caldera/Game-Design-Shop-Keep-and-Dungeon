using UnityEngine;

public class DoorBehavior : MonoBehaviour
{
    private SceneChange sceneChange;
    [SerializeField]
    private GameObject inventory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneChange = GetComponent<SceneChange>();
    }

    public void MoveToScene()
    {
       if (inventory.activeSelf == false)
        {
            sceneChange.ChagneScene();
            Debug.Log("It's working");
        }
    }

}
