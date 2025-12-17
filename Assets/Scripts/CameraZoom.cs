using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float normalFOV = 60f;
    public float zoomFOV = 30f;
    public float zoomSpeed = 8f;

    [Header("Audio")]
    public AudioSource zoomAudio;

    // NEW: Allow other scripts to read this status
    public bool IsZooming { get; private set; }

    private Camera cam;
    private bool wasUsingZ = false;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.fieldOfView = normalFOV; // Force start normal
    }

    void OnDisable()
    {
        // Safety: Stop sound and reset view when script turns off
        if (zoomAudio != null && zoomAudio.isPlaying) zoomAudio.Stop();
        if (cam != null) cam.fieldOfView = normalFOV;

        IsZooming = false;
        wasUsingZ = false;
    }

    void Update()
    {
        if (cam == null) return;

        // 1. Check Input
        IsZooming = Keyboard.current.zKey.isPressed;

        if (IsZooming) wasUsingZ = true;

        // 2. Calculate Movement
        float target = IsZooming ? zoomFOV : normalFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, target, Time.deltaTime * zoomSpeed);

        // 3. Handle Sound
        if (zoomAudio != null)
        {
            float difference = Mathf.Abs(cam.fieldOfView - target);
            bool isMoving = difference > 0.5f;

            if (isMoving && wasUsingZ)
            {
                if (!zoomAudio.isPlaying) zoomAudio.Play();
            }
            else
            {
                if (zoomAudio.isPlaying) zoomAudio.Stop();

                if (!isMoving && !IsZooming)
                {
                    wasUsingZ = false;
                }
            }
        }
    }
}