# シーン遷移問題の診断と修正

## 🔍 状況確認

### 現在の状態
- ターゲットシーン: GameScene ✅
- エラー: Unity AI Toolkitの無関係なエラー
- 問題: シーンが切り替わらない

### 可能性の高い原因

**1. タイトルシーンが存在しない**
```
現在、GameSceneで直接プレイしている可能性が高い
→ TitleScreenManagerがGameScene内にある
→ ボタンを押してもGameScene → GameSceneになってしまう
→ 実質的に何も変わらない
```

**2. Build Settingsの問題**
```
シーンの登録順序:
[0] TitleScene  ← これが存在しない？
[1] GameScene
```

---

## ✅ 解決方法

### **方法1: TitleSceneを作成する（推奨）**

#### ステップ1: 新しいシーンを作成
```
1. File → New Scene
2. Basic (Built-in) を選択
3. シーンを保存
   - 名前: TitleScene
   - 場所: Assets/Scenes/TitleScene.unity
```

#### ステップ2: TitleScreenManagerを追加
```
1. Hierarchy で右クリック → Create Empty
2. 名前を "TitleScreenManager" に変更
3. Inspector → Add Component
4. "TitleScreenManager" スクリプトを追加
```

#### ステップ3: Build Settingsに登録
```
1. File → Build Settings
2. Scenes In Build を確認
3. TitleScene をドラッグ&ドロップ
4. 順序を確認:
   [0] TitleScene  ← 最初
   [1] GameScene   ← 2番目
```

#### ステップ4: テスト
```
1. TitleScene を開く
2. Play ボタンを押す
3. タイトル画面が表示される
4. [Start Game] をクリック
5. GameScene に遷移する ✅
```

---

### **方法2: 現在のシーンで簡易確認（テスト用）**

#### GameScene内で直接テスト

現在のGameSceneに一時的にボタンを追加してテストします。

##### ステップ1: GameSceneにテストボタンを追加

```csharp
// GameScene内の任意のスクリプトに追加
void Start()
{
    CreateTestButton();
}

void CreateTestButton()
{
    Canvas canvas = FindObjectOfType<Canvas>();
    if (canvas == null)
    {
        GameObject canvasObj = new GameObject("TestCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
    }
    
    GameObject buttonObj = new GameObject("TestLoadButton");
    buttonObj.transform.SetParent(canvas.transform, false);
    
    RectTransform rect = buttonObj.AddComponent<RectTransform>();
    rect.anchoredPosition = new Vector2(0, 400);
    rect.sizeDelta = new Vector2(200, 50);
    
    UnityEngine.UI.Image img = buttonObj.AddComponent<UnityEngine.UI.Image>();
    img.color = Color.blue;
    
    UnityEngine.UI.Button btn = buttonObj.AddComponent<UnityEngine.UI.Button>();
    btn.onClick.AddListener(() => {
        Debug.Log("テストボタンクリック！");
        SceneManager.LoadScene("GameScene");
    });
    
    GameObject textObj = new GameObject("Text");
    textObj.transform.SetParent(buttonObj.transform, false);
    UnityEngine.UI.Text text = textObj.AddComponent<UnityEngine.UI.Text>();
    text.text = "Reload Scene";
    text.alignment = TextAnchor.MiddleCenter;
    text.color = Color.white;
    
    RectTransform textRect = textObj.GetComponent<RectTransform>();
    textRect.anchorMin = Vector2.zero;
    textRect.anchorMax = Vector2.one;
    textRect.sizeDelta = Vector2.zero;
}
```

これでシーンリロードが動作するか確認できます。

---

## 🎯 推奨される正しい構成

### プロジェクト構成
```
Assets/
  ├─ Scenes/
  │   ├─ TitleScene.unity     ← タイトル画面
  │   └─ GameScene.unity      ← ゲーム画面
  └─ Scripts/
      ├─ TitleScreenManager.cs ← TitleSceneで使用
      └─ (その他のスクリプト)
```

### Build Settings
```
Scenes In Build:
  [✓] [0] Scenes/TitleScene
  [✓] [1] Scenes/GameScene
```

### 起動フロー
```
Unity起動
  ↓
TitleScene自動ロード
  ↓
TitleScreenManager.Start()
  ↓
タイトル画面表示
  ↓
[Start Game] クリック
  ↓
SceneManager.LoadScene("GameScene")
  ↓
GameScene表示
```

---

## 📋 チェックリスト

### タイトルシーン作成
- [ ] File → New Scene でTitleScene作成
- [ ] TitleScreenManagerオブジェクト追加
- [ ] TitleScreenManagerスクリプト追加
- [ ] シーンを保存

### Build Settings
- [ ] File → Build Settings を開く
- [ ] TitleSceneを追加（インデックス0）
- [ ] GameSceneを確認（インデックス1）
- [ ] 両方にチェックが入っている

### テスト
- [ ] TitleSceneを開く
- [ ] Playボタンを押す
- [ ] タイトル画面が表示される
- [ ] [Start Game]をクリック
- [ ] GameSceneに遷移する

---

## 🐛 もし上記でも動かない場合

### デバッグ用の最小構成テスト

以下の超シンプルなスクリプトでテストしてください：

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimpleSceneLoader : MonoBehaviour
{
    void Start()
    {
        // Canvas作成
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<GraphicRaycaster>();
        
        // EventSystem作成
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        
        // ボタン作成
        GameObject btnObj = new GameObject("LoadButton");
        btnObj.transform.SetParent(canvas.transform, false);
        
        Image img = btnObj.AddComponent<Image>();
        img.color = Color.green;
        
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(LoadGameScene);
        
        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 100);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        Text text = textObj.AddComponent<Text>();
        text.text = "LOAD GAME";
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        Debug.Log("SimpleSceneLoader: ボタン作成完了");
    }
    
    void LoadGameScene()
    {
        Debug.Log("LoadGameScene実行！");
        SceneManager.LoadScene("GameScene");
    }
}
```

このスクリプトを新しいシーンに追加してテストしてください。これで動けば、TitleScreenManagerの問題です。動かなければ、Unityの設定の問題です。

---

## 💡 まとめ

**最も可能性が高い問題:**
- TitleSceneが存在しない
- GameSceneで直接プレイしているため、GameScene → GameScene の遷移になっている

**解決策:**
1. TitleSceneを作成
2. TitleScreenManagerを追加
3. Build Settingsに登録
4. TitleSceneから起動してテスト

これで必ず動作するはずです！
