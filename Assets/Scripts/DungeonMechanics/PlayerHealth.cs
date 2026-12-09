using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private float waitForPlayerDeath = 0.5f;

    [SerializeField] private HealthBarUI healthBar;

    [SerializeField] private ResetSO resetSO;

    private AudioSource audioSource;

    [SerializeField] AudioClip hurt;

    private PlayerMovement playerMovement;

    public float health; // Keep track of player health

    public float maxHealth = 100f;

    Animator animator;

    Rigidbody2D rb;

    bool isDead = false;

    void Start()
    {
        healthBar.SetMaxHealth(maxHealth);

        animator = GetComponentInChildren<Animator>();

        playerMovement = GetComponent<PlayerMovement>();

        rb = GetComponent<Rigidbody2D>();

        audioSource = GetComponent<AudioSource>();

    }

// When enemy script calls this function it passes in how much damage to deal to the player
public void TakeDamage(float amount)
    {

        if (isDead) return; 
        
        audioSource.PlayOneShot(hurt);

        health -= amount;

        healthBar.SetHealth(health);


        if (health <= 0 && !isDead)
        {

            isDead = true;

            playerMovement.enabled = false;

            rb.linearVelocity = Vector2.zero;

            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            animator.SetTrigger("Dead");

            

           StartCoroutine(PlayerDeath());


        }
    }

  
    // Destroy Player gameObject Once player is dead
    private IEnumerator PlayerDeath ()
    {   
       
        yield return new WaitForSeconds(waitForPlayerDeath);

        Destroy(gameObject);

                   resetSO.ResetPlayerInventory();
           SceneManager.LoadScene("Shop");

    }
}
