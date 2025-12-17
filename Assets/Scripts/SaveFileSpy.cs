using UnityEngine;

public class SaveFileSpy : MonoBehaviour
{
    void Start()
    {
        Debug.Log("SAVE FILE SPY REPORT");

        // This prints EVERYTHING you have saved
        // Look for lines starting with "Inv_" (Inventory)

        // Note: Unity doesn't let us easily list all keys, 
        // so we will test the names you probably used.

        string[] commonNames = { "Basic Camera", "Camera", "Pro Camera", "Better Camera", "Health Kit" };

        foreach (string name in commonNames)
        {
            int quantity = PlayerPrefs.GetInt("Inv_" + name, 0);
            Debug.Log($"Item '{name}': You own {quantity}");
        }

        Debug.Log("------------------------------------");
    }
}