# シーン遷移問題 - 完全診断ガイド

## 🔍 診断手順

### ステップ1: SceneDiagnosticsを追加

```
1. GameSceneを開く
2. Hierarchy で右クリック → Create Empty
3. 名前: SceneDiagnostics
4. Add Component → SceneDiagnostics スクリプトをアタッチ
5. 保存
```

---

### ステップ2: テスト実行

```
1. TitleSceneを開く
2. Playボタンを押す
3. タイトル画面で[Start Game]をクリック
4. Consoleウィンドウを開く（Window → General → Console）
5. ログを確認
```

---

### ステップ3: ログの確認ポイント

#### **カメラ診断**
```
期待される状態:
✅ カメラ総数: 2
✅ Camera.main: Main Camera (GameSceneのカメラ)
✅ [0] Main Camera - 有効 / アクティブ [MAIN]
   - CameraFollow: あり (プレイヤー: Player)
✅ [1] Main Camera - 無効 / 非アクティブ
   - CameraFollow: なし

問題がある場合:
❌ TitleSceneのカメラが[MAIN]になっている
❌ GameSceneのカメラが無効
❌ プレイヤー参照がnull
```

#### **Canvas診断**
```
期待される状態:
✅ TitleCanvasが非アクティブ
✅ GameSceneのCanvasのみアクティブ

問題がある場合:
❌ TitleCanvas - アクティブ
❌ TitlePanelがアクティブ
→ タイトル画面のUIが重なっている！
```

#### **プレイヤー診断**
```
期待される状態:
✅ プレイヤー数: 1
✅ Player - アクティブ
   位置: (5, 0.5, 5) など

問題がある場合:
❌ プレイヤー数: 0
→ プレイヤーが生成されていない
```

---

## 🎯 問題パターンと解決策

### **パターン1: TitleCanvasが残っている**

**症状:**
```
Console:
  Canvas総数: 2
  [0] TitleCanvas - アクティブ  ← 問題！
  [1] Canvas - アクティブ
```

**原因:**
```
タイトル画面のUIがGameSceneに残っている
→ ゲーム画面の上に重なって表示
```

**解決:**
```
GameManager.FixCameraIssues()が自動的に
TitleCanvasを無効化するはず

もし無効化されていない場合:
1. Hierarchyで"TitleCanvas"を探す
2. 右クリック → Delete
```

---

### **パターン2: カメラが切り替わっていない**

**症状:**
```
Console:
  カメラ総数: 2
  [0] Main Camera - 有効 [MAIN]  
     CameraFollow: なし  ← TitleSceneのカメラ！
  [1] Main Camera - 無効
     CameraFollow: あり  ← GameSceneのカメラ
```

**原因:**
```
TitleSceneのカメラがメインカメラのまま
```

**解決:**
```
GameManager.FixCameraIssues()を確認
→ すでに実装済みのはず

手動修正:
1. Hierarchyで"Main Camera"を2つ探す
2. CameraFollowスクリプトがない方を選択
3. Inspectorでカメラを無効化
```

---

### **パターン3: プレイヤーが生成されていない**

**症状:**
```
Console:
  プレイヤー数: 0
```

**原因:**
```
MazeGenerator.PlacePlayerRandomly()が動作していない
```

**解決:**
```
1. GameSceneを開く
2. Hierarchyで"MazeGenerator"を探す
3. Inspectorで"Player Prefab"が設定されているか確認
4. 設定されていない場合:
   - Projectウィンドウで"Player" Prefabを探す
   - ドラッグ&ドロップで設定
```

---

## 🛠️ 手動修正手順

### **最も可能性が高い問題: Canvas重複**

#### 手順1: Hierarchyを確認
```
Play中に Hierarchyウィンドウを見る
以下のような構造になっているか確認:

GameScene
  ├─ Main Camera (CameraFollowあり) ← ゲーム用
  ├─ Main Camera (CameraFollowなし) ← タイトル用（これが問題）
  ├─ TitleCanvas ← これが問題！
  ├─ Canvas
  ├─ MazeGenerator
  ├─ Player
  └─ ...
```

