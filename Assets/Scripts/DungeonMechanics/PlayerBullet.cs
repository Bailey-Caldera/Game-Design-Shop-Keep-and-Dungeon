using UnityEngine;

public class PlayerBullet : MonoBehaviour
{

    private void OnTriggerEnter2D (Collider2D collision)
    {

        //Debug.Log( "Entering on trigger"); // Testing purposes

        // Checking if bullet hit player
        if (collision.gameObject.layer == LayerMask.NameToLayer("EnemyHitbox"))
        {

            // Getting referecne to player health script and storing it in variable name
            EnemyHealth enemyHealth = collision.GetComponentInParent<EnemyHealth>();

            // Calling TakeDamage() function in enemyHealth script
            enemyHealth.TakeDamage(10f);

            // Destroying bullet prefab
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacles") || collision.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {

            Destroy(gameObject);
        }
        
        }
}
