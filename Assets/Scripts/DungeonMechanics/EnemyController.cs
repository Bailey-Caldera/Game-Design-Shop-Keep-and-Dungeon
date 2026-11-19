using UnityEngine;
using Pathfinding;
using static EnemyAttack;

public class EnemyController : MonoBehaviour
{

    // Creating a reference to the AIPath component
    private AIPath aiPath;

    private AIDestinationSetter AIDestination;

    // Creating a reference to the Animator component
    private Animator animator;

    // Creating an object of the class EnemyAttack to access the Attack() method
    private EnemyAttack enemyAttack;

    // Getting a reference to the player object in the scene
    [SerializeField] private Transform playerTransform;

    Rigidbody2D rb;

    // Storing the direction of mocement as a Vector2
    Vector2 movementDirection;
    private float enemyAngle;

    // Vector2 to store the current velocity of the enemy
    Vector2 currentVelocity;

    // Creating a variable to store the attack range of the enemy
    // Making public for adjusting in the Unity Editor
    public float attackRange = 1.5f;





    private void Awake()
    {
        // Getting the AIPath component attached to the enemy object
        aiPath = GetComponent<AIPath>();

        // Getting reference to AI destination using AIDestinationSetter
        AIDestination = GetComponent<AIDestinationSetter>();

        // Getting the Animator component attached to the enemy object
        animator = GetComponentInChildren<Animator>();

        // Getting the Rigidbody2D component attached to the enemy object
        rb = GetComponent<Rigidbody2D>();

        // Getting the EnemyAttack component attached to the enemy object
        enemyAttack = GetComponent<EnemyAttack>();

        // Getting the PlayerMovement component to gain access to the player transform component
        playerTransform = FindAnyObjectByType<PlayerMovement>().transform;

        AIDestination.target = playerTransform;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        // Testing purposes to verify the output of the desired velocity from the AIPath component
        //Debug.Log("desiredVelocity: " + aiPath.desiredVelocity);
        idle();
        running();
        InAttackRange();

    }

    private void idle()
    {

        
        // Checking if enemy is moving
        if (aiPath.desiredVelocity.magnitude > 0.1f)
        {
            animator.SetBool("isWalking", true);
            return;
        }

        enemyAngle = Mathf.Atan2(aiPath.desiredVelocity.y, aiPath.desiredVelocity.x) * Mathf.Rad2Deg;

        //Testing purposes to verify angle is being calculated correctly
        //Debug.Log("Enemy Angle: " + enemyAngle);

        animator.SetFloat("Direction", enemyAngle);

    }

    void running()
    {
        // Checking if enemy is idle
        if (aiPath.desiredVelocity.magnitude <= 0.1f)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        enemyAngle = Mathf.Atan2(aiPath.desiredVelocity.y, aiPath.desiredVelocity.x) * Mathf.Rad2Deg;

        //Testing purposes to verify angle is being calculated correctly
        //Debug.Log("Enemy Angle: " + enemyAngle);

        // Setting the Direction parameter in the Animator to the calculated enemy angle
        animator.SetFloat("Direction", enemyAngle);

    }

    private void InAttackRange ()
    {
        if (playerTransform == null)
        {
            return;
        }
        
        if (Vector2.Distance(transform.position, playerTransform.position) <= attackRange)
        {

            animator.SetBool("isWalking", false);
            
            // Testing that enemy reaches attack state when player is within attack range
            //Debug.Log("Enemy is attacking the player!");
            aiPath.canMove = false;
            rb.linearVelocity = Vector2.zero;
            enemyAttack.Attack();

        }
        else
        {
            aiPath.canMove = true;
        }
    }
}
