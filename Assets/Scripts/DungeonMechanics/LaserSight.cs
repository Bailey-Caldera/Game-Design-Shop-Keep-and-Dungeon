using UnityEngine;

public class LaserSight : MonoBehaviour
{
    
    private LineRenderer laserLine;

    PlayerMovement direction;

    private Vector3 endPoint;

    private RaycastHit2D objectDetected;

    private void Awake()
    {
        
        laserLine = GetComponent<LineRenderer>();

        laserLine.startWidth = 0.01f;
        laserLine.endWidth = 0.01f;

        direction = GetComponentInParent<PlayerMovement>();

    }

    private void Update()
    {

        laserLine.enabled = direction.PlayerAiming;

        laserLine.SetPosition(0, transform.position);

        objectDetected = Physics2D.Raycast(transform.position, direction.AimDirection.normalized, 8f, ~LayerMask.GetMask("EnemyBullet", "Player"));

        if (objectDetected.collider)
        {

            Debug.Log(objectDetected.collider.gameObject.name);

            Debug.Log("Hit Disance: " + objectDetected.distance);

            endPoint = new Vector3(objectDetected.point.x, objectDetected.point.y, transform.position.z);

            laserLine.SetPosition(1, endPoint);

        }
        else {

            endPoint = transform.position + new Vector3 (direction.AimDirection.normalized.x, direction.AimDirection.normalized.y, 0f) * 8f;

            laserLine.SetPosition(1, endPoint);
        }

        
    }
}
