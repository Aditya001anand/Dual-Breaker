using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Components")]
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D myBoxCollider; // ADDED: For hazard detection

    [Header("Health")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Movement Settings")]
    public float moveSpeed = 7f;
    private float moveInput;

    [Header("Jump Settings")]
    public float jumpForce = 15f;
    private bool isGrounded;
    public Transform feetPosition;
    public float checkRadius = 0.3f;
    public LayerMask whatIsGround;

    private bool isFacingRight = true;
    private bool isAlive = true;
    public AudioClip deathSound;// ADDED: To track player's life state

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        myBoxCollider = GetComponent<BoxCollider2D>(); // ADDED: Get the capsule collider
    }

    void Update()
    {
        // ADDED: Stop all updates if the player is not alive
        if (!isAlive) { return; }

        moveInput = Input.GetAxisRaw("Horizontal");

        anim.SetBool("isRunning", moveInput != 0);

        isGrounded = Physics2D.OverlapCircle(feetPosition.position, checkRadius, whatIsGround);
        anim.SetBool("isGrounded", isGrounded);

        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // ADDED: Check for death conditions each frame
        Die();
    }

    void FixedUpdate()
    {
        // ADDED: Stop physics if the player is not alive
        if (!isAlive) { return; }

        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        FlipController();
    }

    private void FlipController()
    {
        if (moveInput > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && isFacingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        spriteRenderer.flipX = !isFacingRight;
    }
      
    // ADDED: The entire Die() method
    private void Die()
    {
        if (myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Enemies", "Hazards")) || currentHealth <= 0)
        {
             AudioManager.instance.PlaySFX(deathSound);
            isAlive = false;
            anim.SetTrigger("Dying");
            rb.velocity = new Vector2(5f, 10f);
            if (myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Enemies")))
            {
                PowerupManager.lastEndState = GameEndState.DiedInBattle;
                SceneManager.LoadScene("EndScreen");
            } // Death bounce
            if (myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Hazards")))
            {
                PowerupManager.lastLevelName = SceneManager.GetActiveScene().name;
                PowerupManager.lastEndState = GameEndState.DiedInLevel;
                SceneManager.LoadScene("EndScreen");
            }

            // NOTE: The line below requires a "GameSession" script to manage game state.
                // I have commented it out to prevent errors if you don't have one.
                // FindObjectOfType<GameSession>().ProcessPlayerDeath();
            }
    }
    public void TakeDamage(int damage)
{
    if (!isAlive) return; // Can't take damage if already dead

    currentHealth -= damage;
    Debug.Log("Player Health: " + currentHealth);

    if (currentHealth <= 0)
    {
        // If health is zero or less, call your existing Die() method
        Die();
    }
}
}