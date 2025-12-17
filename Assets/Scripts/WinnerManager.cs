using UnityEngine;
using UnityEngine.SceneManagement;

public class WinnerManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel;
    public string mainMenuSceneName = "MainMenu"; // Make sure this matches your scene name

    // 1. New Game Button: Resets EVERYTHING and goes to Main Menu
    public void StartNewGame()
    {
        Debug.Log("Winner! Resetting game data and returning to menu...");

        // Important: Unpause the game time
        Time.timeScale = 1f;

        // WIPE ALL SAVE DATA (Money, XP, Cameras, Story Progress)
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // Load the Main Menu
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // 2. Settings Button: Opens the settings panel
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    // 3. Close Settings Button
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
}