# ショップ&コインシステム - 完全実装ガイド

## ✅ 実装完了内容

### 1. コイン獲得エフェクト
- ブロック破壊時: 🪙 +1
- モンスター撃破時: 🪙 +3
- プレイヤー頭上に1.5秒表示

### 2. コイン表示
- 画面下部ステータスバーに追加
- リアルタイム更新
- 🪙: 99 形式

### 3. ショップ画面
- 5階層ごとに自動表示
- 左下: コイン数
- 中央上: ランダムアイテム枠（準備中）
- 中央下: たいまつ(1🪙) / 板(3🪙)
- 右下: 出るボタン

---

## 🎮 GameSceneセットアップ

### 必須オブジェクト

#### 1. CoinPopup
```
Hierarchy で右クリック → Create Empty
名前: CoinPopup
Add Component → CoinPopup
```

#### 2. DungeonProgressManager（既存）
すでにあるはずですが、ない場合:
```
Hierarchy で右クリック → Create Empty
名前: DungeonProgressManager  
Add Component → DungeonProgressManager
```

---

## 📝 修正されたスクリプト

### 1. MazeGenerator.cs
**DigBlock()にコイン獲得処理を追加**
```csharp
// ブロック破壊時
Vector3 blockPos = block.transform.position;
Destroy(block);

// コイン獲得（1コイン）
if (DungeonProgressManager.Instance != null)
{
    DungeonProgressManager.Instance.AddCoins(1, blockPos);
}
```

### 2. Monster.cs
**Die()にコイン獲得処理を追加**
```csharp
// モンスター撃破時
Vector3 deathPos = transform.position;

// コイン獲得（3コイン）
if (DungeonProgressManager.Instance != null)
{
    DungeonProgressManager.Instance.AddCoins(3, deathPos);
}
```

### 3. PlayerStatusUI.cs
**コイン表示を追加**
```csharp
private Text coinText;  // コイン表示

void CreateStatDisplay(GameObject parent)
{
    // ...既存のコード...
    coinText = CreateStatText(..., "🪙: 0");
}

void UpdateStatusDisplay()
{
    // コイン表示を更新
    if (DungeonProgressManager.Instance != null)
    {
        coinText.text = $"🪙: {DungeonProgressManager.Instance.GetCoins()}";
    }
}
```

### 4. ShopUIManager.cs
**Canvas自動作成機能を追加**
```csharp
void CreateShopUI()
{
    Canvas canvas = FindObjectOfType<Canvas>();
    if (canvas == null)
    {
        // Canvasを新規作成
        GameObject canvasObj = new GameObject("ShopCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();
    }
    // ...残りのコード...
}
```

---

## 🎯 動作確認

### コイン獲得テスト
```
1. ゲーム開始
2. ブロックを破壊
   → プレイヤー頭上に 🪙 +1 が表示される
   → 1.5秒で上に浮かびながら消える
   → ステータスバーのコイン数が増える
3. モンスターを倒す
   → プレイヤー頭上に 🪙 +3 が表示される
   → ステータスバーのコイン数が増える
```

### ショップ表示テスト
```
1. 4階層をクリア
2. 5階層到達
   → ショップ画面が自動表示される
   → 左下にコイン数が表示される
   → たいまつ(1🪙)と板(3🪙)が購入できる
   → [出る]ボタンで次の階層へ
```

---

## 📊 ステータスバー表示

### レイアウト
```
┌────────────────────────────────────────────┐
│ HP: 100/100 │ ATK: 10 │ DEF: 5 │ EVA: 10% │
│              │ 🔥: 50  │ 🪜: 0  │ 🪙: 25   │
└────────────────────────────────────────────┘
```

---

## 🏪 ショップ画面

### 表示タイミング
- 地下5階、10階、15階...
- 5階層ごとに自動表示
- DungeonProgressManager.shopInterval で変更可能

### 購入処理
```csharp
// たいまつ購入（1コイン）
void BuyTorch()
{
    if (playerCoins >= 1)
    {
        playerCoins -= 1;
        ItemManager.Instance.AddTorch(1);
    }
}

// 板購入（3コイン）
void BuyBridge()
{
    if (playerCoins >= 3)
    {
        playerCoins -= 3;
        ItemManager.Instance.AddLadder(1);
    }
}
```

---

## 🐛 トラブルシューティング

### コインエフェクトが表示されない
```
原因: CoinPopupオブジェクトがない
解決: GameSceneにCoinPopupを追加

Hierarchy → Create Empty → CoinPopup
Add Component → CoinPopup
```

### コイン数が表示されない
```
原因: DungeonProgressManagerがない
解決: GameSceneにDungeonProgressManagerを追加
```

### ショップが真っ暗
```
原因: Canvasがない、または生成に失敗
確認: 
1. Console でエラーログを確認
2. ShopUIManager.CreateShopUI() のログを確認
3. Canvas生成のログが出ているか確認

解決: 修正済み（Canvas自動作成機能追加）
```

---

## 🎉 完成！

### 実装された機能

```
✅ コイン獲得エフェクト（ブロック: +1, モンスター: +3）
✅ ステータスバーにコイン表示
✅ ショップ画面（5階層ごと）
✅ たいまつ購入（1コイン）
✅ 板購入（3コイン）
✅ Canvas自動生成
```

### 次のステップ

```
1. ランダムアイテムの追加
2. ショップアイテムの拡張
3. コイン獲得ボーナスの追加
4. 特殊アイテムの実装
```

これでショップシステムとコイン獲得処理が完全に動作します！🎊
