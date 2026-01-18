
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 穴に設置する板の情報
/// </summary>
public class PitBridge
{
    public Vector2Int position;      // 穴の位置
    public Vector2Int direction;     // 板の向き（プレイヤーが向いていた方向）
    public GameObject bridgeObject;  // 板のGameObject
    
    public PitBridge(Vector2Int pos, Vector2Int dir, GameObject obj)
    {
        position = pos;
        direction = dir;
        bridgeObject = obj;
    }
}

public class ObstacleGenerator : MonoBehaviour
{
    public static ObstacleGenerator Instance { get; private set; }

    [Header("Obstacle Settings")]
    [Range(0f, 0.3f)]
    public float unbreakableWallChance = 0.08f; // 8% chance

    [Range(0f, 0.3f)]
    public float pitChance = 0.05f; // 5% chance

    private MazeGenerator mazeGenerator;
    private Dictionary<Vector2Int, ObstacleType> obstacles = new Dictionary<Vector2Int, ObstacleType>();
    private Dictionary<Vector2Int, GameObject> obstacleObjects = new Dictionary<Vector2Int, GameObject>();
    private Dictionary<Vector2Int, PitBridge> pitBridges = new Dictionary<Vector2Int, PitBridge>();  // 板設置済みの穴

    public enum ObstacleType
    {
        None,
        UnbreakableWall,
        Pit
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("<color=green>ObstacleGenerator initialized</color>");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        mazeGenerator = FindObjectOfType<MazeGenerator>();
        if (mazeGenerator == null)
        {
            Debug.LogError("MazeGenerator not found!");
            return;
        }

        // GameManagerが明示的に呼び出すため、Start()では自動生成しない
        Debug.Log("<color=yellow>ObstacleGenerator.Start() - GameManagerからの呼び出しを待機中</color>");
    }

    public void Initialize(MazeGenerator mg)
    {
        this.mazeGenerator = mg;
        Debug.Log($"<color=green>ObstacleGenerator initialized with new MazeGenerator: {mg.name}</color>");
    }



    public void GenerateObstacles()
    {
        if (mazeGenerator == null) return;

        // 生成前に既存のデータをクリア
        ClearObstaclesData();

        Debug.Log("<color=yellow>===== Generating obstacles =====</color>");

        // Get player and goal positions to avoid placing obstacles there
        // Get player and goal positions to avoid placing obstacles there
        PlayerController player = FindObjectOfType<PlayerController>();
        // Use transform position directly as Start/Awake might not have initialized grid position yet
        Vector2Int playerPos = player != null ? 
            new Vector2Int(Mathf.RoundToInt(player.transform.position.x), Mathf.RoundToInt(player.transform.position.z)) : 
            new Vector2Int(0, 0);

        Vector2Int goalPos = FindGoalPosition();

        int unbreakableWallCount = 0;
        int pitCount = 0;

        for (int x = 0; x < mazeGenerator.width; x++)
        {
            for (int y = 0; y < mazeGenerator.height; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);

                // Skip if there's already a block here (Data check)
                GameObject existingBlock = mazeGenerator.GetBlockInstance(x, y);
                if (existingBlock != null) continue;

                // CRITICAL FIX: Physics check for existing blocks
                // データ上はnullでも、物理的にブロックが存在する場合があるためチェック
                if (Physics.CheckSphere(new Vector3(x, 0.5f, y), 0.4f, LayerMask.GetMask("Default"), QueryTriggerInteraction.Ignore))
                {
                    // 何かがある場合は念のためスキップ（ブロック、敵、アイテムなど）
                    // ただし、床(Floor)には反応しないようにY座標と半径を調整
                    // ブロックは高さ0に配置されることが多い
                    Collider[] hitColliders = Physics.OverlapSphere(new Vector3(x, 0.5f, y), 0.4f);
                    bool hasBlock = false;
                    foreach (var col in hitColliders)
                    {
                        if (col.gameObject.name.Contains("block") || col.CompareTag("Untagged")) // Block usually untagged or has name
                        {
                            // 名前で簡易チェック
                            if (col.gameObject.name.Contains("block") || col.gameObject.name.Contains("Block"))
                            {
                                hasBlock = true;
                                break;
                            }
                        }
                    }
                    if (hasBlock) 
                    {
                        // Debug.Log($"<color=orange>Physical block detected at ({x},{y}). Skipping obstacle.</color>");
                        continue;
                    }
                }

                // Skip player starting position and nearby area
                if (Vector2Int.Distance(pos, playerPos) < 3f) continue;

                // Skip goal position and nearby area
                if (Vector2Int.Distance(pos, goalPos) < 3f) continue;

                // Skip if there's a monster here
                if (IsMonsterAtPosition(pos)) continue;

                // Random obstacle generation
                float roll = Random.value;

                if (roll < unbreakableWallChance)
                {
                    CreateUnbreakableWall(x, y);
                    unbreakableWallCount++;
                }
                else if (roll < unbreakableWallChance + pitChance)
                {
                    CreatePit(x, y);
                    pitCount++;
                }
            }
        }

