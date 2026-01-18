using UnityEngine;
using UnityEditor;

/// <summary>
/// たいまつシステムに必要なタグを自動的に作成するエディタスクリプト
/// </summary>
public class TorchTagSetup
{
    [MenuItem("Tools/Setup Torch Tag")]
    public static void SetupTorchTag()
    {
        // TagManagerを取得
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]
        );
        
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        // 既にTorchタグが存在するかチェック
        bool torchTagExists = false;
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
            if (t.stringValue.Equals("Torch"))
            {
                torchTagExists = true;
                break;
            }
        }
        
        // Torchタグが存在しない場合は追加
        if (!torchTagExists)
        {
            tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
            SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1);
            newTag.stringValue = "Torch";
            tagManager.ApplyModifiedProperties();
            
            Debug.Log("<color=green>✓ 'Torch' タグを作成しました！</color>");
        }
        else
        {
            Debug.Log("<color=yellow>'Torch' タグは既に存在します。</color>");
        }
    }
    
    // Unityエディタ起動時に自動実行
    [InitializeOnLoadMethod]
    static void AutoSetupOnLoad()
    {
        // エディタ起動時に1回だけ実行
        EditorApplication.delayCall += () =>
        {
            // 既にタグが存在するかチェック
            try
            {
                GameObject.FindGameObjectsWithTag("Torch");
            }
            catch (UnityException)
            {
                // タグが存在しない場合は自動作成
                Debug.Log("<color=cyan>Torchタグが見つからないため、自動的に作成します...</color>");
                SetupTorchTag();
            }
        };
    }
}
