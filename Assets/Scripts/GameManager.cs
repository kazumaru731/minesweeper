// 2026/01/05 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public MazeGenerator mazeGenerator;
    public int initialWidth = 10;
    public int initialHeight = 10;
    public int initialBombCount = 10;

    private int currentLevel = 1;

    void Start()
    {
        // Debug.Log("<color=green>===== GameManager.Start() 開始 =====</color>");

        // SceneTransitionEffectを自動生成（最優先）
        if (SceneTransitionEffect.Instance == null)
        {
            GameObject transitionObj = new GameObject("SceneTransitionEffect");
            transitionObj.AddComponent<SceneTransitionEffect>();
            // Debug.Log("<color=green>SceneTransitionEffectを自動生成しました</color>");
        }

        // DungeonProgressManagerを自動生成（最優先）
        if (DungeonProgressManager.Instance == null)
        {
            GameObject dungeonProgressObj = new GameObject("DungeonProgressManager");
            dungeonProgressObj.AddComponent<DungeonProgressManager>();
            Debug.Log("<color=green>DungeonProgressManagerを自動生成しました</color>");
        }

        // CoinPopupを自動生成
        if (CoinPopup.Instance == null)
        {
            GameObject coinPopupObj = new GameObject("CoinPopup");
            coinPopupObj.AddComponent<CoinPopup>();
            Debug.Log("<color=green>CoinPopupを自動生成しました</color>");
        }

        // PlayerInventoryを自動生成（既存インスタンスを確認）
        if (PlayerInventory.Instance == null)
        {
            GameObject inventoryObj = new GameObject("PlayerInventory");
            inventoryObj.AddComponent<PlayerInventory>();
            Debug.Log("<color=green>PlayerInventoryを新規作成しました</color>");
        }
        else
        {
            Debug.Log($"<color=cyan>PlayerInventory既存インスタンスを使用: {PlayerInventory.Instance.gameObject.name}</color>");
            // 既存インスタンスのアイテム数を確認
            Debug.Log($"<color=cyan>既存PlayerInventoryの状態確認中...</color>");
        }

        // InventoryUIManagerを自動生成
        if (InventoryUIManager.Instance == null)
        {
            GameObject invUIObj = new GameObject("InventoryUIManager");
            invUIObj.AddComponent<InventoryUIManager>();
            Debug.Log("<color=green>InventoryUIManagerを自動生成しました</color>");
        }

        // EventSystemを確認・生成（UIに必須）
        UnityEngine.EventSystems.EventSystem eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            Debug.Log("<color=green>EventSystemを自動生成しました</color>");
        }
        else
        {
            Debug.Log($"<color=green>EventSystem既存: {eventSystem.name}</color>");
        }

        // カメラの状態を確認して修正
        FixCameraIssues();

        // まずショップを表示（マップ生成は後）
        ShowInitialShop();
    }

    void ShowInitialShop()
    {
        Debug.Log("<color=cyan>===== ShowInitialShop() 開始 =====</color>");
        Debug.Log($"<color=cyan>Time.timeScale BEFORE shop: {Time.timeScale}</color>");
        Debug.Log($"<color=cyan>mazeGenerator: {mazeGenerator != null}</color>");

        // mazeGeneratorの確認
        if (mazeGenerator == null)
        {
            mazeGenerator = FindObjectOfType<MazeGenerator>();
            if (mazeGenerator == null)
            {
                Debug.LogError("<color=red>MazeGeneratorが見つかりません！</color>");
                return;
            }
            Debug.Log($"<color=green>MazeGeneratorを自動検出: {mazeGenerator.name}</color>");
        }

        // DungeonProgressManagerのcurrentFloorが0（地上）の場合のみショップを表示
        if (DungeonProgressManager.Instance != null)
        {
            int currentFloor = DungeonProgressManager.Instance.currentFloor;
            Debug.Log($"<color=cyan>DungeonProgressManager.currentFloor: {currentFloor}</color>");

            if (currentFloor == 0)
            {
                Debug.Log("<color=cyan>地上階（初回ショップ）を開きます</color>");
                DungeonProgressManager.Instance.OpenShopWithTransition();
            }
            else
            {
                Debug.Log("<color=cyan>地上階ではないため、通常のゲームを開始します</color>");
                StartNewLevel();
            }
        }
        else
        {
            Debug.LogError("<color=red>DungeonProgressManager.Instanceがnullです！</color>");
        }
    }
    
    void FixCameraIssues()
    {
        Debug.Log("<color=cyan>===== カメラとUIの確認と修正 =====</color>");
        
        // Canvasをチェック（タイトル画面のUIが残っている可能性）
        Canvas[] allCanvases = FindObjectsOfType<Canvas>(true);
        Debug.Log($"Canvas総数: {allCanvases.Length}");
        
        foreach (Canvas canvas in allCanvases)
        {
            // TitleCanvasやTitlePanelを無効化
            if (canvas.name.Contains("Title") || canvas.name.Contains("title"))
            {
                Debug.Log($"<color=red>タイトル関連のCanvasを無効化: {canvas.name}</color>");
                canvas.gameObject.SetActive(false);
            }
            else
            {
                Debug.Log($"  Canvas検出: {canvas.name}, アクティブ: {canvas.gameObject.activeInHierarchy}");
            }
        }
        
        Camera[] allCameras = FindObjectsOfType<Camera>();
        Debug.Log($"カメラ総数: {allCameras.Length}");
        
        Camera gameCameraWithFollow = null;
        Camera titleCamera = null;
        
        // 全カメラをチェック
        foreach (Camera cam in allCameras)
        {
            Debug.Log($"  カメラ検出: {cam.name}, 有効: {cam.enabled}, アクティブ: {cam.gameObject.activeInHierarchy}");
            
            CameraFollow followScript = cam.GetComponent<CameraFollow>();
            
            if (followScript != null)
            {
                // GameSceneのカメラ（CameraFollowあり）
                gameCameraWithFollow = cam;
                Debug.Log($"    <color=green>GameSceneカメラ: {cam.name}</color>");
            }
            else
            {
                // TitleSceneのカメラ（CameraFollowなし）
                titleCamera = cam;
                Debug.Log($"    <color=yellow>TitleSceneカメラ: {cam.name}</color>");
            }
        }
        
        // TitleSceneのカメラを無効化
        if (titleCamera != null)
        {
            Debug.Log($"<color=red>TitleSceneカメラを無効化: {titleCamera.name}</color>");
            titleCamera.enabled = false;
            titleCamera.gameObject.SetActive(false);
        }
        
        // GameSceneのカメラを有効化
        if (gameCameraWithFollow != null)
        {
            Debug.Log($"<color=green>GameSceneカメラを有効化: {gameCameraWithFollow.name}</color>");
            gameCameraWithFollow.enabled = true;
            gameCameraWithFollow.gameObject.SetActive(true);
            
            // depthを設定して確実にこのカメラを使う
            gameCameraWithFollow.depth = 0;
            
            // プレイヤーを探して設定
            CameraFollow followScript = gameCameraWithFollow.GetComponent<CameraFollow>();
            if (followScript.player == null)
            {
                Debug.Log("<color=yellow>プレイヤーを探しています...</color>");
                Invoke("AssignPlayerToCamera", 0.5f);
            }
        }
        else
        {
            Debug.LogWarning("<color=orange>GameSceneカメラ（CameraFollow付き）が見つかりません！</color>");
        }
        
        Debug.Log("<color=cyan>===================</color>");
    }
    
    void AssignPlayerToCamera()
    {
        Debug.Log("<color=yellow>===== AssignPlayerToCamera() 開始 =====</color>");
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Debug.Log($"<color=green>プレイヤー発見: {player.name} at {player.transform.position}</color>");

            CameraFollow[] cameraFollows = FindObjectsOfType<CameraFollow>();
            Debug.Log($"<color=cyan>CameraFollow数: {cameraFollows.Length}</color>");

            foreach (CameraFollow follow in cameraFollows)
            {
                Debug.Log($"<color=cyan>CameraFollow検出: {follow.name}, player設定済み: {follow.player != null}</color>");

                // 常に新しいプレイヤーを設定（古い参照が破棄されたオブジェクトの可能性があるため）
                follow.player = player.transform;
                Debug.Log($"<color=green>プレイヤーをカメラに設定: {player.name} → {follow.name}</color>");
            }
        }
        else
        {
            Debug.LogWarning("<color=orange>プレイヤーが見つかりません（Playerタグ）</color>");
        }
    }

    void StartNewLevel()
    {
        Debug.Log($"<color=yellow>===== StartNewLevel() 開始 (currentLevel: {currentLevel}) =====</color>");

        int newWidth = initialWidth + currentLevel * 2;
        int newHeight = initialHeight + currentLevel * 2;
        int newBombCount = initialBombCount + currentLevel * 2;

        mazeGenerator.width = newWidth;
        mazeGenerator.height = newHeight;

        // MazeGenerator.Start()と同じ順序で呼び出す
        Debug.Log("<color=cyan>1. GenerateMaze()</color>");
        mazeGenerator.GenerateMaze();

        Debug.Log("<color=cyan>2. PlacePlayerRandomly()</color>");
        mazeGenerator.PlacePlayerRandomly(); // プレイヤーを先に配置

        Debug.Log("<color=cyan>3. PlaceBombs()</color>");
        mazeGenerator.PlaceBombs(newBombCount); // その後ボムを配置（プレイヤー周辺を避ける）

        Debug.Log("<color=cyan>4. CreateBoundaryWalls()</color>");
        mazeGenerator.CreateBoundaryWalls();

        Debug.Log("<color=cyan>5. GenerateFloor()</color>");
        mazeGenerator.GenerateFloor();

        Debug.Log("<color=cyan>6. RenderMaze()</color>");
        mazeGenerator.RenderMaze();

        Debug.Log("<color=cyan>7. PlaceGoal()</color>");
        mazeGenerator.PlaceGoal();

        Debug.Log("<color=cyan>8. PlaceMonsters()</color>");
        mazeGenerator.PlaceMonsters();

        Debug.Log("<color=cyan>9. GenerateObstacles()</color>");
        // ObstacleGeneratorがある場合、障害物を生成
        ObstacleGenerator obstacleGen = FindObjectOfType<ObstacleGenerator>();
        if (obstacleGen != null)
        {
            // 重要: 新しいMazeGeneratorの参照を渡して初期化
            obstacleGen.Initialize(mazeGenerator);
            obstacleGen.GenerateObstacles();
        }
        else
        {
            Debug.LogWarning("<color=orange>ObstacleGeneratorが見つかりません</color>");
        }

        Debug.Log($"<color=green>レベル {currentLevel} 開始: 幅 {newWidth}, 高さ {newHeight}, 爆弾数 {newBombCount}</color>");

        // プレイヤー生成後、カメラとUIを再設定
        Invoke("SetupAfterPlayerSpawn", 0.2f);
    }

    void SetupAfterPlayerSpawn()
    {
        Debug.Log("<color=yellow>===== SetupAfterPlayerSpawn() 開始 =====</color>");

        // カメラの再設定
        FixCameraIssues();

        // プレイヤーをカメラに割り当て
        AssignPlayerToCamera();

        Debug.Log("<color=green>===== プレイヤー生成後のセットアップ完了 =====</color>");
    }

    public void OnLevelComplete()
    {
        currentLevel++;
        
        // 既存のオブジェクトをクリーンアップ（CleanupMazeを使用して完全にリセット）
        CleanupMaze();
        
        StartNewLevel();
    }
    
    public int GetCurrentLevel()
    {
        return currentLevel;
    }

    // ショップ終了後に呼ばれる、シーン全体をリロードせずにマップだけ再生成
    public void RegenerateMaze()
    {
        Debug.Log("<color=yellow>===== RegenerateMaze() 開始 =====</color>");

        // 既存のマップオブジェクトをクリーンアップ
        CleanupMaze();

        // マップを再生成
        StartNewLevel();

        Debug.Log("<color=green>===== RegenerateMaze() 完了 =====</color>");
    }

    void CleanupMaze()
    {
        Debug.Log("<color=cyan>既存マップをクリーンアップします</color>");

        // カメラの参照を先にクリア
        CameraFollow[] cameraFollows = FindObjectsOfType<CameraFollow>();
        foreach (CameraFollow follow in cameraFollows)
        {
            follow.player = null;
            Debug.Log("<color=yellow>カメラのプレイヤー参照をクリアしました</color>");
        }

        // NumberVisibilityControllerの状態をリセット
        NumberVisibilityController numberVisibility = FindObjectOfType<NumberVisibilityController>();
        if (numberVisibility != null)
        {
            // リフレクションを使用してisInitializedフラグをリセット
            var field = typeof(NumberVisibilityController).GetField("isInitialized", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(numberVisibility, false);
                Debug.Log("<color=yellow>NumberVisibilityControllerをリセットしました</color>");
            }
        }

        // MinimapSystemの状態をリセット
        if (MinimapSystem.Instance != null)
        {
            MinimapSystem.Instance.ClearMinimap();
        }

        // FogOfWarの状態をリセット
        FogOfWar fogOfWar = FindObjectOfType<FogOfWar>();
        if (fogOfWar != null)
        {
            // リフレクションを使用してisInitializedフラグをリセット
            var field = typeof(FogOfWar).GetField("isInitialized", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(fogOfWar, false);
                Debug.Log("<color=yellow>FogOfWarをリセットしました</color>");
            }
        }

        // プレイヤーを削除（新しいものを生成するため）
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Debug.Log("<color=yellow>既存プレイヤーを削除</color>");
            // DestroyImmediateを使用して即座に削除（次のフレームを待たない）
            DestroyImmediate(player);
        }

        // FogPlaneを削除
        GameObject fogPlane = GameObject.Find("FogPlane");
        if (fogPlane != null)
        {
            Debug.Log("<color=yellow>既存FogPlaneを削除</color>");
            DestroyImmediate(fogPlane);
        }

        // ブロック、壁、床などを削除（名前ベースのみ）
        // DestroyImmediateを使用して即座に削除
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        int destroyedCount = 0;
        foreach (GameObject obj in allObjects)
        {
            if (obj == null) continue;

            // DontDestroyOnLoadオブジェクトは削除しない
            if (obj.scene.name == "DontDestroyOnLoad") continue;

            // マネージャーオブジェクトは削除しない
            if (obj.name == "ObstacleGenerator") continue;

            // 名前ベースでチェック
            if (obj.name.Contains("block") ||
                obj.name.Contains("Text_") ||
                obj.name.Contains("BoundaryWall") ||
                obj.name == "Floor" ||
                obj.name.Contains("Monster") ||
                obj.name.Contains("Goal") ||
                obj.name.Contains("Enemy") ||
                obj.name.Contains("Obstacle") ||
                obj.name.Contains("Pit") ||
                obj.name.Contains("UnbreakableWall"))
            {
                DestroyImmediate(obj);
                destroyedCount++;
            }
        }

        Debug.Log($"<color=green>クリーンアップ完了: {destroyedCount}個のオブジェクトを削除</color>");
    }
}