#### 手順2: 不要なオブジェクトを削除
```
Play中に:
1. Hierarchyで"TitleCanvas"を探す
2. 右クリック → Delete

これで画面が切り替わるか確認
```

#### 手順3: カメラを手動切り替え
```
Play中に:
1. Hierarchyで"Main Camera"を2つ探す
2. それぞれ選択してInspectorを見る
3. CameraFollowがない方:
   - Cameraコンポーネントのチェックを外す
4. CameraFollowがある方:
   - Cameraコンポーネントにチェックを入れる
```

---

## 📊 完全な診断ログの例

### **正常な状態**
```
========================================
===== 完全診断 =====
現在のシーン: GameScene
========================================

----- カメラ診断 -----
カメラ総数: 1
Camera.main: Main Camera
  [0] Main Camera
      状態: 有効 / アクティブ [MAIN]
      位置: (5, 8, 2)
      Depth: 0
      CameraFollow: あり (プレイヤー: Player)

----- Canvas診断 -----
Canvas総数: 1
  [0] Canvas - アクティブ
      RenderMode: ScreenSpaceOverlay
      SortOrder: 0
      子オブジェクト数: 3

----- プレイヤー診断 -----
プレイヤー数: 1
  Player - アクティブ
    位置: (5, 0.5, 5)

========================================
```

### **問題がある状態**
```
========================================
===== 完全診断 =====
現在のシーン: GameScene
========================================

----- カメラ診断 -----
カメラ総数: 2  ← 2つある！
Camera.main: Main Camera
  [0] Main Camera
      状態: 有効 / アクティブ [MAIN]
      位置: (0, 1, -10)  ← タイトル用の位置
      Depth: -1
      CameraFollow: なし  ← これが問題！
  [1] Main Camera
      状態: 無効 / アクティブ
      位置: (5, 8, 2)
      Depth: 0
      CameraFollow: あり (プレイヤー: Player)

----- Canvas診断 -----
Canvas総数: 2  ← 2つある！
  [0] TitleCanvas - アクティブ  ← これが問題！
      RenderMode: ScreenSpaceOverlay
      SortOrder: 0
      子オブジェクト数: 3
        ● TitlePanel  ← タイトル画面が表示されている原因！
  [1] Canvas - アクティブ
      RenderMode: ScreenSpaceOverlay
      SortOrder: 0
      子オブジェクト数: 2

----- プレイヤー診断 -----
プレイヤー数: 1
  Player - アクティブ
    位置: (5, 0.5, 5)

========================================
```

→ **TitleCanvasとタイトル用カメラが残っている！**

---

## 🎯 最終チェックリスト

### 診断実行
- [ ] SceneDiagnosticsをGameSceneに追加
- [ ] TitleSceneから起動
- [ ] [Start Game]をクリック
- [ ] Consoleログを確認

### 確認項目
- [ ] **カメラ総数が1つ（または2つで1つが無効）**
- [ ] **Camera.mainにCameraFollowがある**
- [ ] **プレイヤー参照が設定されている**
- [ ] **Canvas総数が1つ（TitleCanvasが非アクティブ）**
- [ ] **プレイヤーが1体生成されている**

### 手動修正（必要な場合）
- [ ] TitleCanvasを削除
- [ ] タイトル用カメラを無効化
- [ ] ゲーム用カメラを有効化

---

## 💡 重要なヒント

### **Playモード中に確認する**
```
問題:
  Edit モードでは正常に見える
  Playモードで問題が発生

解決:
  必ずPlayモード中にHierarchyを確認する
  Playモード中にオブジェクトを削除してテスト
```

### **SceneDiagnosticsのログを見る**
```
3秒ごとに自動的にログ出力
→ 状態の変化を追跡できる
```

---

## 🎉 診断後の対処

### ログをコピーして報告
```
Consoleのログ全体をコピーして
問題の詳細を確認できます
```

### 期待される結果
```
診断後、以下のいずれかになる:
1. 問題が特定される（Canvas重複など）
2. GameManager.FixCameraIssues()で自動修正される
3. 手動修正の必要性が明確になる
```

---

これで必ず問題が特定できます！
Consoleのログを確認して、該当するパターンを見つけてください。
