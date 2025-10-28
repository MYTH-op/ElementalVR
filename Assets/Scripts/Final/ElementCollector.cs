using UnityEngine;

public class ElementCollector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the collided object is tagged as "Collectable"
        if (other.CompareTag("Collectible"))
        {
            Destroy(other.gameObject);
        }
    }
}
