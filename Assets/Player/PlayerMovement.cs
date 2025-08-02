// TEB1043 - OBJECT ORIENTED & PROGRAMMING
// Amirah Nailofar Muhamad Hafidz, 24007510, Computer Science
// Siti Ainna Zahid, 22011144, Information Technology

using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private int appleCount = 0;
    private int bananaCount = 0;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private int jumpCount = 0;
    private int maxJumpCount = 3;

    public int totalApplesToWin = 10;
    public int totalBananasToWin = 0;
    public bool isLevel2 = false;
    private bool hasWon = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateUI(appleCount, bananaCount, totalApplesToWin, totalBananasToWin);
        }
    }

    void Update()
    {
        if (hasWon) return; // Stop movement after winning

        // Move
        float moveInput = Input.GetAxis("Horizontal");
        Vector2 newVelocity = rb.linearVelocity;
        newVelocity.x = moveInput * moveSpeed;
        rb.linearVelocity = newVelocity;

        // Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded)
        {
            jumpCount = 0;
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount)
        {
            Vector2 jumpVelocity = rb.linearVelocity;
            jumpVelocity.y = jumpForce;
            rb.linearVelocity = jumpVelocity;
            jumpCount++;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasWon) return;

        if (other.CompareTag("Apple"))
        {
            appleCount++;
            Destroy(other.gameObject);
            Debug.Log("Apples Collected: " + appleCount);
            
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateUI(appleCount, bananaCount, totalApplesToWin, totalBananasToWin);
            }
        }
        
        if (other.CompareTag("Banana"))
        {
            bananaCount++;
            Destroy(other.gameObject);
            Debug.Log("Bananas Collected: " + bananaCount);
            
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateUI(appleCount, bananaCount, totalApplesToWin, totalBananasToWin);
            }
        }

        if (other.CompareTag("Finish") && appleCount >= totalApplesToWin && bananaCount >= totalBananasToWin)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        hasWon = true;
        rb.linearVelocity = Vector2.zero;
        
        if (isLevel2)
        {
            Debug.Log("🎉 Game Complete! All fruits collected and goal reached!");
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowVictory();
            }
        }
        else
        {
            Debug.Log("🎉 Level 1 Complete! Loading Level 2...");
            if (SceneTransitionManager.Instance != null)
            {
                SceneTransitionManager.Instance.LoadNextLevel();
            }
        }
    }
}
