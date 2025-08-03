using UnityEngine;

public class Spring : MonoBehaviour
{
  
    public AudioClip springSound;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
          
            Rigidbody2D playerRb = other.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
              
                AudioManager.instance.PlaySFX(springSound);
            }
        }
    }
}