// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using System.Collections.Generic;

public class MonsterOutline : MonoBehaviour
{
    private Renderer[] renderers;
    private bool isSelected = false;
    private List<Material> originalMaterials = new List<Material>();
    private List<Material> highlightMaterials = new List<Material>();
    
    [Header("Outline Settings")]
    public Color outlineColor = Color.yellow;
    public float glowIntensity = 2f;
    
    void Start()
    {
        Debug.Log("MonsterOutline: Start が呼ばれました");
        SetupMaterials();
    }
    
    void SetupMaterials()
    {
        // すべてのRendererを取得
        renderers = GetComponentsInChildren<Renderer>();
        
        Debug.Log($"MonsterOutline: {renderers.Length}個のRendererを検出");
        
        if (renderers.Length == 0)
        {
            Debug.LogWarning("MonsterOutline: レンダラーが見つかりません！");
            return;
        }
        
        // 各レンダラーのマテリアルを保存し、ハイライト用マテリアルを作成
        foreach (Renderer rend in renderers)
        {
            if (rend == null) continue;
            
            // オリジナルマテリアルを保存
            if (rend.material != null)
            {
                originalMaterials.Add(rend.material);
                
                // ハイライト用マテリアルを作成
                Material highlightMat = new Material(rend.material);
                
                // Emissionを有効化
                highlightMat.EnableKeyword("_EMISSION");
                highlightMat.SetColor("_EmissionColor", outlineColor * glowIntensity);
                
                highlightMaterials.Add(highlightMat);
                
                Debug.Log($"MonsterOutline: マテリアル準備完了 - {rend.name}");
            }
        }
        
        Debug.Log($"MonsterOutline: 合計{originalMaterials.Count}個のマテリアルを設定");
    }
    
    public void SetSelected(bool selected)
    {
        if (isSelected == selected) return;
        
        isSelected = selected;
        
        Debug.Log($"MonsterOutline: SetSelected({selected}) が呼ばれました");
        
        if (renderers == null || renderers.Length == 0)
        {
            Debug.LogWarning("MonsterOutline: レンダラーが存在しません");
            return;
        }
        
        // マテリアルを切り替え
        for (int i = 0; i < renderers.Length && i < originalMaterials.Count; i++)
        {
            if (renderers[i] == null) continue;
            
            if (isSelected)
            {
                // ハイライトマテリアルに切り替え
                renderers[i].material = highlightMaterials[i];
                Debug.Log($"MonsterOutline: {renderers[i].name} をハイライト");
            }
            else
            {
                // オリジナルマテリアルに戻す
                renderers[i].material = originalMaterials[i];
                Debug.Log($"MonsterOutline: {renderers[i].name} を通常表示");
            }
        }
        
        Debug.Log($"MonsterOutline: アウトライン表示を{(isSelected ? "ON" : "OFF")}にしました");
    }
    
    void OnDestroy()
    {
        // メモリリークを防ぐため、作成したマテリアルを破棄
        foreach (Material mat in highlightMaterials)
        {
            if (mat != null)
            {
                Destroy(mat);
            }
        }
    }
}
