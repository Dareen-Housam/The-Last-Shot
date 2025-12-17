using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using TMPro;

public class TakePhoto : MonoBehaviour
{
    [Header("UI Groups")]
    public GameObject closedStateUI;
    public GameObject openStateUI;

    [Header("Zoom Feedback")]
    public Image zoomIcon;
    public TextMeshProUGUI zoomText;

    [Header("UI Connections")]
    public TextMeshProUGUI totalXPText;
    public TextMeshProUGUI notificationText;
    public Transform galleryContent;
    public GameObject galleryPanel;
    public RawImage photoPreviewUI;
    public Image flashImage;

    [Header("Camera Settings")]
    public float maxRange = 500f;
    public LayerMask obstacleLayer;
    public CameraZoom cameraZoomScript;

    [Header("Settings")]
    public GameObject polaroidPrefab;
    public int wallXpReward = 1;

    // --- NEW: Simplified Camera Data System ---
    [System.Serializable]
    public struct CameraLevel
    {
        public string itemName;      // MUST match Shop ItemData Name (e.g., "Pro Camera")
        public int capacity;         // e.g., 20
    }

    [Header("Camera Tier Setup (Order: BEST to WORST)")]
    public CameraLevel[] availableCameras;

    // This value is updated automatically by the script
    public int maxPhotos = 10;
    // ---------------------------------

    [Header("Audio")]
    public AudioSource sfxAudioSource;
    public AudioClip shutterSound;

    public int currentTotalXP = 0;
    private string saveFolder;
    private Camera cam;
    private bool taking = false;
    private bool isCameraMode = false;

    private Coroutine previewCoroutine;
    private Coroutine notificationRoutine;

    void Start()
    {
        cam = GetComponent<Camera>();

        // 1. Calculate Capacity based on owned items
        EquipBestCamera();

        if (cameraZoomScript != null)
        {
            cameraZoomScript.enabled = false;
            cam.fieldOfView = cameraZoomScript.normalFOV;
        }

        saveFolder = Path.Combine(Application.persistentDataPath, "Photos");
        if (!Directory.Exists(saveFolder)) Directory.CreateDirectory(saveFolder);

        if (galleryPanel != null) galleryPanel.SetActive(false);
        if (photoPreviewUI != null) photoPreviewUI.gameObject.SetActive(false);
        if (notificationText != null) notificationText.text = "";
        if (flashImage != null) flashImage.color = new Color(1, 1, 1, 0);

        UpdateCameraUIState();
        UpdateXPUI();
    }

