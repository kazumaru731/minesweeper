// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using System.Collections.Generic;

public class FogOfWar : MonoBehaviour
{
    private GameObject player;
    private GameObject fogPlane;
    private Material fogMaterial;
    
    [Header("Fog Settings")]
    public float visionRange = 2.5f;
    public float fadeDistance = 1.2f;
    public Color fogColor = Color.black;
    
    [Header("Fog Plane Settings")]
    public float fogHeight = 2.0f;
    public int planeSize = 100;
    
    [Header("Light Sources")]
    public int maxTorches = 20;  // シェーダーの配列サイズと一致
    
    private bool isInitialized = false;
    private float initializationAttempts = 0;
    private float maxInitializationTime = 5f;
    private Vector4[] torchPositions;
    private bool hasLoggedTorches = false;  // デバッグログ用フラグ
    
    void Start()
    {
        torchPositions = new Vector4[maxTorches];

        // 初期化を遅延させる（プレイヤー生成を待つ）
        // ショップ表示中はプレイヤーが存在しないため、すぐには探さない
        Debug.Log("FogOfWar: Start() - 初期化を保留");
    }

    void Update()
    {
        // プレイヤーが破棄された場合、再初期化を許可
        if (isInitialized && player == null)
        {
            Debug.LogWarning("<color=yellow>FogOfWar: プレイヤーが破棄されました。再初期化します</color>");
            isInitialized = false;
            initializationAttempts = 0;
        }

        // まだ初期化されていない場合、プレイヤーを探す
        if (!isInitialized)
        {
            // タイマーを進める前にプレイヤーを探す（0.1秒ごと）
            if (Time.frameCount % 6 == 0) // 約0.1秒ごと（60FPS想定）
            {
                player = GameObject.FindGameObjectWithTag("Player");

                if (player != null)
                {
                    Debug.Log($"<color=green>FogOfWar: プレイヤーを発見！- {player.name}</color>");
                    Initialize();
                    isInitialized = true;
                    initializationAttempts = 0; // リセット
                    return;
                }
            }

            initializationAttempts += Time.deltaTime;

            // タイムアウト時間を延長（ショップ表示時間を考慮）
            if (initializationAttempts > maxInitializationTime)
            {
                Debug.LogWarning("<color=yellow>FogOfWar: 初期化タイムアウト - プレイヤー待機中（ショップ表示中の可能性）</color>");
                // エラーではなく警告にして、継続して探す
                initializationAttempts = 0; // タイマーをリセットして再試行
            }
            return;
        }
        
        // 初期化済み - 通常の更新処理
        if (player == null || fogMaterial == null) return;
        
        UpdateFogOfWar();
    }
    
    void UpdateFogOfWar()
    {
        // プレイヤーの位置をシェーダーに渡す
        Vector2 playerPos2D = new Vector2(player.transform.position.x, player.transform.position.z);
        fogMaterial.SetVector("_PlayerPos", playerPos2D);
        
        // たいまつの位置を収集
        UpdateTorchPositions();
        
        // リアルタイムで設定を更新
        fogMaterial.SetFloat("_VisionRadius", visionRange);
        fogMaterial.SetFloat("_FadeWidth", fadeDistance);
    }
    
    void UpdateTorchPositions()
    {
        // Torchタグを持つすべてのオブジェクトを検索
        GameObject[] torches = null;
        
        try
        {
            torches = GameObject.FindGameObjectsWithTag("Torch");
        }
        catch (UnityException)
        {
            // タグが未登録の場合は空配列として処理
            torches = new GameObject[0];
        }
        
        // 配列をクリア
        for (int i = 0; i < maxTorches; i++)
        {
            torchPositions[i] = Vector4.zero;
        }
        
        // たいまつの位置を配列に格納（最大maxTorches個まで）
        int torchCount = Mathf.Min(torches.Length, maxTorches);
        for (int i = 0; i < torchCount; i++)
        {
            if (torches[i] != null)
            {
                Vector3 pos = torches[i].transform.position;
                torchPositions[i] = new Vector4(pos.x, pos.z, 0, 0);
            }
        }
        
        // デバッグ: たいまつの数をログ出力（初回のみ）
        if (torchCount > 0 && !hasLoggedTorches)
        {
            Debug.Log($"<color=cyan>FogOfWar: {torchCount}個のたいまつを検出しました</color>");
            for (int i = 0; i < torchCount; i++)
            {
                Debug.Log($"  Torch {i}: ({torchPositions[i].x}, {torchPositions[i].y})");
            }
            hasLoggedTorches = true;
        }
        
        // シェーダーに渡す（プロパティの存在チェックなしで直接設定）
        // Unityの配列プロパティはHasProperty()で検出できない場合がある
        try
        {
            fogMaterial.SetInt("_TorchCount", torchCount);
            fogMaterial.SetVectorArray("_TorchPositions", torchPositions);
        }
        catch (System.Exception e)
        {
            if (!hasLoggedTorches)
            {
                Debug.LogWarning($"<color=yellow>FogOfWar: シェーダープロパティの設定に失敗: {e.Message}</color>");
            }
        }
    }
    
