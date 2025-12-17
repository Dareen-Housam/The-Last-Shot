using UnityEngine;
using UnityEditor; // Needed for the menu item

public class ResetData : MonoBehaviour
{
    // This adds a button at the top of your Unity Editor menu bar
    [MenuItem("Tools/Reset Save Data")]
    public static void ClearSaveData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("SAVE DATA CLEARED! You now have 0 items.");
    }
}