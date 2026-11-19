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

    // Animator for chest interaction animation
    private Animator animator;

    // Creating a reference object to the ChestSpawner Script
    ChestSpawner chestSpawner;

    // Declaring variable to find inventory manager object
    private InventoryManager inventoryManager;

    // used for determining if player is in range
    private bool playerInRange;
    // variabel used to store Input Action for interact
    private InputAction interactAction;
    // bool to determine if chest can be opened
    private bool notOpened = true;

    // On trigger method to detect when player trigger enters chest trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {

        // Check that the collision is the Player tag
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player entered radius of chest");   // Testing purposes

            // If tag is player then set bool to true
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

            // If player tag is no longer in chest trigger radius then set bool false
            playerInRange = false;   
        }
    }



    void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Interact");

        // Finding the object with the script InventoryManager
        inventoryManager = FindAnyObjectByType<InventoryManager>();

        // Finding the object in the scene with the script ChestSpawner
        chestSpawner = FindAnyObjectByType<ChestSpawner>();

        // Grab animator componenet from child
        animator = transform.parent.GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // If E was pressed and player was within range of trigger and chest is not already open
      if (interactAction.WasPerformedThisFrame() && playerInRange && notOpened)
        {
           //Debug.Log("Player Opened Chest"); // For testing purposes

           int sizeOfItemList = possibleItems.Length;

           if (sizeOfItemList <= 0)
            {

                Debug.Log("Chest contained no item ERROR!!!");// If this message is recieved I need to assign items to possible item array in terminal

                return;
            }

            // Play chest animation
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

        // Destroy chest PERSONAL NOTE: WHEN ANIMATION IS IMPLEMENTED I NEED TO MAKE SURE IT PLAYS BEFORE DESTRUCTION
        Destroy(transform.parent.gameObject);
    }

}
