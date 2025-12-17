using UnityEngine;
using UnityEngine.AI;

public class MonsterAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource movementSource;
    public AudioSource sfxSource;

    [Header("Sound Clips")]
    public AudioClip idleSound;
    public AudioClip[] walkSteps;
    public AudioClip[] runSteps;
    public AudioClip attackSound; // The "Whoosh"
    public AudioClip roarSound;
    public AudioClip hitSound;    // The "Impact/Crunch"

    [Header("Combat")]
    public GameObject hitSensor; // <--- Drag your HitSensor object here!

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (idleSound != null && movementSource != null)
        {
            movementSource.clip = idleSound;
            movementSource.Play();
        }

        // Safety: Turn off the hitbox at start so player doesn't get hurt instantly
        if (hitSensor != null) hitSensor.SetActive(false);
    }

    // --- ANIMATION EVENTS ---

    // 1. Call this at the START of the punch frame
    public void EnableHitbox()
    {
        if (hitSensor != null) hitSensor.SetActive(true);

        // Also play the "Whoosh" attack sound here
        PlayAttack();
    }

    // 2. Call this at the END of the punch frame
    public void DisableHitbox()
    {
        if (hitSensor != null) hitSensor.SetActive(false);
    }

    public void PlayStep()
    {
        if (sfxSource == null || agent == null) return;

        // Play run sound if fast, walk sound if slow
        if (agent.velocity.magnitude > 3.5f)
        {
            if (runSteps != null && runSteps.Length > 0)
                sfxSource.PlayOneShot(runSteps[Random.Range(0, runSteps.Length)], 0.7f);
        }
        else
        {
            if (walkSteps != null && walkSteps.Length > 0)
                sfxSource.PlayOneShot(walkSteps[Random.Range(0, walkSteps.Length)], 0.4f);
        }
    }

    // Helper functions
    public void PlayAttack()
    {
        if (sfxSource != null)
        {
            sfxSource.pitch = Random.Range(0.85f, 1.15f);
            sfxSource.PlayOneShot(attackSound);
        }
    }

    public void PlayScream()
    {
        if (sfxSource != null) { sfxSource.pitch = 1.0f; sfxSource.PlayOneShot(roarSound); }
    }

    public void PlayHit()
    {
        if (sfxSource != null) { sfxSource.pitch = 1.0f; sfxSource.PlayOneShot(hitSound); }
    }
}