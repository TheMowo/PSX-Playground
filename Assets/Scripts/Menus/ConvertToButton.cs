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

    private Color normalColor;
    private Color hoverColor;
    private Color pressedColor;

    private Renderer cachedRenderer;

    private Vector3 defaultScale;

    private bool animateHover;
    private float hoverWeight;

    private float spawnTimer;
    private bool spawning;

    public bool IsHovered { get; private set; }

    private void Awake()
    {
        if (buttonVisualObject != null)
        {
            cachedRenderer = buttonVisualObject.GetComponent<Renderer>();
            defaultScale = buttonVisualObject.transform.localScale;

            if (playSpawnAnimation)
            {
                spawning = true;

                buttonVisualObject.transform.localScale = new Vector3(
                    defaultScale.x * 1.3f * spawnStartScale,
                    defaultScale.y * 0.7f * spawnStartScale,
                    defaultScale.z * 1.3f * spawnStartScale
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
        if (buttonVisualObject == null)
            return;

        Transform visual = buttonVisualObject.transform;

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

            Vector3 hoverScale = new Vector3(
                defaultScale.x * widthScale,
                defaultScale.y * heightScale,
                defaultScale.z * widthScale
            );

            hoverScale *= hoverPopScale;

            targetScale = Vector3.Lerp(
                defaultScale,
                hoverScale,
                hoverWeight
            );
        }

        if (spawning)
        {
            spawnTimer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(spawnTimer / spawnDuration);

            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            Vector3 spawnScale = new Vector3(
                defaultScale.x * 1.3f * spawnStartScale,
                defaultScale.y * 0.7f * spawnStartScale,
                defaultScale.z * 1.3f * spawnStartScale
            );

            float overshoot = Mathf.Sin(easedT * Mathf.PI) * 0.15f;

            Vector3 spawnTarget = Vector3.Lerp(
                spawnScale,
                defaultScale * (1f + overshoot),
                easedT
            );

            visual.localScale = spawnTarget;

            if (t >= 1f)
            {
                spawning = false;
                visual.localScale = defaultScale;
            }

            return;
        }

        visual.localScale = Vector3.Lerp(
            visual.localScale,
            targetScale,
            Time.unscaledDeltaTime * returnSpeed
        );
    }

    public void HandleSelect()
    {
        if (IsHovered)
            return;

        IsHovered = true;
        animateHover = true;

        SetColor(hoverColor);
        M_AudioManager.Instance.Play_UI_ButtonEnter();
    }

    public void HandleDeselect()
    {
        if (!IsHovered)
            return;

        IsHovered = false;
        animateHover = false;

        SetColor(normalColor);
        M_AudioManager.Instance.Play_UI_ButtonExit();
    }

    public void HandlePress()
    {
        SetColor(pressedColor);
        onClick?.Invoke();
        M_AudioManager.Instance.Play_UI_ButtonConfirm();
    }

    public void HandleRelease()
    {
        SetColor(IsHovered ? hoverColor : normalColor);
        M_AudioManager.Instance.Play_UI_ButtonExit();
    }

    private void SetColor(Color color)
    {
        if (cachedRenderer != null)
            cachedRenderer.material.color = color;
    }
}