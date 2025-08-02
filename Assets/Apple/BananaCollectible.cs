using UnityEngine;

public class BananaCollectible : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Banana collected!");
            Destroy(gameObject);
        }
    }
}