using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildSettingsChecker : MonoBehaviour
{
    void Start()
    {
        CheckBuildSettings();
    }

    void CheckBuildSettings()
    {
        Debug.Log("<color=cyan>========================================</color>");
        Debug.Log("<color=cyan>===== Build Settings 確認 =====</color>");
        Debug.Log("<color=cyan>========================================</color>");
        
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        Debug.Log($"<color=yellow>Build Settingsのシーン総数: {sceneCount}</color>");
        
        if (sceneCount == 0)
        {
            Debug.LogError("<color=red>Build Settingsにシーンが1つも登録されていません！</color>");
            Debug.LogError("<color=red>File → Build Settings でシーンを追加してください</color>");
            return;
        }
        
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            bool isEnabled = true; // Unity 2019以降は常にtrue
            
            string status = isEnabled ? "<color=green>✓ 有効</color>" : "<color=red>✗ 無効</color>";
            Debug.Log($"<color=white>[{i}] {status} {sceneName}</color>");
            Debug.Log($"<color=gray>    パス: {scenePath}</color>");
        }
        
        Debug.Log("<color=cyan>========================================</color>");
        
        // 現在のシーンを確認
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log($"<color=yellow>現在のシーン: {currentScene.name}</color>");
        Debug.Log($"<color=yellow>現在のシーンインデックス: {currentScene.buildIndex}</color>");
        
        Debug.Log("<color=cyan>========================================</color>");
        
        // シーン名の比較テスト
        string targetScene = "GameScene";
        Debug.Log($"<color=magenta>ターゲットシーン名: '{targetScene}'</color>");
        
        bool found = false;
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            
            bool exactMatch = sceneName == targetScene;
            bool caseInsensitiveMatch = sceneName.ToLower() == targetScene.ToLower();
            
            if (exactMatch)
            {
                Debug.Log($"<color=green>✓ 完全一致: [{i}] '{sceneName}' == '{targetScene}'</color>");
                found = true;
            }
            else if (caseInsensitiveMatch)
            {
                Debug.LogWarning($"<color=orange>⚠ 大文字小文字が違う: [{i}] '{sceneName}' vs '{targetScene}'</color>");
                Debug.LogWarning($"<color=orange>  実際のシーン名: '{sceneName}'</color>");
                Debug.LogWarning($"<color=orange>  コード内の名前: '{targetScene}'</color>");
                found = true;
            }
        }
        
        if (!found)
        {
            Debug.LogError($"<color=red>'{targetScene}' という名前のシーンが見つかりません！</color>");
            Debug.LogError("<color=red>Build Settingsに登録されているシーン名を確認してください</color>");
        }
        
        Debug.Log("<color=cyan>========================================</color>");
    }
}
