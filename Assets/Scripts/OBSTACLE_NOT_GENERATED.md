# 障害物が生成されない問題の解決方法

## 問題: シーンに障害物が見つからない

障害物（壊せない壁と穴）が生成されていない場合、以下の手順で原因を特定して修正します。

## ステップ1: ObstacleGeneratorの存在確認

### 確認方法

1. **Hierarchyを確認**
   - シーンに「ObstacleGenerator」という名前のGameObjectがあるか確認
   - ない場合は次のステップへ

### 解決方法: ObstacleGeneratorを追加

1. **空のGameObjectを作成**
   - Hierarchy で右クリック → `Create Empty`
   - 名前を「ObstacleGenerator」に変更

2. **スクリプトをアタッチ**
   - ObstacleGenerator.cs を探す
   - GameObject にドラッグ&ドロップ

3. **Inspector で確認**
   - `Unbreakable Wall Chance`: 0.08 (8%)
   - `Pit Chance`: 0.05 (5%)
   - これらが0になっていないことを確認

4. **ゲームを実行**
   - コンソールで以下のログが出るか確認:
   ```
   ObstacleGenerator initialized
   ===== Generating obstacles =====
   Obstacles generated: X walls, Y pits
   ```

## ステップ2: 診断ツールを使用

### ObstacleDiagnostics.cs をアタッチ

1. **空のGameObjectを作成**
   - Hierarchy で右クリック → `Create Empty`
   - 名前を「ObstacleDiagnostics」に変更

2. **スクリプトをアタッチ**
   - ObstacleDiagnostics.cs をドラッグ&ドロップ

3. **ゲームを実行**
   - 2秒後に自動的に診断が実行される
   - または **Oキー** を押して手動で診断

### 診断結果の見方

#### 正常な場合:
```
━━━━━ 障害物システム診断開始 ━━━━━
✓ ObstacleGenerator が見つかりました
  - 壊せない壁の確率: 8%
  - 穴の確率: 5%
✓ MazeGenerator が見つかりました (サイズ: 20x20)
━━━━━ 障害物の数 ━━━━━
  壊せない壁: 12個
  穴: 8個
✓ 障害物が生成されています
```

#### 異常な場合:
```
❌ ObstacleGenerator が見つかりません！
   解決方法: 空のGameObjectを作成し、ObstacleGenerator.csをアタッチしてください
```

## ステップ3: よくある原因と解決方法

### 原因1: ObstacleGeneratorがシーンにない

**症状:**
- Hierarchy に ObstacleGenerator がない
- コンソールに「ObstacleGenerator initialized」が出ない

**解決方法:**
- ステップ1の手順に従ってObstacleGeneratorを追加

### 原因2: 生成確率が0%

**症状:**
- ObstacleGenerator は存在する
- コンソールに「Obstacles generated: 0 walls, 0 pits」と表示

**解決方法:**
1. Hierarchy で ObstacleGenerator を選択
2. Inspector で確認:
   - `Unbreakable Wall Chance` が 0 になっていないか
   - `Pit Chance` が 0 になっていないか
3. 値を調整:
   - `Unbreakable Wall Chance`: 0.08 (推奨)
   - `Pit Chance`: 0.05 (推奨)

### 原因3: 生成タイミングが早すぎる

**症状:**
- コンソールに「MazeGenerator not found!」と表示
- 障害物が生成されない

**解決方法:**
ObstacleGenerator.cs の生成遅延時間を増やす:

```csharp
void Start()
{
    // 変更前
    Invoke("GenerateObstacles", 0.5f);
    
    // 変更後
    Invoke("GenerateObstacles", 1.0f);  // 1秒に変更
}
```

### 原因4: マップが小さすぎる

**症状:**
- マップサイズが非常に小さい（5x5以下）
- 障害物が生成されない or 非常に少ない

**解決方法:**
1. MazeGenerator の設定を確認
2. `width` と `height` を 20x20 以上に設定

### 原因5: すべてのマスがブロックで埋まっている

**症状:**
- マップ全体がブロックで覆われている
- 障害物を配置する空きスペースがない

**解決方法:**
1. MazeGenerator の設定を確認
2. `bombDensity` が高すぎないか確認（推奨: 0.15-0.25）

## ステップ4: 手動で障害物を確認

### Hierarchy で検索

1. **Hierarchy の検索ボックスに入力:**
   - `UnbreakableWall` と入力
   - 見つかった数を確認

2. **同様に穴を検索:**
   - `Pit` と入力
   - 見つかった数を確認

### Scene ビューで確認

1. **Scene タブを開く**
2. **カメラを真上から見る:**
   - Scene ビューで `Y` キーを押す
   - または手動でカメラを回転

3. **障害物を探す:**
   - **壊せない壁**: 暗い青灰色の立方体
   - **穴**: 黒い円形の平面

## ステップ5: 強制的に障害物を生成

診断の結果、ObstacleGeneratorが存在するのに障害物が生成されない場合は、以下の方法で強制生成できます:

### コンソールからスクリプトを実行

Unityエディタで、以下のコマンドを実行:

```csharp
// Window > General > Console を開く
// 以下のコードを実行（Playモード中）
ObstacleGenerator.Instance.Invoke("GenerateObstacles", 0);
```

または、Debug.Logで確認:

```csharp
Debug.Log(ObstacleGenerator.Instance != null ? "存在する" : "存在しない");
```

## トラブルシューティングチェックリスト

以下の項目をすべて確認してください:

- [ ] ObstacleGenerator がシーンに存在する
- [ ] ObstacleGenerator.cs がアタッチされている
- [ ] `Unbreakable Wall Chance` が 0 より大きい
- [ ] `Pit Chance` が 0 より大きい
- [ ] MazeGenerator が正常に動作している
- [ ] マップサイズが十分に大きい（20x20以上推奨）
- [ ] タグが正しく設定されている（UnbreakableWall, Pit）
- [ ] コンソールにエラーが出ていない

## デバッグ情報の出力

より詳細な情報を得るために、ObstacleGenerator.cs に以下を追加:

```csharp
void GenerateObstacles()
{
    Debug.Log($"<color=cyan>マップサイズ: {mazeGenerator.width}x{mazeGenerator.height}</color>");
    Debug.Log($"<color=cyan>総マス数: {mazeGenerator.width * mazeGenerator.height}</color>");
    
    int totalAttempts = 0;
    int wallsCreated = 0;
    int pitsCreated = 0;
    
    for (int x = 0; x < mazeGenerator.width; x++)
    {
        for (int y = 0; y < mazeGenerator.height; y++)
        {
            totalAttempts++;
            
            // 既存のコード...
        }
    }
    
    Debug.Log($"<color=cyan>試行回数: {totalAttempts}</color>");
    Debug.Log($"<color=cyan>壁生成: {wallsCreated}, 穴生成: {pitsCreated}</color>");
}
```

## まとめ

### クイック修正手順

1. **ObstacleDiagnostics.cs をシーンに追加**
2. **ゲームを実行**
3. **Oキー を押して診断**
4. **診断結果に従って修正**

### 最も一般的な解決方法

**シーンにObstacleGeneratorを追加:**
1. Hierarchy → 右クリック → Create Empty
2. 名前を「ObstacleGenerator」に変更
3. ObstacleGenerator.cs をドラッグ&ドロップ
4. ゲームを実行

これで障害物が正常に生成されるはずです！🎉
