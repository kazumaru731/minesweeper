using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Resourcesフォルダ内のアイコンをチェックするエディタスクリプト
/// </summary>
public class IconDebugger : MonoBehaviour
{
    [ContextMenu("Check Icon Resources")]
    public void CheckIconResources()
    {
        Debug.Log("<color=cyan>===== Checking Icon Resources =====</color>");
        
        // すべてのShopItemTypeをチェック
        ShopItemType[] itemTypes = (ShopItemType[])System.Enum.GetValues(typeof(ShopItemType));
        
        foreach (ShopItemType itemType in itemTypes)
        {
            string path = $"Icons/{itemType}";
            Sprite sprite = Resources.Load<Sprite>(path);
            
            if (sprite != null)
            {
                Debug.Log($"<color=green>✓ Found: {path} - Sprite: {sprite.name}</color>");
            }
            else
            {
                Debug.LogWarning($"<color=yellow>✗ Missing: {path}</color>");
                
                // Texture2Dとしてロードを試みる
                Texture2D texture = Resources.Load<Texture2D>(path);
                if (texture != null)
                {
                    Debug.LogWarning($"<color=orange>  → Found as Texture2D but not as Sprite! Texture Type needs to be set to Sprite.</color>");
                }
            }
        }
        
        Debug.Log("<color=cyan>===== Check Complete =====</color>");
    }
}
