// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject resultPanel;
    public Text finalFloorText;
    public Text blocksDestroyedText;
    public Text coinsCollectedText;
    public Text monstersDefeatedText;
    public Text itemsListText;
    
    private bool isResultShown = false;
    
    void Start()
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
        else
        {
            CreateResultPanel();
        }
    }
    
    void CreateResultPanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        resultPanel = new GameObject("ResultPanel");
        resultPanel.transform.SetParent(canvas.transform, false);
        
        RectTransform panelRect = resultPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        Image panelImage = resultPanel.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.9f);
        
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(resultPanel.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 200);
        titleRect.sizeDelta = new Vector2(600, 80);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "GAME OVER";
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 60;
        titleText.fontStyle = FontStyle.Bold;
        titleText.color = Color.red;
        titleText.alignment = TextAnchor.MiddleCenter;
        
        finalFloorText = CreateResultText("FinalFloor", new Vector2(0, 100), "最終階層: ");
        blocksDestroyedText = CreateResultText("BlocksDestroyed", new Vector2(0, 50), "壊したブロック: ");
        coinsCollectedText = CreateResultText("CoinsCollected", new Vector2(0, 0), "総獲得コイン: ");
        monstersDefeatedText = CreateResultText("MonstersDefeated", new Vector2(0, -50), "倒したモンスター: ");
        itemsListText = CreateResultText("ItemsList", new Vector2(0, -120), "集めたアイテム: ", 20);
        
        CreateRestartButton();
        
        resultPanel.SetActive(false);
        
        Debug.Log("ResultManager: リザルトパネルを生成しました");
    }
    
    Text CreateResultText(string name, Vector2 position, string prefix, int fontSize = 28)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(resultPanel.transform, false);
        
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(600, 40);
        
        Text text = obj.AddComponent<Text>();
        text.text = prefix;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        return text;
    }
    
    void CreateRestartButton()
    {
        GameObject buttonObj = new GameObject("RestartButton");
        buttonObj.transform.SetParent(resultPanel.transform, false);
        
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchoredPosition = new Vector2(0, -220);
        buttonRect.sizeDelta = new Vector2(200, 50);
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 0.9f);
        
        Button button = buttonObj.AddComponent<Button>();
        button.onClick.AddListener(OnRestartClicked);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        Text buttonText = textObj.AddComponent<Text>();
        buttonText.text = "タイトルへ";
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 24;
        buttonText.color = Color.white;
        buttonText.alignment = TextAnchor.MiddleCenter;
    }
    
    public void ShowResult(int finalFloor, int blocksDestroyed, int coinsCollected, int monstersDefeated)
    {
        if (isResultShown) return;
        isResultShown = true;
        
        if (finalFloorText != null)
        {
            if (finalFloor == 0)
            {
                finalFloorText.text = "最終階層: 地上";
            }
            else
            {
                finalFloorText.text = $"最終階層: 地下{Mathf.Abs(finalFloor)}階";
            }
        }
        
        if (blocksDestroyedText != null)
        {
            blocksDestroyedText.text = $"壊したブロック: {blocksDestroyed}";
        }
        
        if (coinsCollectedText != null)
        {
            coinsCollectedText.text = $"総獲得コイン: {coinsCollected}";
        }
        
        if (monstersDefeatedText != null)
        {
            monstersDefeatedText.text = $"倒したモンスター: {monstersDefeated}";
        }
        
        if (itemsListText != null)
        {
            itemsListText.text = "集めたアイテム: なし";
        }
        
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
        
        Time.timeScale = 0;
        
        Debug.Log("<color=yellow>リザルト画面を表示しました</color>");
    }
    
    void OnRestartClicked()
    {
        Time.timeScale = 1;
        
        Debug.Log("タイトル画面へ戻ります");
        
        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.ResetGame();
        }
        
        // タイトルシーン（Index 0）をロード
        SceneManager.LoadScene(0);
    }
}
