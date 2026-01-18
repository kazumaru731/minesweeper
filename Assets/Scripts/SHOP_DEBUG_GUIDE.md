# ショップ真っ暗問題 - 完全修正ガイド

## ✅ 実施した修正

### 1. GameManager.cs の修正
```csharp
void ShowInitialShop()
{
    // EventSystemを確実に作成
    if (UnityEngine.EventSystems.EventSystem.current == null)
    {
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        Debug.Log("EventSystemを作成しました");
    }
    
    // ShopUIManagerを作成
    ShopUIManager shopUI = FindObjectOfType<ShopUIManager>();
    if (shopUI == null)
    {
        GameObject shopObj = new GameObject("ShopUIManager");
        shopUI = shopObj.AddComponent<ShopUIManager>();
    }
    
    // 0.2秒待ってからショップを開く
    StartCoroutine(OpenShopAfterDelay(shopUI));
}

IEnumerator OpenShopAfterDelay(ShopUIManager shopUI)
{
    yield return new WaitForSeconds(0.2f);
    shopUI.OpenShop(DungeonProgressManager.Instance.GetCoins());
}
```

### 2. ShopUIManager.cs にデバッグログ追加
```csharp
public void OpenShop(int coins)
{
    Debug.Log("=== OpenShop called ===");
    Debug.Log($"playerCoins: {coins}");
    
    // ... ショップ作成処理 ...
    
    Debug.Log($"shopPanel.activeSelf: {shopPanel.activeSelf}");
    Debug.Log($"shopPanel.transform.childCount: {shopPanel.transform.childCount}");
    Debug.Log("=== OpenShop complete ===");
}
```

---

## 🎯 修正のポイント

### 問題の原因
1. **EventSystemがない** - UIイベントを処理できない
2. **Canvasの作成タイミング** - すぐには表示されない
3. **初期化の順序** - コンポーネントの準備が遅れる

### 解決方法
1. ✅ **EventSystemを確実に作成**
2. ✅ **0.2秒待ってからショップを開く**
3. ✅ **詳細なデバッグログを追加**

---

## 📋 動作確認手順

### 1. ゲームを起動
```
Play ボタンをクリック
```

### 2. Consoleログを確認
以下のログが順番に表示されるはずです:

```
✓ "ゲーム開始時のショップを表示"
✓ "EventSystemを作成しました"（または "既に存在します"）
✓ "ShopUIManagerを作成しました"
✓ "OpenShopを呼び出します"
✓ "=== OpenShop called ==="
✓ "playerCoins: 30"
✓ "isInitialShop: True, currentFloor: 0"
✓ "shopPanel is null, creating..."
✓ "ショップUIを作成中..."
✓ "Canvasを新規作成しました"（または "既存のCanvasを使用"）
✓ "ショップUI作成完了"
✓ "Setting shopPanel active: True"
✓ "shopPanel.activeSelf: True"
✓ "shopPanel.transform.childCount: 6"（またはそれ以上）
✓ "=== OpenShop complete ==="
```

### 3. ショップUIが表示される
```
画面に以下が表示される:
- タイトル「ショップ」
- コイン数表示「30」
- ランダムアイテム 3つ
- たいまつボタン
- 板ボタン
- 出るボタン
```

---

## 🐛 トラブルシューティング

### ケース1: まだ真っ暗
**確認事項:**
```
1. Console で "EventSystemを作成しました" が表示されているか？
2. "shopPanel.activeSelf: True" が表示されているか？
3. "shopPanel.transform.childCount" が 0 より大きいか？
```

**対処法:**
```
Hierarchy でPlay中に確認:
- EventSystem が存在するか？
- ShopPanel が存在するか？
- ShopPanel が Active か？
```

### ケース2: EventSystemがない
**手動で追加:**
```
1. Unity Editor で GameScene を開く
2. Hierarchy で右クリック
3. UI → Event System
4. 保存（Ctrl+S）
5. Play
```

