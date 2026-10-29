using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] private float waitForPlayerDeath = 5f;

    [SerializeField] private HealthBarUI healthBar;

    public float health; // Keep track of player health

    public float maxHealth = 100f; // Players max Health


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthBar.SetMaxHealth(maxHealth);
    }

// When enemy script calls this function it passes in how much damage to deal to the player
public void TakeDamage(float amount)
    {
        
        health -= amount;

        healthBar.SetHealth(health);

        Debug.Log("Health is " + health); // Testing health is getting lower

        if (health <= 0)
        {
            Destroy(gameObject); // Destroy Player object once dead
        }
    }

  

    private IEnumerator PlayerDeath ()
    {

        Debug.Log("Player is dead playing death animation");

        
        
        yield return new WaitForSeconds(waitForPlayerDeath) ;
    }
}
