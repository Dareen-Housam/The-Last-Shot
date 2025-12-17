using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryController : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource backgroundMusic; // Drag the Audio Source here

    [Header("1. The Start (Video -> Images -> Choice Page)")]
    public GameObject[] introPages;

    [Header("2. Path A (Option 1 -> Win)")]
    public GameObject[] pathAPages; // Drag pages 9 and 10 here
    public string sceneA_Name = "Winner";

    [Header("3. Path B (Option 2 -> Fail/Menu)")]
    public GameObject[] pathBPages; // Drag page 11 and Video 2 here
    public string sceneB_Name = "MainMenu";

    [Header("UI Reference")]
    public GameObject nextButton; // The main "Next" button at the bottom

    private GameObject[] currentSequence;
    private int currentIndex = 0;
    private string finalSceneToLoad = "";

    void OnEnable()
    {
        // --- 1. FREEZE GAME ---
        Time.timeScale = 0f;

        // --- 2. PLAY MUSIC ---
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
        }

        // Start with the Intro sequence
        StartSequence(introPages);
        finalSceneToLoad = "";
    }

    void OnDisable()
    {
        // --- 1. UNFREEZE GAME ---
        Time.timeScale = 1f;

        // --- 2. STOP MUSIC ---
        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }
    }

    // --- NAVIGATION FUNCTIONS ---

    public void NextPage()
    {
        if (currentIndex < currentSequence.Length - 1)
        {
            currentIndex++;
            UpdateVisibility();
        }
        else
        {
            // End of list. If scene is queued, finish game.
            if (finalSceneToLoad != "")
            {
                FinishGameAndReset();
            }
        }
    }

    public void PreviousPage()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            UpdateVisibility();
        }
    }

    // --- CHOICE BUTTON FUNCTIONS ---
    public void ChooseOptionA()
    {
        finalSceneToLoad = sceneA_Name;
        StartSequence(pathAPages);
    }

    public void ChooseOptionB()
    {
        finalSceneToLoad = sceneB_Name;
        StartSequence(pathBPages);
    }

    // --- INTERNAL LOGIC ---

    void StartSequence(GameObject[] pages)
    {
        if (currentSequence != null)
        {
            foreach (GameObject g in currentSequence) g.SetActive(false);
        }

        currentSequence = pages;
        currentIndex = 0;
        UpdateVisibility();
    }

    void UpdateVisibility()
    {
        for (int i = 0; i < currentSequence.Length; i++)
        {
            currentSequence[i].SetActive(i == currentIndex);
        }

        // Hide "Next" button on Choice Page
        if (finalSceneToLoad == "" && currentIndex == currentSequence.Length - 1)
        {
            if (nextButton != null) nextButton.SetActive(false);
        }
        else
        {
            if (nextButton != null) nextButton.SetActive(true);
        }
    }

    void FinishGameAndReset()
    {
        Debug.Log("Game Over. Resetting Data and Loading: " + finalSceneToLoad);

        Time.timeScale = 1f; // Ensure time is running before loading

        // WIPE DATA
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        SceneManager.LoadScene(finalSceneToLoad);
    }
}