    void Initialize()
    {
        CreateFogPlane();
    }
    
    void CreateFogPlane()
    {
        // 既存のfogPlaneを削除（再初期化の場合）
        if (fogPlane != null)
        {
            Debug.Log("<color=yellow>FogOfWar: 既存のFogPlaneを削除します</color>");
            Destroy(fogPlane);
            fogPlane = null;
        }
        if (fogMaterial != null)
        {
            Destroy(fogMaterial);
            fogMaterial = null;
        }

        // 大きな平面を作成
        fogPlane = GameObject.CreatePrimitive(PrimitiveType.Quad);
        fogPlane.name = "FogPlane";
        fogPlane.transform.position = new Vector3(0, fogHeight, 0);
        fogPlane.transform.rotation = Quaternion.Euler(90, 0, 0);
        fogPlane.transform.localScale = new Vector3(planeSize, planeSize, 1);
        
        // コライダーを削除
        Collider collider = fogPlane.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
        
        // カスタムシェーダーを適用
        Shader fogShader = Shader.Find("Custom/CircularFog");
        if (fogShader == null)
        {
            Debug.LogWarning("FogOfWar: CircularFogシェーダーが見つかりません");
            Debug.LogWarning("Assets/Shaders/CircularFog.shader が存在し、インポートされているか確認してください");
            
            // フォールバック: Unlit/Colorを使用（簡易版）
            Debug.LogWarning("FogOfWar: フォールバックとして簡易版の霧を使用します");
            fogShader = Shader.Find("Unlit/Color");
            if (fogShader != null)
            {
                fogMaterial = new Material(fogShader);
                fogMaterial.color = new Color(0, 0, 0, 0.5f);
                
                Renderer renderer = fogPlane.GetComponent<Renderer>();
                renderer.material = fogMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                
                Debug.LogWarning("FogOfWar: 簡易版の霧を適用しました（円形ではありません）");
                return;
            }
            else
            {
                Debug.LogError("FogOfWar: フォールバックシェーダーも見つかりません！");
                return;
            }
        }
        
        fogMaterial = new Material(fogShader);
        
        // シェーダーのプロパティを設定
        fogMaterial.SetColor("_FogColor", fogColor);
        fogMaterial.SetFloat("_VisionRadius", visionRange);
        fogMaterial.SetFloat("_FadeWidth", fadeDistance);
        
        // たいまつ関連のプロパティを初期化（直接設定）
        try
        {
            fogMaterial.SetInt("_TorchCount", 0);
            fogMaterial.SetVectorArray("_TorchPositions", torchPositions);
            Debug.Log("<color=green>FogOfWar: たいまつプロパティを初期化しました</color>");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"<color=yellow>FogOfWar: たいまつプロパティの初期化に失敗: {e.Message}</color>");
            Debug.LogWarning("シェーダーが正しくコンパイルされているか確認してください");
        }
        
        Renderer rend = fogPlane.GetComponent<Renderer>();
        rend.material = fogMaterial;
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rend.receiveShadows = false;
        
        Debug.Log("<color=green>FogOfWar: 円形霧シェーダー適用完了（たいまつサポート有効）</color>");
    }
    
    void OnDestroy()
    {
        if (fogPlane != null)
        {
            Destroy(fogPlane);
        }
        if (fogMaterial != null)
        {
            Destroy(fogMaterial);
        }
    }
}
