using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class HelicopterExit : MonoBehaviour
{
    [Header("Mission Requirement")]
    public int xpQuota = 700;

    [Header("UI Reference")]
    public GameObject extractionPromptUI; // The "Press E to Escape" text
    public GameObject missionReportPanel; // The Win screen panel
    public Button continueButton;

    [Header("UI to Close (Drag Panels Here)")]
    public GameObject inventoryPanel; // Drag your 'InventoryCanvas' or Tab menu here
    public GameObject cameraPanel;    // Drag your Camera UI or Phone object here

    [Header("Report Text")]
    public TextMeshProUGUI xpResultText;
    public TextMeshProUGUI moneyResultText;

    [Header("Scene Names")]
    public string homeSceneName = "UrbunBuilding";
    public string winnerSceneName = "Winner"; // Assuming you want to go to the Winner scene first
    public string gameOverSceneName = "GameOver";

    [Header("Settings")]
    public int currentLevelDifficulty = 1;
    public float countingSpeed = 1.5f;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip successSound;
    public AudioClip failureSound;
    public AudioClip counterTickSound;

    private bool isPlayerInZone = false;
    private int finalXP = 0;
    private int finalMoney = 0;

    void Start()
    {
        if (extractionPromptUI != null) extractionPromptUI.SetActive(false);
        if (missionReportPanel != null) missionReportPanel.SetActive(false);
    }

    void Update()
    {
        // Check for "E" press only if player is in zone and the report isn't already open
        if (isPlayerInZone && Keyboard.current.eKey.wasPressedThisFrame && !missionReportPanel.activeSelf)
        {
            CheckMissionStatus();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;

            // 1. Show the interaction text
            if (extractionPromptUI != null) extractionPromptUI.SetActive(true);

            // 2. FORCE CLOSE other UI (Camera / Inventory)
            if (inventoryPanel != null) inventoryPanel.SetActive(false);
            if (cameraPanel != null) cameraPanel.SetActive(false);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;

            // Hide the prompt when leaving the zone
            if (extractionPromptUI != null) extractionPromptUI.SetActive(false);
        }
    }

    void CheckMissionStatus()
    {
        // Hide prompt so it doesn't overlap the report
        if (extractionPromptUI != null) extractionPromptUI.SetActive(false);

        // Calculate XP from the Camera script
        TakePhoto cameraScript = FindFirstObjectByType<TakePhoto>();
        if (cameraScript != null)
        {
            finalXP = cameraScript.currentTotalXP;
        }

        if (finalXP >= xpQuota)
        {
            ShowWinReport();
        }
        else
        {
            StartCoroutine(TriggerMissionFailRoutine());
        }
    }

    void ShowWinReport()
    {
        Debug.Log("Mission SUCCESS! Starting animation...");

        // Calculate Money based on XP and Difficulty
        float moneyCalc = (finalXP / 10f) * (1f + (0.1f * currentLevelDifficulty));
        finalMoney = Mathf.RoundToInt(moneyCalc);

        SilenceWorld();
        FreezeGame();

        if (audioSource != null && successSound != null)
        {
            audioSource.PlayOneShot(successSound);
        }

        if (missionReportPanel != null) missionReportPanel.SetActive(true);

        // Start counting numbers
        StartCoroutine(CountNumbersRoutine());
    }

    IEnumerator CountNumbersRoutine()
    {
        if (continueButton != null) continueButton.interactable = false;
        if (xpResultText != null) xpResultText.text = "XP Earned: 0";
        if (moneyResultText != null) moneyResultText.text = "Money Earned: $0";

        float timer = 0f;
        float soundTimer = 0f;

        // --- 1. XP Animation ---
        while (timer < countingSpeed)
        {
            timer += Time.unscaledDeltaTime;
            soundTimer += Time.unscaledDeltaTime;
            float progress = timer / countingSpeed;
            int currentDisplayXP = (int)Mathf.Lerp(0, finalXP, progress);

            if (xpResultText != null) xpResultText.text = "XP Earned: " + currentDisplayXP;

            if (soundTimer >= 0.08f)
            {
                if (audioSource != null && counterTickSound != null) audioSource.PlayOneShot(counterTickSound);
                soundTimer = 0f;
            }
            yield return null;
        }
        if (xpResultText != null) xpResultText.text = "XP Earned: " + finalXP;

        yield return new WaitForSecondsRealtime(0.5f);

        // --- 2. Money Animation ---
        timer = 0f;
        soundTimer = 0f;
        while (timer < countingSpeed)
        {
            timer += Time.unscaledDeltaTime;
            soundTimer += Time.unscaledDeltaTime;
            float progress = timer / countingSpeed;
            int currentDisplayMoney = (int)Mathf.Lerp(0, finalMoney, progress);

            if (moneyResultText != null) moneyResultText.text = "Money Earned: $" + currentDisplayMoney;

            if (soundTimer >= 0.08f)
            {
                if (audioSource != null && counterTickSound != null) audioSource.PlayOneShot(counterTickSound);
                soundTimer = 0f;
            }
            yield return null;
        }
        if (moneyResultText != null) moneyResultText.text = "Money Earned: $" + finalMoney;

        if (continueButton != null) continueButton.interactable = true;
    }

    IEnumerator TriggerMissionFailRoutine()
    {
        Debug.Log("Mission FAILED! Not enough XP.");

        SilenceWorld();
        FreezeGame();

        if (audioSource != null && failureSound != null)
        {
            audioSource.PlayOneShot(failureSound);
            yield return new WaitForSecondsRealtime(failureSound.length);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 1f; // Must unfreeze to load scene

        // Use LevelLoader if available, otherwise standard load
        if (LevelLoader.Instance != null)
        {
            LevelLoader.Instance.LoadScene(gameOverSceneName);
        }
        else
        {
            SceneManager.LoadScene(gameOverSceneName);
        }
    }

    void SilenceWorld()
    {
        AudioSource[] allAudio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource a in allAudio)
        {
            if (a != audioSource) a.Stop();
        }
    }

    void FreezeGame()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // --- BUTTON EVENT: CALLED BY UI BUTTON ---
    public void SaveAndLeave()
    {
        Time.timeScale = 1f; // Important: Unfreeze before leaving

        // 1. Save Last Mission Stats (for display in next scene)
        PlayerPrefs.SetInt("LastMissionXP", finalXP);
        PlayerPrefs.SetInt("LastMissionMoney", finalMoney);
        PlayerPrefs.Save();

        // 2. Add to LIFETIME Stats in PlayerData (Persistent Save)
        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.AddMoney(finalMoney);
            PlayerData.Instance.AddXP(finalXP);
            Debug.Log($"Added {finalMoney} Money and {finalXP} XP to saved data.");
        }
        else
        {
            Debug.LogError("PlayerData Instance not found! Data NOT saved.");
        }

        // 3. Load the Scene (using Loader if available)
        if (LevelLoader.Instance != null)
        {
            LevelLoader.Instance.LoadScene(winnerSceneName);
        }
        else
        {
            SceneManager.LoadScene(winnerSceneName);
        }
    }
}