using UnityEngine;

public class ShopStoryManager : MonoBehaviour
{
    [Header("Story Settings")]
    public int xpThreshold = 1400; // Requirement (e.g., 2 wins * 700xp)
    public GameObject storyPanel1400; // Drag your UI Panel here

    void Start()
    {
        // 1. Ensure Panel is hidden when scene starts

        if (storyPanel1400 != null) storyPanel1400.SetActive(false);

        // 2. Check conditions
        CheckForStory();

        if (PlayerData.Instance != null)
        {
            Debug.Log($"TEST REPORT: Total XP is {PlayerData.Instance.TotalLifetimeXP}. Threshold is {xpThreshold}. Has Seen Story? {PlayerData.Instance.HasSeenStory1400}");
        }
    }

    void CheckForStory()
    {
        if (PlayerData.Instance == null) return;

        int currentTotalXP = PlayerData.Instance.TotalLifetimeXP;
        bool hasSeen = PlayerData.Instance.HasSeenStory1400;

        Debug.Log($"Checking Story Logic -> XP: {currentTotalXP}, Already Seen: {hasSeen}");

        // If we have enough XP and HAVEN'T seen it yet...
        if (currentTotalXP >= xpThreshold && !hasSeen)
        {
            ShowStory();
        }
    }

    void ShowStory()
    {
        if (storyPanel1400 != null)
        {
            // Show Panel
            storyPanel1400.SetActive(true);

            // Mark as seen immediately so it doesn't loop
            PlayerData.Instance.HasSeenStory1400 = true;

            // Optional: Unlock cursor just in case
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Connect your panel's "Continue" button to this function
    public void CloseStoryPanel()
    {
        if (storyPanel1400 != null)
        {
            storyPanel1400.SetActive(false);
        }
    }
}