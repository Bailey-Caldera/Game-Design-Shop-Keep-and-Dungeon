using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerClickInteraction : MonoBehaviour
{
    // Setup clicked event
    public event Action clicked;

    // When the player use left mouse button, invoke event
    private void OnInteract(InputValue _) {
        clicked?.Invoke();
    }
}
