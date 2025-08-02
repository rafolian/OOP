// TEB1043 - OBJECT ORIENTED & PROGRAMMING
// Amirah Nailofar Muhamad Hafidz, 24007510, Computer Science
// Siti Ainna Zahid, 22011144, Information Technology

using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 moveDirection = Vector3.right;
    public float moveDistance = 5f;
    public float moveSpeed = 2f;
    public bool startMovingRight = true;
    
    [Header("Movement Type")]
    public bool horizontalMovement = true;
    public bool verticalMovement = false;
    
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingToTarget = true;
    
    void Start()
    {
        startPosition = transform.position;
        
        if (horizontalMovement)
        {
            moveDirection = startMovingRight ? Vector3.right : Vector3.left;
        }
        else if (verticalMovement)
        {
            moveDirection = Vector3.up;
        }
        
        targetPosition = startPosition + (moveDirection * moveDistance);
    }
    
    void Update()
    {
        MovePlatform();
    }
    
    void MovePlatform()
    {
        Vector3 currentTarget = movingToTarget ? targetPosition : startPosition;
        
        transform.position = Vector3.MoveTowards(transform.position, currentTarget, moveSpeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, currentTarget) < 0.1f)
        {
            movingToTarget = !movingToTarget;
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}