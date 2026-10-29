using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{

    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform EnemyTransform;

    public float attackCooldown;

    private void Awake()
    {
    }

    public void PlayerShooting(Vector2 direction)
    {

        Debug.Log("PlayerShooting was called");
        
        Rigidbody2D bullet = Instantiate(bulletPrefab, transform.position, transform.rotation).GetComponent<Rigidbody2D>();
        bullet.linearVelocity = direction.normalized * 5f;
        attackCooldown = 1f;
        //testing to see value of bullet velocity
        //Debug.Log("Bullet Velocity: " + bullet.linearVelocity);
        Destroy(bullet.gameObject, 3f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

}
