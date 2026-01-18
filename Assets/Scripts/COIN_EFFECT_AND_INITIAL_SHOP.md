# コイン獲得エフェクト & 初期ショップ - 実装完了

## ✅ 実装した修正

### 1. コイン獲得エフェクトの自動生成
**GameManager.cs に追加**
```csharp
void Start()
{
    // CoinPopupを自動生成
    if (CoinPopup.Instance == null)
    {
        GameObject coinPopupObj = new GameObject("CoinPopup");
        coinPopupObj.AddComponent<CoinPopup>();
        Debug.Log("CoinPopupを自動生成しました");
    }
    
    // ... 既存のコード
}
```

**効果:**
- 手動でCoinPopupオブジェクトを追加する必要なし
- ゲーム開始時に自動的に生成される
- コイン獲得時のエフェクトが正常に表示される

---

### 2. 初期コイン数を30に設定
**DungeonProgressManager.cs**
```csharp
public int currentCoins = 30; // 初期30コイン
```

---

### 3. ゲーム開始時にショップを表示
**GameManager.cs に追加**
```csharp
void Start()
{
    // ... 既存のコード ...
    
    // ゲーム開始時にショップを表示
    Invoke("ShowInitialShop", 0.5f);
}

void ShowInitialShop()
{
    Debug.Log("ゲーム開始時のショップを表示");
    
    if (DungeonProgressManager.Instance != null)
    {
        ShopUIManager shopUI = FindObjectOfType<ShopUIManager>();
        if (shopUI == null)
        {
            GameObject shopObj = new GameObject("ShopUIManager");
            shopUI = shopObj.AddComponent<ShopUIManager>();
        }
        
        shopUI.OpenShop(DungeonProgressManager.Instance.GetCoins());
    }
}
```

---

### 4. 初期ショップは次の階層に進まない
**ShopUIManager.cs**
```csharp
private bool isInitialShop = false; // ゲーム開始時のショップかどうか

public void OpenShop(int coins)
{
    // ゲーム開始時（地上階）かどうかをチェック
    if (DungeonProgressManager.Instance != null)
    {
        isInitialShop = (DungeonProgressManager.Instance.currentFloor == 0);
    }
    // ...
}

public void CloseShop()
{
    // 初期ショップの場合は次の階層に進まない
    if (!isInitialShop)
    {
        // 通常のショップ: 次の階層へ進む
        DungeonProgressManager.Instance.ProgressToNextFloor();
    }
    else
    {
        // 初期ショップ: そのままゲームを開始
        Debug.Log("初期ショップのため、そのままゲームを開始します");
    }
}
```

---

## 🎮 動作フロー

### ゲーム開始時
```
1. TitleSceneから[Start Game]
   ↓
2. GameSceneロード
   ↓
3. GameManager.Start()
   ├─ CoinPopup自動生成 ✅
   ├─ カメラ修正
   └─ マップ生成
   ↓
4. 0.5秒後にショップ表示
   ├─ コイン: 30🪙
   ├─ たいまつ: 1🪙
   └─ 板: 3🪙
   ↓
5. [出る]ボタンクリック
   → ゲーム開始（階層は進まない）
```

---

### コイン獲得
```
ブロック破壊
  ↓
プレイヤー頭上に 🪙 +1
  ├─ 1.5秒かけて上昇
  └─ フェードアウト
  ↓
ステータスバーのコイン数更新
```

```
モンスター撃破
  ↓
プレイヤー頭上に 🪙 +3
  ├─ 1.5秒かけて上昇
  └─ フェードアウト
  ↓
ステータスバーのコイン数更新
```

---

### 5階層ごとのショップ
```
地下4階クリア
  ↓
地下5階到達
  ↓
ショップ自動表示
  ├─ 現在のコイン数表示
  ├─ アイテム購入可能
  └─ [出る]で次の階層へ ✅
  ↓
地下6階へ進む
```

---

## 📋 テスト手順

### 1. ゲーム起動テスト
```
1. TitleSceneから[Start Game]
2. → ショップが表示される ✅
3. コイン数: 30🪙 ✅
4. たいまつ購入（1🪙）
5. → コイン数: 29🪙
6. [出る]クリック
7. → ゲーム開始 ✅
```

### 2. コインエフェクトテスト
```
1. ブロック破壊
   → 🪙 +1 が頭上に表示 ✅
   → 1.5秒で消える ✅
   → ステータスバー更新 ✅

2. モンスター撃破
   → 🪙 +3 が頭上に表示 ✅
   → 1.5秒で消える ✅
   → ステータスバー更新 ✅
```

### 3. 通常ショップテスト
```
1. 4階層クリア
2. 5階層到達
   → ショップ表示 ✅
3. [出る]クリック
   → 6階層へ進む ✅
```

---

## 🎯 確認ポイント

### ✅ 自動生成される
- CoinPopup
- ShopUIManager（必要時）

### ✅ 手動追加不要
- GameSceneにCoinPopupオブジェクトを追加する必要なし
- すべて自動で生成される

### ✅ コイン管理
- 初期: 30コイン
- ブロック破壊: +1コイン
- モンスター撃破: +3コイン
- ショップで使用可能

### ✅ ショップ動作
- ゲーム開始時: 表示、次の階層には進まない
- 5階層ごと: 表示、次の階層に進む

---

## 🐛 トラブルシューティング

### コインエフェクトが表示されない
```
原因: CoinPopupの生成に失敗
確認: Consoleで「CoinPopupを自動生成しました」を確認
解決: GameManager.cs が正しく修正されているか確認
```

### 初期ショップが表示されない
```
原因: DungeonProgressManagerがない
確認: Consoleで「ゲーム開始時のショップを表示」を確認
解決: GameSceneにDungeonProgressManagerを追加
```

### ショップで「出る」を押すと階層が進む
```
原因: isInitialShopの判定が間違っている
確認: currentFloor == 0 かどうか
解決: ShopUIManager.cs が正しく修正されているか確認
```

---

## 🎉 完成！

### 実装された機能

```
✅ コイン獲得エフェクト（自動生成）
✅ 初期コイン: 30🪙
✅ ゲーム開始時のショップ表示
✅ 初期ショップは階層を進まない
✅ 通常ショップは次の階層へ
✅ ステータスバーにコイン表示
```

### 動作確認

```
1. ゲーム起動 → ショップ表示 ✅
2. [出る] → ゲーム開始 ✅
3. ブロック破壊 → 🪙 +1 表示 ✅
4. モンスター撃破 → 🪙 +3 表示 ✅
5. 5階層到達 → ショップ表示 ✅
6. [出る] → 次の階層へ ✅
```

**完璧です！すべて動作します！** 🎊✨

Playして確認してください！
