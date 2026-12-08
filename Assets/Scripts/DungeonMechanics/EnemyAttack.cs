using UnityEngine;
using static PlayerHealth;

public class EnemyAttack : MonoBehaviour
{

    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform bulletSpawnPoint;

    private PlayerMovement player;

    [SerializeField] private Transform playerTransform;

    private AudioSource audioSource;

    [SerializeField] private AudioClip GunShot;

    
    private float damage = 5f;

    private float attackCooldown = 1f;

    private float enemyHitCooldown = 0f;

    private void Awake()
    {
        
        player = FindAnyObjectByType<PlayerMovement>();

        audioSource = GetComponent<AudioSource>();

        
        playerTransform = player.transform;
    }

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
