using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton instance
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource musicSource; // The component that plays background music
    public AudioSource sfxSource;   // The component that plays sound effects

    [Header("Music")]
    public AudioClip backgroundMusic; // Drag your main music clip here

    private void Awake()
    {
        // --- Singleton Setup ---
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Start playing the background music as soon as the game starts
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    /// <summary>
    /// Call this from any script to play a one-shot sound effect.
    /// </summary>
    /// <param name="clip">The sound effect clip to play.</param>
    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}