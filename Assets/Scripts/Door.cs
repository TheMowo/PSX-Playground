using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform door;
    [SerializeField] private Renderer doorRenderer;

    [Header("Movement")]
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private AnimationCurve moveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool locked;

    [Tooltip("If enabled, SetLocked() and ToggleLock() will do nothing.")]
    [SerializeField] private bool disableLockAdjustments;

    [Header("Visuals")]
    [SerializeField] private int emissionMaterialIndex = 0;
    [SerializeField] private Color lockedEmissionColor = Color.red;
    [SerializeField] private Color unlockedEmissionColor = Color.green;

    private Vector3 closedPosition;
    private Vector3 openPosition;

    private bool playerInside;
    private float progress;

    private Material emissionMaterial;

    private void Awake()
    {
        if (door == null)
            door = transform;

        if (doorRenderer != null)
        {
            Material[] materials = doorRenderer.materials;

            if (emissionMaterialIndex >= 0 && emissionMaterialIndex < materials.Length)
                emissionMaterial = materials[emissionMaterialIndex];
        }

        closedPosition = door.localPosition;
        openPosition = closedPosition + openOffset;

        UpdateVisuals();
    }

    private void Update()
    {
        bool targetOpen = playerInside && !locked;

        float targetProgress = targetOpen ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, targetProgress, Time.deltaTime / moveDuration);

        float curveValue = moveCurve.Evaluate(progress);
        door.localPosition = Vector3.LerpUnclamped(closedPosition, openPosition, curveValue);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
            playerInside = false;
    }

    private void UpdateVisuals()
    {
        if (emissionMaterial == null)
            return;

        emissionMaterial.SetColor(
            "_EmissionColor",
            locked ? lockedEmissionColor : unlockedEmissionColor
        );
    }

    public void SetLocked(bool value)
    {
        if (disableLockAdjustments)
            return;

        locked = value;
        UpdateVisuals();
    }

    public void ToggleLock()
    {
        if (disableLockAdjustments)
            return;

        locked = !locked;
        UpdateVisuals();
    }

    public bool IsLocked()
    {
        return locked;
    }

    public void SetPermanentLockState(bool value)
    {
        disableLockAdjustments = value;
    }

    public bool HasPermanentLockState()
    {
        return disableLockAdjustments;
    }
}