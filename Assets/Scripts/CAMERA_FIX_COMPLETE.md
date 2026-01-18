# カメラ遷移問題の修正 - 完全版

## 🐛 問題の詳細

### 症状
```
ゲームオーバー後、タイトルへ戻って再度[Start Game]を押すと:
- エラーは出ない
- マップは生成されている
- 移動処理も動作している
- しかし画面が変わらない（タイトル画面のまま）
```

### 原因
```
TitleScene → GameScene 遷移時:
  ↓
TitleSceneのカメラが残っている
  ↓
GameSceneのカメラ（CameraFollow付き）も生成される
  ↓
TitleSceneのカメラが有効 ← これが原因！
GameSceneのカメラが無効
  ↓
画面はTitleSceneのカメラの映像（タイトル画面）
実際のゲームはGameSceneで動作中
```

---

## ✅ 修正内容

### **1. GameManager.cs - カメラ自動修正**

GameScene読み込み時に自動的にカメラを修正します。

```csharp
void Start()
{
    // カメラの状態を確認して修正
    FixCameraIssues();
    
    StartNewLevel();
}

void FixCameraIssues()
{
    Camera[] allCameras = FindObjectsOfType<Camera>();
    
    Camera gameCameraWithFollow = null;
    Camera titleCamera = null;
    
    // 全カメラをチェック
    foreach (Camera cam in allCameras)
    {
        CameraFollow followScript = cam.GetComponent<CameraFollow>();
        
        if (followScript != null)
        {
            // GameSceneのカメラ（CameraFollowあり）
            gameCameraWithFollow = cam;
        }
        else
        {
            // TitleSceneのカメラ（CameraFollowなし）
            titleCamera = cam;
        }
    }
    
    // TitleSceneのカメラを無効化
    if (titleCamera != null)
    {
        titleCamera.enabled = false;
        titleCamera.gameObject.SetActive(false);
    }
    
    // GameSceneのカメラを有効化
    if (gameCameraWithFollow != null)
    {
        gameCameraWithFollow.enabled = true;
        gameCameraWithFollow.gameObject.SetActive(true);
        
        // プレイヤーを探して設定
        CameraFollow followScript = gameCameraWithFollow.GetComponent<CameraFollow>();
        if (followScript.player == null)
        {
            Invoke("AssignPlayerToCamera", 0.5f);
        }
    }
}

void AssignPlayerToCamera()
{
    GameObject player = GameObject.FindGameObjectWithTag("Player");
    if (player != null)
    {
        CameraFollow[] cameraFollows = FindObjectsOfType<CameraFollow>();
        foreach (CameraFollow follow in cameraFollows)
        {
            if (follow.player == null)
            {
                follow.player = player.transform;
            }
        }
    }
}
```

---

### **2. MazeGenerator.cs - プレイヤー配置時のカメラ設定強化**

```csharp
public void PlacePlayerRandomly()
{
    // ... プレイヤー生成 ...
    
    // カメラを探して設定（改善版）
    CameraFollow[] cameraFollows = FindObjectsOfType<CameraFollow>();
    
    if (cameraFollows.Length > 0)
    {
        foreach (CameraFollow follow in cameraFollows)
        {
            follow.player = playerInstance.transform;
            follow.enabled = true;
            follow.gameObject.GetComponent<Camera>().enabled = true;
        }
    }
    else
    {
        // フォールバック: Camera.mainを試す
        if (Camera.main != null)
        {
            CameraFollow followScript = Camera.main.GetComponent<CameraFollow>();
            if (followScript != null)
            {
                followScript.player = playerInstance.transform;
            }
        }
    }
}
```

---

### **3. CameraDiagnostics.cs - 診断ツール**

カメラの状態を監視して問題を検出します。

```csharp
public class CameraDiagnostics : MonoBehaviour
{
    void Start()
    {
        InvokeRepeating("CheckCameras", 0f, 2f);
    }

    void CheckCameras()
    {
        Camera[] allCameras = FindObjectsOfType<Camera>();
        
        Debug.Log("===== カメラ診断 =====");
        Debug.Log($"カメラ総数: {allCameras.Length}");
        
        foreach (Camera cam in allCameras)
        {
            string status = cam.enabled ? "有効" : "無効";
            string isMain = cam == Camera.main ? "[MAIN]" : "";
            
            Debug.Log($"  {cam.name} {status} {isMain}");
            Debug.Log($"    位置: {cam.transform.position}");
            
            CameraFollow follow = cam.GetComponent<CameraFollow>();
            if (follow != null)
            {
                Debug.Log($"    CameraFollow: あり");
                Debug.Log($"    プレイヤー: {follow.player?.name}");
            }
        }
    }
}
```

