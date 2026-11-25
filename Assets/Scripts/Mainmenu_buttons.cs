using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu_buttons : MonoBehaviour
{
    public void StartGame() {
        SceneManager.LoadScene("Shop");
    }

    public void Continue(){
        SceneManager.LoadScene("Shop");
    }

    public void Settings(){
        
    }

    public void Quit()
    {
       Application.Quit();
    }
}
