# ショップシステムとコイン獲得処理 - 実装ガイド

## 📦 実装したスクリプト

### 1. ShopUIManager.cs
ショップ画面の管理

**機能:**
- 5階層ごとにショップを表示
- 左下にコイン数表示
- 中央上にランダムアイテム枠（準備中）
- 中央下にたいまつ(1コイン)と板(3コイン)
- 右下に「出る」ボタン

### 2. CoinPopup.cs
コイン獲得時のエフェクト

**機能:**
- プレイヤー頭上にコインマーク🪙と+数字を表示
- 1.5秒かけて上に浮かびながらフェードアウト

### 3. DungeonProgressManager.cs（更新）
コイン管理機能を追加

**追加機能:**
- `currentCoins`: 現在所持コイン
- `AddCoins(amount, position)`: コイン獲得
- `SetCoins(amount)`: コイン設定
- `GetCoins()`: コイン取得
- `LoadShopScene()`: ショップ表示

---

## 🎮 使用方法

### GameSceneのセットアップ

#### 1. CoinPopupを追加
```
1. Hierarchyで右クリック → Create Empty
2. 名前: CoinPopup
3. Add Component → CoinPopup
```

#### 2. ShopUIManagerを追加（自動生成されるが手動でも可）
```
1. Hierarchyで右クリック → Create Empty
2. 名前: ShopUIManager
3. Add Component → ShopUIManager
```

---

### コイン獲得処理の実装

#### MazeGenerator.DigBlock()に追加

**ブロック破壊時: 1コイン**
```csharp
public void DigBlock(int x, int y)
{
    // ... 既存のコード ...
    
    // ブロックを破壊した時
    if (block != null)
    {
        Vector3 blockPos = block.transform.position;
        Destroy(block);
        blockInstances[x, y] = null;
        
        // コイン獲得（1コイン）
        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.AddCoins(1, blockPos);
        }
    }
}
```

#### Monster.TakeDamage()に追加

**モンスター撃破時: 3コイン**
```csharp
public void TakeDamage(int damage)
{
    currentHealth -= damage;
    
    if (currentHealth <= 0)
    {
        Vector3 deathPos = transform.position;
        
        // コイン獲得（3コイン）
        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.AddCoins(3, deathPos);
        }
        
        Destroy(gameObject);
    }
}
```

---

## 🏪 ショップ画面の仕様

### レイアウト

```
┌──────────────────────────────────┐
│          ショップ                │
├──────────────────────────────────┤
│ 🪙 100    ┌─────────────────┐   │
│          │ ランダムアイテム │   │
│          │   (準備中)      │   │
│          │  ?   ?   ?      │   │
│          └─────────────────┘   │
│          ┌─────────────────┐   │
│          │  基本アイテム    │   │
│          │ 🔥たいまつ 1🪙  │   │
│          │ 🟫板      3🪙   │   │
│          └─────────────────┘   │
│                         [出る]  │
└──────────────────────────────────┘
```

### 購入処理

```csharp
// たいまつ購入
void BuyTorch()
{
    if (playerCoins >= 1)
    {
        playerCoins -= 1;
        itemManager.AddTorch();
    }
}

// 板購入
void BuyBridge()
{
    if (playerCoins >= 3)
    {
        playerCoins -= 3;
        itemManager.AddBridge();
    }
}
```

---

## 💰 コイン獲得エフェクト

### 表示内容
```
    🪙 +1    ← ブロック破壊
    🪙 +3    ← モンスター撃破
```

### アニメーション
1. プレイヤー頭上2mの位置に出現
2. 1.5秒かけて上に1.5m移動
3. 同時にフェードアウト
4. 削除

---

## 📋 実装チェックリスト

### スクリプト追加
- [ ] ShopUIManager.cs を作成
- [ ] CoinPopup.cs を作成
- [ ] DungeonProgressManager.cs を更新

### GameSceneセットアップ
- [ ] CoinPopup オブジェクトを追加
- [ ] ShopUIManager オブジェクトを追加（または自動生成を確認）

### コイン獲得処理
- [ ] MazeGenerator.DigBlock() にコイン獲得処理を追加
- [ ] Monster.TakeDamage() にコイン獲得処理を追加

### TextMeshPro
- [ ] TextMeshPro パッケージがインポート済みか確認
- [ ] Window → TextMeshPro → Import TMP Essential Resources

---

## 🎯 テスト手順

### ショップ表示テスト
```
1. ゲーム開始
2. 4階層クリア
3. 5階層到達時にショップ表示確認
4. コイン数が表示されているか確認
5. たいまつ/板が購入できるか確認
6. 「出る」ボタンで次の階層へ進めるか確認
```

### コイン獲得テスト
```
1. ブロックを破壊
   → 🪙 +1 が表示される
   → 1.5秒で消える
2. モンスターを倒す
   → 🪙 +3 が表示される
   → 1.5秒で消える
3. ショップでコイン数を確認
   → 正しい数が表示される
```

---

## 🐛 トラブルシューティング

### ショップが表示されない
```
原因: DungeonProgressManagerがない
解決: GameSceneにDungeonProgressManagerを追加
```

### コインエフェクトが表示されない
```
原因: CoinPopupがない
解決: GameSceneにCoinPopupオブジェクトを追加
```

### TextMeshProエラー
```
原因: TextMeshProがインポートされていない
解決: Window → TextMeshPro → Import TMP Essential Resources
```

---

## 🎉 完成イメージ

### ゲームフロー
```
地下1階 → コイン獲得 → 地下2階 → コイン獲得
  ↓
地下3階 → コイン獲得 → 地下4階 → コイン獲得
  ↓
地下5階（ショップ） → アイテム購入 → 地下6階
  ↓
...繰り返し
```

### コイン収集
```
ブロック破壊: 1コイン × 多数 = 安定収入
モンスター撃破: 3コイン × 少数 = ボーナス
```

これで楽しいショップシステムが完成です！🎊
