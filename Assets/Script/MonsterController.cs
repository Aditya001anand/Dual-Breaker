using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterController : MonoBehaviour
{
    [Header("Stats")]
    public int health = 2;
    public float moveSpeed = 1f;
    public List<string> weaknesses = new List<string>();

    [Header("Combat")]
    public GameObject bulletPrefab;
    public float fireRate = 5f;

    [Header("Audio")]
    public AudioClip walkingSound;
    public AudioClip shootSound;

    // Private variables
    private Transform firePoint;
    private float fireTimer;
    private Transform playerTransform;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        firePoint = transform.Find("FirePoint");
        fireTimer = fireRate;

        // --- AUDIO SETUP ---
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null && walkingSound != null)
        {
            audioSource.clip = walkingSound;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        if (playerTransform == null) return;
        MoveTowardsPlayer();
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            FireBullet();
            fireTimer = fireRate;
        }
    }
    
    public void TakeDamage(string incomingPowerType)
    {
        if (weaknesses.Contains(incomingPowerType))
        {
            health--;
            if (health <= 0)
            {
                Die();
            }
        }
    }

    private void Die()
    {
        PowerupManager.lastEndState = GameEndState.WonBattle;
        SceneManager.LoadScene("EndScreen");
        Destroy(gameObject);
    }
    
    private void MoveTowardsPlayer()
    {
        if (transform.position.x < playerTransform.position.x)
        {
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
            spriteRenderer.flipX = false;
        }
        else
        {
            transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            spriteRenderer.flipX = true;
        }
    }

    private void FireBullet()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            audioSource.PlayOneShot(shootSound); // Play shoot sound
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }

    public void SetWeaknesses(string weak1, string weak2)
    {
        weaknesses.Clear();
        weaknesses.Add(weak1);
        weaknesses.Add(weak2);
    }
}