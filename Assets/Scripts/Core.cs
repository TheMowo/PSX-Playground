using System.Collections;
using UnityEngine;

public sealed class Core : MonoBehaviour
{
    [SerializeField] GameObject LockObject;
 
    [Header("Idle Animation")]
    [SerializeField] private float bobHeight = 0.2f;
    [SerializeField] private float bobSpeed = 1.5f;

    [SerializeField] private float rotationAngle = 20f;
    [SerializeField] private float rotationSpeed = 1f;

    [SerializeField] private float pulseAmount = 0.05f;
    [SerializeField] private float pulseSpeed = 2f;

    [Header("Collection Animation")]
    [SerializeField] private float collectPause = 0.05f;
    [SerializeField] private float expandDuration = 0.08f;
    [SerializeField] private float collapseDuration = 0.18f;

    [SerializeField] private float expandScale = 1.2f;

    [Tooltip("Number of full turns during collapse.")]
    [SerializeField] private float collapseTurns = 1.5f;

    [Tooltip("Rotation applied during the expand phase. Collapse rotates in the opposite direction.")]
    [SerializeField] private float expandRotationDegrees = 45f;

    private bool isLocked;
    public bool IsLocked => isLocked;


    private bool isRegistered;
    private bool isCollecting;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 startScale;

    private Collider cachedCollider;

    private void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        startScale = transform.localScale;

        cachedCollider = GetComponent<Collider>();

        Register();
    }

    private void Update()
    {
        if (isCollecting)
            return;

        AnimateIdle();
    }

    private void OnDestroy()
    {
        Unregister();
    }

    public void SetLocked(bool locked)
    {
        isLocked = locked;

        if (locked)
        {
            LockObject.SetActive(true);
        }
        else
        {
            LockObject.SetActive(false);
            // PLAY SOUND HERE
            M_AudioManager.Instance.Play_Core_Unlock();
        }
    }

    private void AnimateIdle()
    {
        float time = Time.time;

        float bobOffset = Mathf.Sin(time * bobSpeed) * bobHeight;
        transform.localPosition = startPosition + Vector3.up * bobOffset;

        float yRotation = Mathf.Sin(time * rotationSpeed) * rotationAngle;
        transform.localRotation = startRotation * Quaternion.Euler(0f, yRotation, 0f);

        float pulse = 1f + Mathf.Sin(time * pulseSpeed) * pulseAmount;
        transform.localScale = startScale * pulse;
    }

    private void Register()
    {
        if (isRegistered)
            return;

        if (M_GameManager.Instance == null)
            return;

        M_GameManager.Instance.RegisterCore(this);

        isRegistered = true;

        Debug.Log("Core Registered");
    }

    private void Unregister()
    {
        if (!isRegistered)
            return;

        if (M_GameManager.Instance == null)
            return;

        M_GameManager.Instance.UnregisterCore(this);

        isRegistered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerPublicRef>(out PlayerPublicRef _))
            return;

        if (isLocked)
        {
            M_AudioManager.Instance.Play_Core_Invalid();
            return;
        }

        if (isCollecting)
            return;

        if (!other.TryGetComponent<PlayerPublicRef>(out _))
            return;

        StartCoroutine(CollectionSequence());
    }

    private IEnumerator CollectionSequence()
    {
        isCollecting = true;

        if (cachedCollider != null)
            cachedCollider.enabled = false;

        M_GameManager.Instance.CoreCollected(this);

        M_AudioManager.Instance.Play_Core_Collected();

        yield return new WaitForSeconds(collectPause);

        Vector3 initialScale = transform.localScale;
        Quaternion initialRotation = transform.localRotation;

        // Expand with a small twist.
        Quaternion expandedRotation = initialRotation * Quaternion.Euler(0f, expandRotationDegrees, 0f);

        float timer = 0f;

        while (timer < expandDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / expandDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            transform.localScale = Vector3.Lerp( initialScale, startScale * expandScale, eased);

            transform.localRotation = Quaternion.Slerp(initialRotation, expandedRotation, eased);

            yield return null;
        }

        Vector3 expandedScale = transform.localScale;

        Quaternion collapseStartRotation = transform.localRotation;

        // Rotate opposite to the expansion direction.
        float collapseRotationDegrees = -(collapseTurns * 360f);

        Quaternion collapseEndRotation = collapseStartRotation * Quaternion.Euler(0f, collapseRotationDegrees, 0f);

        timer = 0f;

        while (timer < collapseDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / collapseDuration);

            // Accelerating shrink.
            float eased = t * t;
            float scale = Mathf.Lerp(1f, 0f, eased);

            // Non-uniform corkscrew compression.
            // Creates a twisted "screwing inward" look.
            float xScale = scale * 1.25f;
            float yScale = scale;
            float zScale = scale * 0.45f;

            transform.localScale = new Vector3(expandedScale.x * xScale, expandedScale.y * yScale, expandedScale.z * zScale);

            transform.localRotation = Quaternion.Slerp(collapseStartRotation, collapseEndRotation, eased);

            yield return null;
        }

        transform.localScale = Vector3.zero;

        gameObject.SetActive(false);
    }
}