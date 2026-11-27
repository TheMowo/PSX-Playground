using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ConvertToButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    [Header("Target Visual")]
    [SerializeField] private GameObject targetVisualObject;

    [Header("Colors")]
    [SerializeField] private string normalHex = "#808080";
    [SerializeField] private string hoverHex = "#FFFFFF";
    [SerializeField] private string pressedHex = "#00FF00";

    [Header("Hover Animation")]
    [SerializeField] private float hoverScaleAmount = 0.08f;
    [SerializeField] private float hoverScaleSpeed = 10f;
    [SerializeField] private float hoverPopScale = 1.15f;
    [SerializeField] private float hoverBlendSpeed = 15f;
    [SerializeField] private float returnSpeed = 12f;

    [Header("Spawn Animation")]
    [SerializeField] private bool playSpawnAnimation = true;
    [SerializeField] private float spawnDuration = 0.35f;
    [SerializeField] private float spawnStartScale = 0.5f;

    private Renderer cachedRenderer;

    private Color normalColor;
    private Color hoverColor;
    private Color pressedColor;

    private Vector3 defaultScale;

    private bool animateHover;
    private float hoverWeight;

    private bool spawning;
    private float spawnTimer;

    public bool IsHovered { get; private set; }

    private void Awake()
    {
        if (targetVisualObject != null)
        {
            cachedRenderer = targetVisualObject.GetComponent<Renderer>();
            defaultScale = targetVisualObject.transform.localScale;

            if (playSpawnAnimation)
            {
                spawning = true;

                targetVisualObject.transform.localScale = new Vector3(defaultScale.x * 1.3f * spawnStartScale, defaultScale.y * 0.7f * spawnStartScale, defaultScale.z * 1.3f * spawnStartScale
                );
            }
        }

        ColorUtility.TryParseHtmlString(normalHex, out normalColor);
        ColorUtility.TryParseHtmlString(hoverHex, out hoverColor);
        ColorUtility.TryParseHtmlString(pressedHex, out pressedColor);

        SetColor(normalColor);
    }

    private void Update()
    {
        if (targetVisualObject == null)
            return;

        Transform visual = targetVisualObject.transform;

        hoverWeight = Mathf.MoveTowards(
            hoverWeight,
            animateHover ? 1f : 0f,
            Time.unscaledDeltaTime * hoverBlendSpeed
        );

        Vector3 targetScale = defaultScale;

        if (hoverWeight > 0f)
        {
            float pulse = Mathf.Sin(Time.unscaledTime * hoverScaleSpeed);

            float widthScale = 1f + hoverScaleAmount * pulse;
            float heightScale = 1f - hoverScaleAmount * pulse;

            Vector3 hoverScale = new Vector3(defaultScale.x * widthScale, defaultScale.y * heightScale, defaultScale.z * widthScale);

            hoverScale *= hoverPopScale;

            targetScale = Vector3.Lerp(defaultScale, hoverScale, hoverWeight);
        }

        if (spawning)
        {
            spawnTimer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(spawnTimer / spawnDuration);
            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            Vector3 spawnScale = new Vector3(defaultScale.x * 1.3f * spawnStartScale, defaultScale.y * 0.7f * spawnStartScale, defaultScale.z * 1.3f * spawnStartScale
            );

            float overshoot = Mathf.Sin(easedT * Mathf.PI) * 0.15f;

            visual.localScale = Vector3.Lerp(spawnScale, defaultScale * (1f + overshoot), easedT);

            if (t >= 1f)
            {
                spawning = false;
                visual.localScale = defaultScale;
            }

            return;
        }

        visual.localScale = Vector3.Lerp(visual.localScale, targetScale, Time.unscaledDeltaTime * returnSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        HandleSelect();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HandleDeselect();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        HandlePress();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        HandleRelease();
    }

    public void OnSelect(BaseEventData eventData)
    {
        HandleSelect();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        HandleDeselect();
    }

    public void HandleSelect()
    {
        if (IsHovered)
            return;

        IsHovered = true;
        animateHover = true;

        SetColor(hoverColor);

        if (M_AudioManager.Instance != null)
            M_AudioManager.Instance.Play_UI_ButtonEnter();
    }

    public void HandleDeselect()
    {
        if (!IsHovered)
            return;

        IsHovered = false;
        animateHover = false;

        SetColor(normalColor);

        if (M_AudioManager.Instance != null)
            M_AudioManager.Instance.Play_UI_ButtonExit();
    }

    public void HandlePress()
    {
        SetColor(pressedColor);

        if (M_AudioManager.Instance != null)
            M_AudioManager.Instance.Play_UI_ButtonConfirm();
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