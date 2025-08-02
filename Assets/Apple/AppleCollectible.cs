
using UnityEngine;

public class AppleCollectible : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Apple collected!");
            Destroy(gameObject);
        }
    }
}
