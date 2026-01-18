# 障害物タグエラーの修正方法

## エラー内容
```
Tag: UnbreakableWall is not defined.
Tag: Pit is not defined.
```

このエラーは、Unityプロジェクトに「UnbreakableWall」と「Pit」タグが登録されていないために発生します。

## 自動修正（推奨）

Unityエディタで以下のメニューを実行してください：

1. **Tools → Setup Obstacle Tags** をクリック
2. コンソールに以下のメッセージが表示されれば成功:
   ```
   ✓ 'UnbreakableWall' タグを作成しました！
   ✓ 'Pit' タグを作成しました！
   ✓ 2個のタグを追加しました！
   ```

または、Unityエディタを再起動すると自動的にタグが作成されます。

## 手動修正

自動修正がうまくいかない場合は、以下の手順で手動でタグを追加してください：

### 手順：

1. **Unityエディタのメニューバーから：**
   - `Edit` → `Project Settings` を開く

2. **Tags and Layers を選択：**
   - 左側のメニューから `Tags and Layers` をクリック

3. **UnbreakableWall タグを追加：**
   - `Tags` セクションの `+` ボタンをクリック
   - 表示されたフィールドに `UnbreakableWall` と入力
   - Enter キーを押して保存

4. **Pit タグを追加：**
   - 再度 `+` ボタンをクリック
   - 表示されたフィールドに `Pit` と入力
   - Enter キーを押して保存

5. **確認：**
   - タグリストに「UnbreakableWall」と「Pit」が表示されていることを確認

## 修正後の確認

タグを作成したら、以下の手順でゲームをテストしてください：

1. **ゲームを開始**
2. **コンソールを確認:**
   ```
   Obstacles generated: X walls, Y pits
   UnbreakableWall created at (x, y)
   Pit created at (x, y)
   ```
3. **壊せない壁をクリック:**
   - 「この壁は壊せません！」と表示される
4. **穴をクリック:**
   - 「穴は選択できません！」と表示される

## トラブルシューティング

### タグを追加してもエラーが出る場合

1. **Unityエディタを完全に閉じる**
2. **プロジェクトを再度開く**
3. **スクリプトの再コンパイルを待つ**
4. **もう一度ゲームを実行**

### それでも解決しない場合

コンソールに以下の警告が表示されているはずです：
```
UnbreakableWallタグが未登録です。Tools > Setup Obstacle Tags を実行してください。
Pitタグが未登録です。Tools > Setup Obstacle Tags を実行してください。
```

この場合は、上記の手動修正の手順を再度実行してください。

## 技術的な説明

### 修正内容

修正後のコードは、タグが存在しない場合でもエラーで停止せず、警告メッセージを表示して続行します。

#### PlayerDig.cs の修正

```csharp
// 安全なタグチェック
bool isUnbreakableWall = false;
try
{
    isUnbreakableWall = hitObject.CompareTag("UnbreakableWall");
}
catch (UnityException)
{
    // タグが未登録の場合は名前でチェック
    isUnbreakableWall = hitObject.name.Contains("UnbreakableWall");
}
```

#### ObstacleGenerator.cs の修正

```csharp
// 安全なタグ設定
try
{
    wall.tag = "UnbreakableWall";
}
catch (UnityException)
{
    Debug.LogWarning("UnbreakableWallタグが未登録です。");
}
```

### ObstacleTagSetup.cs（新規作成）

自動的にタグを作成するエディタスクリプト：

```csharp
[MenuItem("Tools/Setup Obstacle Tags")]
public static void SetupObstacleTags()
{
    // UnbreakableWall と Pit タグを自動作成
}

[InitializeOnLoadMethod]
static void AutoSetupOnLoad()
{
    // エディタ起動時に自動実行
}
```

## ファイルの変更点

以下のファイルが修正されました：

1. **ObstacleTagSetup.cs**（新規作成）
   - エディタ起動時に自動的にタグを作成
   - メニューから手動でもタグを作成可能

2. **PlayerDig.cs**（修正）
   - タグエラーのハンドリングを追加
   - try-catchブロックで安全にタグを処理
   - タグが未登録でも名前でチェック

3. **ObstacleGenerator.cs**（修正）
   - タグ設定時のエラーハンドリング
   - 警告メッセージを表示

これらの修正により、より安全でユーザーフレンドリーなシステムになりました。

## まとめ

### 修正手順（簡易版）

1. **Unity エディタで `Tools` → `Setup Obstacle Tags` をクリック**
2. **ゲームを実行してエラーが出ないことを確認**

それだけです！🎉

### 手動の場合

1. `Edit` → `Project Settings` → `Tags and Layers`
2. `UnbreakableWall` タグを追加
3. `Pit` タグを追加
4. ゲームを実行

これで障害物システムが正常に動作します！
