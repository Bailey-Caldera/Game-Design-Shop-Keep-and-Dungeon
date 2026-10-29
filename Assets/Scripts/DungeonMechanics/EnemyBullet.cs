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

       // Debug.Log( gameObject.name + "I am hitting" + collision.gameObject.name); // Testing purposes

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
        else if (collision.CompareTag("Obstacles")) // Cheking if bullet hit wall
        {
            //Debug.Log("Bullet is hitting wall");
            // Destroy bullet
            Destroy(gameObject);
        }
        
        }
}
