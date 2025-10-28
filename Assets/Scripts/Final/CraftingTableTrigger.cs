using UnityEngine;
using UnityEngine.SceneManagement;

public class CraftingTableTrigger : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "SampleScene";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CraftingTable"))
        {
            Debug.Log("Crafting Table touched — loading next scene...");
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
