using UnityEngine;
using UnityEngine.SceneManagement;

public class M_CursorManager : Singleton<M_CursorManager>
{
    private void OnEnable()
    {
        M_PauseManager.PauseStateChanged += HandlePauseStateChanged;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        M_PauseManager.PauseStateChanged -= HandlePauseStateChanged;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void Start()
    {
        RefreshCursorState();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshCursorState();
    }

    public void LockCursor()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1 || SceneManager.GetActiveScene().buildIndex == 5)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void HandlePauseStateChanged(bool paused)
    {
        RefreshCursorState();
    }

    public void RefreshCursorState()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            UnlockCursor();
            return;
        }

        bool paused = M_PauseManager.Instance != null && M_PauseManager.Instance.IsPaused;

        if (paused)
            UnlockCursor();
        else
            LockCursor();
    }
}