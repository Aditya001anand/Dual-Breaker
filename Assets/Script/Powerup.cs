using UnityEngine;

public class Powerup : MonoBehaviour
{
    // ADD THIS LINE
    public AudioClip pickupSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ADD THIS LINE
            AudioManager.instance.PlaySFX(pickupSound);

            PowerupManager.instance.AddPowerup(gameObject.tag);
            Destroy(gameObject);
        }
    }
}