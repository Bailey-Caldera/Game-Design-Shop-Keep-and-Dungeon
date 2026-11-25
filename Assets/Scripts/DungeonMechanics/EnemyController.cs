using UnityEngine;
using Pathfinding;
using static EnemyAttack;

public class EnemyController : MonoBehaviour
{

    // Creating a reference to the AIPath component
    private AIPath aiPath;

    private AIDestinationSetter AIDestination;

    // Creating a reference to the Animator component
    [SerializeField] private Animator animator;

    [SerializeField] private GameObject EnemyCharacterModel;

    // Creating an object of the class EnemyAttack to access the Attack() method
    private EnemyAttack enemyAttack;

    // Getting a reference to the player object in the scene
    [SerializeField] private Transform playerTransform;

    Rigidbody2D rb;

    public Rigidbody2D EnemyRb
    {
        get {return rb;}
    }

    public Animator EnemyAnimator
    {
        get {return animator;}
    }

    public AIPath EnemyAIPath
    {
        get {return aiPath;}
    }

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
        //animator = GetComponentInChildren<Animator>();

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
        running();
        InAttackRange();

    }


    void running()
    {
        // Checking if enemy is moving
        if (aiPath.desiredVelocity.magnitude <= 0.1f)
        {
            animator.SetBool("isShooting", true);
            return;
        }
        else animator.SetBool("isShooting", false);

        enemyAngle = Mathf.Atan2(aiPath.desiredVelocity.y, aiPath.desiredVelocity.x) * Mathf.Rad2Deg;

        //Testing purposes to verify angle is being calculated correctly
        //Debug.Log("Enemy Angle: " + enemyAngle);

        // Setting the Direction parameter in the Animator to the calculated enemy angle
        //animator.SetFloat("Direction", enemyAngle);

        EnemyCharacterModel.transform.rotation = Quaternion.Euler(0f,90f - enemyAngle,0f);

    }

    private void InAttackRange ()
    {
        if (playerTransform == null)
        {
            return;
        }
        
        if (Vector2.Distance(transform.position, playerTransform.position) <= attackRange)
        {

            animator.SetBool("isShooting", true);

            Vector2 attackDirection = playerTransform.position - transform.position;

            enemyAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;

            EnemyCharacterModel.transform.rotation = Quaternion.Euler(0f,90f - enemyAngle,0f);
            
            
            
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
