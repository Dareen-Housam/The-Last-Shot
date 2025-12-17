using UnityEngine;
using TMPro;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    [Header("Settings")]
    public int startingMoney = 0;
    public string firstCameraName = "Basic Camera";

    [Header("UI References")]
    public TMP_Text moneyTextUI;

    // --- MONEY SYSTEM ---
    public int Money
    {
        get { return PlayerPrefs.GetInt("PlayerMoney", startingMoney); }
        set
        {
            PlayerPrefs.SetInt("PlayerMoney", value);
            PlayerPrefs.Save();
            UpdateMoneyUI();
        }
    }

    // --- NEW: LIFETIME XP SYSTEM ---
    public int TotalLifetimeXP
    {
        get { return PlayerPrefs.GetInt("TotalLifetimeXP", 0); }
        set
        {
            PlayerPrefs.SetInt("TotalLifetimeXP", value);
            PlayerPrefs.Save();
        }
    }

    // --- NEW: STORY PROGRESS SYSTEM ---
    public bool HasSeenStory1400
    {
        get { return PlayerPrefs.GetInt("Story_1400_Shown", 0) == 1; }
        set
        {
            PlayerPrefs.SetInt("Story_1400_Shown", value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        // 1. Give Free Camera
        if (GetItemQuantity(firstCameraName) == 0)
        {
            Debug.Log("New Game Detected: Granting Free Camera.");
            ChangeItemQuantity(firstCameraName, 1);
        }

        UpdateMoneyUI();
    }

    // --- MONEY METHODS ---
    public void AddMoney(int amount)
    {
        Money += amount;
    }

    public bool CanAfford(int cost)
    {
        return Money >= cost;
    }

    public void SpendMoney(int cost)
    {
        if (CanAfford(cost))
        {
            Money -= cost;
        }
    }

    public void UpdateMoneyUI()
    {
        if (moneyTextUI != null)
        {
            moneyTextUI.text = "Money: $" + Money.ToString();
        }
    }

    // --- NEW: XP METHODS ---
    public void AddXP(int amount)
    {
        TotalLifetimeXP += amount;
        Debug.Log("Lifetime XP Updated: " + TotalLifetimeXP);
    }

    // --- INVENTORY SYSTEM ---
    public int GetItemQuantity(string itemName)
    {
        return PlayerPrefs.GetInt("Inv_" + itemName, 0);
    }

    public void ChangeItemQuantity(string itemName, int amount)
    {
        int current = GetItemQuantity(itemName);
        PlayerPrefs.SetInt("Inv_" + itemName, current + amount);
        PlayerPrefs.Save();
    }
}