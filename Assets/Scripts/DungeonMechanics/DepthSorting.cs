using Unity.VisualScripting;
using UnityEngine;

public class DepthSorting : MonoBehaviour
{

    [SerializeField] private GameObject characterModel;

    int obstaclesLayer;

    private Vector2 closestPoint; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //characterModel = GameObject.Find("Player_Character_Animation_rigged");
        obstaclesLayer = LayerMask.NameToLayer("Obstacles");
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.layer == obstaclesLayer)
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
