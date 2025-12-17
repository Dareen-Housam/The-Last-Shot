using UnityEngine;
using UnityEngine.InputSystem;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;

    [Header("UI")]
    public GameObject inventoryScreenUI;

    [Header("Buttons to Hide")]
    // Drag your "Play / Start Hunt" button here in the Inspector
    public GameObject startHuntButton;

    public bool isOpen;
    public bool canOpen = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    void Start()
    {
        isOpen = false;

        // Hide Inventory UI at start
        if (inventoryScreenUI != null) inventoryScreenUI.SetActive(false);

        // Ensure the Play Button is VISIBLE at start
        if (startHuntButton != null) startHuntButton.SetActive(true);
    }

    void Update()
    {
        if (canOpen && Keyboard.current.pKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;

        // 1. Toggle the Inventory UI
        if (inventoryScreenUI != null)
            inventoryScreenUI.SetActive(isOpen);

        // 2. Toggle the Start Hunt Button (Opposite of Inventory)
        if (startHuntButton != null)
        {
            // If Inventory is OPEN (true), Button is HIDDEN (false)
            // If Inventory is CLOSED (false), Button is VISIBLE (true)
            startHuntButton.SetActive(!isOpen);
        }

        if (isOpen)
        {
            Time.timeScale = 0f; // Freeze Game

            // Unlock Cursor so you can click items
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f; // Unfreeze Game

            // Lock Cursor (Optional: remove this if you want the cursor free in the menu scene)
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void CloseInventory()
    {
        isOpen = false;
        if (inventoryScreenUI != null) inventoryScreenUI.SetActive(false);

        // Force the Play Button back on if we close the inventory
        if (startHuntButton != null) startHuntButton.SetActive(true);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}