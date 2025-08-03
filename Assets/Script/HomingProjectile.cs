using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;
    public int damage = 1;

    private Rigidbody2D rb;
    private Transform playerTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Find the player GameObject by its tag
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // Destroy the bullet after its lifetime expires
        Destroy(gameObject, lifeTime);
    }

    // Use FixedUpdate for physics-based movement
    void FixedUpdate()
    {
        if (playerTransform == null)
        {
            // If player is not found (e.g., already destroyed), just fly straight.
            // Or you could destroy the bullet.
            return;
        }

        // Calculate the direction from the bullet to the player
        Vector2 direction = (playerTransform.position - transform.position).normalized;

        // Set the bullet's velocity to move in that direction
        rb.velocity = direction * speed;

        // Optional: Rotate the bullet to face the player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    // This function is called when the bullet's trigger collider hits another collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object we hit has the "Player" tag
        if (other.CompareTag("Player"))
        {
            // Get the PlayerController component from the player and call TakeDamage
            other.GetComponent<PlayerController>().TakeDamage(damage);

            // Destroy the bullet on impact
            Destroy(gameObject);
        }
    }
}