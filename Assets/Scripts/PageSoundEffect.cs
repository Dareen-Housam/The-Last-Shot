using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PageSoundEffect : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Runs automatically when this specific page appears
    void OnEnable()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }

    // Runs automatically when you click "Next" and this page disappears
    void OnDisable()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}