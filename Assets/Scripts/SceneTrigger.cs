using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrigger : MonoBehaviour
{
    [SerializeField]
    private string changeSceneTo;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            if (!string.IsNullOrEmpty(changeSceneTo))
            {
                SceneManager.LoadScene(changeSceneTo);
            }
        }
    }
}
