# 障害物システム - 壊せない壁と穴

## 概要
マップにランダムに配置される2種類の障害物を実装しました：
1. **壊せない壁** - 通過も破壊もできない障害物
2. **穴** - 通過できない（はしごがあれば将来的に通過可能）

## 実装されたファイル

### 新規作成
- **Pit.shader** - 穴の視覚的表現用シェーダー

### 更新
- **ObstacleGenerator.cs** - 障害物の生成と管理
- **PlayerDig.cs** - 壊せない壁と穴の選択禁止
- **PlayerController.cs** - 移動時の衝突判定

## 障害物の詳細

### 壊せない壁

#### 視覚的特徴
- **色**: 暗い青灰色（0.15, 0.15, 0.2）
- **質感**: メタリック（金属的）で硬い
- **装飾**: 上部に小さな暗い装飾
- **高さ**: 1.5ユニット（通常の壁と同じ）

#### 動作
- プレイヤーは通過できない
- 破壊できない（選択不可）
- モンスターも通過できない
- 視界を遮る

#### 生成確率
- デフォルト: 8%（各空きマスごと）
- 調整可能: Inspector で `unbreakableWallChance` を変更

### 穴

#### 視覚的特徴
- **形状**: 水平な円形の平面
- **グラデーション**: 中心が暗く、端に向かって明るくなる
  - 中心色: ほぼ黒（0.02, 0.02, 0.02）
  - 端の色: 暗い灰色（0.15, 0.15, 0.15）
- **深さ**: 0.7（設定可能）
- **エフェクト**: 放射状のグラデーション

#### 動作
- プレイヤーは通過できない（現在）
- はしごがあれば通過可能（将来実装）
- 破壊できない（選択不可）
- 視界は通る（上から見える）

#### 生成確率
- デフォルト: 5%（各空きマスごと）
- 調整可能: Inspector で `pitChance` を変更

## 技術的な実装

### 穴のシェーダー（Pit.shader）

```hlsl
Shader "Custom/Pit"
{
    Properties
    {
        _CenterColor ("Center Color", Color) = (0, 0, 0, 1)
        _EdgeColor ("Edge Color", Color) = (0.1, 0.1, 0.1, 1)
        _Depth ("Depth", Range(0, 1)) = 0.5
        _Radius ("Radius", Range(0, 1)) = 0.8
    }
    
    // 放射状のグラデーションを計算
    float distance = length(centered);
    float gradient = smoothstep(0.0, _Radius, distance);
    color = lerp(_CenterColor, _EdgeColor, gradient);
}
```

#### パラメータ
- **_CenterColor**: 穴の中心の色
- **_EdgeColor**: 穴の端の色
- **_Depth**: 深さの効果（0-1）
- **_Radius**: グラデーションの範囲（0-1）

### 障害物の生成ロジック

```csharp
void GenerateObstacles()
{
    for (int x = 0; x < width; x++)
    {
        for (int y = 0; y < height; y++)
        {
            // 既にブロックがある場所はスキップ
            if (existingBlock != null) continue;
            
            // プレイヤーとゴールの近くはスキップ
            if (Distance(pos, playerPos) < 3f) continue;
            if (Distance(pos, goalPos) < 3f) continue;
            
            // ランダム生成
            float roll = Random.value;
            if (roll < unbreakableWallChance)
            {
                CreateUnbreakableWall(x, y);
            }
            else if (roll < unbreakableWallChance + pitChance)
            {
                CreatePit(x, y);
            }
        }
    }
}
```

### 配置ルール

1. **既存のブロック** - ブロックがある場所には配置しない
2. **プレイヤー周辺** - 開始地点から3マス以内には配置しない
3. **ゴール周辺** - ゴールから3マス以内には配置しない
4. **モンスター位置** - モンスターがいる場所には配置しない

## 使用方法

### Inspector での設定

1. **ObstacleGenerator を見つける**
   - Hierarchy で "ObstacleGenerator" を検索

2. **生成確率を調整**
   - `Unbreakable Wall Chance`: 0.0 - 0.3（デフォルト: 0.08）
   - `Pit Chance`: 0.0 - 0.3（デフォルト: 0.05）

### ゲーム内での確認

