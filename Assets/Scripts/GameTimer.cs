using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameTimer : MonoBehaviour
{
    [Header("UI Connections")]
    public TextMeshProUGUI timerText;

    [Header("Settings")]
    public float totalTimeInSeconds = 300f;
    public string gameOverSceneName = "GameOver";
    private float currentTime;
    private bool timerRunning = true;

    [Header("Audio Settings")]
    public AudioSource timerAudioSource;
    public AudioClip tickingSound;

    [Header("Time Up Sequence")]
    public AudioClip timeUpSound;
    public AudioClip gameOverSound;

    private bool warningModeStarted = false;

    void Start()
    {
        currentTime = totalTimeInSeconds;
        AudioListener.pause = false;
        if (timerText != null) timerText.color = Color.white;
    }

    void Update()
    {
        if (timerRunning)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 30f && !warningModeStarted)
            {
                StartWarningMode();
            }

            if (currentTime <= 0)
            {
                currentTime = 0;
                StartCoroutine(GameOverSequence());
            }

            UpdateTimerUI();
        }
    }

    void StartWarningMode()
    {
        warningModeStarted = true;
        if (timerText != null) timerText.color = Color.red;

        if (timerAudioSource != null && tickingSound != null)
        {
            timerAudioSource.clip = tickingSound;
            timerAudioSource.spatialBlend = 0f;
            timerAudioSource.loop = true;
            timerAudioSource.Play();
        }
    }

    IEnumerator GameOverSequence()
    {
        timerRunning = false;
        Debug.Log("MISSION FAILED! TIME UP.");

        Time.timeScale = 0f;

        // Silence other sounds
        AudioSource[] allAudio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource a in allAudio)
        {
            if (a != timerAudioSource) a.Stop();
        }

        // 1. Play Alarm & Wait
        if (timerAudioSource != null && timeUpSound != null)
        {
            timerAudioSource.PlayOneShot(timeUpSound);
            yield return new WaitForSecondsRealtime(timeUpSound.length);
        }

        // 2. Play Game Over Music & WAIT FOR IT
        if (timerAudioSource != null && gameOverSound != null)
        {
            timerAudioSource.PlayOneShot(gameOverSound);
            // This is the line that fixes the cut-off:
            yield return new WaitForSecondsRealtime(gameOverSound.length);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameOverSceneName);
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            float minutes = Mathf.FloorToInt(currentTime / 60);
            float seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }
}