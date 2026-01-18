using UnityEngine;

/// <summary>
/// ゲーム開始時にMinimapSystemを初期化
/// </summary>
public class MinimapInitializer : MonoBehaviour
{
    void Start()
    {
        // MinimapSystemがシーンに存在しない場合、追加
        if (MinimapSystem.Instance == null)
        {
            GameObject minimapObj = new GameObject("MinimapSystem");
            minimapObj.AddComponent<MinimapSystem>();
            Debug.Log("<color=green>MinimapSystem auto-created</color>");
        }
    }
}