1. **ゲームを開始**
2. **コンソールログを確認:**
   ```
   Obstacles generated: X walls, Y pits
   Unbreakable wall created at (x, y)
   Pit created at (x, y)
   ```

3. **視覚的に確認:**
   - 壊せない壁: 暗い青灰色で上部に装飾
   - 穴: 黒い円形で中心が暗い

## トラブルシューティング

### 穴が表示されない

**原因1**: シェーダーが見つからない
```
Pit shader not found, using fallback color
```
**解決方法:**
1. `Assets/Shaders/Pit.shader` が存在するか確認
2. `Assets → Refresh` を実行
3. Unityを再起動

**原因2**: 生成確率が0
- Inspector で `Pit Chance` を確認
- 0より大きい値に設定（推奨: 0.05）

### 壊せない壁が破壊できてしまう

**原因**: タグが設定されていない
**解決方法:**
1. `Edit → Project Settings → Tags and Layers`
2. "UnbreakableWall" タグを追加
3. "Pit" タグを追加

### 障害物が全く生成されない

**確認事項:**
1. ObstacleGenerator が有効化されているか
2. MazeGenerator が正常に動作しているか
3. コンソールにエラーが出ていないか

**解決方法:**
```csharp
// ObstacleGenerator.cs の Start() で
Invoke("GenerateObstacles", 0.5f);  // 0.5秒後に生成
```

遅延時間を増やす: `Invoke("GenerateObstacles", 1.0f);`

## カスタマイズ

### 穴の見た目を変更

Inspector で穴のマテリアルを選択して調整:
- **Center Color**: より暗く → (0, 0, 0)
- **Edge Color**: より明るく → (0.3, 0.3, 0.3)
- **Depth**: より深く → 0.9
- **Radius**: より急なグラデーション → 0.6

### 壁の見た目を変更

`ObstacleGenerator.cs` の `CreateUnbreakableWall()`:
```csharp
// 色を変更
wallMaterial.color = new Color(0.3f, 0.1f, 0.1f);  // 赤みがかった色

// 質感を変更
wallMaterial.SetFloat("_Metallic", 0.8f);  // よりメタリック
wallMaterial.SetFloat("_Glossiness", 0.3f);  // より粗い
```

### 生成数を調整

Inspector で確率を変更:
- **より多く**: 0.15（15%）
- **標準**: 0.08（8%）
- **少なく**: 0.03（3%）
- **なし**: 0.0（0%）

または、コードで直接変更:
```csharp
public float unbreakableWallChance = 0.15f;  // 15%
public float pitChance = 0.10f;  // 10%
```

## 将来の拡張

### はしごとの連携（計画中）

```csharp
if (ObstacleGenerator.Instance.IsPit(x, y))
{
    if (ItemManager.Instance.HasLadder())
    {
        // はしごを使って穴を渡る
        ItemManager.Instance.UseLadder(x, y);
        // 移動を許可
    }
    else
    {
        // 移動をブロック
        Debug.Log("はしごが必要！");
    }
}
```

### 特殊な穴の種類

- **溶岩の穴**: ダメージを受ける
- **氷の穴**: 滑る
- **深い穴**: はしごでも渡れない

### 破壊可能な壁

- **ひび割れた壁**: 複数回攻撃で破壊可能
- **爆弾で破壊**: 特定のアイテムで破壊

## デバッグ

### コンソールログ

```
ObstacleGenerator initialized
===== Generating obstacles =====
Unbreakable wall created at (5, 3)
Pit created at (8, 7)
Obstacles generated: 12 walls, 8 pits
```

### 位置の確認

Hierarchy で障害物を選択:
- 名前: `UnbreakableWall_(x,y)` または `Pit_(x,y)`
- Position: (x, height, y)

### Inspector での確認

ObstacleGenerator を選択:
- `obstacles` Dictionary: 配置された障害物のリスト
- `obstacleObjects` Dictionary: 実際のGameObject

## まとめ

この実装により、マップに戦略的な要素が追加されました：

✅ 壊せない壁で通路をブロック
✅ 穴で移動を制限
✅ はしごとの将来的な連携
✅ カスタマイズ可能な生成確率
✅ 視覚的に区別しやすいデザイン

プレイヤーは障害物を考慮してルートを計画する必要があり、ゲームの戦略性が向上しました！
