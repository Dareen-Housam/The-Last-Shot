using UnityEngine;

public class PhotoTarget : MonoBehaviour
{
    [Header("Base Stats")]
    public string targetName = "Monster";
    public int baseXP = 10;  // Minimum score (e.g. for a bad photo)

    [Header("AI Reference")]
    public MonsterAI aiScript; // Drag the MonsterAI script here manually

    [HideInInspector]
    public bool wasPhotographed = false;

    void Start()
    {
        // Searches parents too, in case the collider is on a bone
        if (aiScript == null) aiScript = GetComponentInParent<MonsterAI>();
    }
}