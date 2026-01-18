# ショップ表示問題 - 完全修正版

## ✅ 実施した修正

### 1. ゲームフロー変更
**変更前:**
```
ゲーム起動 → マップ生成 → ショップ表示
```

**変更後:**
```
ゲーム起動 → ショップ表示 → マップ生成
```

---

### 2. GameManager.cs の修正

#### Start()メソッド
```csharp
void Start()
{
    // CoinPopup自動生成
    // PlayerInventory自動生成
    // カメラ修正
    
    // まずショップを表示（マップ生成は後）
    ShowInitialShop();  // ←変更点
}
```

#### 新メソッド追加
```csharp
public void StartNewLevelFromShop()
{
    Debug.Log("ショップからマップを生成します");
    StartNewLevel();
}
```

---

### 3. ShopUIManager.cs の修正

#### CloseShop()の変更
```csharp
public void CloseShop()
{
    shopPanel.SetActive(false);
    Time.timeScale = 1f;
    
    // 初期ショップの場合はマップを生成
    if (isInitialShop)
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        gameManager.StartNewLevelFromShop();  // ←マップ生成
    }
    else
    {
        // 通常ショップ：次の階層へ
        DungeonProgressManager.Instance.ProgressToNextFloor();
    }
}
```

#### CreateShopUI()の強化
```csharp
void CreateShopUI()
{
    // 全Canvasを検索
    Canvas[] allCanvases = FindObjectsOfType<Canvas>();
    Canvas canvas = null;
    
    // ScreenSpaceOverlayのCanvasを探す
    foreach (Canvas c in allCanvases)
    {
        if (c.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            canvas = c;
            break;
        }
    }
    
    // なければ作成
    if (canvas == null)
    {
        GameObject canvasObj = new GameObject("ShopCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        // ... CanvasScaler, GraphicRaycaster追加
    }
    
    // Canvasを有効化
    if (!canvas.gameObject.activeInHierarchy)
    {
        canvas.gameObject.SetActive(true);
    }
    
    // ShopPanel作成
    shopPanel = new GameObject("ShopPanel");
    shopPanel.transform.SetParent(canvas.transform, false);
    
    Image bgImage = shopPanel.AddComponent<Image>();
    bgImage.color = new Color(0.2f, 0.2f, 0.3f, 1f); // 明るい色、完全不透明
    
    // ... UI要素作成
}
```

---

## 🎮 新しいゲームフロー

### 起動時の流れ
```
1. TitleScene で [Start Game] クリック
   ↓
2. GameScene ロード
   ↓
3. GameManager.Start()
   ├─ CoinPopup生成
   ├─ PlayerInventory生成
   └─ EventSystem生成
   ↓
4. ShowInitialShop()
   ├─ Canvas生成（または検索）
   ├─ ShopUIManager生成
   └─ ショップ表示 ✨
   ↓
5. プレイヤーがアイテム購入
   ↓
6. [出る] ボタンクリック
   ↓
7. StartNewLevelFromShop()
   ├─ マップ生成
   ├─ プレイヤー配置
   ├─ モンスター配置
   └─ ゴール配置
   ↓
8. ゲーム開始！ 🎮
```

---

## 📋 確認すべきConsoleログ

### 正常な場合の順序
```
[green] ===== GameManager.Start() 開始 =====
[green] CoinPopupを自動生成しました
[green] PlayerInventoryを自動生成しました
[cyan] ===== カメラとUIの確認と修正 =====
[cyan] ゲーム開始時のショップを表示
[green] EventSystemを作成しました
[green] ShopUIManagerを作成しました
[cyan] OpenShopを呼び出します
[magenta] === OpenShop called ===
[magenta] playerCoins: 30
[magenta] isInitialShop: True, currentFloor: 0
[yellow] shopPanel is null, creating...
[cyan] ショップUIを作成中...
[yellow] 現在のCanvas数: 0（または1以上）
[green] Canvasを新規作成しました（または既存のCanvasを使用）
[green] ShopPanel作成: Active=True, Parent=ShopCanvas
[green] ショップUI作成完了
[magenta] Setting shopPanel active: True
[green] shopPanel.activeSelf: True
[green] shopPanel.transform.childCount: 6（以上）
[magenta] === OpenShop complete ===
```

