using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    EnenmySpawn enemySpawn;

    public float maxHealth;

    public float health;

    void Awake()
    {
        enemySpawn = FindAnyObjectByType<EnenmySpawn>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        health = maxHealth;
        
    }

    public void TakeDamage(float amount)
    {

        health -= amount;

        Debug.Log("Enemies Health is " + health);
        
        if (health <= 0)
        {
            
            Destroy(gameObject);

            enemySpawn.enemyDied();

        }
    }

}
