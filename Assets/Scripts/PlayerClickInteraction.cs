using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerClickInteraction : MonoBehaviour
{
    // Setup clicked event
    public event Action clicked;

    [SerializeField]
    private ShopMode shopMode;

    // When the player use left mouse button, invoke event
    private void OnInteract(InputValue _) {
        if (shopMode.activeShopMode == false)
            clicked?.Invoke();
    }

    private void OnPause()
    {
        Debug.Log("Game Closed");
        Application.Quit();
    }
}
