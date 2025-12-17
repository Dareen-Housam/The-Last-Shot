using UnityEngine;

public class UISoundManager : MonoBehaviour
{
    public static UISoundManager Instance;

    [Header("Audio Source")]
    public AudioSource uiAudioSource;

    [Header("Clips")]
    public AudioClip hoverSound;
    public AudioClip clickSound;

    private void Awake()
    {
        // Singleton pattern: Allows any script to access this easily
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keeps this alive between scenes
        }
    }

    public void PlayHover()
    {
        if (hoverSound != null && uiAudioSource != null)
        {
            uiAudioSource.PlayOneShot(hoverSound);
        }
    }

    public void PlayClick()
    {
        if (clickSound != null && uiAudioSource != null)
        {
            uiAudioSource.PlayOneShot(clickSound);
        }
    }
}