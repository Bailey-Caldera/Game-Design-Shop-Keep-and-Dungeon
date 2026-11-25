using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private InventoryManager inventoryMananger;

    [SerializeField] private Animator animator;

    [SerializeField] private Transform characterModel;
    [SerializeField] private GameObject rifle;

    //Initializing variables inputActions variable to access the InputActionAsset in the Unity Editor
    public InputActionAsset inputActions;

    //Intialize animator variable to access the Animator component attached to the player object
    //private Animator animator;

    // Declaring variables to store the actions for movement and mouse input
    private InputAction moveAction;
    private InputAction mouseAction;
    private InputAction sprintAction;
    private InputAction shoot;
    private InputAction inventory;
    private InputAction isAiming;
    private InputAction equipRifle;

    private InputAction quitAction; // remove later

    // Declaring variables to store the vector values for movement and mouse input
    private Vector2 moveInput;
    private Vector2 mouseInput;
    private float sprintInput;
    private Vector2 attackInput;

    private float quitInput; // Remove later

    //Creating variables to store rigidbody
    private Rigidbody2D rb;

    // Creating a vector to store the mouse position in world space
    private  Vector3 mouseWorldPosition;

    // Only storing the x and y positions
    private Vector2 mouseWorldPosition2D;

    // Creating a variable to store the direction the player is facing
    private Vector2 playerDirection;

    //Creating vector to store the rotation angle of the player
    private float playerRotation;

    // Creating variables to store the speed of walking and mouse rotation
    public float walkSpeed = 2f;
    public float mouseSensitivity = 1f;
    public float sprintSpeed = 4f;
    // Creating a boolean variable to check if the player is walking
   // bool isWalking = false;

   private bool isRifleEquipped = false;

   private bool playerAiming = false;

    //Enable action map to use Action map
    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    //Disable action map if player not active
    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {

        quitAction = InputSystem.actions.FindAction("CloseGame"); // remove later

        // Finding the actions for movement and mouse input in the InputActionAsset
        moveAction = InputSystem.actions.FindAction("Move");
        mouseAction = InputSystem.actions.FindAction("Look");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        shoot = InputSystem.actions.FindAction("Attack");
        inventory = InputSystem.actions.FindAction("Inventory");
        equipRifle = InputSystem.actions.FindAction("EquipRifle");
        isAiming = InputSystem.actions.FindAction("Aiming");


        // Getting the Rigidbody2D component attached to the player object
        rb = GetComponent<Rigidbody2D>();

        // Getting animator from child component
       // animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
       moveInput = moveAction.ReadValue<Vector2>();
       mouseInput = mouseAction.ReadValue<Vector2>();
       sprintInput = sprintAction.ReadValue<float>();
       quitInput = quitAction.ReadValue<float>(); // remove later
       aiming();
       attacking();
       toggleInventory();
       equipWeapon();
    }
    
    private void FixedUpdate()
    {

        Move();
        Aiming();
        CloseGame(); // remove later
        //sprinting();
        //walking();

    }

    // remove later
    private void CloseGame()
    {
        if (quitInput == 1)
        {
            Debug.Log("Game close");
            Application.Quit();
        }
    }

    public Vector2 AimDirection
    {
        get {return playerDirection;}
    }

    public bool PlayerAiming
    {
        get {return playerAiming;}
    }

    private void Move()
    {

        if (moveInput == Vector2.zero)
        {
            rb.linearVelocity = Vector2.zero;
        }

        else if ((moveInput.x != 0 || moveInput.y != 0) && sprintInput == 0)
        {
            //Ensuring if statement being reached
           // Debug.Log("Entering walkstate");
            walking();
        }
        else if ((moveInput.x != 0 || moveInput.y != 0) && sprintInput > 0)
        {
            // Ensuring if statement being reached
           // Debug.Log("Entering run state");
            sprinting();
        }
    }

    private void Aiming() 
    {

        if(moveInput.x == 0 && moveInput.y == 0)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isRunning", false);
        }

        // Getting the mouse position in world space and converting it to a 2D vector
        mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(mouseInput.x, mouseInput.y, 10f));
        mouseWorldPosition2D = new Vector2(mouseWorldPosition.x, mouseWorldPosition.y);

        // Getting the direction the player is facing
        playerDirection = mouseWorldPosition2D - rb.position;

        // Converting player directions to an angle in degrees
        playerRotation = Mathf.Atan2(playerDirection.y, playerDirection.x) * Mathf.Rad2Deg;

        characterModel.rotation = Quaternion.Euler(0f,90f - playerRotation,0f);

        //rb.MoveRotation(playerRotation);
        //Testing purposes to verify angle is being calculated correctly
        //Debug.Log("Player Rotation: " + playerRotation);
        // Setting the PlayerDirection parameter in the Animator to the calculated player rotation angle
        //animator.SetFloat("PlayerDirection", playerRotation);
    }

    private void walking() 
    {

        if(moveInput.x != 0 || moveInput.y != 0)
        {
            // Set walking bool to false
            animator.SetBool("isRunning", false);
            // Ensuring if statement is getting reached
            //Debug.Log("Player is walking");
            rb.MovePosition(rb.position + moveInput * walkSpeed * Time.fixedDeltaTime);
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

    }

    private void sprinting()
    {

        // Testing seeing what sprintInput returns
        //Debug.Log("Sprint Input: " + sprintInput);
        
        if (sprintInput > 0)
        {
            // Set walking bool to false
            animator.SetBool("isWalking", false);
            // Ensuring if statement is getting reached
            //Debug.Log("Player is sprinting");
            rb.MovePosition(rb.position + moveInput * sprintInput * sprintSpeed * Time.fixedDeltaTime);
            animator.SetBool("isRunning", true);
        }
        else
        {
            // Ensuring else statement is getting reached
            //Debug.Log("Player is not sprinting");
            animator.SetBool("isRunning", false);
        }
    }

    private void attacking()
    {
        //Debug.Log("Mouse button value return " + shoot.ReadValue<float>()); // Testing purposed only

        // Check if Inventory menu open (Or possibly pause) then freeze shooting
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (shoot.WasPressedThisFrame() && isRifleEquipped && isAiming.IsPressed())
        {
            
            PlayerAttack playerAttack = GetComponent<PlayerAttack>();

            Vector2 playerDirection = mouseWorldPosition2D - rb.position;

            playerAttack.PlayerShooting(playerDirection);

            animator.SetTrigger("Shoot");
        }
    }

    private void toggleInventory()
    {
        
        // Open inventory when I is pressed
        if (inventory.WasPressedThisFrame())
        {

            inventoryMananger.ToggleInventory();
        }
    }

    private void equipWeapon()
    {
        
        if (equipRifle.WasPressedThisFrame())
        {

            isRifleEquipped = !isRifleEquipped;

            if (isRifleEquipped)
            {
                animator.SetLayerWeight(1, 1f);
                rifle.SetActive(true);
            }
            else
            {
                animator.SetLayerWeight(1, 0f);
                rifle.SetActive(false);
            }
            
        }
    }

    private void aiming()
    {
        
        if (isRifleEquipped && isAiming.IsPressed())
        {
            playerAiming = true;
           animator.SetBool("isAiming", true); 
        }
        else
        {
            playerAiming = false;
            animator.SetBool("isAiming", false);
        }
    }
}