        Debug.Log($"<color=green>Obstacles generated: {unbreakableWallCount} walls, {pitCount} pits</color>");
    }

    void CreateUnbreakableWall(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        // 壊せない壁のメインオブジェクト
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = $"UnbreakableWall_({x},{y})";
        wall.transform.position = new Vector3(x, 0.75f, y);
        wall.transform.localScale = new Vector3(1f, 1.5f, 1f);

        // 暗い石の色（普通の壁より暗く、少し青みがかった色）
        Renderer renderer = wall.GetComponent<Renderer>();
        Material wallMaterial = new Material(Shader.Find("Standard"));
        wallMaterial.color = new Color(0.15f, 0.15f, 0.2f);  // 暗い青灰色
        
        // メタリックで硬い質感
        wallMaterial.SetFloat("_Metallic", 0.3f);
        wallMaterial.SetFloat("_Glossiness", 0.6f);
        
        renderer.material = wallMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = true;

        // タグを設定
        try
        {
            wall.tag = "UnbreakableWall";
        }
        catch (UnityException)
        {
            Debug.LogWarning("UnbreakableWallタグが未登録です。Tools > Setup Obstacle Tags を実行してください。");
        }

        // 視覚的な区別のために上部に小さな装飾を追加
        GameObject decoration = GameObject.CreatePrimitive(PrimitiveType.Cube);
        decoration.name = "WallDecoration";
        decoration.transform.SetParent(wall.transform);
        decoration.transform.localPosition = new Vector3(0, 0.6f, 0);
        decoration.transform.localScale = new Vector3(0.8f, 0.1f, 0.8f);
        
        Renderer decoRenderer = decoration.GetComponent<Renderer>();
        Material decoMaterial = new Material(Shader.Find("Standard"));
        decoMaterial.color = new Color(0.1f, 0.1f, 0.15f);  // さらに暗い
        decoRenderer.material = decoMaterial;
        
        // 装飾のColliderを削除
        Destroy(decoration.GetComponent<Collider>());

        obstacles[pos] = ObstacleType.UnbreakableWall;
        obstacleObjects[pos] = wall;

        Debug.Log($"<color=cyan>Unbreakable wall created at ({x}, {y})</color>");
    }

    void CreatePit(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        // 穴のメインオブジェクト（円形の平面、上から見える）
        GameObject pit = GameObject.CreatePrimitive(PrimitiveType.Quad);
        pit.name = $"Pit_({x},{y})";
        pit.transform.position = new Vector3(x, 0.01f, y);  // 地面より少し上
        pit.transform.rotation = Quaternion.Euler(90, 0, 0);  // 水平に回転
        pit.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);  // マスより10%大きく

        // カスタムシェーダーを適用
        Shader pitShader = Shader.Find("Custom/Pit");
        if (pitShader != null)
        {
            Material pitMaterial = new Material(pitShader);
            pitMaterial.SetColor("_CenterColor", new Color(0f, 0f, 0f, 1f));           // 中心: 真っ黒
            pitMaterial.SetColor("_EdgeColor", new Color(0.3f, 0.25f, 0.2f, 1f));   // 端: 土色
            pitMaterial.SetFloat("_Depth", 0.98f);              // 深さ（最大級）
            pitMaterial.SetFloat("_PitRadius", 0.95f);          // 穴の半径（マスの95%）
            pitMaterial.SetFloat("_EdgeSoftness", 0.05f);      // 縁（非常にシャープ）
            pitMaterial.SetFloat("_DepthCurve", 4.0f);         // 深さカーブ（強調）
            
            Renderer renderer = pit.GetComponent<Renderer>();
            renderer.material = pitMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        else
        {
            // フォールバック: シンプルな暗い色
            Debug.LogWarning("Pit shader not found, using fallback color");
            Renderer renderer = pit.GetComponent<Renderer>();
            renderer.material.color = new Color(0.05f, 0.05f, 0.05f);
        }

        // Colliderを削除（視覚的な表現のみ）
        Collider pitCollider = pit.GetComponent<Collider>();
        if (pitCollider != null)
        {
            Destroy(pitCollider);
        }
        
        // 選択用の透明なColliderを追加（Raycast用）
        GameObject selector = new GameObject($"PitSelector_({x},{y})");
        selector.transform.position = new Vector3(x, 0.5f, y);
        selector.transform.SetParent(pit.transform);
        
        BoxCollider selectorCollider = selector.AddComponent<BoxCollider>();
        selectorCollider.size = new Vector3(0.9f, 0.1f, 0.9f);
        selectorCollider.center = Vector3.zero;
        selectorCollider.isTrigger = true;  // 移動を妊げない
        
        // タグを設定
        try
        {
            selector.tag = "Pit";
        }
        catch (UnityException)
        {
            Debug.LogWarning("Pitタグが未登録です。");
        }

        // 移動をブロックする見えないCollider
        GameObject blocker = new GameObject($"PitBlocker_({x},{y})");
        blocker.transform.position = new Vector3(x, 0, y);
        blocker.transform.SetParent(pit.transform);
        blocker.layer = 2;  // Ignore Raycast レイヤーに設定

        BoxCollider collider = blocker.AddComponent<BoxCollider>();
        collider.size = new Vector3(1f, 2f, 1f);
        collider.center = new Vector3(0, 1f, 0);
        collider.isTrigger = false;

        // タグを設定
        try
        {
            blocker.tag = "Pit";
            pit.tag = "Pit";
        }
        catch (UnityException)
        {
            Debug.LogWarning("Pitタグが未登録です。Tools > Setup Obstacle Tags を実行してください。");
        }

        obstacles[pos] = ObstacleType.Pit;
        obstacleObjects[pos] = pit;

        Debug.Log($"<color=cyan>Circular pit created at ({x}, {y})</color>");
    }

    public ObstacleType GetObstacleType(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        if (obstacles.ContainsKey(pos))
        {
            return obstacles[pos];
        }
        return ObstacleType.None;
    }

    public bool IsUnbreakableWall(int x, int y)
    {
        return GetObstacleType(x, y) == ObstacleType.UnbreakableWall;
    }

    public bool IsPit(int x, int y)
    {
        return GetObstacleType(x, y) == ObstacleType.Pit;
    }

    public bool IsObstacle(int x, int y)
    {
        return obstacles.ContainsKey(new Vector2Int(x, y));
    }

    public bool CanPassThroughPit(int x, int y)
    {
        // はしごを持っているかチェック
        if (ItemManager.Instance != null)
        {
            return ItemManager.Instance.HasBridge();
        }
        return false;
    }

    /// <summary>
    /// 穴に板が設置されているか
    /// </summary>
    public bool HasBridgeOnPit(int x, int y)
    {
        return pitBridges.ContainsKey(new Vector2Int(x, y));
    }
    
    /// <summary>
    /// 指定方向に穴を渡れるか判定
    /// </summary>
    public bool CanCrossPit(int fromX, int fromY, int toX, int toY)
    {
        Vector2Int fromPos = new Vector2Int(fromX, fromY);
        Vector2Int toPos = new Vector2Int(toX, toY);
        
        // 板があるかチェック
        PitBridge bridge = null;
        bool hasBridge = false;
        
        // 移動元に板があるか
        if (pitBridges.ContainsKey(fromPos))
        {
            bridge = pitBridges[fromPos];
            hasBridge = true;
        }
        // 移動先に板があるか
        else if (pitBridges.ContainsKey(toPos))
        {
            bridge = pitBridges[toPos];
            hasBridge = true;
        }
        
        if (!hasBridge)
        {
            return false;
        }
        
        // 移動方向を計算
        Vector2Int moveDir = new Vector2Int(toX - fromX, toY - fromY);
        
        // 板の向きと移動方向が一致するか、または逆向きか
        bool forward = (moveDir == bridge.direction);
        bool backward = (moveDir == -bridge.direction);
        
        return forward || backward;
    }
    
    /// <summary>
    /// 穴に板を設置
    /// </summary>
    public void PlaceBridgeOnPit(int x, int y, Vector2Int playerDirection)
    {
        Vector2Int pos = new Vector2Int(x, y);
        
        if (!IsPit(x, y))
        {
            Debug.LogWarning($"({x}, {y}) is not a pit!");
            return;
        }

        if (HasBridgeOnPit(x, y))
        {
            Debug.Log("<color=yellow>この穴には既に板が設置されています</color>");
            return;
        }
        
        if (obstacleObjects.ContainsKey(pos))
        {
            GameObject pit = obstacleObjects[pos];
            
            // 板を作成
            GameObject bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bridge.name = $"Bridge_on_Pit_({x},{y})";
            bridge.transform.SetParent(pit.transform);
            bridge.transform.localPosition = new Vector3(0, 0.05f, 0);
            
            // 向きに応じて回転とスケールを設定
            // 板のScale: X=1.3(長さ), Y=0.12(厚み), Z=0.7(幅)
            // 長さ(1.3)を進行方向に配置する
            
            if (playerDirection == Vector2Int.right || playerDirection == Vector2Int.left)  // 東西移動
            {
                // X軸方向に移動 → X軸を進行方向に（回転なし）
                bridge.transform.localRotation = Quaternion.Euler(90, 0, 0);  // 回転なし
                bridge.transform.localScale = new Vector3(1.0f, 0.12f, 0.4f);  // X:長さ(1.3), Y:厚み, Z:幅(0.7)
            }
            else if (playerDirection == Vector2Int.up || playerDirection == Vector2Int.down)  // 南北移動
            {
                // Z軸方向に移動 → Z軸を進行方向に（90度回転）
                bridge.transform.localRotation = Quaternion.Euler(0, 90, 90);  // 90度回転
                bridge.transform.localScale = new Vector3(1.0f, 0.12f, 0.4f);  // 回転後: Z軸が進行方向に
            }
            
            // マテリアル設定
            Renderer renderer = bridge.GetComponent<Renderer>();
            Material bridgeMaterial = new Material(Shader.Find("Standard"));
            bridgeMaterial.color = new Color(0.55f, 0.35f, 0.2f);  // 濃い木の色
            bridgeMaterial.SetFloat("_Metallic", 0f);
            bridgeMaterial.SetFloat("_Glossiness", 0.2f);
            renderer.material = bridgeMaterial;
            
            Destroy(bridge.GetComponent<Collider>());
            
            // 穴のPitBlockerを削除して通過可能に
            Transform blockerTransform = pit.transform.Find($"PitBlocker_({x},{y})");
            if (blockerTransform != null)
            {
                Debug.Log($"<color=cyan>PitBlockerを削除しました at ({x}, {y})</color>");
                Destroy(blockerTransform.gameObject);
            }
            
            // 板情報を保存
            PitBridge pitBridge = new PitBridge(pos, playerDirection, bridge);
            pitBridges[pos] = pitBridge;
            
            // ミニマップに板設置を通知
            if (MinimapSystem.Instance != null)
            {
                MinimapSystem.Instance.OnBridgePlaced(x, y);
            }
            
            Debug.Log($"<color=green>板を設置しました at ({x}, {y}), direction: {playerDirection}</color>");
        }
    }



    public void RemoveObstacleAt(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        bool removed = false;

        // データ削除
        if (obstacles.ContainsKey(pos))
        {
            obstacles.Remove(pos);
            removed = true;
        }

        // 管理オブジェクト削除
        if (obstacleObjects.ContainsKey(pos))
        {
            if (obstacleObjects[pos] != null)
            {
                Destroy(obstacleObjects[pos]);
            }
            obstacleObjects.Remove(pos);
            removed = true;
        }

        // 念のため名前でも検索して削除（ゴースト対策）
        Transform wall = transform.Find($"UnbreakableWall_({x},{y})");
        if (wall != null) 
        {
            Destroy(wall.gameObject);
            removed = true;
        }
        
        Transform pit = transform.Find($"Pit_({x},{y})");
        if (pit != null) 
        {
            Destroy(pit.gameObject);
            removed = true;
        }

        if (removed)
        {
            Debug.Log($"<color=cyan>Obstacle removed at ({x}, {y}) due to block destruction</color>");
        }
    }

    public void RemovePit(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        if (obstacles.ContainsKey(pos) && obstacles[pos] == ObstacleType.Pit)
        {
            if (obstacleObjects.ContainsKey(pos))
            {
                Destroy(obstacleObjects[pos]);
                obstacleObjects.Remove(pos);
            }

            obstacles.Remove(pos);
            Debug.Log($"<color=yellow>Pit removed at ({x}, {y})</color>");
        }
    }

    Vector2Int FindGoalPosition()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag("Goal") || obj.name.Contains("goal") || obj.name.Contains("Goal"))
            {
                return new Vector2Int(
                    Mathf.RoundToInt(obj.transform.position.x),
                    Mathf.RoundToInt(obj.transform.position.z)
                );
            }
        }
        return new Vector2Int(mazeGenerator.width - 1, mazeGenerator.height - 1);
    }

    bool IsMonsterAtPosition(Vector2Int pos)
    {
        Monster[] monsters = FindObjectsOfType<Monster>();
        foreach (Monster monster in monsters)
        {
            if (monster.gridPosition == pos)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 障害物データをクリア
    /// </summary>
    public void ClearObstaclesData()
    {
        obstacles.Clear();
        obstacleObjects.Clear();
        pitBridges.Clear();
        Debug.Log("<color=cyan>ObstacleGenerator data cleared</color>");
    }
}