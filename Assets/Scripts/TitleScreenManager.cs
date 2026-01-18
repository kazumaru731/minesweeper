// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class TitleScreenManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject titlePanel;
    public GameObject settingsPanel;
    
    private void Start()
    {
        Debug.Log("<color=green>===== TitleScreenManager.Start() 開始 =====</color>");
        
        // GameSceneからの残骨Canvasのみ削除（TitleCanvasは残す）
        Canvas[] existingCanvases = FindObjectsOfType<Canvas>();
        Debug.Log($"<color=cyan>既存Canvas数: {existingCanvases.Length}</color>");
        
        foreach (Canvas canvas in existingCanvases)
        {
            // GameScene由来のCanvasのみ削除（"Canvas"という名前のもの）
            if (canvas.name == "Canvas" && !canvas.name.Contains("Title"))
            {
                Debug.Log($"<color=red>GameSceneのCanvasを削除: {canvas.name}</color>");
                Destroy(canvas.gameObject);
            }
            else
            {
                Debug.Log($"<color=green>Canvasを保持: {canvas.name}</color>");
            }
        }
        
        // GameSceneからのカメラのみ削除（CameraFollow付きのもの）
        Camera[] existingCameras = FindObjectsOfType<Camera>();
        Debug.Log($"<color=cyan>既存Camera数: {existingCameras.Length}</color>");
        
        foreach (Camera cam in existingCameras)
        {
            CameraFollow followScript = cam.GetComponent<CameraFollow>();
            if (followScript != null)
            {
                // GameSceneのカメラ（CameraFollow付き）を削除
                Debug.Log($"<color=red>GameSceneカメラを削除: {cam.name}</color>");
                Destroy(cam.gameObject);
            }
            else
            {
                Debug.Log($"<color=green>カメラを保持: {cam.name}</color>");
            }
        }
        
        Debug.Log("<color=green>TitleScreenManager: クリーンアップ完了</color>");
        
        // タイトル用のカメラがない場合のみ作成
        Camera existingCamera = FindObjectOfType<Camera>();
        if (existingCamera == null)
        {
            Debug.Log("<color=cyan>タイトル用カメラを作成中...</color>");
            GameObject cameraObj = new GameObject("Main Camera");
            Camera newCamera = cameraObj.AddComponent<Camera>();
            newCamera.transform.position = new Vector3(0, 1, -10);
            newCamera.clearFlags = CameraClearFlags.SolidColor;
            newCamera.backgroundColor = new Color(0.05f, 0.05f, 0.1f, 1f);
            cameraObj.tag = "MainCamera";
            
            // 音声リスナーも追加
            cameraObj.AddComponent<AudioListener>();
            
            Debug.Log("<color=green>タイトル用カメラ作成完了</color>");
        }
        else
        {
            Debug.Log($"<color=green>既存カメラを使用: {existingCamera.name}</color>");
        }
        
        // EventSystemの確認（Input System Moduleを使用）
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            Debug.LogWarning("EventSystemが見つかりません。自動作成します");
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystem = eventSystemObj.AddComponent<EventSystem>();
            
            // 古いStandaloneInputModuleを削除して、InputSystemUIInputModuleを追加
            StandaloneInputModule oldModule = eventSystemObj.GetComponent<StandaloneInputModule>();
            if (oldModule != null)
            {
                Destroy(oldModule);
            }
            
            // Input System用のモジュールを追加
            eventSystemObj.AddComponent<InputSystemUIInputModule>();
            
            Debug.Log("EventSystem (Input System対応) を作成しました");
        }
        else
        {
            // 既存のEventSystemがある場合もInput System対応に変更
            StandaloneInputModule oldModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (oldModule != null)
            {
                Debug.Log("StandaloneInputModuleをInputSystemUIInputModuleに置き換えます");
                Destroy(oldModule);
                eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            }
            
            // InputSystemUIInputModuleがない場合は追加
            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            {
                eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
                Debug.Log("InputSystemUIInputModuleを追加しました");
            }
        }
        
        // タイトルパネルがない場合は自動生成
        if (titlePanel == null)
        {
            CreateTitleScreen();
        }
        
        // 設定パネルを非表示
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        Debug.Log("<color=green>TitleScreenManager: 初期化完了</color>");
    }
    
    void CreateTitleScreen()
    {
        Debug.Log("TitleScreenManager: タイトル画面を生成中...");
        
        // Canvas を作成または検索
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("TitleCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            Debug.Log("Canvas作成完了");
        }
        
        // タイトルパネル
        titlePanel = new GameObject("TitlePanel");
        titlePanel.transform.SetParent(canvas.transform, false);
        
        RectTransform panelRect = titlePanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        // 背景グラデーション
        Image bgImage = titlePanel.AddComponent<Image>();
        bgImage.color = new Color(0.05f, 0.05f, 0.1f, 1f); // ダークブルー
        
        // タイトルロゴ
        CreateTitleLogo(titlePanel);
        
        // ボタンコンテナ
        GameObject buttonContainer = new GameObject("ButtonContainer");
        buttonContainer.transform.SetParent(titlePanel.transform, false);
        
        RectTransform containerRect = buttonContainer.AddComponent<RectTransform>();
        containerRect.anchoredPosition = new Vector2(0, -100);
        containerRect.sizeDelta = new Vector2(400, 400);
        
        // ゲーム開始ボタン
        CreateStylishButton(buttonContainer, "Start Game", new Vector2(0, 50), OnStartGame, new Color(0.2f, 0.6f, 0.9f));
        
        // 設定ボタン
        CreateStylishButton(buttonContainer, "Settings", new Vector2(0, -50), OnOpenSettings, new Color(0.5f, 0.5f, 0.5f));
        
        // 終了ボタン
        CreateStylishButton(buttonContainer, "Quit", new Vector2(0, -150), OnQuitGame, new Color(0.6f, 0.2f, 0.2f));
        
        // バージョン表示
        CreateVersionText(titlePanel);
        
        Debug.Log("TitleScreenManager: タイトル画面生成完了");
    }
    
    void CreateTitleLogo(GameObject parent)
    {
        GameObject logoObj = new GameObject("TitleLogo");
        logoObj.transform.SetParent(parent.transform, false);
        
        RectTransform logoRect = logoObj.AddComponent<RectTransform>();
        logoRect.anchoredPosition = new Vector2(0, 250);
        logoRect.sizeDelta = new Vector2(800, 200);
        
        Text logoText = logoObj.AddComponent<Text>();
        logoText.text = "DUNGEON MINESWEEPER";
        logoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        logoText.fontSize = 70;
        logoText.fontStyle = FontStyle.Bold;
        logoText.color = new Color(0.9f, 0.9f, 1f);
        logoText.alignment = TextAnchor.MiddleCenter;
        
        // アウトライン効果
        Outline outline = logoObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.2f, 0.4f, 0.8f);
        outline.effectDistance = new Vector2(3, -3);
        
        // 影
        Shadow shadow = logoObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.8f);
        shadow.effectDistance = new Vector2(5, -5);
    }
    
    GameObject CreateStylishButton(GameObject parent, string buttonText, Vector2 position, UnityEngine.Events.UnityAction onClick, Color buttonColor)
    {
        Debug.Log($"<color=cyan>CreateStylishButton: '{buttonText}' を作成中...</color>");
        
        GameObject buttonObj = new GameObject($"Button_{buttonText.Replace(" ", "")}");
        buttonObj.transform.SetParent(parent.transform, false);
        
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = new Vector2(350, 70);
        
        // ボタン背景
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = buttonColor;
        
        // ボタンコンポーネント
        Button button = buttonObj.AddComponent<Button>();
        
        // イベントリスナーを追加（重要！）
        Debug.Log($"<color=yellow>'{buttonText}' ボタンに onClick イベントを追加中...</color>");
        button.onClick.AddListener(() => 
        {
            Debug.Log($"<color=magenta>========================================</color>");
            Debug.Log($"<color=magenta>ボタンクリック検出: '{buttonText}'</color>");
            Debug.Log($"<color=magenta>========================================</color>");
            
            if (onClick != null)
            {
                Debug.Log($"<color=green>onClick イベントを実行中...</color>");
                onClick.Invoke();
            }
            else
            {
                Debug.LogError($"<color=red>onClick が null です！</color>");
            }
        });
        
        Debug.Log($"<color=green>'{buttonText}' ボタンの onClick イベント追加完了</color>");
        
        // ホバーエフェクト用のColorBlock
        ColorBlock colors = button.colors;
        colors.normalColor = buttonColor;
        colors.highlightedColor = buttonColor * 1.2f;
        colors.pressedColor = buttonColor * 0.8f;
        colors.selectedColor = buttonColor * 1.1f;
        button.colors = colors;
        
        // ボタンテキスト
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        Text text = textObj.AddComponent<Text>();
        text.text = buttonText;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 32;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        // 影
        Shadow textShadow = textObj.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0, 0, 0, 0.5f);
        textShadow.effectDistance = new Vector2(2, -2);
        
        Debug.Log($"<color=green>ボタン作成完了: '{buttonText}'</color>");
        
        return buttonObj;
    }
    
    void CreateVersionText(GameObject parent)
    {
        GameObject versionObj = new GameObject("VersionText");
        versionObj.transform.SetParent(parent.transform, false);
        
        RectTransform versionRect = versionObj.AddComponent<RectTransform>();
        versionRect.anchorMin = new Vector2(1, 0);
        versionRect.anchorMax = new Vector2(1, 0);
        versionRect.pivot = new Vector2(1, 0);
        versionRect.anchoredPosition = new Vector2(-20, 20);
        versionRect.sizeDelta = new Vector2(200, 30);
        
        Text versionText = versionObj.AddComponent<Text>();
        versionText.text = "v0.1.0 Alpha";
        versionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        versionText.fontSize = 18;
        versionText.color = new Color(0.5f, 0.5f, 0.5f);
        versionText.alignment = TextAnchor.LowerRight;
    }
    
    // ボタンイベント
    public void OnStartGame()
    {
        Debug.Log("<color=green>===== OnStartGame開始 =====</color>");
        
        // タイトル画面のUIを完全に削除（重要！）
        if (titlePanel != null)
        {
            Debug.Log("<color=red>TitlePanelを削除</color>");
            Destroy(titlePanel);
            titlePanel = null;
        }
        
        if (settingsPanel != null)
        {
            Debug.Log("<color=red>SettingsPanelを削除</color>");
            Destroy(settingsPanel);
            settingsPanel = null;
        }
        
        // タイトルCanvasを削除
        Canvas[] allCanvases = FindObjectsOfType<Canvas>();
        foreach (Canvas canvas in allCanvases)
        {
            if (canvas.name.Contains("Title") || canvas.name == "TitleCanvas")
            {
                Debug.Log($"<color=red>TitleCanvasを削除: {canvas.name}</color>");
                Destroy(canvas.gameObject);
            }
        }
        
        // すべてのシングルトンマネージャーをクリーンアップ
        if (DungeonProgressManager.Instance != null)
        {
            Debug.Log("<color=yellow>DungeonProgressManagerを破棄</color>");
            Destroy(DungeonProgressManager.Instance.gameObject);
        }
        
        if (TurnManager.Instance != null)
        {
            Debug.Log("<color=yellow>TurnManagerを破棄</color>");
            Destroy(TurnManager.Instance.gameObject);
        }
        
        if (MinimapSystem.Instance != null)
        {
            Debug.Log("<color=yellow>MinimapSystemを破棄</color>");
            Destroy(MinimapSystem.Instance.gameObject);
        }
        
        // Build Settings内の全シーンをリスト
        Debug.Log("<color=cyan>===== Build Settings内のシーン一覧 =====</color>");
        int sceneCount = SceneManager.sceneCountInBuildSettings;
        Debug.Log($"総シーン数: {sceneCount}");
        
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            Debug.Log($"  [{i}] {sceneName} (Path: {scenePath})");
        }
        
        // GameSceneを探す
        string targetScene = "GameScene";
        Debug.Log($"<color=magenta>ターゲットシーン: '{targetScene}'</color>");
        
        bool sceneExists = false;
        int targetIndex = -1;
        
        for (int i = 0; i < sceneCount; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            
            Debug.Log($"<color=white>比較中: '{sceneName}' == '{targetScene}' ? {sceneName == targetScene}</color>");
            
            if (sceneName == targetScene)
            {
                sceneExists = true;
                targetIndex = i;
                Debug.Log($"<color=green>✓ シーン '{targetScene}' が見つかりました（インデックス {i}）</color>");
                break;
            }
        }
        
        if (!sceneExists)
        {
            Debug.LogError($"<color=red>✗ シーン '{targetScene}' がBuild Settingsに登録されていません！</color>");
            Debug.LogError("<color=red>File → Build Settings でシーンを登録してください</color>");
            
            // 代替: インデックス1を試す
            if (sceneCount > 1)
            {
                Debug.LogWarning($"<color=orange>代替として インデックス 1 のシーンをロードします</color>");
                string fallbackPath = SceneUtility.GetScenePathByBuildIndex(1);
                string fallbackName = System.IO.Path.GetFileNameWithoutExtension(fallbackPath);
                Debug.Log($"<color=orange>フォールバックシーン: {fallbackName}</color>");
                SceneManager.LoadScene(1);
            }
            return;
        }
        
        Debug.Log($"<color=cyan>===== シーンロード開始 =====</color>");
        Debug.Log($"シーン名: {targetScene}");
        Debug.Log($"インデックス: {targetIndex}");
        
        try
        {
            SceneManager.LoadScene(targetScene);
            Debug.Log($"<color=green>SceneManager.LoadScene('{targetScene}') 実行完了</color>");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"<color=red>シーンロードエラー: {e.Message}</color>");
            Debug.LogError($"<color=red>スタックトレース: {e.StackTrace}</color>");
        }
    }
    
    public void OnOpenSettings()
    {
        Debug.Log("<color=cyan>OnOpenSettings呼び出し！</color>");
        
        if (settingsPanel == null)
        {
            CreateSettingsPanel();
        }
        
        if (titlePanel != null)
        {
            titlePanel.SetActive(false);
        }
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    public void OnCloseSettings()
    {
        Debug.Log("<color=cyan>OnCloseSettings呼び出し！</color>");
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        if (titlePanel != null)
        {
            titlePanel.SetActive(true);
        }
    }
    
    public void OnQuitGame()
    {
        Debug.Log("<color=red>OnQuitGame呼び出し！</color>");
        
#if UNITY_EDITOR
        Debug.Log("エディタモードのため、Playモードを停止します");
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Debug.Log("アプリケーションを終了します");
        Application.Quit();
#endif
    }
    
    void CreateSettingsPanel()
    {
        Debug.Log("設定パネルを作成中...");
        
        Canvas canvas = FindObjectOfType<Canvas>();
        
        settingsPanel = new GameObject("SettingsPanel");
        settingsPanel.transform.SetParent(canvas.transform, false);
        
        RectTransform panelRect = settingsPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        // 背景
        Image bgImage = settingsPanel.AddComponent<Image>();
        bgImage.color = new Color(0.05f, 0.05f, 0.1f, 1f);
        
        // タイトル
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(settingsPanel.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 300);
        titleRect.sizeDelta = new Vector2(600, 80);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "SETTINGS";
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 50;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAnchor.MiddleCenter;
        
        // 設定項目（今後追加予定）
        GameObject infoObj = new GameObject("InfoText");
        infoObj.transform.SetParent(settingsPanel.transform, false);
        
        RectTransform infoRect = infoObj.AddComponent<RectTransform>();
        infoRect.anchoredPosition = new Vector2(0, 50);
        infoRect.sizeDelta = new Vector2(800, 300);
        
        Text infoText = infoObj.AddComponent<Text>();
        infoText.text = "設定項目は今後追加予定\n\n" +
                        "・音量調整\n" +
                        "・画面設定\n" +
                        "・キー設定\n" +
                        "・難易度設定";
        infoText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        infoText.fontSize = 28;
        infoText.color = new Color(0.7f, 0.7f, 0.7f);
        infoText.alignment = TextAnchor.MiddleCenter;
        
        // 戻るボタン
        CreateStylishButton(settingsPanel, "Back", new Vector2(0, -300), OnCloseSettings, new Color(0.5f, 0.5f, 0.5f));
        
        Debug.Log("設定パネル作成完了");
    }
    
    // デバッグ用：マウスクリックを検出（Input System対応）
    void Update()
    {
        // Input System対応のマウスクリック検出
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Debug.Log($"<color=magenta>マウスクリック検出: {mousePos}</color>");
            
            // EventSystemが機能しているか確認
            EventSystem eventSystem = FindObjectOfType<EventSystem>();
            if (eventSystem == null)
            {
                Debug.LogError("EventSystemが見つかりません！");
            }
            else
            {
                Debug.Log($"EventSystem: {eventSystem.name}, 有効: {eventSystem.enabled}");
            }
        }
    }
}
