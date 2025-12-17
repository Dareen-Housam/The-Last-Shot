using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // Required for detecting Hover/Click

public class ButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private Button btn;

    void Start()
    {
        btn = GetComponent<Button>();
    }

    // Detects when the mouse goes OVER the button
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (btn != null && btn.interactable) // Only play if button is active
        {
            if (UISoundManager.Instance != null)
            {
                UISoundManager.Instance.PlayHover();
            }
        }
    }

    // Detects when the button is CLICKED
    public void OnPointerClick(PointerEventData eventData)
    {
        if (btn != null && btn.interactable)
        {
            if (UISoundManager.Instance != null)
            {
                UISoundManager.Instance.PlayClick();
            }
        }
    }
}