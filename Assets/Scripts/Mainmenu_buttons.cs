using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu_buttons : MonoBehaviour
{
    public void StartGame() {
        SceneManager.LoadScene("Dungeon");
    }

    public void Continue(){
        SceneManager.LoadScene("Dungeon");
    }

    public void Settings(){
        
    }

    public void Quit()
    {
       Application.Quit();
    }
}
