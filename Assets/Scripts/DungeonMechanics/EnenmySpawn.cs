using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class EnenmySpawn : MonoBehaviour
{

    // Array of transform different spawn locations
    [SerializeField] private Transform[] spawnLocations;

    [SerializeField] public GameObject enemyPrefab;

    // Getting the time that the player entered the dungeon
    private float dungeonStartTime;

    // Variable to store the amount of enemies allowed at the current time
    private int maxAmount;

    // Variable to store total amount of enemies so far
    private int totalEnemies;

    void Start()
    {
        dungeonStartTime = Time.time;
    }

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
            // first time interval spawn amount, 5 enemies
            maxAmount = 5;
        }
        else if (time < 120f)
        {
            // Second time interval spawn amount, 10 enemies
            maxAmount = 10;
        }
        else if (time < 180f)
        {
            // Third time interval spawn amount, 15 enemies
            maxAmount = 15;           
        }
        else if (time < 240f)
        {
            // Fourth time interval spawn amount, 20 enemies
            maxAmount = 20;
        }
        else
        {
            // Absolute max amount of enemies spawning, 30 enemies
            maxAmount = 30;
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
