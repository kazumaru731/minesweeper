# たいまつとはしごシステムの実装ガイド

## 概要
このドキュメントでは、マインスイーパー×迷路×ローグライクゲームに追加された「たいまつ」と「はしご」システムの実装について説明します。

## 実装されたスクリプト

### 1. ItemManager.cs
プレイヤーのアイテム管理を行うメインクラスです。

**主な機能:**
- たいまつとはしごの所持数管理
- キー入力によるアイテム使用
- アイテムの設置処理
- UIの更新

**重要な設定:**
- `torchCount`: たいまつの初期所持数（デフォルト: 50個）
- `ladderCount`: はしごの初期所持数（デフォルト: 0個）
- `torchKey`: たいまつ使用キー（デフォルト: C）
- `ladderKey`: はしご使用キー（デフォルト: G）

### 2. Torch.cs
たいまつの動作を制御するクラスです。

**主な機能:**
- 周囲1マスを照らす光源の生成
- 炎のゆらぎエフェクト
- FogOfWarの解除

**特徴:**
- プレイヤーやモンスターは物理的に接触しない（Collider無効）
- 設置された位置から移動しない
- Point Lightを使用した照明効果

### 3. Ladder.cs
はしごの動作を制御するクラス（将来の穴システム用）。

**主な機能:**
- はしごの向き管理（水平方向）
- 移動可能方向の判定

**注意:**
- 現在は穴システムが未実装のため、使用機能は未完成です
- 将来的に穴と組み合わせて使用されます

### 4. ItemPrefabCreator.cs
たいまつとはしごのビジュアルを動的に生成するヘルパークラスです。

**主な機能:**
- たいまつのプロシージャル生成
- はしごのプロシージャル生成

### 5. PlayerStatusUI.cs（更新）
プレイヤーのステータスUIにアイテム表示を追加しました。

**追加された表示:**
- 🔥: たいまつの所持数
- 🪜: はしごの所持数

## セットアップ手順

### 1. PlayerPrefabにItemManagerを追加

1. Unity エディタでプロジェクトを開く
2. `Assets/Prefab/playerPrefab.prefab` を選択
3. Inspector で「Add Component」をクリック
4. 「ItemManager」を検索して追加
5. ItemManager の設定:
   - Torch Count: 50
   - Ladder Count: 0
   - Torch Key: C
   - Ladder Key: G
   - Torch Prefab: (オプション - 空欄でも動的生成される)
   - Ladder Prefab: (オプション - 空欄でも動的生成される)

### 2. Torchタグの作成

1. Unity エディタのメニューから「Edit > Project Settings」を開く
2. 「Tags and Layers」セクションを選択
3. 「Tags」の「+」ボタンをクリック
4. 新しいタグ名に「Torch」と入力して保存

### 3. テスト

1. GameScene を開いて実行
2. ゲーム中に「C」キーを押してたいまつを設置
3. たいまつが設置され、周囲が明るくなることを確認
4. UIに所持数が表示されることを確認

## 使用方法

### たいまつの使用
1. ゲーム中に「C」キーを押す
2. プレイヤーの現在位置にたいまつが設置される
3. たいまつは周囲2マス（プレイヤーの視界と同じ範囲）を照らす
4. 所持数が1つ減る
5. ターンが消費される

### はしごの使用（将来実装）
1. ゲーム中に「G」キーを押す
2. 穴の前でGキーを押すと、はしごが設置される（予定）
3. はしごは水平方向にのみ移動可能（予定）

## 技術的な詳細

### たいまつの照明システム
- Point Lightコンポーネントを使用
- 光の範囲: **2.5 units（周囲2マス分、プレイヤーの視界と同じ）**
- 光の色: 暖色系（オレンジ）
- 炎のゆらぎ: Perlin Noiseを使用した動的な強度変化
- ソフトシャドウ: 自然な影の表現

### FogOfWarとの連携
- たいまつ設置時に周囲1マスのFogOfWarを解除
- RevealTile()メソッドを使用して視界を確保

### ターンシステムとの連携
- たいまつ使用時にTurnManager.PlayerAction()を呼び出し
- 敵のターンが実行される

## トラブルシューティング

### たいまつが設置できない
- ItemManagerがPlayerPrefabに追加されているか確認
- たいまつの所持数が0以上か確認
- TurnManagerが正しく初期化されているか確認

### たいまつが表示されない
- Torchタグが作成されているか確認
- Lightコンポーネントが正しく追加されているか確認
- カメラの設定を確認

### UIにアイテム数が表示されない
- PlayerStatusUIが正しく初期化されているか確認
- ItemManager.Instance が null でないか確認

## 今後の拡張予定

1. **穴システムの実装**
   - 穴の生成と配置
   - はしごとの連携
   - 移動制限の実装

2. **アイテムショップの実装**
   - コインによるたいまつ購入
   - はしご購入
   - 価格バランス調整

3. **追加アイテム**
   - 爆弾: 広範囲のブロック破壊
   - 地図: マップの一部を明らかにする
   - ポーション: HP回復

## コード例

### たいまつを動的に追加する例
```csharp
// ItemManagerから直接追加
ItemManager.Instance.AddTorch(10);

// プログラムから設置
Vector2Int pos = new Vector2Int(5, 5);
// 内部的にPlaceTorch()が呼ばれる
```

### はしごの向きを設定する例（将来）
```csharp
Ladder ladder = ladderObject.GetComponent<Ladder>();
ladder.SetDirection(Vector2Int.up); // 縦向き
```

## 関連ファイル

- `Assets/Scripts/ItemManager.cs`
- `Assets/Scripts/Torch.cs`
- `Assets/Scripts/Ladder.cs`
- `Assets/Scripts/ItemPrefabCreator.cs`
- `Assets/Scripts/PlayerStatusUI.cs`

## 変更履歴

- 2025/01/13: 初版作成
  - たいまつシステム実装
  - はしご基本機能実装（穴システムは未実装）
  - UI表示追加
