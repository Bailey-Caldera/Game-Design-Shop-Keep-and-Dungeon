using UnityEngine;
using static PlayerHealth;

public class EnemyAttack : MonoBehaviour
{

    //Creating a reference to the prefab of the bullet to be instantiated when the enemy attacks
    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform bulletSpawnPoint;

    private PlayerMovement player;

    [SerializeField] private Transform playerTransform;

    private AudioSource audioSource;

    [SerializeField] private AudioClip GunShot;

    // Creating a variable to store the damage value of the enemy attack
    private float damage = 5f;

    // Creating a variable to store an attack cooldown to prevent the enemy from attacking too frequently
    private float attackCooldown = 1f;

    private float enemyHitCooldown = 0f;

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    private void Awake()
    {
        
        player = FindAnyObjectByType<PlayerMovement>();

        audioSource = GetComponent<AudioSource>();

        
        playerTransform = player.transform;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        attackCooldown -= Time.deltaTime;
        enemyHitCooldown -= Time.deltaTime;
        
    }

    public void Attack ()
    {

        if (attackCooldown <= 0 && enemyHitCooldown <= 0)
        {
        
            audioSource.PlayOneShot(GunShot);
            Rigidbody2D bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation).GetComponent<Rigidbody2D>();
            bullet.linearVelocity = ((Vector2)(playerTransform.position - bulletSpawnPoint.position)).normalized * 5f;
            attackCooldown = 1f;

            Destroy(bullet.gameObject, 1f);
        

        }
    }

    public void EnemyHit()
    {
        
        enemyHitCooldown = 1f;
    }

}
