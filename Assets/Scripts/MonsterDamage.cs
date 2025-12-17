using UnityEngine;

public class MonsterDamage : MonoBehaviour
{
    [Header("Settings")]
    public float damageAmount = 5f; // Keep this small (5)

    private MonsterAudio audioManager;
    private bool hasHitThisSwing = false;

    void Start()
    {
        // Try to find audio manager on the parent (The Monster body)
        audioManager = GetComponentInParent<MonsterAudio>();
    }

    // This runs every time the MonsterAI turns the HitSensor ON
    void OnEnable()
    {
        // Reset the flag so we can hit again!
        hasHitThisSwing = false;
    }

    void OnTriggerEnter(Collider other)
    {
        // Only hit the player if we haven't already hit them during THIS specific flash
        if (other.CompareTag("Player") && !hasHitThisSwing)
        {
            // 1. Play Sound
            if (audioManager != null)
            {
                audioManager.PlayHit();
            }

            // 2. Deal Damage
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
            }

            // 3. Mark as hit so we don't deal damage multiple times in a single frame
            hasHitThisSwing = true;
        }
    }
}