    // --- NEW FUNCTION: Only Updates Capacity ---
    void EquipBestCamera()
    {
        if (PlayerData.Instance == null)
        {
            Debug.LogWarning("PlayerData not found. Using default maxPhotos.");
            return;
        }

        bool foundCamera = false;

        // Loop through the list (Best -> Worst)
        foreach (CameraLevel camLevel in availableCameras)
        {
            // Check if we own this camera
            if (PlayerData.Instance.GetItemQuantity(camLevel.itemName) > 0)
            {
                // FOUND IT!
                maxPhotos = camLevel.capacity;
                Debug.Log($"Equipped {camLevel.itemName}. Capacity set to {maxPhotos}");
                foundCamera = true;
                break; // Stop looking
            }
        }

        if (!foundCamera)
        {
            maxPhotos = 10;
            Debug.Log("No owned cameras found. Defaulting to 10.");
        }
    }
    // -------------------------------------------------

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame) ToggleGallery();

        bool isGalleryOpen = galleryPanel != null && galleryPanel.activeSelf;

        if (Keyboard.current.cKey.wasPressedThisFrame && !isGalleryOpen)
            ToggleCameraMode();

        if (isCameraMode && !isGalleryOpen)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && !taking)
            {
                StartCoroutine(CaptureSequence());
            }

            if (cameraZoomScript != null)
            {
                bool isZooming = cameraZoomScript.IsZooming;
                if (zoomIcon != null) zoomIcon.color = isZooming ? Color.green : Color.white;
                if (zoomText != null) zoomText.color = isZooming ? Color.green : Color.white;
            }
        }
    }

    void ToggleCameraMode()
    {
        isCameraMode = !isCameraMode;
        UpdateCameraUIState();
    }

    void UpdateCameraUIState()
    {
        if (isCameraMode)
        {
            if (openStateUI != null) openStateUI.SetActive(true);
            if (closedStateUI != null) closedStateUI.SetActive(false);
            if (cameraZoomScript != null) cameraZoomScript.enabled = true;
        }
        else
        {
            if (openStateUI != null) openStateUI.SetActive(false);
            if (closedStateUI != null) closedStateUI.SetActive(true);
            if (cameraZoomScript != null) cameraZoomScript.enabled = false;
        }
    }

    void ToggleGallery()
    {
        if (galleryPanel == null) return;
        bool isActive = !galleryPanel.activeSelf;
        galleryPanel.SetActive(isActive);

        if (isActive)
        {
            if (photoPreviewUI != null) photoPreviewUI.gameObject.SetActive(false);
            if (isCameraMode)
            {
                isCameraMode = false;
                UpdateCameraUIState();
            }
            if (closedStateUI != null) closedStateUI.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            UpdateCameraUIState();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    IEnumerator CaptureSequence()
    {
        // Use the new dynamic maxPhotos limit
        if (galleryContent.childCount >= maxPhotos)
        {
            ShowNotification($"<color=red>GALLERY FULL! ({maxPhotos} photos max)</color>");
            yield break;
        }

        taking = true;

        if (sfxAudioSource != null && shutterSound != null) sfxAudioSource.PlayOneShot(shutterSound);
        if (flashImage != null) StartCoroutine(FlashEffect());

        if (openStateUI != null) openStateUI.SetActive(false);

        yield return new WaitForEndOfFrame();

        Texture2D photoTexture = CaptureScreenTexture();

        int photoXP = 0;
        string bonusText = "";
        PhotoTarget target = ScanForTarget();

        if (target != null)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            photoXP = CalculateScore(target, distance, target.transform, out bonusText);
            target.wasPhotographed = true;
        }
        else
        {
            if (Physics.Raycast(transform.position, transform.forward, maxRange, obstacleLayer))
            {
                photoXP = wallXpReward;
                bonusText = "";
            }
            else photoXP = 0;
        }

        currentTotalXP += photoXP;
        UpdateXPUI();

        string filename = $"photo_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string fullPath = Path.Combine(saveFolder, filename);

        SpawnPolaroid(photoTexture, fullPath, photoXP);
        SavePhotoAsync(photoTexture.EncodeToPNG(), fullPath);

        if (isCameraMode && openStateUI != null) openStateUI.SetActive(true);
        ShowPreview(photoTexture);

        string message = $"<color=green>+{photoXP} XP</color>";
        if (photoXP > wallXpReward) message += $" {bonusText}";
        ShowNotification(message);

        taking = false;
    }

    PhotoTarget ScanForTarget()
    {
        PhotoTarget[] allTargets = FindObjectsByType<PhotoTarget>(FindObjectsSortMode.None);

        PhotoTarget bestTarget = null;
        float closestDist = maxRange;

        foreach (PhotoTarget t in allTargets)
        {
            Collider col = t.GetComponent<Collider>();
            if (col == null) col = t.GetComponentInChildren<Collider>();
            if (col == null) continue;

            Vector3 center = col.bounds.center;
            Vector3 head = center + new Vector3(0, col.bounds.extents.y * 0.9f, 0);
            Vector3 feet = center - new Vector3(0, col.bounds.extents.y * 0.9f, 0);

            if (IsPointVisible(center, t.transform) || IsPointVisible(head, t.transform) || IsPointVisible(feet, t.transform))
            {
                float dist = Vector3.Distance(transform.position, center);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    bestTarget = t;
                }
            }
        }
        return bestTarget;
    }

    bool IsPointVisible(Vector3 point, Transform targetTransform)
    {
        Vector3 vp = cam.WorldToViewportPoint(point);
        bool onScreen = (vp.x > 0 && vp.x < 1 && vp.y > 0 && vp.y < 1 && vp.z > 0);
        if (!onScreen) return false;

        float dist = Vector3.Distance(transform.position, point);
        Vector3 dir = point - transform.position;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, dir, out hit, dist, obstacleLayer))
        {
            if (hit.transform.root == targetTransform.root) return true;
            return false;
        }
        return true;
    }

    void SpawnPolaroid(Texture2D tex, string path, int xpValue)
    {
        GameObject go = Instantiate(polaroidPrefab, galleryContent);
        RawImage img = go.GetComponentInChildren<RawImage>();
        if (img != null) img.texture = tex;
        PhotoDelete deleteScript = go.GetComponent<PhotoDelete>();
        if (deleteScript != null) deleteScript.Setup(path, xpValue, this);
        go.transform.localScale = Vector3.zero;
        StartCoroutine(ScaleUp(go.transform));
    }

    public void RemoveXP(int amount)
    {
        currentTotalXP -= amount;
        if (currentTotalXP < 0) currentTotalXP = 0;
        UpdateXPUI();
        ShowNotification($"<color=red>-{amount} XP</color> (Photo Deleted)");
    }

    int CalculateScore(PhotoTarget target, float distance, Transform monsterT, out string bonusLog)
    {
        int score = target.baseXP;
        bonusLog = "";

        if (cam.fieldOfView < 45) { score += 5; bonusLog += "[Zoom]"; }
        if (distance < 15f) { score += 25; bonusLog += "[Risk]"; }
        if (target.aiScript != null && target.aiScript.isAttacking) { score += 50; bonusLog += "[ACTION]"; }
        return score;
    }

    void UpdateXPUI() { if (totalXPText != null) totalXPText.text = "XPs: " + currentTotalXP; }

    IEnumerator FlashEffect()
    {
        flashImage.color = new Color(1, 1, 1, 1);
        yield return new WaitForSeconds(0.1f);
        flashImage.color = new Color(1, 1, 1, 0);
    }

    void ShowNotification(string message)
    {
        if (notificationText != null)
        {
            if (notificationRoutine != null) StopCoroutine(notificationRoutine);
            notificationRoutine = StartCoroutine(NotificationCoroutine(message));
        }
    }

    IEnumerator NotificationCoroutine(string message)
    {
        notificationText.text = message;
        yield return new WaitForSeconds(2.5f);
        notificationText.text = "";
    }

    Texture2D CaptureScreenTexture()
    {
        RenderTexture rt = new RenderTexture(512, 512, 24);
        cam.targetTexture = rt;
        Texture2D tex = new Texture2D(512, 512, TextureFormat.RGB24, false);
        cam.Render();
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0);
        tex.Apply();
        cam.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);
        return tex;
    }

    void ShowPreview(Texture2D tex)
    {
        if (photoPreviewUI != null)
        {
            photoPreviewUI.texture = tex;
            photoPreviewUI.gameObject.SetActive(true);
            if (previewCoroutine != null) StopCoroutine(previewCoroutine);
            previewCoroutine = StartCoroutine(HidePreviewDelay(2.5f));
        }
    }

    IEnumerator HidePreviewDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (photoPreviewUI != null) photoPreviewUI.gameObject.SetActive(false);
    }

    async void SavePhotoAsync(byte[] bytes, string path)
    {
        await Task.Run(() => File.WriteAllBytes(path, bytes));
    }

    IEnumerator ScaleUp(Transform t)
    {
        float time = 0f;
        while (time < 0.25f)
        {
            t.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, time / 0.25f);
            time += Time.unscaledDeltaTime;
            yield return null;
        }
        t.localScale = Vector3.one;
    }
}