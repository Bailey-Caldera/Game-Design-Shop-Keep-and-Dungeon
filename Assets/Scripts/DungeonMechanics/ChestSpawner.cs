using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ChestSpawner : MonoBehaviour
{
    [SerializeField] private GameObject chest;

    [SerializeField] private Transform[] locations;

    // Variable to store the max amount of chests that can be spawned at a time
    public int maxAmount;

    // The current amount of chests that are unopened
    private int currentCount;

    // Bool to record if it is time to spawn new chests
    private bool isRespawning = false;

    // Choose random location to spawn chests
    void randomSpawnLocations()
    {
        
        if (maxAmount > locations.Length)
        {
            maxAmount = currentCount =  locations.Length;
        }

        // Array to store locations that have already been taken
        bool[] takenLocations = new bool[locations.Length];
    
        // Begin spawning chests in random locations
        for (int i = 0; i < maxAmount; i++)
        {
            int randomLocation = Random.Range(0, locations.Length);

            if (!takenLocations[randomLocation]) 
            {
            spawnChests(randomLocation);

            takenLocations[randomLocation] = true;

            }
            else
            {
                --i;
            }

        }
    }

    // Spawn the chest
    void spawnChests(int location)
    {
        Instantiate(chest, locations[location].position, Quaternion.identity);
    }

    private IEnumerator RespawnChests()
    {

        yield return new WaitForSeconds(5f);

        // Increment currentCount and maxAmount to the size of locations array
        currentCount = maxAmount;

        // Call method to get random locations and start spawning
        randomSpawnLocations();

        isRespawning = false;

    }

    // Decrement total amount of chests by 1 when player opens chest
    public void chestsCollected()
    {
        currentCount -= 1;
    } 

    void Update()
    {
        // Check if all chests have been spawned if so spawn more chests
        if (currentCount == 0 && maxAmount > 0 && locations.Length > 0 && !isRespawning) 
        {

            isRespawning = true;

            // Delay the respawn of the next chests
            StartCoroutine(RespawnChests());
        }
    }
}
