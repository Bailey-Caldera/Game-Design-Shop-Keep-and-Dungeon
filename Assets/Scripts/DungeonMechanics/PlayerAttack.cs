using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{

    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private Transform bulletSpawnPoint;

    [SerializeField] private Transform EnemyTransform;

    private AudioSource audioSource;

    [SerializeField] AudioClip shooting;

    public float attackCooldown;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayerShooting(Vector2 direction)
    {

        audioSource.PlayOneShot(shooting);
        Rigidbody2D bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, transform.rotation).GetComponent<Rigidbody2D>();
        bullet.linearVelocity = direction.normalized * 5f;
        attackCooldown = 1f;
        Destroy(bullet.gameObject, 3f);
    }

}
