using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private float waitForPlayerDeath = 0.5f;

    [SerializeField] private HealthBarUI healthBar;

    private PlayerMovement playerMovement;

    public float health; // Keep track of player health

    public float maxHealth = 100f; // Players max Health

    Animator animator;

    Rigidbody2D rb;

    bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBar.SetMaxHealth(maxHealth);

        animator = GetComponentInChildren<Animator>();

        playerMovement = GetComponent<PlayerMovement>();

        rb = GetComponent<Rigidbody2D>();
    }

// When enemy script calls this function it passes in how much damage to deal to the player
public void TakeDamage(float amount)
    {

        if (isDead) return; 
        
        health -= amount;

        healthBar.SetHealth(health);

        //Debug.Log("Health is " + health); // Testing health is getting lower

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

  

    private IEnumerator PlayerDeath ()
    {   
       
        yield return new WaitForSeconds(waitForPlayerDeath);

        Destroy(gameObject); // Destroy Player object once dead

    }
}
