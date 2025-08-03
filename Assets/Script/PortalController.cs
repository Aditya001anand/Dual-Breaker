using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalController : MonoBehaviour
{
    [SerializeField]
    private string sceneToLoad = "BattleWorld";
    [SerializeField]
    private string portalOriginID;

    // ADD THIS LINE
    public AudioClip portalSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ADD THIS LINE
            AudioManager.instance.PlaySFX(portalSound);
            
            PowerupManager.instance.originLevel = portalOriginID;
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}