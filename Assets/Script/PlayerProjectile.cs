using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed = 25f;
    public string powerTypeTag; // This will be set by the player when it's fired

    void Start()
    {
        // Fire the projectile straight ahead
        GetComponent<Rigidbody2D>().velocity = transform.right * speed;
        // Destroy the projectile after 3 seconds if it doesn't hit anything
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if we hit an object tagged "Monster"
        if (other.CompareTag("Monster"))
        {
            // Tell the monster it took damage, passing the power type
            other.GetComponent<MonsterController>().TakeDamage(powerTypeTag);
            // Destroy the projectile on impact
            Destroy(gameObject);
        }
    }
}