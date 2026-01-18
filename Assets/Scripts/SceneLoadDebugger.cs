// 2026/01/12 AI-Tag
// Scene load debug script

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadDebugger : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        Debug.Log("<color=magenta>===== SceneLoadDebugger initialized =====</color>");
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"<color=magenta>===== SCENE LOADED: {scene.name} (mode: {mode}) =====</color>");
        Debug.Log($"<color=magenta>Active objects in scene:</color>");

        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        int uiObjectCount = 0;

        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains("PauseMenuManager") ||
                obj.name.Contains("PlayerStatusUI") ||
                obj.name.Contains("Canvas"))
            {
                Debug.Log($"<color=yellow>  - {obj.name} (active: {obj.activeInHierarchy})</color>");
                uiObjectCount++;
            }
        }

        Debug.Log($"<color=magenta>Total UI-related objects found: {uiObjectCount}</color>");

        // PauseMenuManager の状態確認
        if (PauseMenuManager.Instance != null)
        {
            Debug.Log($"<color=green>PauseMenuManager.Instance exists: {PauseMenuManager.Instance.gameObject.name}</color>");
        }
        else
        {
            Debug.Log("<color=red>PauseMenuManager.Instance is NULL!</color>");
        }

        // PlayerStatusUI の状態確認
        if (PlayerStatusUI.Instance != null)
        {
            Debug.Log($"<color=green>PlayerStatusUI.Instance exists: {PlayerStatusUI.Instance.gameObject.name}</color>");
        }
        else
        {
            Debug.Log("<color=red>PlayerStatusUI.Instance is NULL!</color>");
        }
    }

    void OnSceneUnloaded(Scene scene)
    {
        Debug.Log($"<color=magenta>===== SCENE UNLOADED: {scene.name} =====</color>");
    }
}