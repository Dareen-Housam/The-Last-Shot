using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource stepSource;

    [Header("Footstep Sounds")]
    public AudioClip[] stepSounds; // <--- Just ONE list for everything

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Called by Animation Event: "PlayStep"
    public void PlayStep()
    {
        if (stepSource == null || stepSounds.Length == 0) return;

        // 1. Pick a random sound from the single list
        AudioClip clip = stepSounds[Random.Range(0, stepSounds.Length)];

        // 2. Check if Running (Speed > 4)
        bool isRunning = controller.velocity.magnitude > 4.0f;

        if (isRunning)
        {
            // RUNNING: Louder and slightly higher pitch (faster)
            stepSource.pitch = Random.Range(1.1f, 1.3f);
            stepSource.PlayOneShot(clip, 0.7f); // Volume 0.7
        }
        else
        {
            // WALKING: Normal pitch and quieter
            stepSource.pitch = Random.Range(0.9f, 1.0f);
            stepSource.PlayOneShot(clip, 0.4f); // Volume 0.4
        }
    }
}