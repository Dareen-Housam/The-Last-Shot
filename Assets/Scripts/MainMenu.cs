using UnityEngine;
using UnityEngine.SceneManagement; // For scene management navigation
using UnityEngine.UI; // To control UI elements like Sound Toggle

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel; // Reference to the Settings Panel
    public GameObject storyPanel;    // Reference to the Story/Email Panel (ASSIGN THIS IN INSPECTOR)

    [Header("Scene Settings")]
    public string gameSceneName = "UrbunBuilding"; // The name of the game scene

    // 1. Play Button: Checks if player is new or returning
    public void PlayGame()
    {
        Debug.Log("Checking Player Progress...");

        // Check if the key "HasSeenStory" exists and is set to 1
        // 0 = False (First Time), 1 = True (Returning Player)
        if (PlayerPrefs.GetInt("HasSeenStory", 0) == 0)
        {
            // Case 1: First time playing -> Show the Story Panel
            Debug.Log("First Time User: Opening Story...");
            if (storyPanel != null)
            {
                storyPanel.SetActive(true);
            }
            else
            {
                Debug.LogError("Story Panel is not assigned in the Inspector!");
            }
        }
        else
        {
            // Case 2: Returning player -> Load Game directly
            Debug.Log("Returning User: Loading Game directly...");
            SceneManager.LoadScene(gameSceneName);
        }
    }

    // 2. Start Mission Button: Call this from the button INSIDE the Story Panel
    public void StartMission()
    {
        // Save that the player has seen the story
        PlayerPrefs.SetInt("HasSeenStory", 1);
        PlayerPrefs.Save(); // Save immediately

        Debug.Log("Story Finished. Loading Game...");
        SceneManager.LoadScene(gameSceneName);
    }

    // 3. Quit Button: Exits the application
    public void QuitGame()
    {
        Debug.Log("Quit Game!");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // 4. Settings Button: Opens the settings panel
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    // 5. Close Button (inside Settings): Closes the settings panel
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    // Function to save the selected character index
    public void SetCharacter(int characterIndex)
    {
        PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
        Debug.Log("Character Selected: " + characterIndex);
    }

    // 6. Sound Toggle: Mutes or unmutes the audio
    public void ToggleSound(bool isMuted)
    {
        if (isMuted)
        {
            AudioListener.volume = 0; // Mute sound
        }
        else
        {
            AudioListener.volume = 1; // Unmute sound
        }
    }

    // *** FOR TESTING ONLY ***
    // Right-click the script in Inspector and select "Reset Progress" to test again as a new player
    [ContextMenu("Reset Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("HasSeenStory");
        Debug.Log("Progress Reset! You are now a new player.");
    }
}