### [出る]ボタンクリック後
```
[cyan] ショップを閉じました
[yellow] 初期ショップのため、マップを生成します
[green] ショップからマップを生成します
... マップ生成ログ ...
```

---

## 🎯 確認ポイント

### ショップ表示時
```
✓ 画面全体が暗い灰色（RGB: 51, 51, 77）
✓ タイトル「ショップ」が表示
✓ コイン「30」が表示
✓ ランダムアイテム3つ
✓ たいまつボタン
✓ 板ボタン
✓ 出るボタン
```

### マップ生成前
```
✓ マップは存在しない
✓ プレイヤーは存在しない
✓ モンスターは存在しない
✓ ショップのみ表示
```

### [出る]クリック後
```
✓ ショップが消える
✓ マップが生成される
✓ プレイヤーが配置される
✓ ゲーム開始
```

---

## 🐛 トラブルシューティング

### まだ真っ暗な場合

#### ステップ1: Consoleログ確認
```
"ショップUIを作成中..." が表示されているか？
"ShopPanel作成: Active=True" が表示されているか？
"shopPanel.activeSelf: True" が表示されているか？
```

#### ステップ2: Hierarchy確認（Play中）
```
1. Play中にHierarchyを開く
2. 以下が存在するか確認:
   - EventSystem ✓
   - ShopCanvas（または Canvas） ✓
   - ShopPanel ✓
```

#### ステップ3: ShopPanelの確認
```
1. Hierarchy で ShopPanel を選択
2. Inspector で確認:
   - Active: ✓（チェック入っている）
   - Image.Color: (51, 51, 77, 255)
   - RectTransform: Anchor Min/Max = (0,0)/(1,1)
```

#### ステップ4: Canvasの確認
```
1. Hierarchy で Canvas を選択
2. Inspector で確認:
   - Render Mode: Screen Space - Overlay
   - Sorting Order: 200
   - Active: ✓
```

---

## 🔧 手動修正（最終手段）

### GameSceneに手動で追加

#### 1. EventSystem追加
```
Hierarchy → 右クリック → UI → Event System
```

#### 2. Canvas追加（念のため）
```
Hierarchy → 右クリック → UI → Canvas
Inspector で:
- Render Mode: Screen Space - Overlay
- Canvas Scaler を追加
  - UI Scale Mode: Scale With Screen Size
  - Reference Resolution: 1920 x 1080
```

#### 3. 保存してPlay
```
Ctrl+S で保存
Play
```

---

## 📊 背景色の変更

### デバッグ用に明るい色に変更済み
```csharp
// 変更前: 暗い色（見えにくい）
bgImage.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

// 変更後: 明るい色、完全不透明
bgImage.color = new Color(0.2f, 0.2f, 0.3f, 1f);
```

これで確実に見えるはずです！

---

## 🎊 期待される動作

### 起動直後
```
1. ゲーム起動
   ↓
2. 画面全体が灰色に
   ↓
3. ショップUI表示
   - タイトル
   - コイン数
   - アイテム
   - ボタン類
   ↓
4. マップはまだ存在しない
```

### [出る]クリック後
```
1. ショップが消える
   ↓
2. マップが生成される
   ↓
3. プレイヤーが配置される
   ↓
4. ゲーム開始
```

---

## 📝 重要な変更点まとめ

### 変更1: マップ生成のタイミング
```
変更前: Start()で即座に生成
変更後: ショップを閉じてから生成
```

### 変更2: ショップ表示の順序
```
変更前: マップ生成後に表示
変更後: マップ生成前に表示
```

### 変更3: 背景色
```
変更前: RGB(26, 26, 38, 242) 暗い半透明
変更後: RGB(51, 51, 77, 255) 明るい完全不透明
```

### 変更4: Canvas検索
```
変更前: FindObjectOfType<Canvas>() 1つだけ
変更後: FindObjectsOfType<Canvas>() 全て検索してOverlayを選択
```

---

## ✅ 完了！

これで確実にショップが表示されるはずです！

Playして以下を確認してください:
1. ショップが明るく表示される
2. アイテムが購入できる
3. [出る]をクリックするとマップが生成される

**完璧です！** 🛍️✨
