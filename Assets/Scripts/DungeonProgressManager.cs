// 2026/01/16 AI-Tag
// Updated for shop and coin system

using UnityEngine;

public class DungeonProgressManager : MonoBehaviour
{
    public static DungeonProgressManager Instance { get; private set; }

    [Header("Dungeon Settings")]
    public int currentFloor = 0;
    public int shopInterval = 5;

    [Header("Game Statistics")]
    public int totalBlocksDestroyed = 0;
    public int totalCoinsCollected = 0;
    public int totalMonstersDefeated = 0;
    public int currentCoins = 30; // 初期30コイン

    private void Awake()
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
        Debug.Log("<color=green>DungeonProgressManager初期化</color>");
    }

    public void ProgressToNextFloor()
    {
        // ステージ限定効果をリセット（Shadowなど）
        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.OnStageComplete();
        }
        
        currentFloor--;
        Debug.Log($"<color=cyan>次の階層へ: {GetFloorDisplayName()}</color>");

        if (IsShopFloor())
        {
            LoadShopScene();
        }
        else
        {
            LoadDungeonScene();
        }
    }
    
    // 統一ショップ開始メソッド（初期ショップと途中ショップの両方で使用）
    public void OpenShopWithTransition()
    {
        Debug.Log("<color=magenta>===== OpenShopWithTransition() 開始 =====</color>");
        Debug.Log($"<color=magenta>DungeonProgressManager.gameObject.name: {gameObject.name}</color>");
        Debug.Log($"<color=magenta>DungeonProgressManager.enabled: {enabled}</color>");
        Debug.Log($"<color=magenta>SceneTransitionEffect.Instance: {SceneTransitionEffect.Instance != null}</color>");
        StartCoroutine(OpenShopSequence());
        Debug.Log("<color=magenta>StartCoroutine(OpenShopSequence) called</color>");
    }

    System.Collections.IEnumerator OpenShopSequence()
    {
        Debug.Log("<color=cyan>>>> OpenShopSequence コルーチン開始！</color>");

        // フェードアウト
        if (SceneTransitionEffect.Instance != null)
        {
            Debug.Log("<color=cyan>SceneTransitionEffect.FadeOut 呼び出し</color>");
            SceneTransitionEffect.Instance.FadeOut(0.5f);
        }
        else
        {
            Debug.LogWarning("<color=yellow>SceneTransitionEffect.Instance is null!</color>");
        }

        yield return new WaitForSeconds(0.5f);

        Debug.Log("<color=yellow>フェード完了、ショップを開きます</color>");

        ShopUIManager shopUI = FindObjectOfType<ShopUIManager>();
        if (shopUI == null)
        {
            Debug.Log("<color=cyan>ShopUIManagerが見つからないため、新規作成します</color>");
            GameObject shopObj = new GameObject("ShopUIManager");
            shopUI = shopObj.AddComponent<ShopUIManager>();
            Debug.Log($"<color=green>ShopUIManager作成完了: {shopUI != null}</color>");
        }
        else
        {
            Debug.Log($"<color=cyan>既存のShopUIManagerを使用: {shopUI.name}</color>");
        }

        Debug.Log($"<color=yellow>shopUI.OpenShop({currentCoins}) を呼び出します</color>");
        shopUI.OpenShop(currentCoins);
        Debug.Log("<color=yellow>shopUI.OpenShop() 完了</color>");

        // ショップを開いた後、フェードイン（画面を明るく）
        if (SceneTransitionEffect.Instance != null)
        {
            Debug.Log("<color=cyan>SceneTransitionEffect.FadeIn 呼び出し</color>");
            SceneTransitionEffect.Instance.FadeIn(0.5f);
        }

        Debug.Log("<color=cyan>>>> OpenShopSequence コルーチン終了！</color>");
    }
    
    // ショップ終了後のシーンリロード（初期・途中共通）
    public void CloseShopAndReloadScene()
    {
        Debug.Log("<color=green>===== CloseShopAndReloadScene() 開始 =====</color>");
        StartCoroutine(ReloadSceneSequence());
    }
    
    System.Collections.IEnumerator ReloadSceneSequence()
    {
        Debug.Log("<color=cyan>===== ReloadSceneSequence 開始 =====</color>");

        // インベントリの状態を確認（デバッグ用）
        if (PlayerInventory.Instance != null)
        {
            Debug.Log($"<color=cyan>ショップ終了時のPlayerInventory状態:</color>");
            Debug.Log($"<color=cyan>  consumableItems count: {PlayerInventory.Instance.consumableItems.Count}</color>");
            Debug.Log($"<color=cyan>  stackableItems count: {PlayerInventory.Instance.stackableItems.Count}</color>");
        }

        // フェードアウト
        if (SceneTransitionEffect.Instance != null)
        {
            SceneTransitionEffect.Instance.FadeOut(0.5f);
        }

        yield return new WaitForSeconds(0.5f);

        Debug.Log("<color=yellow>フェード完了、マップ再生成開始</color>");

        // シーン全体をリロードせず、GameManagerを使ってマップだけ再生成
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            Debug.Log("<color=green>GameManager経由でマップを再生成します</color>");
            gameManager.RegenerateMaze();
        }
        else
        {
            Debug.LogError("<color=red>GameManagerが見つかりません！</color>");
        }

        // フェードイン
        if (SceneTransitionEffect.Instance != null)
        {
            SceneTransitionEffect.Instance.FadeIn(0.5f);
        }

        // マップ再生成後のインベントリ状態を確認
        yield return new WaitForSeconds(0.1f);
        if (PlayerInventory.Instance != null)
        {
            Debug.Log($"<color=magenta>マップ再生成後のPlayerInventory状態:</color>");
            Debug.Log($"<color=magenta>  consumableItems count: {PlayerInventory.Instance.consumableItems.Count}</color>");
            Debug.Log($"<color=magenta>  stackableItems count: {PlayerInventory.Instance.stackableItems.Count}</color>");
        }
    }

    public bool IsShopFloor()
    {
        if (currentFloor >= 0) return false;
        return (Mathf.Abs(currentFloor) % shopInterval == 0);
    }

    public bool IsNextFloorShop()
    {
        int nextFloor = currentFloor - 1;
        if (nextFloor >= 0) return false;
        return (Mathf.Abs(nextFloor) % shopInterval == 0);
    }

    public string GetFloorDisplayName()
    {
        if (currentFloor == 0)
        {
            return "地上";
        }
        else if (IsShopFloor())
        {
            return $"地下{Mathf.Abs(currentFloor)}階 (Shop)";
        }
        else
        {
            return $"地下{Mathf.Abs(currentFloor)}階";
        }
    }

    public string GetNextFloorDisplayName()
    {
        int nextFloor = currentFloor - 1;
        if (nextFloor == 0)
        {
            return "地上";
        }
        else if (Mathf.Abs(nextFloor) % shopInterval == 0)
        {
            return $"地下{Mathf.Abs(nextFloor)}階 (Shop)";
        }
        else
        {
            return $"地下{Mathf.Abs(nextFloor)}階";
        }
    }

    void LoadDungeonScene()
    {
        Debug.Log("<color=cyan>次のダンジョン階層へ進む（マップ再生成）</color>");
        
        // シーン全体をリロードするのではなく、GameManagerのOnLevelCompleteを呼び出す
        // これにより、CleanupMaze()が確実に実行され、カメラやプレイヤーの参照が正しくリセットされる
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            Debug.Log("<color=green>GameManager.OnLevelComplete()を呼び出します</color>");
            gameManager.OnLevelComplete();
        }
        else
        {
            Debug.LogError("<color=red>GameManagerが見つかりません！シーンリロードにフォールバック</color>");
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }

    void LoadShopScene()
    {
        Debug.Log("ショップを表示");
        
        // 統一ショップシステムを使用
        OpenShopWithTransition();
    }

    public void RecordBlockDestroyed()
    {
        totalBlocksDestroyed++;
    }

    public void RecordCoinCollected(int amount = 1)
    {
        totalCoinsCollected += amount;
    }

    public void RecordMonsterDefeated()
    {
        totalMonstersDefeated++;
    }
    
    public void AddCoins(int amount, Vector3 position)
    {
        currentCoins += amount;
        totalCoinsCollected += amount;
        
        if (CoinPopup.Instance != null)
        {
            CoinPopup.Instance.ShowCoinGain(position, amount);
        }
        
        Debug.Log($"<color=yellow>コイン獲得: +{amount} (総所持: {currentCoins})</color>");
    }
    
    public void SetCoins(int amount)
    {
        currentCoins = amount;
    }
    
    public int GetCoins()
    {
        return currentCoins;
    }

    public void GameOver()
    {
        Debug.Log("<color=red>ゲームオーバー！リザルト画面へ</color>");

        ResultManager resultManager = FindObjectOfType<ResultManager>();
        if (resultManager != null)
        {
            resultManager.ShowResult(
                currentFloor,
                totalBlocksDestroyed,
                totalCoinsCollected,
                totalMonstersDefeated
            );
        }
        else
        {
            Debug.LogError("ResultManagerが見つかりません");
        }
    }

    public void ResetGame()
    {
        currentFloor = 0;
        totalBlocksDestroyed = 0;
        totalCoinsCollected = 0;
        totalMonstersDefeated = 0;
        currentCoins = 0;

        Debug.Log("ゲームをリセットしました");
    }
}
