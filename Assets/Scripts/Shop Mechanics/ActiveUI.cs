using UnityEngine;

public class ActiveUI : MonoBehaviour
{
    public bool setMode = false;

    private void OnEnable()
    {
        DefaultUI.OnResetUI += ActivateUI;
    }

    private void ActivateUI()
    {
        transform.GetChild(0).gameObject.SetActive(setMode);
    }
}
