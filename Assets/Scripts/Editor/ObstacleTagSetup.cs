using UnityEngine;
using UnityEditor;

/// <summary>
/// 障害物システムに必要なタグを自動的に作成するエディタスクリプト
/// </summary>
public class ObstacleTagSetup
{
    [MenuItem("Tools/Setup Obstacle Tags")]
    public static void SetupObstacleTags()
    {
        // TagManagerを取得
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]
        );
        
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        string[] requiredTags = { "UnbreakableWall", "Pit" };
        int tagsAdded = 0;
        
        foreach (string tagName in requiredTags)
        {
            // 既にタグが存在するかチェック
            bool tagExists = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
                if (t.stringValue.Equals(tagName))
                {
                    tagExists = true;
                    break;
                }
            }
            
            // タグが存在しない場合は追加
            if (!tagExists)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1);
                newTag.stringValue = tagName;
                tagsAdded++;
                
                Debug.Log($"<color=green>✓ '{tagName}' タグを作成しました！</color>");
            }
            else
            {
                Debug.Log($"<color=yellow>'{tagName}' タグは既に存在します。</color>");
            }
        }
        
        if (tagsAdded > 0)
        {
            tagManager.ApplyModifiedProperties();
            Debug.Log($"<color=green>✓ {tagsAdded}個のタグを追加しました！</color>");
        }
        else
        {
            Debug.Log("<color=cyan>すべての障害物タグは既に設定されています。</color>");
        }
    }
    
    // Unityエディタ起動時に自動実行
    [InitializeOnLoadMethod]
    static void AutoSetupOnLoad()
    {
        // エディタ起動時に1回だけ実行
        EditorApplication.delayCall += () =>
        {
            bool missingTags = false;
            string[] requiredTags = { "UnbreakableWall", "Pit" };
            
            foreach (string tagName in requiredTags)
            {
                // タグが存在するかチェック
                try
                {
                    GameObject.FindGameObjectsWithTag(tagName);
                }
                catch (UnityException)
                {
                    missingTags = true;
                    break;
                }
            }
            
            if (missingTags)
            {
                Debug.Log("<color=cyan>障害物タグが見つからないため、自動的に作成します...</color>");
                SetupObstacleTags();
            }
        };
    }
}
