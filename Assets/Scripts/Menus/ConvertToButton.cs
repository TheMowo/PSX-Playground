
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class ConvertToButton : MonoBehaviour
{
    [Header("Navigation")]
    public ConvertToButton up;
    public ConvertToButton down;
    public ConvertToButton left;
    public ConvertToButton right;

    [Header("Button Events")]
    [SerializeField] private UnityEvent onClick;

    [Header("Button Colors")]
    [SerializeField] private GameObject buttonVisualObject;
    [SerializeField] private string normalHex = "#525252";
    [SerializeField] private string hoverHex = "#808080";
    [SerializeField] private string pressedHex = "#00FF00";

    private Color normalColor;
    private Color hoverColor;
    private Color pressedColor;

    private Renderer cachedRenderer;

    public bool IsHovered { get; private set; }

    private void Awake()
    {
        if (buttonVisualObject != null)
            cachedRenderer = buttonVisualObject.GetComponent<Renderer>();

        ColorUtility.TryParseHtmlString(normalHex, out normalColor);
        ColorUtility.TryParseHtmlString(hoverHex, out hoverColor);
        ColorUtility.TryParseHtmlString(pressedHex, out pressedColor);

        SetColor(normalColor);
    }

    public void HandleSelect()
    {
        if (IsHovered)
            return;

        IsHovered = true;
        SetColor(hoverColor);
    }

    public void HandleDeselect()
    {
        if (!IsHovered)
            return;

        IsHovered = false;
        SetColor(normalColor);
    }

    public void HandlePress()
    {
        SetColor(pressedColor);
        onClick?.Invoke();
    }

    public void HandleRelease()
    {
        SetColor(IsHovered ? hoverColor : normalColor);
    }

    private void SetColor(Color color)
    {
        if (cachedRenderer != null)
            cachedRenderer.material.color = color;
    }
}
