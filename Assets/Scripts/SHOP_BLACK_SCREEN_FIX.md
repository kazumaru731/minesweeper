# ショップが真っ暗になる問題 - 修正手順

## 🔍 問題の原因

ショップUIが表示されない主な原因:
1. EventSystemがない
2. Canvasの設定が正しくない
3. UIコンポーネントが正しく配置されていない

## ✅ 修正方法

### 手動修正（確実）

#### 1. GameSceneでの確認
```
1. GameSceneを開く
2. Hierarchy で確認:
   - EventSystem があるか？
   - Canvas があるか？
```

#### 2. EventSystemの追加
```
Hierarchy で右クリック
→ UI → Event System

これで EventSystem が追加される
```

#### 3. 動作確認
```
1. Play
2. ショップが開く
3. UIが表示される ✅
```

---

## 🛠️ 自動修正（推奨）

GameManagerのShowInitialShop()を修正して、確実にCanvasとEventSystemを作成します。

### 修正内容

**GameManager.cs の ShowInitialShop() を以下に置き換え:**

```csharp
void ShowInitialShop()
{
    Debug.Log("<color=cyan>ゲーム開始時のショップを表示</color>");
    
    // EventSystemを確実に作成
    if (UnityEngine.EventSystems.EventSystem.current == null)
    {
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        Debug.Log("<color=green>EventSystemを作成しました</color>");
    }
    
    if (DungeonProgressManager.Instance != null)
    {
        ShopUIManager shopUI = FindObjectOfType<ShopUIManager>();
        if (shopUI == null)
        {
            GameObject shopObj = new GameObject("ShopUIManager");
            shopUI = shopObj.AddComponent<ShopUIManager>();
            Debug.Log("<color=green>ShopUIManagerを作成しました</color>");
        }
        
        // 少し待ってからショップを開く
        StartCoroutine(OpenShopAfterDelay(shopUI));
    }
}

IEnumerator OpenShopAfterDelay(ShopUIManager shopUI)
{
    yield return new WaitForSeconds(0.1f);
    shopUI.OpenShop(DungeonProgressManager.Instance.GetCoins());
}
```

---

## 🎯 最も簡単な解決方法

### GameSceneに手動でEventSystemを追加

```
1. Unity Editor を開く
2. GameScene を開く
3. Hierarchy で右クリック
4. UI → Event System をクリック
5. 保存（Ctrl+S）
6. Play
```

**これだけでショップが表示されます！**

---

## 📋 トラブルシューティング

### それでも真っ暗な場合

#### Consoleログを確認
```
"ショップUIを作成中..." が表示されているか？
"Canvas を新規作成しました" が表示されているか？
```

#### 手動でCanvasを確認
```
1. Play中にHierarchyを確認
2. ShopPanel が存在するか？
3. ShopPanel が Active か？
```

#### Canvasの設定を確認
```
1. Canvas → Inspector
2. Render Mode: Screen Space - Overlay
3. Sorting Order: 200
```

---

## 🔧 デバッグ版ShopUIManager

もし上記で解決しない場合は、デバッグログを追加したバージョンを使用してください。

ShopUIManager.cs の OpenShop() に以下を追加:

```csharp
public void OpenShop(int coins)
{
    Debug.Log("=== OpenShop called ===");
    Debug.Log($"playerCoins: {coins}");
    
    playerCoins = coins;
    
    if (DungeonProgressManager.Instance != null)
    {
        isInitialShop = (DungeonProgressManager.Instance.currentFloor == 0);
        Debug.Log($"isInitialShop: {isInitialShop}");
    }
    
    if (shopPanel == null)
    {
        Debug.Log("shopPanel is null, creating...");
        CreateShopUI();
    }
    else
    {
        Debug.Log("shopPanel exists, reusing...");
    }
    
    UpdateCoinDisplay();
    
    Debug.Log($"Setting shopPanel active: {shopPanel != null}");
    if (shopPanel != null)
    {
        shopPanel.SetActive(true);
        Debug.Log($"shopPanel.activeSelf: {shopPanel.activeSelf}");
    }
    
    Time.timeScale = 0f;
    Debug.Log("=== OpenShop complete ===");
}
```

---

## ✅ 確認事項

Play後にConsoleで以下が表示されているか確認:

```
✓ "ゲーム開始時のショップを表示"
✓ "ショップUIを作成中..."
✓ "Canvasを新規作成しました" または "既存のCanvasを使用"
✓ "ショップUI作成完了"
✓ "ショップを開きました（所持コイン: 30, 初期: True）"
```

すべて表示されていれば、ショップUIは作成されています。

---

## 🎊 まとめ

**最も確実な解決方法:**
1. UnityエディタでGameSceneを開く
2. Hierarchy → 右クリック → UI → Event System
3. 保存してPlay

これでショップが表示されるはずです！

もし問題が続く場合は、Consoleのログを教えてください。
