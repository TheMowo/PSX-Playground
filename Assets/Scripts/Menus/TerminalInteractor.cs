using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TerminalInteractor : MonoBehaviour
{
    private readonly List<RaycastResult> results = new();

    private GameObject currentHovered;

    private void Start()
    {
        M_InputManager.Instance.AttackPerformed += OnInteract;
    }

    private void OnDisable()
    {
        if (M_InputManager.Instance != null)
            M_InputManager.Instance.AttackPerformed -= OnInteract;
    }

    private void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * 5f, Color.green);

        PointerEventData pointerData = new PointerEventData(EventSystem.current);

        pointerData.position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        results.Clear();

        EventSystem.current.RaycastAll(pointerData, results);

        GameObject newHovered = null;

        foreach (RaycastResult result in results)
        {
            Selectable selectable = result.gameObject.GetComponent<Selectable>();

            if (selectable == null)
                continue;

            newHovered = selectable.gameObject;
            break;
        }

        if (newHovered == currentHovered)
            return;

        if (currentHovered != null)
        {
            ExecuteEvents.Execute(currentHovered, pointerData, ExecuteEvents.pointerExitHandler);

            //Debug.Log($"Pointer Exit: {currentHovered.name}");
        }

        if (newHovered != null)
        {
            ExecuteEvents.Execute(newHovered, pointerData, ExecuteEvents.pointerEnterHandler);

            EventSystem.current.SetSelectedGameObject(newHovered);

            //Debug.Log($"Pointer Enter: {newHovered.name}");
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        currentHovered = newHovered;
    }

    private void OnInteract()
    {
        //Debug.Log("Attack pressed");

        PointerEventData pointerData = new PointerEventData(EventSystem.current);

        pointerData.position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        results.Clear();

        EventSystem.current.RaycastAll(pointerData, results);

        //Debug.Log($"UI Hits: {results.Count}");

        foreach (RaycastResult result in results)
        {
            Selectable selectable = result.gameObject.GetComponent<Selectable>();

            if (selectable == null)
                continue;

            Debug.Log($"Clicked: {selectable.name}");

            EventSystem.current.SetSelectedGameObject(selectable.gameObject);

            ExecuteEvents.Execute(selectable.gameObject, pointerData, ExecuteEvents.pointerDownHandler);

            ExecuteEvents.Execute(selectable.gameObject, pointerData, ExecuteEvents.pointerUpHandler);

            ExecuteEvents.Execute(selectable.gameObject, pointerData, ExecuteEvents.pointerClickHandler);

            return;
        }

        //Debug.Log("No selectable found under crosshair");
    }
}