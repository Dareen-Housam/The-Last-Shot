using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float chipSpeed = 2f;
    public float lowHealthThreshold = 30f;
    public string gameOverSceneName = "GameOver";

    [Header("Damage Flash Settings")]
    public float flashFadeSpeed = 2.0f;

    [Header("Health Kits (Connected to Shop)")]
    // Make sure this name matches exactly what you wrote in your Kit ItemData!
    public string kitItemName = "Health Kit";
    public int healAmount = 10;
    public TextMeshProUGUI kitCountText;
    public AudioClip healSound;

    [Header("UI Connections")]
    public Slider realHealthSlider;
    public Slider easeHealthSlider;
    public Image fillImage;
    public Image damagePanel;

    [Header("Visual Settings")]
    public Gradient healthGradient;

    [Header("Audio")]
    public AudioSource sfxAudioSource;
    public AudioSource heartbeatSource;
    public AudioClip[] hurtSounds;
    public AudioClip deathSound;
    public AudioClip gameOverSound;

    private bool isDead = false;
    private bool isLowHealth = false;
    private PlayerMovement playerMovement;
    private float originalRunSpeed;

    void Start()
    {
        currentHealth = maxHealth;

        // Setup Sliders
        if (realHealthSlider != null)
        {
            realHealthSlider.maxValue = maxHealth;
            realHealthSlider.value = maxHealth;
        }
        if (easeHealthSlider != null)
        {
            easeHealthSlider.maxValue = maxHealth;
            easeHealthSlider.value = maxHealth;
        }

        UpdateHealthColor();
        UpdateKitUI(); // Shows correct count from Save Data immediately

        // Reset Damage Flash
        if (damagePanel != null)
        {
            Color c = damagePanel.color;
            c.a = 0f;
            damagePanel.color = c;
        }

        playerMovement = GetComponent<PlayerMovement>();
        if (playerMovement != null) originalRunSpeed = playerMovement.runSpeed;
    }

    void Update()
    {
        // 1. INPUT: Check for 'H' key to Heal
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            UseHealthKit();
        }

        // 2. Slider Animation
        if (easeHealthSlider != null && realHealthSlider != null)
        {
            if (easeHealthSlider.value != realHealthSlider.value)
            {
                easeHealthSlider.value = Mathf.Lerp(easeHealthSlider.value, currentHealth, Time.deltaTime * chipSpeed);
            }
        }

        CheckLowHealth();

        // 3. Damage Flash Logic
        if (damagePanel != null)
        {
            Color c = damagePanel.color;
            float targetAlpha = 0f;

            if (isLowHealth) targetAlpha = 0.4f;

            // Smooth fade to prevent flickering
            c.a = Mathf.MoveTowards(c.a, targetAlpha, Time.deltaTime * flashFadeSpeed);
            damagePanel.color = c;
        }
    }

    public void UseHealthKit()
    {
        // --- UPDATED LOGIC: CHECK PLAYERDATA ---
        int kitsOwned = 0;

        if (PlayerData.Instance != null)
        {
            kitsOwned = PlayerData.Instance.GetItemQuantity(kitItemName);
        }

        if (kitsOwned > 0 && currentHealth < maxHealth)
        {
            // Remove 1 kit from Save Data
            if (PlayerData.Instance != null)
            {
                PlayerData.Instance.ChangeItemQuantity(kitItemName, -1);
            }

            Heal(healAmount);

            if (sfxAudioSource != null && healSound != null)
            {
                sfxAudioSource.PlayOneShot(healSound);
            }

            UpdateKitUI();
        }
        else
        {
            Debug.Log($"Cannot heal! Health: {currentHealth}/{maxHealth}, Kits Owned: {kitsOwned}");
        }
    }

    void UpdateKitUI()
    {
        if (kitCountText != null)
        {
            int count = 0;
            if (PlayerData.Instance != null)
            {
                count = PlayerData.Instance.GetItemQuantity(kitItemName);
            }
            kitCountText.text = "KITS: " + count;
        }
    }

    void CheckLowHealth()
    {
        if (isDead) return;

        if (currentHealth <= lowHealthThreshold && !isLowHealth)
        {
            isLowHealth = true;
            if (heartbeatSource != null && !heartbeatSource.isPlaying)
            {
                heartbeatSource.loop = true;
                heartbeatSource.Play();
            }
            if (playerMovement != null) playerMovement.runSpeed = playerMovement.walkSpeed;
        }
        else if (currentHealth > lowHealthThreshold && isLowHealth)
        {
            isLowHealth = false;
            if (heartbeatSource != null) heartbeatSource.Stop();
            if (playerMovement != null) playerMovement.runSpeed = originalRunSpeed;
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (realHealthSlider != null) realHealthSlider.value = currentHealth;

        if (damagePanel != null)
        {
            Color c = damagePanel.color;
            c.a = 0.8f;
            damagePanel.color = c;
        }

        if (sfxAudioSource != null && hurtSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, hurtSounds.Length);
            if (!sfxAudioSource.isPlaying) sfxAudioSource.PlayOneShot(hurtSounds[randomIndex]);
        }

        UpdateHealthColor();

        if (currentHealth <= 0)
        {
            StartCoroutine(DieSequence());
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        if (realHealthSlider != null) realHealthSlider.value = currentHealth;
        UpdateHealthColor();
    }

    void UpdateHealthColor()
    {
        if (fillImage != null && realHealthSlider != null)
        {
            fillImage.color = healthGradient.Evaluate(realHealthSlider.normalizedValue);
        }
    }

    IEnumerator DieSequence()
    {
        isDead = true;
        currentHealth = 0;

        if (heartbeatSource != null) heartbeatSource.Stop();
        if (realHealthSlider != null) realHealthSlider.value = 0;
        if (playerMovement != null) playerMovement.enabled = false;

        AudioSource[] allAudio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource a in allAudio)
        {
            if (a != sfxAudioSource) a.Stop();
        }

        if (sfxAudioSource != null && deathSound != null)
        {
            sfxAudioSource.PlayOneShot(deathSound);
            yield return new WaitForSecondsRealtime(deathSound.length);
        }

        if (sfxAudioSource != null && gameOverSound != null)
        {
            sfxAudioSource.PlayOneShot(gameOverSound);
            yield return new WaitForSecondsRealtime(gameOverSound.length);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameOverSceneName);
    }
}