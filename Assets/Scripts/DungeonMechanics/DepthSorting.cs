using Unity.VisualScripting;
using UnityEngine;

public class DepthSorting : MonoBehaviour
{

    [SerializeField] private GameObject characterModel;

    int obstaclesLayer;

    int wallsLayer;

    private Vector2 closestPoint; 



    void Start()
    {
        obstaclesLayer = LayerMask.NameToLayer("Obstacles");
        wallsLayer = LayerMask.NameToLayer("Walls");
    }

    // Change Z axis value from -0.8 and 2 to determine if player is in front of obstacle or behind
    void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.layer == obstaclesLayer || collision.gameObject.layer == wallsLayer)
        {

            closestPoint = collision.ClosestPoint(characterModel.transform.position);

            if (characterModel.transform.position.y < closestPoint.y)
            {

                Vector3 newPosition = characterModel.transform.localPosition;

                characterModel.transform.localPosition = new Vector3(newPosition.x, newPosition.y, -0.8f);

            }
            else if (characterModel.transform.position.y > closestPoint.y)
            {

                characterModel.transform.localPosition = new Vector3(characterModel.transform.localPosition.x, characterModel.transform.localPosition.y, 2f);
            }
        }
    }

}
