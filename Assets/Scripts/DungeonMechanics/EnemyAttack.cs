using UnityEngine;
using static PlayerHealth;

public class EnemyAttack : MonoBehaviour
{

    //Creating a reference to the prefab of the bullet to be instantiated when the enemy attacks
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform bulletSpawnPoint;

    private PlayerMovement player;

    [SerializeField] private Transform playerTransform;

    // Creating a variable to store the damage value of the enemy attack
    private float damage = 10f;

    // Creating a variable to store an attack cooldown to prevent the enemy from attacking too frequently
    private float attackCooldown = 1f;

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    private void Awake()
    {
        
        player = FindAnyObjectByType<PlayerMovement>();
        
        playerTransform = player.transform;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        attackCooldown -= Time.deltaTime;
        
    }

    public void Attack ()
    {
        // Testing to see if the Attack() method is being called when the enemy is within attack range of the player
        //Debug.Log("Enemy is attacking");

        if (attackCooldown <= 0)
        {
        Rigidbody2D bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation).GetComponent<Rigidbody2D>();
        bullet.linearVelocity = ((Vector2)(playerTransform.position - bulletSpawnPoint.position)).normalized * 5f;
        attackCooldown = 1f;
        //testing to see value of bullet velocity
        //Debug.Log("Bullet Velocity: " + bullet.linearVelocity);
        Destroy(bullet.gameObject, 1f);
        

        }
    }

}
