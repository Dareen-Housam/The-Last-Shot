using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Shop/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Item Details")]
    public string itemName = "New Item";
    public Sprite itemIcon;

    [Header("Shop Settings")]
    public int price = 100;

    [Header("Purchase Type")]
    public bool isOneTimePurchase = false; // Check TRUE for Cameras

    [Header("Camera Stats")]
    public string capacityDescription; // Write "15 Photos" or "30 Photos" here
}