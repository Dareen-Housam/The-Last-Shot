using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour
{
    public ItemData data;

    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text priceText;

    [Header("Dynamic Info Text")]
    // Drag your existing "Quantity Text" object here!
    // The script will automatically change it to show Capacity for cameras.
    public TMP_Text infoText;

    public Button buyButton;

    void Start()
    {
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(BuyItem);
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (data == null) return;

        int currentQuantity = PlayerData.Instance.GetItemQuantity(data.itemName);

        // 1. Basic Name
        if (nameText != null) nameText.text = data.itemName;

        // 2. LOGIC: Decide what to write in the Info Text
        if (infoText != null)
        {
            if (data.isOneTimePurchase)
            {
                // === CAMERA ===
                // Instead of quantity, we write the Capacity (e.g. "15 Photos")
                infoText.text = data.capacityDescription;
            }
            else
            {
                // === KIT ===
                // For kits, we still want to see how many we have (e.g. "x3")
                infoText.text = "x" + currentQuantity;
            }
        }

        // 3. Button Logic (Grey out if owned or too expensive)
        if (data.isOneTimePurchase && currentQuantity >= 1)
        {
            // Camera Logic: If owned, disable button
            if (buyButton != null) buyButton.interactable = false;
            if (priceText != null) priceText.text = "OWNED";
        }
        else
        {
            // Kit Logic: Check money
            if (buyButton != null)
            {
                buyButton.interactable = PlayerData.Instance.CanAfford(data.price);
            }
            if (priceText != null) priceText.text = data.price + "$";
        }
    }

    public void BuyItem()
    {
        int currentQuantity = PlayerData.Instance.GetItemQuantity(data.itemName);

        // Prevent buying Camera twice
        if (data.isOneTimePurchase && currentQuantity >= 1) return;

        if (PlayerData.Instance.CanAfford(data.price))
        {
            PlayerData.Instance.SpendMoney(data.price);
            PlayerData.Instance.ChangeItemQuantity(data.itemName, 1);

            // Refresh UI for all items
            InventoryItem[] allItems = FindObjectsByType<InventoryItem>(FindObjectsSortMode.None);
            foreach (var item in allItems)
            {
                item.UpdateUI();
            }
        }
    }
}