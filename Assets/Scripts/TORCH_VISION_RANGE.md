# たいまつの視界範囲の設定

## 概要
たいまつは**プレイヤーの視界と同じ範囲（周囲2マス分）**を照らすように設定されています。

## 技術的な詳細

### 視界範囲の設定

たいまつの照明範囲は `Torch.cs` で以下のように設定されています：

```csharp
public float lightRadius = 2.5f;  // 照明範囲（プレイヤーの視界と同じ、周囲2マス分）
public float lightIntensity = 3.5f;  // 光の強度（範囲が広いので強めに設定）
torchLight.range = lightRadius * 2.5f;  // 2.5 * 2.5 = 6.25 units
```

### FogOfWar との連携

プレイヤーの視界範囲は `FogOfWar.cs` で設定されています：

```csharp
public float visionRange = 2.5f;  // プレイヤーの視界範囲
public float fadeDistance = 1.2f;  // フェード距離
```

たいまつも**同じ値**（2.5f）を使用しているため、プレイヤーがいなくても、たいまつの周囲は同じように明るく照らされます。

## 視界範囲の可視化

```
グリッド表示（1マス = 1 unit）

       -2  -1   0  +1  +2
    +2 [ ][ ][ ][ ][ ]
    +1 [ ][▓][▓][▓][ ]
     0 [ ][▓][🔥][▓][ ]  ← たいまつ（中心）
    -1 [ ][▓][▓][▓][ ]
    -2 [ ][ ][ ][ ][ ]

凡例：
  🔥 = たいまつ（中心）
  ▓  = 完全に照らされる範囲（周囲2マス）
  [ ] = フェードアウト範囲（徐々に暗くなる）
```

### 照明の特徴

1. **中心（たいまつの位置）**: 最も明るい
2. **周囲1マス**: 非常に明るい
3. **周囲2マス**: 明るい（プレイヤーの視界と同等）
4. **周囲2マス以降**: 徐々にフェードアウト

## カスタマイズ方法

### たいまつの照明範囲を変更したい場合

1. **Unity エディタで Torch Prefab を開く**
2. **Torch コンポーネントを選択**
3. **Light Settings を調整：**
   - `Light Radius`: 照明範囲（デフォルト: 2.5）
   - `Light Intensity`: 光の強度（デフォルト: 3.5）
   - `Fade Distance`: フェード距離（デフォルト: 1.2）

### プレイヤーと同じ視界を維持したい場合

`FogOfWar.cs` の `visionRange` を変更したら、`Torch.cs` の `lightRadius` も同じ値に変更してください。

## 光の品質設定

たいまつは高品質レンダリングを使用しています：

```csharp
torchLight.type = LightType.Point;  // ポイントライト（全方向に照らす）
torchLight.shadows = LightShadows.Soft;  // ソフトシャドウ（自然な見た目）
torchLight.renderMode = LightRenderMode.ForcePixel;  // ピクセル単位の高品質レンダリング
```

### 光の効果

- **炎のゆらぎ**: Perlin Noise を使用した動的な強度変化
- **ソフトシャドウ**: 壁や障害物による自然な影
- **暖色系の光**: オレンジ色（1f, 0.8f, 0.4f）で暖かい雰囲気

## パフォーマンスへの影響

### 最適化のヒント

1. **多数のたいまつを設置する場合**:
   - 光の強度を下げる
   - シャドウを無効化する: `torchLight.shadows = LightShadows.None;`

2. **パフォーマンス重視の設定**:
   ```csharp
   torchLight.renderMode = LightRenderMode.Auto;  // デフォルトに戻す
   torchLight.shadows = LightShadows.None;  // シャドウを無効化
   ```

3. **品質重視の設定**（現在の設定）:
   ```csharp
   torchLight.renderMode = LightRenderMode.ForcePixel;  // 高品質
   torchLight.shadows = LightShadows.Soft;  // ソフトシャドウ
   ```

## トラブルシューティング

### たいまつの光が弱い場合

`Torch.cs` の `lightIntensity` を増やしてください：
```csharp
public float lightIntensity = 4.5f;  // 5.0f まで上げても良い
```

### たいまつの光が強すぎる場合

`Torch.cs` の `lightIntensity` を減らしてください：
```csharp
public float lightIntensity = 2.5f;  // 2.0f まで下げても良い
```

### たいまつの範囲を変更したい場合

**周囲1マスにしたい場合**:
```csharp
public float lightRadius = 1.5f;  // 周囲1マス
torchLight.range = lightRadius * 2.5f;  // 1.5 * 2.5 = 3.75 units
```

**周囲3マスにしたい場合**:
```csharp
public float lightRadius = 3.5f;  // 周囲3マス
torchLight.range = lightRadius * 2.5f;  // 3.5 * 2.5 = 8.75 units
```

## まとめ

現在の設定では、たいまつは**プレイヤーの視界と完全に同じ範囲（周囲2マス分）**を照らします。これにより：

- ✅ プレイヤーがいない場所でも視界を確保できる
- ✅ 戦略的な配置で探索範囲を拡大できる
- ✅ モンスターの動きを遠くから観察できる
- ✅ 自然で美しい照明効果

たいまつを活用して、ダンジョン探索を有利に進めましょう！🔥
