using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤーのアイテム管理クラス
/// たいまつ、はしごなどの所持数と使用を管理する
/// </summary>
public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance { get; private set; }
    
    [Header("Item Counts")]
    public int torchCount = 50;  // たいまつの所持数
    public int bridgeCount = 5;  // 橋の所持数（初期5個）
    
    [Header("Prefabs")]
    public GameObject torchPrefab;
    public GameObject bridgePrefab;
    
    [Header("Key Bindings")]
    public Key torchKey = Key.C;  // たいまつの使用キー
    public Key bridgeKey = Key.G; // 橋の使用キー
    
    private MazeGenerator mazeGenerator;
    private PlayerController playerController;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        mazeGenerator = FindObjectOfType<MazeGenerator>();
        playerController = GetComponent<PlayerController>();
        
        // 初期化時のはしご数をログ出力
        // Debug.Log($"<color=yellow>[ItemManager.Start] bridgeCount = {bridgeCount}</color>");
        
        if (mazeGenerator == null)
        {
            Debug.LogError("MazeGenerator not found!");
        }
        
        if (playerController == null)
        {
            Debug.LogError("PlayerController not found!");
        }
        
        // Prefabが未設定の場合は動的に作成
        if (torchPrefab == null)
        {
            Debug.LogWarning("Torch Prefab not assigned, will create dynamically");
        }
        if (bridgePrefab == null)
        {
            Debug.LogWarning("Ladder Prefab not assigned, will create dynamically");
        }
        
        // Debug.Log($"<color=cyan>ItemManager initialized: Torches={torchCount}, Bridges={bridgeCount}</color>");
    }
    
    void Update()
    {
        if (TurnManager.Instance == null || !TurnManager.Instance.IsPlayerTurn())
        {
            return;
        }
        
        // たいまつの使用
        if (Keyboard.current[torchKey].wasPressedThisFrame)
        {
            UseTorch();
        }
        
        // 橋の使用（将来実装）
        if (Keyboard.current[bridgeKey].wasPressedThisFrame)
        {
            UseBridge();
        }
    }
    
    /// <summary>
    /// たいまつを使用する
    /// </summary>
    public void UseTorch()
    {
        if (torchCount <= 0)
        {
            Debug.Log("<color=yellow>たいまつがありません！</color>");
            return;
        }
        
        if (playerController == null)
        {
            Debug.LogError("PlayerController is null!");
            return;
        }
        
        Vector2Int playerPos = playerController.GetGridPosition();
        
        // たいまつを設置
        if (PlaceTorch(playerPos.x, playerPos.y))
        {
            torchCount--;
            Debug.Log($"<color=cyan>たいまつを設置しました。残り: {torchCount}個</color>");
            
            // ターンを消費
            if (TurnManager.Instance != null)
            {
                TurnManager.Instance.PlayerAction();
            }
            
            // UIを更新
            UpdateUI();
        }
    }
    
    /// <summary>
    /// 橋を使用する（選択した穴に設置）
    /// </summary>
    public void UseBridge()
    {
        Debug.Log($"<color=cyan>[UseLadder] Called. bridgeCount={bridgeCount}</color>");
        
        if (bridgeCount <= 0)
        {
            Debug.Log("<color=yellow>はしごがありません！</color>");
            return;
        }
        
        // PlayerDigから選択中の穴を取得
        PlayerDig playerDig = FindObjectOfType<PlayerDig>();
        if (playerDig == null)
        {
            Debug.LogError("PlayerDig not found!");
            return;
        }
        
        Debug.Log("<color=cyan>[UseBridge] Calling TryPlaceBridgeOnSelectedPit()</color>");
        
        // 選択中のターゲットが穴かどうかチェック
        if (playerDig.TryPlaceBridgeOnSelectedPit())
        {
            bridgeCount--;
            Debug.Log($"<color=cyan>板を設置しました。残り: {bridgeCount}個</color>");
            
            // ターンを消費
            if (TurnManager.Instance != null)
            {
                TurnManager.Instance.PlayerAction();
            }
            
            UpdateUI();
        }
        else
        {
            Debug.Log("<color=yellow>穴を選択してください！</color>");
        }
    }
    
    /// <summary>
    /// 橋を持っているか
    /// </summary>
    public bool HasBridge()
    {
        return bridgeCount > 0;
    }
    
    /// <summary>
    /// 指定位置にたいまつを設置
    /// </summary>
    bool PlaceTorch(int x, int y)
    {
        if (mazeGenerator == null)
        {
            Debug.LogError("MazeGenerator is null!");
            return false;
        }
        
        // 既にたいまつが設置されているか確認
        try
        {
            GameObject[] existingTorches = GameObject.FindGameObjectsWithTag("Torch");
            foreach (GameObject existingTorch in existingTorches)
            {
                Vector2Int torchPos = new Vector2Int(
                    Mathf.RoundToInt(existingTorch.transform.position.x),
                    Mathf.RoundToInt(existingTorch.transform.position.z)
                );
                
                if (torchPos.x == x && torchPos.y == y)
                {
                    Debug.Log("<color=yellow>既にたいまつが設置されています</color>");
                    return false;
                }
            }
        }
        catch (UnityException e)
        {
            Debug.LogWarning($"Torchタグが未登録です: {e.Message}. たいまつにタグを設定せずに続行します。");
        }
        
        // たいまつPrefabを生成
        GameObject newTorch;
        if (torchPrefab != null)
        {
            Vector3 position = new Vector3(x, 0.5f, y);
            newTorch = Instantiate(torchPrefab, position, Quaternion.identity);
        }
        else
        {
            // Prefabがない場合は動的に作成
            newTorch = ItemPrefabCreator.CreateTorchPrefab();
            newTorch.transform.position = new Vector3(x, 0.5f, y);
            Debug.LogWarning("Torch created dynamically (Prefab not assigned)");
        }
        
        // タグを安全に設定
        try
        {
            newTorch.tag = "Torch";
        }
        catch (UnityException)
        {
            Debug.LogWarning("Torchタグが未登録のため、タグを設定できませんでした。Edit > Project Settings > Tags and Layers から 'Torch' タグを追加してください。");
        }
        
        newTorch.name = $"Torch ({x}, {y})";
        
        Debug.Log($"<color=green>たいまつを ({x}, {y}) に設置しました</color>");
        return true;
    }
    
    /// <summary>
    /// アイテムを追加
    /// </summary>
    public void AddTorch(int amount)
    {
        torchCount += amount;
        UpdateUI();
        Debug.Log($"<color=cyan>たいまつを {amount} 個入手しました。合計: {torchCount}個</color>");
    }
    
    public void AddBridge(int amount)
    {
        bridgeCount += amount;
        UpdateUI();
        Debug.Log($"<color=cyan>橋を {amount} 個入手しました。合計: {bridgeCount}個</color>");
    }
    
    /// <summary>
    /// UIを更新
    /// </summary>
    void UpdateUI()
    {
        // PlayerStatusUIがあれば更新
        PlayerStatusUI statusUI = FindObjectOfType<PlayerStatusUI>();
        if (statusUI != null)
        {
            statusUI.UpdateItemDisplay(torchCount, bridgeCount);
        }
    }
    
    // Getter
    public int GetTorchCount() => torchCount;
    public int GetBridgeCount() => bridgeCount;
}
