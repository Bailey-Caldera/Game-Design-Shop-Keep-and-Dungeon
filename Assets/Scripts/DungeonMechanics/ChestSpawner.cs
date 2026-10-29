using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ChestSpawner : MonoBehaviour
{
    // Place chest prefab in inspector
    [SerializeField] private GameObject chest;

    // List of empty game object locations for chests to spawn in
    [SerializeField] private Transform[] locations;

    // Variable to store the max amount of chests that can be spawned at a time (adjust in inspector)
    public int maxAmount;

    // The current amount of chests that are unopened
    private int currentCount;

    // Bool to record if it is time to spawn new chests
    private bool isRespawning = false;

    void randomSpawnLocations()
    {
        
        // Check if max amount is less than or equal to locations
        if (maxAmount > locations.Length)
        {
            // If it is then set max amount to the amount of spawn locations available
            maxAmount = currentCount =  locations.Length;
        }

        // Array to store locations that have already been taken
        bool[] takenLocations = new bool[locations.Length];
    
        // For loop to begin spawning chests in random locations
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

    void spawnChests(int location)
    {
        // Spawn the chest using chest prefab transform array and rotation 0
        Instantiate(chest, locations[location].position, Quaternion.identity);
    }

    private IEnumerator RespawnChests()
    {

        // Delay the spawn of the next chests
        yield return new WaitForSeconds(5f);

        // Increment currentCount and maxAmount to the size of locations array
        currentCount = maxAmount;

        // Call method to get random locations and start spawning
        randomSpawnLocations();

        // Set bool back to false so it will be ready for the next round
        isRespawning = false;

    }

    public void chestsCollected()
    {
        currentCount -= 1;
    } 

    // Update is called once per frame
    void Update()
    {
        // Check if all chests have been spawned if so spawn more chests
        if (currentCount == 0 && maxAmount > 0 && locations.Length > 0 && !isRespawning) 
        {

            // Currently in the process of respawning set bool to true
            isRespawning = true;

            // Delay the respawn of the next chests
            StartCoroutine(RespawnChests());
        }
    }
}
