using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            // Add to inventory
            InventorySystem.Instance.AddItem(other.name);
            Destroy(other.gameObject);
        }
    }
}
