using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 改善されたミニマップシステム
/// - プレイヤー中心表示
/// - シビアな視界システム（Raycast使用）
/// - ポーズボタンの下に配置
/// </summary>
public class MinimapSystem : MonoBehaviour
{
    public static MinimapSystem Instance { get; private set; }

    [Header("Minimap Settings")]
    public int minimapSize = 200;
    public int cellSize = 15;  // 1タイルのサイズをさらに拡大（10→15ピクセル）
    public float visibilityRadius = 6f;  // 視界半径を少し狭く
    public float updateInterval = 0.1f;
    public float pauseButtonHeight = 80f;  // ポーズボタンの高さ + マージン
    
    [Header("Colors")]
    public Color unexploredColor = new Color(0.1f, 0.1f, 0.1f, 1f);
    public Color passageColor = new Color(0.7f, 0.7f, 0.7f, 1f);
    public Color wallColor = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color unbreakableWallColor = new Color(0.15f, 0.15f, 0.2f, 1f);
    public Color pitColor = new Color(0.05f, 0.05f, 0.05f, 1f);
    public Color monsterColor = new Color(1f, 0.3f, 0.3f, 1f);
    public Color goalColor = new Color(1f, 1f, 0f, 1f);
    public Color playerColor = new Color(0f, 1f, 1f, 1f);
    public Color flagColor = new Color(1f, 0.5f, 0f, 1f);  // オレンジ：旗
    public Color bridgeColor = new Color(0.6f, 0.4f, 0.2f, 1f);  // 茶色：板

    private RawImage minimapImage;
    private Texture2D minimapTexture;
    private Canvas minimapCanvas;
    private GameObject minimapPanel;
    
    private MazeGenerator mazeGenerator;
    private PlayerController player;
    private HashSet<Vector2Int> exploredTiles = new HashSet<Vector2Int>();
    private HashSet<Vector2Int> dirtyTiles = new HashSet<Vector2Int>();
    
    private int mapWidth;
    private int mapHeight;
    private float lastUpdateTime;
    private Vector2Int lastPlayerPos;
    
    // キャッシュ
    private Vector2Int? cachedGoalPos;
    private Dictionary<Vector2Int, Color> tileColorCache = new Dictionary<Vector2Int, Color>();
    
    // プレイヤー中心表示用
    private int displayWidth;
    private int displayHeight;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("<color=green>MinimapSystem (Enhanced) initialized</color>");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        mazeGenerator = FindObjectOfType<MazeGenerator>();
        player = FindObjectOfType<PlayerController>();
        
        if (mazeGenerator == null)
        {
            Debug.LogError("MazeGenerator not found!");
            return;
        }
        
        mapWidth = mazeGenerator.width;
        mapHeight = mazeGenerator.height;
        
        // 表示サイズを計算（プレイヤー中心に表示する範囲）
        displayWidth = minimapSize / cellSize;
        displayHeight = minimapSize / cellSize;
        
        CacheGoalPosition();
        CreateMinimapUI();
        
