using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class EnenmySpawn : MonoBehaviour
{

    // Array of transform different spawn locations
    [SerializeField] private Transform[] spawnLocations;

    // Place enemy prefab in inspector
    [SerializeField] public GameObject enemyPrefab;

    // Getting the time that the player entered the dungeon
    private float dungeonStartTime;

    // Variable to store the amount of enemies allowed at the current time
    private int maxAmount;

    // Variable to store total amount of enemies so far
    private int totalEnemies;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dungeonStartTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {

        float totalTimeSoFar = Time.time - dungeonStartTime;

        // retrieve updated maxAmount based on total time since entering the dungeon
        getMaxAmount(totalTimeSoFar);

        if (totalEnemies < maxAmount) 
        {

        int location = getRandomLocation();

        spawnEnemies(location);
        }
    }

    private void getMaxAmount(float time)
    {

        if (time < 60f)
        {
            // first time interval spawn amount, 4 enemies
            maxAmount = 10;
        }
        else if (time < 120f)
        {
            // Second time interval spawn amount, 8 enemies
            maxAmount = 20;
        }
        else if (time < 180f)
        {
            // Third time interval spawn amount, 12 enemies
            maxAmount = 30;           
        }
        else if (time < 240f)
        {
            // Fourth time interval spawn amount, 16 enemies
            maxAmount = 35;
        }
        else
        {
            // Absolute max amount of enemies spawning, 20 enemies
            maxAmount = 40;
        }   
    }

    private int getRandomLocation()
    {
        return Random.Range(0, spawnLocations.Length);
    }

    // Public function for script EnemyHealth to call to report death of enemy
    public void enemyDied()
    {
        totalEnemies -= 1;
    }

    private void spawnEnemies(int location)
    {

        ++totalEnemies;

        Instantiate(enemyPrefab, spawnLocations[location].position, Quaternion.identity);
        
    }
}
