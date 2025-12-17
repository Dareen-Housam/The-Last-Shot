using UnityEngine;
using UnityEngine.UI; // Essential for the Button
using System.IO;

public class PhotoDelete : MonoBehaviour
{
    [Header("UI Connection")]
    // Drag your "X" Button from the Prefab into this slot in the Inspector
    public Button deleteButton;

    private string myFilePath;
    private int myXPValue;
    private TakePhoto mainCamera;

    public void Setup(string path, int xp, TakePhoto cameraScript)
    {
        myFilePath = path;
        myXPValue = xp;
        mainCamera = cameraScript;

        // --- NEW: Automatically connect the button logic ---
        if (deleteButton != null)
        {
            // Reset any previous connections to be safe
            deleteButton.onClick.RemoveAllListeners();
            // Tell the button: "When clicked, run the DeletePhoto function"
            deleteButton.onClick.AddListener(DeletePhoto);
        }
    }

    public void DeletePhoto()
    {
        // 1. Delete file from computer
        if (File.Exists(myFilePath))
        {
            File.Delete(myFilePath);
        }

        // 2. Remove XP from the total
        if (mainCamera != null)
        {
            mainCamera.RemoveXP(myXPValue);
        }

        // 3. Destroy this Polaroid UI Object
        Destroy(gameObject);
    }
}