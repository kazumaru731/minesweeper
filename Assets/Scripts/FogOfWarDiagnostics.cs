using UnityEngine;

/// <summary>
/// FogOfWarシステムの診断ツール
/// デバッグ情報を表示し、問題を特定する
/// </summary>
public class FogOfWarDiagnostics : MonoBehaviour
{
    private FogOfWar fogOfWar;
    private bool showDebugInfo = true;
    
    void Start()
    {
        fogOfWar = FindObjectOfType<FogOfWar>();
        
        if (fogOfWar == null)
        {
            Debug.LogError("<color=red>FogOfWar診断: FogOfWarコンポーネントが見つかりません！</color>");
            return;
        }
        
        Debug.Log("<color=cyan>===== FogOfWar診断開始 =====</color>");
        DiagnoseShader();
        DiagnoseTorches();
    }
    
    void Update()
    {
        // Tキーで診断情報の表示切り替え
        if (Input.GetKeyDown(KeyCode.T))
        {
            showDebugInfo = !showDebugInfo;
            Debug.Log($"<color=cyan>FogOfWar診断情報表示: {(showDebugInfo ? "ON" : "OFF")}</color>");
        }
        
        // Dキーで現在の状態を診断
        if (Input.GetKeyDown(KeyCode.D))
        {
            Debug.Log("<color=cyan>===== 現在の状態診断 =====</color>");
            DiagnoseTorches();
        }
    }
    
    void DiagnoseShader()
    {
        // シェーダーが存在するか確認
        Shader shader = Shader.Find("Custom/CircularFog");
        
        if (shader == null)
        {
            Debug.LogError("<color=red>診断: CircularFogシェーダーが見つかりません！</color>");
            Debug.LogError("Assets/Shaders/CircularFog.shader を確認してください");
            return;
        }
        
        Debug.Log("<color=green>✓ CircularFogシェーダーが見つかりました</color>");
        
        // マテリアルを確認
        GameObject fogPlane = GameObject.Find("FogPlane");
        if (fogPlane == null)
        {
            Debug.LogWarning("<color=yellow>診断: FogPlaneが見つかりません（まだ生成されていない可能性）</color>");
            return;
        }
        
        Renderer renderer = fogPlane.GetComponent<Renderer>();
        if (renderer == null || renderer.material == null)
        {
            Debug.LogError("<color=red>診断: FogPlaneにRendererまたはMaterialがありません</color>");
            return;
        }
        
        Material material = renderer.material;
        Debug.Log($"<color=green>✓ FogPlane Material: {material.shader.name}</color>");
        
        // シェーダープロパティを確認
        if (material.shader.name == "Custom/CircularFog")
        {
            Debug.Log("<color=green>✓ 正しいシェーダーが適用されています</color>");
            
            // プロパティの値を表示
            Vector4 playerPos = material.GetVector("_PlayerPos");
            float visionRadius = material.GetFloat("_VisionRadius");
            Debug.Log($"  _PlayerPos: ({playerPos.x}, {playerPos.y})");
            Debug.Log($"  _VisionRadius: {visionRadius}");
            
            // たいまつ関連のプロパティを試す
            try
            {
                int torchCount = material.GetInt("_TorchCount");
                Debug.Log($"<color=cyan>  _TorchCount: {torchCount}</color>");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"<color=yellow>  _TorchCount の取得に失敗: {e.Message}</color>");
            }
        }
        else
        {
            Debug.LogWarning($"<color=yellow>診断: 予期しないシェーダー: {material.shader.name}</color>");
        }
    }
    
    void DiagnoseTorches()
    {
        GameObject[] torches = null;
        
        try
        {
            torches = GameObject.FindGameObjectsWithTag("Torch");
        }
        catch (UnityException)
        {
            Debug.LogWarning("<color=yellow>診断: Torchタグが未登録です</color>");
            torches = new GameObject[0];
        }
        
        if (torches.Length == 0)
        {
            Debug.Log("<color=yellow>診断: たいまつが見つかりません（まだ設置されていない）</color>");
            return;
        }
        
        Debug.Log($"<color=cyan>診断: {torches.Length}個のたいまつを検出</color>");
        
        for (int i = 0; i < torches.Length && i < 5; i++)  // 最初の5個のみ表示
        {
            Vector3 pos = torches[i].transform.position;
            Debug.Log($"  Torch {i}: {torches[i].name} at ({pos.x:F2}, {pos.y:F2}, {pos.z:F2})");
        }
        
        if (torches.Length > 5)
        {
            Debug.Log($"  ... 他 {torches.Length - 5}個");
        }
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUIStyle style = new GUIStyle();
        style.fontSize = 16;
        style.normal.textColor = Color.white;
        style.padding = new RectOffset(10, 10, 10, 10);
        
        string debugText = "=== FogOfWar診断 ===\n";
        debugText += "T: 表示切替  D: 状態診断\n\n";
        
        // たいまつの数
        GameObject[] torches = null;
        try
        {
            torches = GameObject.FindGameObjectsWithTag("Torch");
            debugText += $"たいまつ数: {torches.Length}\n";
        }
        catch
        {
            debugText += "たいまつ数: 0 (タグ未登録)\n";
        }
        
        // プレイヤー位置
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            debugText += $"プレイヤー: ({player.transform.position.x:F1}, {player.transform.position.z:F1})\n";
        }
        
        GUI.Label(new Rect(10, 10, 400, 200), debugText, style);
    }
}
