using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using JetBrains.Annotations;

public class ChestInteraction : MonoBehaviour
{
    // variable to store chestItem that is selected from possible items
    private int chestItem;

    // Array of possible items to spawn in chest add items in inspector
    [SerializeField] private Item[] possibleItems;

    private AudioSource audioSource;

    [SerializeField] AudioClip openingChest;

    private Animator animator;

    ChestSpawner chestSpawner;

    private InventoryManager inventoryManager;

    private bool playerInRange;
    private InputAction interactAction;
    private bool notOpened = true;

    // On trigger method to detect when player trigger enters chest trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {

        // Check that collision is the player
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player entered radius of chest");   // Testing purposes

            // If tag is player then can open chest
            playerInRange = true;

        }
    }
    // Method to check when player trigger is out of the chest trigger
    private void OnTriggerExit2D(Collider2D collision)
    {

        // Check that player tag has left the chest trigger area
         if (collision.CompareTag("Player"))
        {
            Debug.Log("Player exited radius of chest"); // Testing purposes

            // If player tag is no longer in chest range cannot open
            playerInRange = false;   
        }
    }



    void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Interact");

        inventoryManager = FindAnyObjectByType<InventoryManager>();

        chestSpawner = FindAnyObjectByType<ChestSpawner>();

        animator = transform.parent.GetComponentInChildren<Animator>();

        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // If E was pressed and player was within range of trigger and chest is not already open
      if (interactAction.WasPerformedThisFrame() && playerInRange && notOpened)
        {

           int sizeOfItemList = possibleItems.Length;

           if (sizeOfItemList <= 0)
            {

                return;
            }

            audioSource.PlayOneShot(openingChest);

            animator.SetTrigger("OpenChest");

            StartCoroutine(chestOpening());

           // Call RandomSelection to get a random element from inventory array
           chestItem = RandomSelection(sizeOfItemList);

           // Call method within InventoryManager script to add the item to inventory
           inventoryManager.AddItem(possibleItems[chestItem]);

           // Set not opened to false to avoid repeated opens
           notOpened = false;

        }  
    }

    private int RandomSelection(int size)
    {
        
       int randomIndex = Random.Range(0, size);

       return randomIndex;
    }

    private IEnumerator chestOpening()
    {
        yield return new WaitForSeconds(2f);

        // Call chestsCollected method from ChestSpawner object to reduce the amount of chests left to open
        chestSpawner.chestsCollected();

        Destroy(transform.parent.gameObject);
    }

}
