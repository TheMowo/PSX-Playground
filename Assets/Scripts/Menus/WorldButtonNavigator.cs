using UnityEngine;
using UnityEngine.EventSystems;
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

    private InputMode currentMode = InputMode.Mouse;

    private void Update()
    {
        DetectInputMode();

        if (currentMode == InputMode.Navigation)
            EnsureSelectionExists();
    }

    private void DetectInputMode()
    {
        if (Mouse.current != null)
        {
            if (Mouse.current.delta.ReadValue().sqrMagnitude > 0.01f ||
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                currentMode = InputMode.Mouse;
            }
        }

        if (Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            currentMode = InputMode.Navigation;
        }

        if (Gamepad.current != null)
        {
            Gamepad pad = Gamepad.current;

            if (pad.leftStick.ReadValue().sqrMagnitude > 0.01f ||
                pad.dpad.ReadValue().sqrMagnitude > 0.01f ||
                pad.buttonSouth.wasPressedThisFrame ||
                pad.buttonEast.wasPressedThisFrame ||
                pad.buttonNorth.wasPressedThisFrame ||
                pad.buttonWest.wasPressedThisFrame)
            {
                currentMode = InputMode.Navigation;
            }
        }
    }

    private void EnsureSelectionExists()
    {
        if (EventSystem.current == null)
            return;

        if (EventSystem.current.currentSelectedGameObject == null)
            SelectStartingButton();
    }

    public void SelectStartingButton()
    {
        if (EventSystem.current == null || startingButton == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(startingButton.gameObject);
    }

    public void SetStartingButton(ConvertToButton button)
    {
        startingButton = button;
    }

    public ConvertToButton GetCurrentSelection()
    {
        if (EventSystem.current == null)
            return null;

        GameObject selected = EventSystem.current.currentSelectedGameObject;

        if (selected == null)
            return null;

        return selected.GetComponent<ConvertToButton>();
    }

    public InputMode GetCurrentInputMode()
    {
        return currentMode;
    }

    private void OnEnable()
    {
        M_AudioManager.Instance.Play_OST_MainMenu();
    }
}