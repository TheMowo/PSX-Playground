using Unity.Cinemachine;
using UnityEngine;

public class GhostNoClip : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] private CharacterMotor characterMotor;
    [SerializeField] private GameObject playerUI;

    [Header("No Clip")]
    [SerializeField] private KeyCode toggleKey = KeyCode.N;
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float sprintMultiplier = 3f;

    [Header("FOV")]
    [SerializeField] private float minFOV = 20f;
    [SerializeField] private float maxFOV = 120f;
    [SerializeField] private float fovSpeed = 80f;

    private bool noClipEnabled;

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleNoClip();
        }

        if (noClipEnabled)
        {
            HandleMovement();
            HandleFOV();
        }
    }

    private void ToggleNoClip()
    {
        noClipEnabled = !noClipEnabled;

        if (characterController != null)
        {
            // Disable collision while retaining transform control
            characterController.detectCollisions = !noClipEnabled;
        }

        if (characterMotor != null)
        {
            characterMotor.enabled = !noClipEnabled;
        }

        if (playerUI != null)
        {
            playerUI.SetActive(!noClipEnabled);
        }
    }

    private void HandleMovement()
    {
        float speed = moveSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
            speed *= sprintMultiplier;

        Vector3 moveDirection = Vector3.zero;

        moveDirection += transform.forward * Input.GetAxisRaw("Vertical");
        moveDirection += transform.right * Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.E))
            moveDirection += Vector3.up;

        if (Input.GetKey(KeyCode.Q))
            moveDirection += Vector3.down;

        moveDirection = moveDirection.normalized;

        if (characterController != null)
        {
            characterController.Move(moveDirection * speed * Time.deltaTime);
        }
        else
        {
            transform.position += moveDirection * speed * Time.deltaTime;
        }
    }

    private void HandleFOV()
    {
        if (virtualCamera == null)
            return;

        float fov = virtualCamera.Lens.FieldOfView;

        if (Input.GetKey(KeyCode.Y))
            fov += fovSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.U))
            fov -= fovSpeed * Time.deltaTime;

        virtualCamera.Lens.FieldOfView = Mathf.Clamp(fov, minFOV, maxFOV);
    }
}