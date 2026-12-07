using System.Collections;
using Pathfinding;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    [SerializeField] private float waitForEnemyDeath = 2f;

    [SerializeField] private Collider2D enemyHitbox;

    private AudioSource audioSource;

    [SerializeField] AudioClip hurt;

    private Collider2D collider2D;

    AIPath enemyAi;

    Animator animator;

    EnemyAttack enemyAttack;

    private EnemyController enemy;

    Rigidbody2D rb;

    EnenmySpawn enemySpawn;

    public float maxHealth;

    public float health;

    private bool isDead = false;

    void Awake()
    {
        enemySpawn = FindAnyObjectByType<EnenmySpawn>();
        enemy = GetComponent<EnemyController>();
        collider2D = GetComponent<Collider2D>();
        enemyAttack = GetComponent<EnemyAttack>();
        audioSource = GetComponent<AudioSource>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        health = maxHealth;
        
    }

    public void TakeDamage(float amount)
    {

        enemyAttack.EnemyHit();

        audioSource.PlayOneShot(hurt);

        health -= amount;

        Debug.Log("Enemies Health is " + health);
        
        if (health <= 0 && !isDead)
        {

            isDead = true;

            enemy.enabled = false;

            rb = enemy.EnemyRb;

            rb.linearVelocity = Vector2.zero;

            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            enemyAi = enemy.EnemyAIPath;

            enemyAi.canMove = false;

            collider2D.enabled = false;

            enemyHitbox.enabled = false;

            StartCoroutine(EnemyDeath());

            animator = enemy.EnemyAnimator;

            animator.SetLayerWeight(1, 0f);

            animator.SetTrigger("Dead");
            
        }
    }

    private IEnumerator EnemyDeath()
    {
        yield return new WaitForSeconds(waitForEnemyDeath);

        Destroy(gameObject);

        enemySpawn.enemyDied();

    }

}