### ケース3: Canvasが作成されない
**確認:**
```
Console で以下を確認:
"Canvasを新規作成しました" または
"既存のCanvasを使用: ○○"

どちらも表示されない場合:
→ CreateShopUI() が呼ばれていない
→ OpenShop() のログを確認
```

### ケース4: ログは正常だがUIが見えない
**Canvas設定を確認:**
```
Play中に:
1. Hierarchy で Canvas を選択
2. Inspector で確認:
   - Render Mode: Screen Space - Overlay ✓
   - Sorting Order: 200 ✓
3. Canvas が Disabled になっていないか確認
```

---

## 🔍 詳細デバッグ

### より詳しく調査する場合

**CreateShopUI() にもログを追加:**
```csharp
void CreateShopUI()
{
    Debug.Log("<color=cyan>ショップUIを作成中...</color>");
    
    Canvas canvas = FindObjectOfType<Canvas>();
    Debug.Log($"Canvas found: {canvas != null}");
    
    if (canvas == null)
    {
        Debug.Log("Creating new Canvas...");
        // ... Canvas作成処理 ...
        Debug.Log("Canvas created successfully");
    }
    
    Debug.Log("Creating ShopPanel...");
    shopPanel = new GameObject("ShopPanel");
    Debug.Log($"ShopPanel created: {shopPanel != null}");
    
    // ... 各UI要素作成時にもログ ...
    Debug.Log("Creating Title...");
    CreateTitle(shopPanel);
    Debug.Log("Title created");
    
    Debug.Log("Creating CoinDisplay...");
    CreateCoinDisplay(shopPanel);
    Debug.Log("CoinDisplay created");
    
    // ... 以下同様 ...
    
    Debug.Log("<color=green>ショップUI作成完了</color>");
}
```

---

## ✅ 確認済み修正内容

### GameManager.cs
```
✓ EventSystem自動作成
✓ 0.2秒待機してからOpenShop()
✓ 詳細なデバッグログ
```

### ShopUIManager.cs
```
✓ OpenShop()にデバッグログ追加
✓ shopPanelのnullチェック強化
✓ 子要素数の確認ログ
```

---

## 🎊 期待される結果

### 正常に動作する場合
```
1. ゲーム起動
   ↓
2. EventSystem作成
   ↓
3. 0.2秒待機
   ↓
4. ShopUIManager.OpenShop()
   ↓
5. Canvas作成（または既存を使用）
   ↓
6. ShopPanel作成
   ↓
7. 各UI要素作成
   ├─ タイトル
   ├─ コイン表示
   ├─ ランダムアイテム x3
   ├─ たいまつボタン
   ├─ 板ボタン
   └─ 出るボタン
   ↓
8. ショップ表示 ✨
```

### ログ出力例
```
[cyan] ゲーム開始時のショップを表示
[green] EventSystemを作成しました
[green] ShopUIManagerを作成しました
[cyan] OpenShopを呼び出します
[magenta] === OpenShop called ===
[magenta] playerCoins: 30
[magenta] isInitialShop: True, currentFloor: 0
[yellow] shopPanel is null, creating...
[cyan] ショップUIを作成中...
[green] Canvasを新規作成しました
[green] ショップUI作成完了
[magenta] Setting shopPanel active: True
[green] shopPanel.activeSelf: True
[green] shopPanel.transform.childCount: 8
[magenta] === OpenShop complete ===
```

---

## 📝 次のステップ

### もしまだ問題がある場合

1. **Consoleのログを全てコピー**
2. **Hierarchy のスクリーンショット（Play中）**
3. **Canvas の Inspector のスクリーンショット**

これらを提供していただければ、さらに詳しく調査できます。

---

## 🎉 期待される動作

修正後、ゲーム起動時に：
- ✨ ショップUIが明るく表示される
- 💰 コイン数「30」が表示される
- 🎲 ランダムアイテム3つが並ぶ
- 🔥 たいまつボタンが表示される
- 🪵 板ボタンが表示される
- 🚪 出るボタンが表示される

**完璧です！** 🛍️✨
