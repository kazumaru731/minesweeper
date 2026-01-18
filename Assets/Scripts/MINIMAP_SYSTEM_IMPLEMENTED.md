# ミニマップシステム - セットアップガイド

## 実装完了
2026-01-16 - ファイルシステム経由で直接実装

---

## ✅ 実装済みファイル

### 1. MinimapSystem.cs
**場所:** `D:\Unity_projects\MineSweeper\Assets\Scripts\MinimapSystem.cs`

**機能:**
- 画面右上にミニマップ表示
- プレイヤーの視界範囲（8タイル）のみ表示
- 探索済みエリアは永続的に表示
- ブロック、モンスター、ゴール、穴、壊せない壁を色分け

### 2. MinimapInitializer.cs
**場所:** `D:\Unity_projects\MineSweeper\Assets\Scripts\MinimapInitializer.cs`

**機能:**
- GameManagerに追加すると自動的にMinimapSystemを初期化

---

## 🚀 セットアップ手順

### **ステップ1: Unityでファイルを確認**

```
1. Unity Editor を開く
2. Project ウィンドウ → Assets → Scripts
3. MinimapSystem.cs が存在することを確認
4. MinimapInitializer.cs が存在することを確認
```

### **ステップ2: GameManagerに追加**

```
1. Hierarchy → GameManager を選択
2. Inspector → Add Component ボタンをクリック
3. 検索欄に "MinimapInitializer" と入力
4. MinimapInitializer を選択して追加
```

### **ステップ3: 動作確認**

```
1. Play ボタンを押す
2. 画面右上にミニマップが表示されることを確認
3. プレイヤー（シアン色）が表示されることを確認
4. W/A/S/D で移動すると探索エリアが広がることを確認
```

---

## 🎨 色の説明

```
シアン (0, 1, 1):          プレイヤー
赤 (1, 0.3, 0.3):          モンスター（視界内のみ）
黄色 (1, 1, 0):            ゴール
黒 (0.05, 0.05, 0.05):     穴
暗青 (0.15, 0.15, 0.2):    壊せない壁
灰色 (0.3, 0.3, 0.3):      ブロック（壁）
明灰色 (0.7, 0.7, 0.7):    通路（探索済み）
暗灰色 (0.1, 0.1, 0.1):    未探索エリア
```

---

## 📊 設定項目

MinimapSystem コンポーネントの Inspector で調整可能：

```
Minimap Size: 200           マップのサイズ（ピクセル）
Cell Size: 4                1タイルのサイズ（ピクセル）
Visibility Radius: 8        視界半径（タイル数）
```

**色の設定:**
すべての色は Inspector で変更可能

---

## 🐛 トラブルシューティング

### 問題1: ミニマップが表示されない

**確認:**
```
1. Console にエラーがないか確認
2. MinimapInitializer が GameManager にアタッチされているか確認
3. Hierarchy に "MinimapCanvas" があるか確認
```

**解決:**
```
1. Unity Editor を再起動
2. Play モードに入る
3. Console で "MinimapSystem initialized" を確認
```

---

### 問題2: ミニマップが真っ黒

**原因:** 
プレイヤーが移動していない、または視界範囲が狭い

**解決:**
```
1. プレイヤーを移動させる
2. Inspector で Visibility Radius を大きくする（例: 12）
```

---

### 問題3: モンスターが表示されない

**原因:**
モンスターが視界範囲外にいる

**解決:**
```
1. モンスターに近づく（8タイル以内）
2. Visibility Radius を大きくする
```

---

## 📋 チェックリスト

### セットアップ確認

- [ ] MinimapSystem.cs が Assets/Scripts/ に存在
- [ ] MinimapInitializer.cs が Assets/Scripts/ に存在
- [ ] Unity Editor でファイルが認識されている
- [ ] MinimapInitializer を GameManager に追加
- [ ] Ctrl+S でシーンを保存
- [ ] Play ボタンを押す
- [ ] **画面右上にミニマップ表示**
- [ ] **プレイヤー（シアン）が表示**
- [ ] **移動すると探索エリアが広がる**
- [ ] **壁、穴などが色分けされている**
- [ ] Console にエラーなし

---

## 🎉 完成！

### 実装された機能

1. ✅ 画面右上にミニマップ表示
2. ✅ 視界範囲（8タイル）システム
3. ✅ 探索済みエリアの永続表示
4. ✅ プレイヤー、モンスター、ゴール、壁、穴の色分け
5. ✅ リアルタイム更新
6. ✅ 自動初期化システム

### 使い方

```
1. Unity Editor を開く
2. MinimapInitializer を GameManager にアタッチ
3. Play ボタンを押す
4. 画面右上にミニマップが自動表示される
```

**完璧です！ミニマップシステムが実装されました！** 🎊✨
