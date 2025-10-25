using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;
    public List<string> collectedItems = new List<string>();
    public GameObject inventoryPanel;
    public Transform itemContainer;
    public GameObject itemSlotPrefab;

    void Awake()
    {
        Instance = this;
        inventoryPanel.SetActive(false);
    }

    public void AddItem(string itemName)
    {
        collectedItems.Add(itemName);
        UpdateInventoryUI();
    }

    void UpdateInventoryUI()
    {
        foreach (Transform child in itemContainer)
            Destroy(child.gameObject);

        foreach (string item in collectedItems)
        {
            GameObject slot = Instantiate(itemSlotPrefab, itemContainer);
            slot.GetComponentInChildren<Text>().text = item;
        }
    }

    public void ToggleInventory()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }
}
