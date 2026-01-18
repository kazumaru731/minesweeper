// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class NumberVisibilityController : MonoBehaviour
{
    private MazeGenerator mazeGenerator;
    private GameObject player;
    private GameObject[,] textInstances;
    
    [Header("Visibility Settings")]
    public float visionRange = 2.5f;
    
    private bool isInitialized = false;
    private float initializationAttempts = 0;
    private float maxInitializationTime = 5f;
    
    void Start()
    {
        Debug.Log("NumberVisibilityController: Start() - 初期化を保留");
    }

    void Update()
    {
        if (!isInitialized)
        {
            // 0.1秒ごとにプレイヤーとMazeGeneratorを探す
            if (Time.frameCount % 6 == 0)
            {
                player = GameObject.FindGameObjectWithTag("Player");
                mazeGenerator = FindObjectOfType<MazeGenerator>();

                if (player != null && mazeGenerator != null)
                {
                    Debug.Log("<color=green>NumberVisibilityController: プレイヤーとMazeGeneratorを発見！</color>");
                    Initialize();
                    
                    // Initialize()内でisInitializedがfalseに戻された場合は再試行
                    if (textInstances != null)
                    {
                        isInitialized = true;
                        initializationAttempts = 0;
                    }
                    return;
                }
            }

            initializationAttempts += Time.deltaTime;

            if (initializationAttempts > maxInitializationTime)
            {
                Debug.LogWarning("<color=yellow>NumberVisibilityController: 初期化タイムアウト - 再試行中（ショップ表示中の可能性）</color>");
                initializationAttempts = 0; // リセットして再試行
            }
            return;
        }
        
        UpdateNumberVisibility();
    }
    
    void Initialize()
    {
        // タイトル画面などゲームシーン以外では初期化しない
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (currentScene.Contains("Title") || currentScene.Contains("title"))
        {
            Debug.Log("<color=yellow>NumberVisibilityController: タイトル画面のため初期化をスキップ</color>");
            isInitialized = true; // 再試行を防ぐ
            enabled = false; // このコンポーネントを無効化
            return;
        }

        var field = typeof(MazeGenerator).GetField("textInstances", 
            System.Reflection.BindingFlags.NonPublic | 
            System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            textInstances = (GameObject[,])field.GetValue(mazeGenerator);
            
            // textInstancesがnullの場合は初期化失敗
            if (textInstances == null)
            {
                Debug.LogWarning("<color=yellow>NumberVisibilityController: textInstancesがnullです。MazeGeneratorがまだ初期化されていません</color>");
                isInitialized = false; // 再試行を許可
                return;
            }
            
            Debug.Log($"<color=green>NumberVisibilityController初期化完了: {textInstances.GetLength(0)}x{textInstances.GetLength(1)}のテキストを管理</color>");
        }
        else
        {
            Debug.LogError("NumberVisibilityController: textInstancesフィールドが見つかりません");
        }
    }
    
    void UpdateNumberVisibility()
    {
        if (player == null || textInstances == null || mazeGenerator == null) return;
        
        Vector2 playerPos = new Vector2(player.transform.position.x, player.transform.position.z);
        
        for (int x = 0; x < textInstances.GetLength(0); x++)
        {
            for (int y = 0; y < textInstances.GetLength(1); y++)
            {
                GameObject textObj = textInstances[x, y];
                if (textObj == null) continue;
                
                // ブロックが存在する場合は数字を表示しない（最重要）
                GameObject block = mazeGenerator.GetBlockInstance(x, y);
                if (block != null)
                {
                    if (textObj.activeSelf)
                    {
                        textObj.SetActive(false);
                    }
                    continue;
                }
                
                // ブロックがない場合のみ視界判定
                Vector2 textPos = new Vector2(x, y);
                float distance = Vector2.Distance(playerPos, textPos);
                
                if (distance <= visionRange)
                {
                    // 視界内かつブロックなし → 表示
                    if (!textObj.activeSelf)
                    {
                        textObj.SetActive(true);
                    }
                }
                else
                {
                    // 視界外 → 非表示
                    if (textObj.activeSelf)
                    {
                        textObj.SetActive(false);
                    }
                }
            }
        }
    }
    
    public void SetVisionRange(float range)
    {
        visionRange = range;
    }
}
