using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Scene Settings")]
    public string gameSceneName = "demo_city_night";
    public string mainMenuSceneName = "MainMenu";

    [Header("UI References")]
    public GameObject settingsPanel;

    // 1. Open Settings
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    // 2. Close Settings
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    // 3. Restart Game (Loads the specific Game Scene)
    public void RestartGame()
    {
        // Important: Unpause the game first!
        Time.timeScale = 1f;

        // Load the mission scene directly
        SceneManager.LoadScene(gameSceneName);
    }

    // 4. Main Menu
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // 5. Quit Game
    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}