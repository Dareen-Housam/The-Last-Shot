using UnityEngine;

public class TablePrompt : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject promptUI;

    // We add this flag to track if the player is currently standing there
    private bool isPlayerInZone = false;

    void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);
    }

    void Update()
    {
        // Only run logic if the player is standing in the zone
        if (isPlayerInZone)
        {
            if (InventorySystem.Instance != null)
            {
                // Logic: Hide the prompt if the inventory is OPEN. Show it if CLOSED.
                if (InventorySystem.Instance.isOpen)
                {
                    if (promptUI.activeSelf) promptUI.SetActive(false);
                }
                else
                {
                    if (!promptUI.activeSelf) promptUI.SetActive(true);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;

            // Allow opening
            if (InventorySystem.Instance != null)
            {
                InventorySystem.Instance.canOpen = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;

            // Force hide the text immediately when leaving
            if (promptUI != null) promptUI.SetActive(false);

            // Block & Close Inventory
            if (InventorySystem.Instance != null)
            {
                InventorySystem.Instance.canOpen = false;
                InventorySystem.Instance.CloseInventory();
            }
        }
    }
}