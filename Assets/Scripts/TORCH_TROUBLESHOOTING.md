# たいまつの視界が機能しない問題のトラブルシューティング

## 問題の症状
たいまつを設置しても、プレイヤーの視界（Fog of War）にたいまつの周囲が明るくならない。

## 診断手順

### ステップ1: 診断スクリプトを使用

1. **FogOfWarDiagnostics.cs を空のGameObjectにアタッチ**
   - Hierarchy で右クリック → Create Empty
   - 名前を "FogOfWarDiagnostics" に変更
   - FogOfWarDiagnostics.cs をドラッグ&ドロップ

2. **ゲームを実行して診断情報を確認**
   - 画面左上に診断情報が表示される
   - **Tキー**: 診断情報の表示/非表示
   - **Dキー**: 現在の状態を診断

3. **コンソールログを確認**
   - 緑のメッセージ: 正常
   - 黄色のメッセージ: 警告
   - 赤のメッセージ: エラー

### ステップ2: よくある問題と解決方法

#### 問題A: シェーダーが見つからない

**症状:**
```
診断: CircularFogシェーダーが見つかりません！
```

**解決方法:**
1. `Assets/Shaders/CircularFog.shader` が存在するか確認
2. シェーダーファイルをクリックして、Inspectorで `Shader "Custom/CircularFog"` になっているか確認
3. Unityエディタで `Assets → Refresh` を実行
4. シェーダーが壊れている場合は再作成

#### 問題B: Torchタグが未登録

**症状:**
```
診断: Torchタグが未登録です
```

**解決方法:**
1. `Tools → Setup Torch Tag` を実行
2. または手動で: `Edit → Project Settings → Tags and Layers` で "Torch" タグを追加

#### 問題C: たいまつが検出されない

**症状:**
```
診断: たいまつが見つかりません（まだ設置されていない）
```

**確認事項:**
- ゲーム中に **Cキー** でたいまつを設置しましたか？
- たいまつオブジェクトに "Torch" タグが設定されていますか？
- ItemManager が正しく動作していますか？

#### 問題D: シェーダープロパティが設定されない

**症状:**
```
_TorchCount の取得に失敗
```

**原因:**
シェーダーが正しくコンパイルされていない可能性があります。

**解決方法:**
1. **シェーダーキャッシュをクリア:**
   - Unityエディタを閉じる
   - プロジェクトフォルダの `Library/ShaderCache` を削除
   - Unityを再起動

2. **シェーダーを再インポート:**
   - `CircularFog.shader` を右クリック
   - `Reimport` を選択

3. **シェーダーのコンパイルエラーを確認:**
   - Console で Shader エラーを確認
   - `#pragma target 3.0` が含まれているか確認

#### 問題E: FogOfWarが初期化されない

**症状:**
```
FogOfWar: 初期化タイムアウト - プレイヤーが見つかりませんでした
```

**解決方法:**
1. プレイヤーオブジェクトに "Player" タグが設定されているか確認
2. プレイヤーがシーン内に存在するか確認
3. FogOfWar の `maxInitializationTime` を増やす（デフォルト5秒）

### ステップ3: 手動でのシェーダー確認

#### 方法1: FogPlane のマテリアルを確認

1. **ゲーム実行中に Hierarchy で "FogPlane" を探す**
2. **Inspector で Material を確認:**
   - Shader: "Custom/CircularFog" になっているか？
   - _TorchCount が表示されているか？
   - _TorchPositions が表示されているか？

3. **_TorchCount の値を手動で変更してテスト:**
   - 1 に設定
   - 霧が変化するか確認

#### 方法2: シェーダーコードを確認

`CircularFog.shader` を開いて以下を確認:

1. **配列の宣言:**
```hlsl
int _TorchCount;
float4 _TorchPositions[20];
```

