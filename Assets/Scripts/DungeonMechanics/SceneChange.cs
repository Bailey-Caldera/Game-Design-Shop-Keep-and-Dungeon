using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    [SerializeField] 
    private string changeSceneTo;

    public void ChagneScene()
    {
        if (!string.IsNullOrEmpty(changeSceneTo))
        {
            SceneManager.LoadScene(changeSceneTo);
        }
    }
}
