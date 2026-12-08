using UnityEngine;

public class PlayerBullet : MonoBehaviour
{

    private void OnTriggerEnter2D (Collider2D collision)
    {

        // Checking if bullet hit player
        if (collision.gameObject.layer == LayerMask.NameToLayer("EnemyHitbox"))
        {

            EnemyHealth enemyHealth = collision.GetComponentInParent<EnemyHealth>();

            // Calling TakeDamage() function in enemyHealth script
            enemyHealth.TakeDamage(10f);

            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacles") || collision.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {

            Destroy(gameObject);
        }
        
        }
}
