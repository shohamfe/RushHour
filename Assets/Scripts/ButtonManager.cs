using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Text Positioning")] [SerializeField]
    private RectTransform textTransform;

    [SerializeField] private Vector2 normalPosition = Vector2.zero;
    [SerializeField] private Vector2 hoverPosition = Vector2.zero;
    [SerializeField] private Vector2 pressedPosition = new(0, -2);

    [Header("Button Text")] [SerializeField]
    private TextMeshProUGUI buttonText;

    private void Start()
    {
        // Auto-find components if not assigned
        if (textTransform == null && buttonText == null)
        {
            buttonText = GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
                textTransform = buttonText.rectTransform;
        }
        else if (textTransform == null && buttonText != null)
        {
            textTransform = buttonText.rectTransform;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (textTransform != null)
            textTransform.anchoredPosition = pressedPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (textTransform != null)
            textTransform.anchoredPosition = hoverPosition;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (textTransform != null)
            textTransform.anchoredPosition = normalPosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Deselect the button to prevent "selected" state
        EventSystem.current.SetSelectedGameObject(null);

        if (textTransform != null)
            textTransform.anchoredPosition = hoverPosition;
    }

    public void SetButtonText(string text)
    {
        if (buttonText != null)
            buttonText.text = text;
    }
}