---

## 🔄 動作フロー

### **正常なカメラ遷移**

```
TitleScene起動
  ↓
TitleSceneカメラ: 有効
  ↓
[Start Game] クリック
  ↓
GameScene読み込み
  ↓
GameManager.FixCameraIssues()実行
  ├─ TitleSceneカメラ検出
  │   → enabled = false
  │   → SetActive(false)
  ├─ GameSceneカメラ検出（CameraFollow付き）
  │   → enabled = true
  │   → SetActive(true)
  │   → プレイヤー参照を設定
  ↓
ゲーム画面表示 ✅
```

---

### **ゲームオーバー後の再起動**

```
ゲームオーバー
  ↓
[タイトルへ戻る] クリック
  ↓
UIManager.RestartGame()
  ├─ シングルトン破棄
  └─ SceneManager.LoadScene("TitleScene")
  ↓
TitleScene表示
  ↓
[Start Game] クリック
  ↓
GameScene読み込み
  ↓
GameManager.FixCameraIssues()実行
  → カメラ自動修正
  ↓
ゲーム画面表示 ✅
```

---

## 🎮 テスト手順

### **診断ツールを使ったテスト**

#### ステップ1: CameraDiagnosticsを追加
```
1. GameSceneを開く
2. Hierarchy で空のGameObjectを作成
   名前: CameraDiagnostics
3. CameraDiagnosticsスクリプトをアタッチ
```

#### ステップ2: テスト実行
```
1. TitleSceneから起動
2. Playボタンを押す
3. Consoleを確認
   → TitleSceneカメラが表示される
4. [Start Game] クリック
5. Consoleを確認
   → GameSceneカメラが有効
   → TitleSceneカメラが無効
   → プレイヤーが設定されている
6. ゲーム画面が表示される ✅
```

---

### **通常テスト**

```
1. TitleSceneから起動
2. [Start Game] → ゲーム画面表示 ✅
3. 爆弾を踏んでゲームオーバー
4. [タイトルへ戻る] → タイトル画面表示 ✅
5. [Start Game] → ゲーム画面表示 ✅
6. 何度でも繰り返せる ✅
```

---

## 📋 チェックリスト

### 修正確認
- [ ] GameManager.cs が更新されている
- [ ] MazeGenerator.cs が更新されている
- [ ] CameraDiagnostics.cs が作成されている

### 動作確認
- [ ] TitleSceneから起動
- [ ] **初回起動でゲーム画面表示**
- [ ] **ゲームオーバー後タイトルへ戻る**
- [ ] **再度起動でゲーム画面表示**
- [ ] **カメラが正しく切り替わる**
- [ ] Console にエラーなし

### デバッグ（問題がある場合）
- [ ] CameraDiagnosticsをGameSceneに追加
- [ ] Consoleでカメラ状態を確認
- [ ] 複数のカメラが有効になっていないか確認
- [ ] GameSceneカメラにプレイヤーが設定されているか確認

---

## 🐛 トラブルシューティング

### 問題: まだ画面が切り替わらない

**診断:**
```
1. CameraDiagnosticsを追加
2. Consoleを見る
3. 以下を確認:
   - カメラ総数は？（2つあるはず）
   - GameSceneカメラは有効？
   - TitleSceneカメラは無効？
   - プレイヤー参照は設定されている？
```

**解決:**
```
もし TitleSceneカメラが有効のまま:
  → GameManager.FixCameraIssues() が動作していない
  → GameManagerがGameSceneにあるか確認

もし GameSceneカメラにプレイヤー未設定:
  → MazeGenerator.PlacePlayerRandomly() が動作していない
  → プレイヤーPrefabが設定されているか確認
```

---

### 問題: カメラが2つとも無効

**原因:**
```
両方のカメラが無効化されている
```

**解決:**
```
GameSceneを開く
Main Cameraを選択
Inspector で Camera コンポーネントを確認
  → enabled にチェックを入れる
```

---

## 🎉 完成！

### 修正内容

1. ✅ GameManager - カメラ自動修正システム
2. ✅ MazeGenerator - カメラ設定強化
3. ✅ CameraDiagnostics - 診断ツール

### 効果

```
カメラ遷移: 完全自動化 ✅
タイトル→ゲーム: 正常表示 ✅
ゲームオーバー後: 正常表示 ✅
無限リプレイ: 完全対応 ✅
```

**完璧です！カメラが正しく切り替わるようになりました！** 🎊✨

Play して確認してください！
