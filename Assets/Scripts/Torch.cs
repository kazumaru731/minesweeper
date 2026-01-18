using UnityEngine;

/// <summary>
/// たいまつのクラス
/// 周囲2マス分を照らす効果を持つ（プレイヤーの視界と同等）
/// プレイヤーやモンスターは物理的に接触しない
/// </summary>
public class Torch : MonoBehaviour
{
    [Header("Light Settings")]
    public float lightRadius = 2.5f;  // 照明範囲（プレイヤーの視界と同じ、周囲2マス分）
    public Color lightColor = new Color(1f, 0.8f, 0.4f);  // 暖色系の光
    public float lightIntensity = 3.5f;  // 光の強度（範囲が広いので強めに設定）
    public float fadeDistance = 1.2f;  // フェード距離（FogOfWarと同じ）
    
    private Light torchLight;
    private Vector2Int gridPosition;
    
    void Start()
    {
        // Lightコンポーネントを追加
        torchLight = gameObject.AddComponent<Light>();
        torchLight.type = LightType.Point;
        torchLight.color = lightColor;
        torchLight.intensity = lightIntensity;
        
        // 範囲をプレイヤーの視界と同じに設定
        // visionRange * 2 = 直径、さらに少し広めにして視界を完全にカバー
        torchLight.range = lightRadius * 2.5f;  // 2.5 * 2.5 = 6.25 units
        torchLight.shadows = LightShadows.Soft;  // ソフトシャドウで自然な見た目に
        
        // フェードエフェクトを追加（端で光が減衰）
        torchLight.renderMode = LightRenderMode.ForcePixel;  // 高品質レンダリング
        
        // グリッド位置を記録
        gridPosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );
        
        Debug.Log($"<color=yellow>Torch placed at ({gridPosition.x}, {gridPosition.y}) - Vision Range: {lightRadius} units (周囲2マス分)</color>");
    }
    
    void Update()
    {
        // 炎のゆらぎ効果（オプション）
        if (torchLight != null)
        {
            float flicker = Mathf.PerlinNoise(Time.time * 5f, 0) * 0.3f + 0.85f;
            torchLight.intensity = lightIntensity * flicker;
        }
    }
    
    void OnDestroy()
    {
        Debug.Log($"<color=yellow>Torch at ({gridPosition.x}, {gridPosition.y}) destroyed</color>");
    }
}
