using UnityEngine;
using System.IO;

public class PhotoBoardDisplay : MonoBehaviour
{
    [Header("Folder Settings")]
    [Tooltip("Leave empty to use the default game save folder")]
    public string photosFolder;

    [Header("Grid Settings")]
    public int rows = 4;
    public int columns = 5;
    public float spacingX = 0.05f;
    public float spacingY = 0.05f;
    public Vector2 imageScale = new Vector2(0.4f, 0.4f);

    [Header("Image Settings")]
    [Range(0.1f, 1f)]
    public float sizeMultiplier = 0.5f;

    [Header("Board Offset")]
    public Vector2 boardOffset = new Vector2(0.1f, -0.1f);

    void Start()
    {
        // 1. AUTO-DETECT FOLDER if left empty
        if (string.IsNullOrEmpty(photosFolder))
        {
            photosFolder = Path.Combine(Application.persistentDataPath, "Photos");
        }

        DisplayPhotos();
    }

    void DisplayPhotos()
    {
        // 2. CHECK & CREATE FOLDER (Safety Check)
        if (!Directory.Exists(photosFolder))
        {
            // If the folder doesn't exist, we just create it to stop the error.
            // (It will be empty, but it won't crash the game).
            Directory.CreateDirectory(photosFolder);
            Debug.Log("Photo folder created at: " + photosFolder);
            return; // Nothing to display yet
        }

        string[] pngFiles = Directory.GetFiles(photosFolder, "*.png");
        string[] jpgFiles = Directory.GetFiles(photosFolder, "*.jpg");
        string[] files = new string[pngFiles.Length + jpgFiles.Length];
        pngFiles.CopyTo(files, 0);
        jpgFiles.CopyTo(files, pngFiles.Length);

        int index = 0;

        // Ensure we have a Renderer to measure
        Renderer boardRenderer = GetComponent<Renderer>();
        if (boardRenderer == null)
        {
            Debug.LogError("PhotoBoardDisplay needs a Renderer component (like a Cube or Quad) to measure size!");
            return;
        }

        Vector3 boardSize = boardRenderer.bounds.size;

        // Calculate start positions based on board size
        float startX = -boardSize.x / 2 + (imageScale.x * sizeMultiplier) / 2 + boardOffset.x;
        float startY = boardSize.y / 2 - (imageScale.y * sizeMultiplier) / 2 + boardOffset.y;
        float zOffset = 0.01f; // Slight offset so it sits ON TOP of the board

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                if (index >= files.Length) return;

                byte[] data = File.ReadAllBytes(files[index]);
                Texture2D tex = new Texture2D(2, 2);
                tex.LoadImage(data);

                // Create the Photo Quad
                GameObject imgQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                imgQuad.name = "Photo_" + index; // Clean name
                imgQuad.transform.parent = transform;

                // Scale it
                imgQuad.transform.localScale = new Vector3(
                    imageScale.x * sizeMultiplier,
                    imageScale.y * sizeMultiplier,
                    1
                );

                // Position it relative to the parent (The Board)
                imgQuad.transform.localPosition = new Vector3(
                    startX + c * ((imageScale.x * sizeMultiplier) + spacingX),
                    startY - r * ((imageScale.y * sizeMultiplier) + spacingY),
                    zOffset
                );

                // Rotate to face outward (relative to board)
                imgQuad.transform.localEulerAngles = new Vector3(0, 180, 0);

                // Apply Texture
                Renderer rend = imgQuad.GetComponent<Renderer>();
                // Use Unlit/Texture so it doesn't look dark if there are no lights
                rend.material = new Material(Shader.Find("Unlit/Texture"));
                rend.material.mainTexture = tex;

                index++;
            }
        }
    }
}