        if (player != null)
        {
            lastPlayerPos = player.GetGridPosition();
            ExploreAreaWithLineOfSight(lastPlayerPos);
            UpdateMinimapFull();
        }
    }

    void Update()
    {
        if (Time.time - lastUpdateTime < updateInterval)
            return;
            
        lastUpdateTime = Time.time;
        
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
            if (player == null) return;
        }
        
        Vector2Int playerPos = player.GetGridPosition();
        
        if (playerPos != lastPlayerPos)
        {
            dirtyTiles.Add(lastPlayerPos);
            ExploreAreaWithLineOfSight(playerPos);
            dirtyTiles.Add(playerPos);
            lastPlayerPos = playerPos;
            
            // プレイヤー中心表示のため全体を再描画
            UpdateMinimapFull();
        }
        else
        {
            UpdateMinimapPartial();
        }
    }

    void CacheGoalPosition()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag("Goal") || obj.name.Contains("goal") || obj.name.Contains("Goal"))
            {
                cachedGoalPos = new Vector2Int(
                    Mathf.RoundToInt(obj.transform.position.x),
                    Mathf.RoundToInt(obj.transform.position.z)
                );
                Debug.Log($"<color=yellow>Goal cached at {cachedGoalPos}</color>");
                break;
            }
        }
    }

    void CreateMinimapUI()
    {
        GameObject canvasObj = new GameObject("MinimapCanvas");
        minimapCanvas = canvasObj.AddComponent<Canvas>();
        minimapCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        minimapCanvas.sortingOrder = 100;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();
        
        minimapPanel = new GameObject("MinimapPanel");
        minimapPanel.transform.SetParent(canvasObj.transform, false);
        
        Image panelImage = minimapPanel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.8f);
        
        RectTransform panelRect = minimapPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1, 1);
        panelRect.anchorMax = new Vector2(1, 1);
        panelRect.pivot = new Vector2(1, 1);
        // ポーズボタンの下に配置
        panelRect.anchoredPosition = new Vector2(-20, -20 - pauseButtonHeight);
        panelRect.sizeDelta = new Vector2(minimapSize + 20, minimapSize + 20);
        
        GameObject imageObj = new GameObject("MinimapImage");
        imageObj.transform.SetParent(minimapPanel.transform, false);
        
        minimapImage = imageObj.AddComponent<RawImage>();
        
        RectTransform imageRect = imageObj.GetComponent<RectTransform>();
        imageRect.anchorMin = new Vector2(0.5f, 0.5f);
        imageRect.anchorMax = new Vector2(0.5f, 0.5f);
        imageRect.pivot = new Vector2(0.5f, 0.5f);
        imageRect.anchoredPosition = Vector2.zero;
        imageRect.sizeDelta = new Vector2(minimapSize, minimapSize);
        
        // テクスチャは表示サイズで作成
        minimapTexture = new Texture2D(minimapSize, minimapSize, TextureFormat.RGBA32, false);
        minimapTexture.filterMode = FilterMode.Point;
        
        Color[] pixels = new Color[minimapSize * minimapSize];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = unexploredColor;
        }
        minimapTexture.SetPixels(pixels);
        minimapTexture.Apply();
        
        minimapImage.texture = minimapTexture;
        
        Debug.Log($"<color=cyan>Minimap created: {minimapSize}x{minimapSize}</color>");
    }

    void ExploreAreaWithLineOfSight(Vector2Int centerPos)
    {
        int radius = Mathf.CeilToInt(visibilityRadius);
        
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector2Int tilePos = new Vector2Int(centerPos.x + x, centerPos.y + y);
                
                if (tilePos.x < 0 || tilePos.x >= mapWidth || tilePos.y < 0 || tilePos.y >= mapHeight)
                    continue;
                
                float distance = Vector2Int.Distance(centerPos, tilePos);
                if (distance > visibilityRadius)
                    continue;
                
                // 視線チェック（壁に遮られているか）
                if (HasLineOfSight(centerPos, tilePos))
                {
                    if (exploredTiles.Add(tilePos))
                    {
                        dirtyTiles.Add(tilePos);
                    }
                }
            }
        }
    }

    bool HasLineOfSight(Vector2Int from, Vector2Int to)
    {
        // Bresenhamのライン描画アルゴリズムで視線チェック
        int x0 = from.x;
        int y0 = from.y;
        int x1 = to.x;
        int y1 = to.y;
        
        int dx = Mathf.Abs(x1 - x0);
        int dy = Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1;
        int sy = y0 < y1 ? 1 : -1;
        int err = dx - dy;
        
        int x = x0;
        int y = y0;
        
        while (true)
        {
            // 目標地点に到達
            if (x == x1 && y == y1)
                return true;
            
            // 壁に遮られている
            if (x != x0 || y != y0)  // 開始位置は除く
            {
                GameObject block = mazeGenerator.GetBlockInstance(x, y);
                if (block != null)
                    return false;
                
                if (ObstacleGenerator.Instance != null)
                {
                    if (ObstacleGenerator.Instance.IsUnbreakableWall(x, y))
                        return false;
                }
            }
            
            int e2 = 2 * err;
            if (e2 > -dy)
            {
                err -= dy;
                x += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                y += sy;
            }
        }
    }

    void UpdateMinimapFull()
    {
        if (minimapTexture == null || mazeGenerator == null || player == null) return;
        
        Vector2Int playerPos = player.GetGridPosition();
        
        // プレイヤー中心の表示範囲を計算
        int halfWidth = displayWidth / 2;
        int halfHeight = displayHeight / 2;
        
        int startX = playerPos.x - halfWidth;
        int startY = playerPos.y - halfHeight;
        
        for (int px = 0; px < displayWidth; px++)
        {
            for (int py = 0; py < displayHeight; py++)
            {
                int worldX = startX + px;
                int worldY = startY + py;
                
                Vector2Int tilePos = new Vector2Int(worldX, worldY);
                Color cellColor;
                
                // マップ外
                if (worldX < 0 || worldX >= mapWidth || worldY < 0 || worldY >= mapHeight)
                {
                    cellColor = unexploredColor;
                }
                else
                {
                    cellColor = GetTileColorAtPosition(tilePos, playerPos);
                }
                
                FillCellDirect(px, py, cellColor);
            }
        }
        
        minimapTexture.Apply();
    }

    void UpdateMinimapPartial()
    {
        if (minimapTexture == null || mazeGenerator == null || dirtyTiles.Count == 0)
            return;
        
        // モンスター位置も更新
        Vector2Int playerPos = player != null ? player.GetGridPosition() : Vector2Int.zero;
        Monster[] monsters = FindObjectsOfType<Monster>();
        foreach (Monster monster in monsters)
        {
            float dist = Vector2Int.Distance(playerPos, monster.gridPosition);
            if (dist <= visibilityRadius && exploredTiles.Contains(monster.gridPosition))
            {
                dirtyTiles.Add(monster.gridPosition);
            }
        }
        
        // プレイヤー中心の範囲内のみ更新
        int halfWidth = displayWidth / 2;
        int halfHeight = displayHeight / 2;
        int startX = playerPos.x - halfWidth;
        int startY = playerPos.y - halfHeight;
        
        foreach (Vector2Int tile in dirtyTiles)
        {
            int px = tile.x - startX;
            int py = tile.y - startY;
            
            if (px >= 0 && px < displayWidth && py >= 0 && py < displayHeight)
            {
                Color cellColor = GetTileColorAtPosition(tile, playerPos);
                FillCellDirect(px, py, cellColor);
            }
        }
        
        minimapTexture.Apply();
        dirtyTiles.Clear();
    }

    Color GetTileColorAtPosition(Vector2Int tilePos, Vector2Int playerPos)
    {
        // 未探索
        if (!exploredTiles.Contains(tilePos))
        {
            return unexploredColor;
        }
        
        // プレイヤー位置
        if (tilePos == playerPos)
        {
            return playerColor;
        }
        
        // 視界内のモンスター
        float distanceToPlayer = Vector2Int.Distance(tilePos, playerPos);
        if (distanceToPlayer <= visibilityRadius)
        {
            Monster[] monsters = FindObjectsOfType<Monster>();
            foreach (Monster monster in monsters)
            {
                if (monster.gridPosition == tilePos)
                {
                    return monsterColor;
                }
            }
        }
        
        // キャッシュ使用
        if (tileColorCache.TryGetValue(tilePos, out Color cachedColor))
        {
            return cachedColor;
        }
        
        Color color = GetTileColor(tilePos.x, tilePos.y);
        tileColorCache[tilePos] = color;
        return color;
    }

    Color GetTileColor(int x, int y)
    {
        // ゴールチェック（キャッシュ使用）
        if (cachedGoalPos.HasValue && cachedGoalPos.Value.x == x && cachedGoalPos.Value.y == y)
        {
            return goalColor;
        }
        
        // 旗チェック
        if (FlagManager.Instance != null && FlagManager.Instance.HasFlag(x, y))
        {
            return flagColor;
        }
        
        // 障害物チェック
        if (ObstacleGenerator.Instance != null)
        {
            if (ObstacleGenerator.Instance.IsUnbreakableWall(x, y))
            {
                return unbreakableWallColor;
            }
            
            if (ObstacleGenerator.Instance.IsPit(x, y))
            {
                // 松が置かれているかチェック
                if (ObstacleGenerator.Instance.HasBridgeOnPit(x, y))
                {
                    return bridgeColor;
                }
                return pitColor;
            }
        }
        
        // ブロックチェック
        GameObject block = mazeGenerator.GetBlockInstance(x, y);
        if (block != null)
        {
            return wallColor;
        }
        
        return passageColor;
    }

    void FillCellDirect(int px, int py, Color color)
    {
        // ピクセル座標に直接描画（プレイヤー中心表示用）
        int startX = px * cellSize;
        int startY = py * cellSize;
        
        for (int x = 0; x < cellSize; x++)
        {
            for (int y = 0; y < cellSize; y++)
            {
                int texX = startX + x;
                int texY = startY + y;
                
                if (texX >= 0 && texX < minimapTexture.width && texY >= 0 && texY < minimapTexture.height)
                {
                    minimapTexture.SetPixel(texX, texY, color);
                }
            }
        }
    }

    public void ClearMinimap()
    {
        exploredTiles.Clear();
        dirtyTiles.Clear();
        tileColorCache.Clear();
        
        if (minimapTexture != null)
        {
            Color[] pixels = new Color[minimapTexture.width * minimapTexture.height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = unexploredColor;
            }
            minimapTexture.SetPixels(pixels);
            minimapTexture.Apply();
        }
        
        Debug.Log("<color=yellow>Minimap cleared</color>");
    }
    
    /// <summary>
    /// ブロックが破壊されたときに呼ぶ
    /// </summary>
    public void OnBlockDestroyed(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        
        // キャッシュをクリア（ブロックがなくなったので再計算）
        if (tileColorCache.ContainsKey(pos))
        {
            tileColorCache.Remove(pos);
        }
        
        // 更新対象に追加
        dirtyTiles.Add(pos);
        
        Debug.Log($"<color=cyan>Minimap: Block destroyed at ({x}, {y})</color>");
    }
    
    /// <summary>
    /// 旗が立てられたときに呼ぶ
    /// </summary>
    public void OnFlagPlaced(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        
        // キャッシュをクリア
        if (tileColorCache.ContainsKey(pos))
        {
            tileColorCache.Remove(pos);
        }
        
        // 更新対象に追加
        dirtyTiles.Add(pos);
        
        Debug.Log($"<color=orange>Minimap: Flag placed at ({x}, {y})</color>");
    }
    
    /// <summary>
    /// 板が置かれたときに呼ぶ
    /// </summary>
    public void OnBridgePlaced(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        
        // キャッシュをクリア
        if (tileColorCache.ContainsKey(pos))
        {
            tileColorCache.Remove(pos);
        }
        
        // 更新対象に追加
        dirtyTiles.Add(pos);
        
        Debug.Log($"<color=brown>Minimap: Bridge placed at ({x}, {y})</color>");
    }

    void OnDestroy()
    {
        if (minimapTexture != null)
        {
            Destroy(minimapTexture);
        }
    }
}
