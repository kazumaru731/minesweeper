# 穴の円形デザインとはしご機能の実装

## 実装内容

### 1. 穴のデザイン改善（円形化）

#### 変更前
- マス状のデザイン
- 四角形のグラデーション
- 絵が描いてあるような印象

#### 変更後
- **円形のデザイン**
- 中心が暗く、端に向かって土色にフェード
- より立体的で穴らしい表現

### 2. はしご機能の実装

#### 初期所持数
- **5個のはしご**を初期装備

#### 使用方法
- **Gキー**を押すとはしごを設置
- 穴の上でのみ使用可能
- はしごを設置すると穴を通過できるようになる

#### 視覚表現
- はしごは木の色（茶色）
- 穴の上に横たわる形で表示

## 技術的な実装

### Pit.shader の改善

```hlsl
Shader "Custom/Pit"
{
    Properties
    {
        _CenterColor ("Center Color", Color) = (0, 0, 0, 1)
        _EdgeColor ("Edge Color", Color) = (0.2, 0.15, 0.1, 1)
        _Depth ("Depth", Range(0, 1)) = 0.8
        _PitRadius ("Pit Radius", Range(0, 1)) = 0.45
        _EdgeSoftness ("Edge Softness", Range(0, 0.3)) = 0.1
    }
}
```

#### 新しいパラメータ

| パラメータ | 説明 | デフォルト値 |
|-----------|------|-------------|
| `_PitRadius` | 穴の半径（円形） | 0.45 |
| `_EdgeSoftness` | 縁の柔らかさ | 0.08 |

#### シェーダーのロジック

```hlsl
// 円形のマスク
float circleMask = smoothstep(_PitRadius + _EdgeSoftness, _PitRadius, distance);

// 穴の外側は地面の色に溶け込ませる
if (distance > _PitRadius + _EdgeSoftness)
{
    color = fixed4(0.4, 0.35, 0.3, 1.0);  // 地面の色
}
else if (distance > _PitRadius)
{
    // 穴の縁のグラデーション
    float edgeFade = (distance - _PitRadius) / _EdgeSoftness;
    color = lerp(pitColor, groundColor, edgeFade);
}
```

### ObstacleGenerator.cs の更新

#### CreatePit()の改善

```csharp
void CreatePit(int x, int y)
{
    // 円形の穴を作成
    GameObject pit = GameObject.CreatePrimitive(PrimitiveType.Quad);
    pit.transform.localScale = new Vector3(1f, 1f, 1f);  // フルサイズ
    
    // 新しいシェーダーパラメータ
    pitMaterial.SetColor("_CenterColor", new Color(0.01f, 0.01f, 0.01f, 1f));
    pitMaterial.SetColor("_EdgeColor", new Color(0.2f, 0.15f, 0.1f, 1f));  // 土色
    pitMaterial.SetFloat("_Depth", 0.85f);
    pitMaterial.SetFloat("_PitRadius", 0.45f);       // 円形の半径
    pitMaterial.SetFloat("_EdgeSoftness", 0.08f);    // 縁の柔らかさ
}
```

#### はしご設置機能

```csharp
public void PlaceLadderOnPit(int x, int y)
{
    // 視覚的なはしごを作成
    GameObject ladder = GameObject.CreatePrimitive(PrimitiveType.Cube);
    ladder.transform.localScale = new Vector3(0.3f, 0.05f, 0.8f);  // 横長の木材
    
    Material ladderMaterial = new Material(Shader.Find("Standard"));
    ladderMaterial.color = new Color(0.6f, 0.4f, 0.2f);  // 木の色
    
    // 穴のColliderを削除して通過可能に
    Transform blocker = pit.transform.Find($"PitBlocker_({x},{y})");
    if (blocker != null)
    {
        Destroy(blocker.gameObject);
    }
}
```

#### 穴の通過判定

```csharp
public bool CanPassThroughPit(int x, int y)
{
    // はしごを持っているかチェック
    if (ItemManager.Instance != null)
    {
        return ItemManager.Instance.HasLadder();
    }
    return false;
}
```

### ItemManager.cs の更新

#### 初期設定

```csharp
[Header("Item Counts")]
public int torchCount = 50;  // たいまつ
public int ladderCount = 5;  // はしご（初期5個）
```

#### はしご使用

```csharp
public void UseLadder()
{
    if (ladderCount <= 0)
    {
        Debug.Log("はしごがありません！");
        return;
    }
    
    Vector2Int playerPos = playerController.GetGridPosition();
    
    // 足元が穴かチェック
    if (ObstacleGenerator.Instance.IsPit(playerPos.x, playerPos.y))
    {
        ObstacleGenerator.Instance.PlaceLadderOnPit(playerPos.x, playerPos.y);
        ladderCount--;
        
        // ターンを消費
        TurnManager.Instance.PlayerAction();
        
        UpdateUI();
    }
    else
    {
        Debug.Log("ここには穴がありません！");
    }
}

public bool HasLadder()
{
    return ladderCount > 0;
}
```

### PlayerController.cs の更新

