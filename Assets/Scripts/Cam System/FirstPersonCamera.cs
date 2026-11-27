using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    public static FirstPersonCamera Instance;

    private float mouseSensitivity = 100f;

    public Transform playerBody;

    private float xRotation;
    private bool lookInputEnabled = true;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CharacterMotor.Instance.isFirstPerson = true;
    }

    private void OnEnable()
    {
        M_PauseManager.PauseStateChanged += HandlePauseStateChanged;

        if (M_PauseManager.Instance != null && M_PauseManager.Instance.IsPaused)
            DisableLookInput();
        else
            EnableLookInput();
    }

    private void OnDisable()
    {
        if (CharacterMotor.Instance != null)
            CharacterMotor.Instance.isFirstPerson = false;

        M_PauseManager.PauseStateChanged -= HandlePauseStateChanged;
    }

    private void Update()
    {
        if (!lookInputEnabled)
            return;

        if (M_InputManager.Instance == null)
            return;

        Vector2 lookInput = M_InputManager.Instance.LookInput;

        float lookX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float lookY = lookInput.y * mouseSensitivity * Time.deltaTime;

        xRotation -= lookY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
            playerBody.Rotate(Vector3.up * lookX);
    }

    private void HandlePauseStateChanged(bool paused)
    {
        if (paused)
            DisableLookInput();
        else
            EnableLookInput();
    }

    public void DisableLookInput()
    {
        lookInputEnabled = false;
    }

    public void EnableLookInput()
    {
        lookInputEnabled = true;
    }
}