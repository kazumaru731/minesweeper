using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using System.IO;

/// <summary>
/// Resourcesフォルダ内のアイコンのインポート設定を修正するエディタスクリプト
/// </summary>
public class FixIconImportSettings : MonoBehaviour
{
    [MenuItem("Tools/Fix Icon Import Settings")]
    public static void FixAllIcons()
    {
        Debug.Log("<color=cyan>===== Fixing Icon Import Settings =====</color>");
        
        string iconsPath = "Assets/Resources/Icons";
        
        if (!Directory.Exists(iconsPath))
        {
            Debug.LogError($"Icons folder not found at: {iconsPath}");
            return;
        }
        
        string[] files = Directory.GetFiles(iconsPath, "*.png");
        int fixedCount = 0;
        
        foreach (string file in files)
        {
            // Convert to Unity asset path
            string assetPath = file.Replace("\\", "/");
            
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            
            if (importer != null)
            {
                bool needsUpdate = false;
                
                // Set to Sprite (2D and UI)
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    needsUpdate = true;
                }
                
                // Set to Single sprite mode
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    needsUpdate = true;
                }
                
                // Set max size
                if (importer.maxTextureSize != 2048)
                {
                    importer.maxTextureSize = 2048;
                    needsUpdate = true;
                }
                
                // Set filter mode to Point for pixel art
                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                if (settings.filterMode != FilterMode.Point)
                {
                    settings.filterMode = FilterMode.Point;
                    importer.SetTextureSettings(settings);
                    needsUpdate = true;
                }
                
                if (needsUpdate)
                {
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                    Debug.Log($"<color=green>Fixed: {Path.GetFileName(assetPath)}</color>");
                    fixedCount++;
                }
                else
                {
                    Debug.Log($"<color=gray>Already correct: {Path.GetFileName(assetPath)}</color>");
                }
            }
        }
        
        AssetDatabase.Refresh();
        Debug.Log($"<color=cyan>===== Fixed {fixedCount} icon(s) =====</color>");
    }
}
#endif