#### 穴の通過チェック

```csharp
if (ObstacleGenerator.Instance.IsPit(newGridPos.x, newGridPos.y))
{
    // はしごを持っているかチェック
    bool canPass = ObstacleGenerator.Instance.CanPassThroughPit(newGridPos.x, newGridPos.y);
    if (!canPass)
    {
        Debug.Log("穴によって移動がブロックされました！（はしごがGキーで設置可能）");
        return;
    }
}
```

## 視覚的な変化

### 穴のデザイン比較

#### 修正前（四角形）
```
┌─────────┐
│░░░░░░░░░│
│░▒▒▒▒▒▒░│  マス状
│░▒▓▓▓▒░│
│░▒▒▒▒▒▒░│
│░░░░░░░░░│
└─────────┘
```

#### 修正後（円形）
```
┌─────────┐
│         │
│   ●●●   │  円形
│  ●●●●●  │  中心が暗い
│   ●●●   │  土色の縁
│         │
└─────────┘
```

### はしごの表示

```
穴にはしごを設置:

┌─────────┐
│   ●●●   │
│  ●╔═╗●  │  ← はしご（茶色）
│ ●●║ ║●● │
│  ●╚═╝●  │
│   ●●●   │
└─────────┘
```

## ゲームプレイへの影響

### 穴の戦略性

1. **障害物として**
   - 移動を制限する
   - ルート選択を強制

2. **はしごの活用**
   - 限られたはしご（5個）を戦略的に使用
   - どの穴にはしごをかけるか考える必要がある

3. **リスク管理**
   - はしごを使い切ると穴を越えられない
   - 退路確保のためにはしごを残す戦略も

### 使用シナリオ

#### シナリオ1: ショートカット
```
プレイヤー   壁   穴   ゴール
    P       ████  ●    🏁

はしごを使って穴を渡り、ゴールへのショートカット
```

#### シナリオ2: 退路確保
```
        穴   モンスター
        ●      👾
        
プレイヤー
    P

はしごで穴を渡って逃げ道を確保
```

#### シナリオ3: アイテム回収
```
    アイテム
      💎
      ●   ← 穴
      
    P

はしごを使って穴を越えてアイテムを取る
```

## 操作方法

### キーバインド

| キー | 機能 | 説明 |
|-----|------|------|
| **G** | はしご設置 | 足元の穴にはしごを設置 |
| **C** | たいまつ設置 | 現在位置にたいまつを設置 |

### 使い方

1. **穴の上に移動しようとする**
   - 「穴によって移動がブロックされました」と表示

2. **Gキーを押してはしごを設置**
   - 「はしごを設置しました。残り: X個」と表示
   - はしごが穴の上に表示される
   - ターンを1消費

3. **穴の上を移動**
   - はしごがあるので通過可能

## カスタマイズ

### 穴の見た目を調整

ObstacleGenerator.cs の CreatePit():

```csharp
// より暗い穴
pitMaterial.SetColor("_CenterColor", new Color(0, 0, 0, 1f));  // 真っ黒
pitMaterial.SetFloat("_Depth", 0.95f);  // より深く

// より小さい穴
pitMaterial.SetFloat("_PitRadius", 0.35f);  // 小さめ

// よりソフトな縁
pitMaterial.SetFloat("_EdgeSoftness", 0.12f);  // ぼかし多め
```

### はしごの初期所持数を変更

ItemManager.cs:

```csharp
public int ladderCount = 10;  // 5 → 10 に変更
```

### はしごの見た目を変更

ObstacleGenerator.cs の PlaceLadderOnPit():

```csharp
// より太いはしご
ladder.transform.localScale = new Vector3(0.5f, 0.05f, 0.9f);

// より明るい色
ladderMaterial.color = new Color(0.8f, 0.6f, 0.3f);  // 明るい木の色
```

## トラブルシューティング

### 穴が円形に見えない

**原因:** シェーダーが正しく読み込まれていない

**解決方法:**
1. `Assets → Refresh`
2. Unityを再起動
3. `Library/ShaderCache` を削除して再起動

### はしごが使えない

**原因1:** 足元に穴がない
- 穴の上に移動してからGキーを押す

**原因2:** はしごを使い切った
- `ItemManager.ladderCount` を確認
- Inspectorで増やすことも可能

### はしごを設置しても穴を通過できない

**原因:** Colliderが残っている

**デバッグ:**
1. Hierarchyで穴を探す
2. `PitBlocker_(x,y)` が削除されているか確認
3. 削除されていなければ手動で削除

## まとめ

### 実装された機能

✅ 円形の穴デザイン
✅ より立体的で穴らしい表現
✅ はしごシステムの完全実装
✅ 初期5個のはしご所持
✅ Gキーではしご設置
✅ はしごを設置すると穴を通過可能

### ゲームプレイの改善

✅ 穴が視覚的に分かりやすい
✅ はしごによる戦略性の向上
✅ リソース管理の要素追加
✅ より多様なルート選択

プレイヤーは限られたはしごをどこで使うか、戦略的に考える必要があります！🪜🕳️
