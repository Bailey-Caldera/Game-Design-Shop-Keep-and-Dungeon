using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D (Collider2D collision)
    {


        // Checking if bullet hit player
        if (collision.CompareTag("Player"))
        {

            // Getting referecne to player health script and storing it in variable name
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            // Calling TakeDamage() function in PlayerHealth script
            playerHealth.TakeDamage(5f);

            // Destroying bullet prefab
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacles") || collision.gameObject.layer == LayerMask.NameToLayer("Walls")) // Checking if bullet hit wall
        {
            // Destroy bullet
            Destroy(gameObject);
        }
        
        }
}