2. **ループ処理:**
```hlsl
for (int j = 0; j < _TorchCount && j < 20; j++)
{
    float2 torchPos = _TorchPositions[j].xy;
    float torchAlpha = CalculateAlphaForPosition(pixelPos, torchPos);
    alpha = min(alpha, torchAlpha);
}
```

3. **#pragma target 3.0 が含まれているか:**
```hlsl
#pragma target 3.0
```

これがないと、古いGPUで配列がサポートされない可能性があります。

### ステップ4: デバッグログの読み方

#### 正常な起動ログ:
```
FogOfWar: プレイヤーの生成を待っています...
FogOfWar: プレイヤーを発見！(0.12秒後) - playerPrefab
✓ CircularFogシェーダーが見つかりました
✓ FogPlane Material: Custom/CircularFog
✓ 正しいシェーダーが適用されています
FogOfWar: たいまつプロパティを初期化しました
FogOfWar: 円形霧シェーダー適用完了（たいまつサポート有効）
```

#### たいまつ設置時のログ:
```
Torch placed at (5, 3) - Vision Range: 2.5 units (周囲2マス分)
FogOfWar: 1個のたいまつを検出しました
  Torch 0: (5, 3)
```

### ステップ5: 最終手段

上記すべてを試しても解決しない場合:

#### オプションA: シェーダーを再作成
1. `CircularFog.shader` を削除
2. 新しく作成（この文書の最後に完全なコードあり）
3. Unityを再起動

#### オプションB: 簡易デバッグ版を使用

FogOfWar.cs の `CreateFogPlane()` で以下を追加:

```csharp
// デバッグ: シェーダーなしのテスト
if (Input.GetKey(KeyCode.LeftShift))
{
    fogMaterial = new Material(Shader.Find("Unlit/Color"));
    fogMaterial.color = new Color(0, 0, 0, 0.5f);
    Debug.Log("デバッグモード: 簡易Fogを使用");
}
```

これで、Shift キーを押しながら起動すると、シェーダーなしでFogが機能するか確認できます。

## 完全なシェーダーコード（参考用）

問題が解決しない場合は、以下の完全なシェーダーコードと置き換えてください:

```hlsl
Shader "Custom/CircularFog"
{
    Properties
    {
        _PlayerPos ("Player Position", Vector) = (0, 0, 0, 0)
        _VisionRadius ("Vision Radius", Float) = 2.5
        _FadeWidth ("Fade Width", Float) = 1.2
        _FogColor ("Fog Color", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            float2 _PlayerPos;
            float _VisionRadius;
            float _FadeWidth;
            float4 _FogColor;
            int _TorchCount;
            float4 _TorchPositions[20];

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float CalculateAlphaForPosition(float2 pixelPos, float2 lightPos)
            {
                float distance = length(pixelPos - lightPos);
                float innerRadius = _VisionRadius - _FadeWidth;
                
                if (distance <= innerRadius)
                {
                    return 0.0;
                }
                else if (distance <= _VisionRadius)
                {
                    float fadeRatio = (distance - innerRadius) / _FadeWidth;
                    fadeRatio = fadeRatio * fadeRatio;
                    return fadeRatio;
                }
                else
                {
                    return 1.0;
                }
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 pixelPos = i.worldPos.xz;
                float alpha = CalculateAlphaForPosition(pixelPos, _PlayerPos);
                
                for (int j = 0; j < _TorchCount && j < 20; j++)
                {
                    float2 torchPos = _TorchPositions[j].xy;
                    float torchAlpha = CalculateAlphaForPosition(pixelPos, torchPos);
                    alpha = min(alpha, torchAlpha);
                }
                
                return float4(_FogColor.rgb, alpha);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Transparent"
}
```

## サポート

それでも問題が解決しない場合は、以下の情報を収集してください:

1. Unity バージョン
2. グラフィックスAPI (Edit → Project Settings → Player → Graphics APIs)
3. コンソールログ全体
4. 診断スクリプトの出力
5. FogPlane の Inspector スクリーンショット

これらの情報があれば、より詳細な診断が可能です。
