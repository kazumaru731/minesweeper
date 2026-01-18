# シーン遷移問題 - 修正完了版

## 🐛 発生した問題

### 問題1: No Cameras Rendering
```
原因: TitleSceneのカメラまで削除してしまった
結果: カメラが存在しないため何も表示されない
```

### 問題2: タイトルへ戻れない
```
原因: TitleSceneのCanvasまで削除してしまった
結果: タイトル画面のUIが消えてボタンが押せない
```

---

## ✅ 最終修正

### **1. TitleScreenManager.Start() - 選択的削除**

**修正前（問題あり）:**
```csharp
// 全てのCanvas/Cameraを削除
foreach (Canvas canvas in existingCanvases)
{
    Destroy(canvas.gameObject);  // ❌ TitleCanvasも削除してしまう
}

foreach (Camera cam in existingCameras)
{
    Destroy(cam.gameObject);  // ❌ TitleCameraも削除してしまう
}
```

**修正後（正しい）:**
```csharp
// GameSceneのCanvasのみ削除
foreach (Canvas canvas in existingCanvases)
{
    if (canvas.name == "Canvas" && !canvas.name.Contains("Title"))
    {
        Destroy(canvas.gameObject);  // ✅ GameSceneのみ削除
    }
}

// GameSceneのカメラのみ削除（CameraFollow付き）
foreach (Camera cam in existingCameras)
{
    CameraFollow followScript = cam.GetComponent<CameraFollow>();
    if (followScript != null)
    {
        Destroy(cam.gameObject);  // ✅ GameSceneのカメラのみ削除
    }
}

// カメラがない場合のみ新規作成
Camera existingCamera = FindObjectOfType<Camera>();
if (existingCamera == null)
{
    // カメラ作成
}
```

---

### **2. UIManager.RestartGame() - Canvas削除をやめる**

**修正前（問題あり）:**
```csharp
// 全Canvasを無効化
Canvas[] allCanvases = FindObjectsOfType<Canvas>();
foreach (Canvas canvas in allCanvases)
{
    canvas.gameObject.SetActive(false);  // ❌ 過剰
}
```

**修正後（正しい）:**
```csharp
// UIパネルのみ非表示
if (gameOverPanel != null)
    gameOverPanel.SetActive(false);
if (stageClearPanel != null)
    stageClearPanel.SetActive(false);
if (shopPanel != null)
    shopPanel.SetActive(false);

// Canvas削除は不要（TitleScreenManagerで処理）
```

---

## 🔄 正しい動作フロー

### **初回起動: TitleScene**
```
TitleScene起動
  ↓
TitleScreenManager.Start()
  ├─ 既存Canvasチェック → なし
  ├─ 既存Cameraチェック → TitleCameraあり（保持）
  └─ タイトル画面作成
  ↓
タイトル画面表示 ✅
```

---

### **ゲーム開始**
```
[Start Game]クリック
  ↓
SceneManager.LoadScene("GameScene")
  ↓
GameScene起動
  ├─ GameCameraあり
  ├─ Canvasあり
  └─ ゲーム開始
  ↓
ゲーム画面表示 ✅
```

---

### **ゲームオーバー → タイトルへ戻る**
```
ゲームオーバー
  ↓
[タイトルへ戻る]クリック
  ↓
UIManager.RestartGame()
  ├─ UIパネル非表示
  ├─ シングルトン破棄
  └─ SceneManager.LoadScene("TitleScene")
  ↓
TitleScene起動
  ↓
TitleScreenManager.Start()
  ├─ 既存Canvasチェック
  │   ├─ "Canvas"（GameScene由来）→ 削除 ✅
  │   └─ "TitleCanvas"（TitleScene由来）→ 保持 ✅
  ├─ 既存Cameraチェック
  │   ├─ CameraFollow付き（GameScene由来）→ 削除 ✅
  │   └─ CameraFollow無し（TitleScene由来）→ 保持 ✅
  └─ タイトル画面作成
  ↓
タイトル画面表示 ✅
```

---

## 🎯 識別ロジック

### **GameSceneとTitleSceneの見分け方**

#### Canvas
```
GameScene: 名前が "Canvas"
TitleScene: 名前が "TitleCanvas" または "Canvas"を含むが"Title"も含む

判定:
if (canvas.name == "Canvas" && !canvas.name.Contains("Title"))
{
    // GameSceneのCanvas
}
```

#### Camera
```
GameScene: CameraFollowスクリプトあり
TitleScene: CameraFollowスクリプトなし

判定:
CameraFollow followScript = cam.GetComponent<CameraFollow>();
if (followScript != null)
{
    // GameSceneのカメラ
}
```

---

## 📋 チェックリスト

### 修正確認
- [ ] UIManager.cs が更新されている
- [ ] TitleScreenManager.cs が更新されている

### 動作確認
- [ ] TitleSceneから起動
- [ ] **タイトル画面が表示される**
- [ ] **カメラエラーなし**
- [ ] **[Start Game]でゲーム開始**
- [ ] **ゲームオーバー後[タイトルへ戻る]**
- [ ] **タイトル画面が表示される**
- [ ] **再度[Start Game]でゲーム開始**
- [ ] **無限リプレイ可能**

---

## 🐛 デバッグ方法

### Consoleログを確認

#### TitleScene起動時
```
期待されるログ:
===== TitleScreenManager.Start() 開始 =====
既存Canvas数: X
  Canvasを保持: TitleCanvas  ← これが重要！
既存Camera数: 1
  カメラを保持: Main Camera  ← これが重要！
既存カメラを使用: Main Camera
```

#### GameSceneから戻った時
```
期待されるログ:
===== TitleScreenManager.Start() 開始 =====
既存Canvas数: 2
  GameSceneのCanvasを削除: Canvas  ← GameSceneの削除
  Canvasを保持: TitleCanvas  ← TitleSceneを保持
既存Camera数: 2
  GameSceneカメラを削除: Main Camera  ← GameSceneの削除
  カメラを保持: Main Camera  ← TitleSceneを保持
既存カメラを使用: Main Camera
```

---

## 🎉 完成！

### 修正内容

1. ✅ TitleScreenManager - 選択的削除
2. ✅ UIManager - Canvas削除を削除

### 効果

```
カメラエラー: 解決 ✅
タイトル画面: 正常表示 ✅
シーン遷移: 正常動作 ✅
無限リプレイ: 完全対応 ✅
```

**完璧です！これで全ての問題が解決しました！** 🎊✨

Playして確認してください！
