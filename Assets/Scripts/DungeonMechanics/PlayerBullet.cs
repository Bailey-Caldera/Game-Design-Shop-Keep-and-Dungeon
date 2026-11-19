using UnityEngine;

public class PlayerBullet : MonoBehaviour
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

        //Debug.Log( "Entering on trigger"); // Testing purposes

        // Checking if bullet hit player
        if (collision.CompareTag("Enemy"))
        {

            // Getting referecne to player health script and storing it in variable name
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();

            // Calling TakeDamage() function in enemyHealth script
            enemyHealth.TakeDamage(10f);

            // Destroying bullet prefab
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Obstacles")) // Cheking if bullet hit wall
        {
            //Debug.Log("Entering collision with obstacles condition"); // For testing purposes
            // Destroy bullet
            Destroy(gameObject);
        }
        
        }
}
