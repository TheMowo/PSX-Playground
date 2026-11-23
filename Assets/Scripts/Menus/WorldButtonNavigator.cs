using UnityEngine;
using UnityEngine.InputSystem;

public class WorldButtonNavigator : Singleton<WorldButtonNavigator>
{
    public enum InputMode
    {
        Mouse,
        Navigation
    }

    [Header("Starting Selection")]
    [SerializeField] private ConvertToButton startingButton;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference navigateAction;
    [SerializeField] private InputActionReference submitAction;

    [Header("Navigation")]
    [SerializeField] private float navigationDeadzone = 0.5f;

    [Header("Mouse")]
    [SerializeField] private LayerMask buttonLayer = ~0;

    private ConvertToButton currentButton;
    private ConvertToButton pressedButton;

    private InputMode currentMode = InputMode.Mouse;

    private bool navigationReleased = true;

    private void OnEnable()
    {
        if (navigateAction != null)
            navigateAction.action.Enable();

        if (submitAction != null)
            submitAction.action.Enable();

        if (startingButton != null)
            SelectButton(startingButton);
    }

    private void OnDisable()
    {
        if (navigateAction != null)
            navigateAction.action.Disable();

        if (submitAction != null)
            submitAction.action.Disable();
    }

    private void Update()
    {
        DetectInputMode();

        if (currentMode == InputMode.Mouse)
        {
            HandleMouse();
        }
        else
        {
            HandleNavigation();
            HandleSubmit();
        }
    }

    // ---------------------------------
    // INPUT DETECTION
    // ---------------------------------

    private void DetectInputMode()
    {
        // Mouse activity
        if (Mouse.current != null)
        {
            if (Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f ||
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                currentMode = InputMode.Mouse;
            }
        }

        // Keyboard activity
        if (Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            currentMode = InputMode.Navigation;
        }

        // Controller activity
        if (Gamepad.current != null)
        {
            Gamepad pad = Gamepad.current;

            if (pad.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                pad.dpad.ReadValue().sqrMagnitude > 0.1f ||
                pad.buttonSouth.wasPressedThisFrame ||
                pad.buttonEast.wasPressedThisFrame ||
                pad.buttonWest.wasPressedThisFrame ||
                pad.buttonNorth.wasPressedThisFrame ||
                pad.startButton.wasPressedThisFrame)
            {
                currentMode = InputMode.Navigation;
            }
        }
    }

    // ---------------------------------
    // MOUSE
    // ---------------------------------

    private void HandleMouse()
    {
        if (Mouse.current == null || M_MenuCam.Instance == null)
            return;

        Vector2 pointerPosition = Mouse.current.position.ReadValue();

        Ray ray = M_MenuCam.Instance.GetActiveCameraRay(
            pointerPosition,
            null
        );

        ConvertToButton hoveredButton = null;

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity,
            buttonLayer))
        {
            hoveredButton =
                hit.collider.GetComponentInParent<ConvertToButton>();
        }

        if (hoveredButton != null)
        {
            SelectButton(hoveredButton);
        }

        // Only press the button under the mouse.
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (hoveredButton != null)
            {
                SelectButton(hoveredButton);

                pressedButton = hoveredButton;
                pressedButton.HandlePress();
            }
            else
            {
                pressedButton = null;
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            pressedButton?.HandleRelease();
            pressedButton = null;
        }
    }

    // ---------------------------------
    // KEYBOARD / CONTROLLER NAVIGATION
    // ---------------------------------

    private void HandleNavigation()
    {
        if (navigateAction == null || currentButton == null)
            return;

        Vector2 input =
            navigateAction.action.ReadValue<Vector2>();

        if (!navigationReleased)
        {
            if (input.magnitude < 0.2f)
                navigationReleased = true;

            return;
        }

        ConvertToButton target = null;

        if (input.y > navigationDeadzone)
            target = currentButton.up;

        else if (input.y < -navigationDeadzone)
            target = currentButton.down;

        else if (input.x > navigationDeadzone)
            target = currentButton.right;

        else if (input.x < -navigationDeadzone)
            target = currentButton.left;

        if (target != null)
        {
            SelectButton(target);
            navigationReleased = false;
        }
    }

    // ---------------------------------
    // SUBMIT
    // ---------------------------------

    private void HandleSubmit()
    {
        if (currentButton == null || submitAction == null)
            return;

        if (submitAction.action.WasPressedThisFrame())
        {
            pressedButton = currentButton;
            pressedButton.HandlePress();
        }

        if (submitAction.action.WasReleasedThisFrame())
        {
            pressedButton?.HandleRelease();
            pressedButton = null;
        }
    }

    // ---------------------------------
    // SELECTION
    // ---------------------------------

    public void SelectButton(ConvertToButton button)
    {
        if (button == null || button == currentButton)
            return;

        currentButton?.HandleDeselect();

        currentButton = button;

        currentButton.HandleSelect();
    }

    public ConvertToButton GetCurrentSelection()
    {
        return currentButton;
    }

    public InputMode GetCurrentInputMode()
    {
        return currentMode;
    }
}
