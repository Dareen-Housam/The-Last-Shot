using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // Needed for the new Input System

public class ShopExit : MonoBehaviour
{
    [Header("Scene Settings")]
    public string gameSceneName = "demo_city_night";

    [Header("Interaction Settings")]
    public Key startKey = Key.E; // Choose which key starts the game

    void Update()
    {
        // Check every frame: Did the user press the key?
        if (Keyboard.current[startKey].wasPressedThisFrame)
        {
            PlayGame();
        }
    }

    public void PlayGame()
    {
        Debug.Log("Key Pressed! Loading Game...");
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }
}