using UnityEngine;
using UnityEngine.SceneManagement;

public class OpeningText : MonoBehaviour
{
    public GameObject introText;
    public GameObject shopTutorialText;
    public GameObject mallTutorialText;
    public GameObject button1;
    public GameObject button2;
    public GameObject button3;

    

    private void Start()
    {
        introText.SetActive(true);
        shopTutorialText.SetActive(false);
        mallTutorialText.SetActive(false);
        button1.SetActive(true);
        button2.SetActive(false);
        button3.SetActive(false);
    }

    public void shopTutorial()
    {
        introText.SetActive(false);
        button1.SetActive(false);
        shopTutorialText.SetActive(true);
        button2.SetActive(true);
        //mallTutorialText.SetActive(true);
        //button3.SetActive(true);
    }

    public void mallTutorial()
    {
        shopTutorialText.SetActive(false);
        button2.SetActive(false);
        mallTutorialText.SetActive(true);
        button3.SetActive(true);
    }

    public void goToShop()
    {
        SceneManager.LoadScene("Shop");
    }
   
}
