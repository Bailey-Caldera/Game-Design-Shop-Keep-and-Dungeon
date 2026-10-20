using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ClickReaction : MonoBehaviour
{
    [SerializeField]
    private UnityEvent _Onclicked;

    private Collider collider;
    private PlayerClickInteraction mouseInteract;

    private void Awake()
    {
        // Need 3D collider since object act as 3D
        collider = GetComponent<Collider>();

        mouseInteract = FindAnyObjectByType<PlayerClickInteraction>();
        mouseInteract.clicked += MouseOnClick;
    }

    // Active clicked object scripts that are subscribe to _Onclicked
    private void MouseOnClick()
    {
        if (Mouse.current == null)
            return;

        Vector2 screenMousePosition = Mouse.current.position.ReadValue();

        // Object were rotated using x, y, and z so they are consider 3D
        // So they need to be treated as 3D object
        Ray ray = Camera.main.ScreenPointToRay(screenMousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit)){
            if(hit.collider == collider)
            {
                _Onclicked?.Invoke();
            }
        }
            
    }
}
