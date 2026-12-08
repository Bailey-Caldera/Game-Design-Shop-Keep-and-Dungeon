using UnityEngine;

public class EnemyBullet : MonoBehaviour
{

    private void OnTriggerEnter2D (Collider2D collision)
    {


        // Checking if bullet hit player if so deal damage
        if (collision.CompareTag("Player"))
        {

            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

            playerHealth.TakeDamage(5f);

            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacles") || collision.gameObject.layer == LayerMask.NameToLayer("Walls")) // Checking if bullet hit wall
        {
            Destroy(gameObject);
        }
        
        }
}
