using UnityEngine;
using System.IO;
using System.Text.RegularExpressions;

/// <summary>
/// .metaファイルを直接編集してspriteMode を 1 (Single) に修正
/// </summary>
public class FixIconMetaFiles : MonoBehaviour
{
    [ContextMenu("Fix All Icon Meta Files")]
    public void FixAllMetaFiles()
    {
        Debug.Log("<color=cyan>===== Fixing Icon Meta Files =====</color>");
        
        string iconsPath = "d:/Unity_projects/MineSweeper/Assets/Resources/Icons";
        
        if (!Directory.Exists(iconsPath))
        {
            Debug.LogError($"Icons folder not found at: {iconsPath}");
            return;
        }
        
        string[] metaFiles = Directory.GetFiles(iconsPath, "*.png.meta");
        int fixedCount = 0;
        
        foreach (string metaFile in metaFiles)
        {
            try
            {
                string content = File.ReadAllText(metaFile);
                string originalContent = content;
                
                // spriteMode: 2 を spriteMode: 1 に変更
                content = Regex.Replace(content, @"spriteMode:\s*2", "spriteMode: 1");
                
                if (content != originalContent)
                {
                    File.WriteAllText(metaFile, content);
                    Debug.Log($"<color=green>Fixed: {Path.GetFileName(metaFile)}</color>");
                    fixedCount++;
                }
                else
                {
                    Debug.Log($"<color=gray>Already correct: {Path.GetFileName(metaFile)}</color>");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error fixing {metaFile}: {e.Message}");
            }
        }
        
        Debug.Log($"<color=cyan>===== Fixed {fixedCount} meta file(s) =====</color>");
        Debug.Log("<color=yellow>Please return to Unity Editor to reimport assets.</color>");
    }
}
