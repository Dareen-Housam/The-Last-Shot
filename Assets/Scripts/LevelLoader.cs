using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance; // Singleton to access it from anywhere

    [Header("UI References")]
    public GameObject loadingScreenCanvas; // Drag the Canvas holding the loading screen
    public Slider progressBar; // Optional: Drag a UI Slider here (or leave empty)

    void Awake()
    {
        // This ensures there is only ONE loader that survives between scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Destroy duplicates if we return to MainMenu
        }
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadAsynchronously(sceneName));
    }

    IEnumerator LoadAsynchronously(string sceneName)
    {
        // 1. Show the Loading Screen
        loadingScreenCanvas.SetActive(true);

        // Ensure time is running so the animation plays
        Time.timeScale = 1f;

        // 2. Start loading the scene in the background
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Optional: Prevent the scene from switching immediately until it's ready
        // operation.allowSceneActivation = false; 

        while (!operation.isDone)
        {
            // Calculate progress (Unity loads from 0 to 0.9, then flips to 1.0)
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Update Slider (if you have one)
            if (progressBar != null)
            {
                progressBar.value = progress;
            }

            yield return null;
        }

        // 3. Hide Screen after load finishes
        loadingScreenCanvas.SetActive(false);
    }
}