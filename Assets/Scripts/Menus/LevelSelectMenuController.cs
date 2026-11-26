using UnityEditor;
using UnityEngine;

public class LevelSelectMenuController : MonoBehaviour
{
    public void SelectLevel(string sceneToLoad)
    {
        Debug.Log($"Level {sceneToLoad} has been selected");
        M_SceneManager.Instance.LoadScene(sceneToLoad);
    }
}
