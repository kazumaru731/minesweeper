// 2026/01/12 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance { get; private set; }
    
    private Canvas pauseCanvas;
    private GameObject pauseButton;
    private GameObject pausePanel;
    private GameObject confirmPanel;
    
    private bool isPaused = false;
    
    void Awake()
    {
        Debug.Log("<color=cyan>PauseMenuManager Awake() called</color>");
        
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("<color=green>PauseMenuManager Instance set</color>");
        }
        else
        {
            Debug.LogWarning("Duplicate PauseMenuManager detected, destroying");
            Destroy(gameObject);
            return;
        }
    }
    
    void OnDestroy()
    {
        Debug.Log("<color=red>PauseMenuManager OnDestroy() called</color>");
        if (Instance == this)
        {
            Instance = null;
        }
    }
    
    void Start()
    {
        Debug.Log("<color=cyan>PauseMenuManager Start() called</color>");
        EnsureEventSystem();
        CreatePauseUI();
    }
    
    void EnsureEventSystem()
    {
        UnityEngine.EventSystems.EventSystem eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        
        if (eventSystem == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystem = eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            Debug.Log("<color=green>EventSystem created automatically</color>");
        }
        else
        {
            Debug.Log("<color=green>EventSystem already exists</color>");
        }
    }
    
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    
    void CreatePauseUI()
    {
        Debug.Log("<color=yellow>CreatePauseUI() called</color>");
        
        GameObject canvasObj = new GameObject("PauseCanvas");
        canvasObj.transform.SetParent(transform);
        pauseCanvas = canvasObj.AddComponent<Canvas>();
        pauseCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        pauseCanvas.sortingOrder = 1000;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();
        
        CreatePauseButton();
        CreatePausePanel();
        CreateConfirmPanel();
        
        pausePanel.SetActive(false);
        confirmPanel.SetActive(false);
        
        Debug.Log("<color=green>PauseMenuManager initialized successfully</color>");
    }
    
    void CreatePauseButton()
    {
        pauseButton = new GameObject("PauseButton");
        pauseButton.transform.SetParent(pauseCanvas.transform, false);
        
        RectTransform rect = pauseButton.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-30, -30);
        rect.sizeDelta = new Vector2(150, 70);
        
        Image image = pauseButton.AddComponent<Image>();
        image.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        
        Button button = pauseButton.AddComponent<Button>();
        button.onClick.AddListener(PauseGame);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(pauseButton.transform, false);
        
        Text text = textObj.AddComponent<Text>();
        text.text = "Pause";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 32;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
    }
    
    void CreatePausePanel()
    {
        pausePanel = new GameObject("PausePanel");
        pausePanel.transform.SetParent(pauseCanvas.transform, false);
        
        RectTransform rect = pausePanel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(600, 450);
        
        Image bg = pausePanel.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);
        
        CreatePanelText(pausePanel, "Title", "PAUSE MENU", new Vector2(0, 150), 48);
        CreatePanelButton(pausePanel, "ResumeButton", "Resume", new Vector2(0, 30), ResumeGame);
        CreatePanelButton(pausePanel, "SettingsButton", "Settings", new Vector2(0, -60), OpenSettings);
        CreatePanelButton(pausePanel, "RetireButton", "Retire", new Vector2(0, -150), ShowRetireConfirm);
    }
    
    void CreateConfirmPanel()
    {
        confirmPanel = new GameObject("ConfirmPanel");
        confirmPanel.transform.SetParent(pauseCanvas.transform, false);
        
        RectTransform rect = confirmPanel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(700, 350);
        
        Image bg = confirmPanel.AddComponent<Image>();
        bg.color = new Color(0.15f, 0.1f, 0.1f, 0.95f);
        
        CreatePanelText(confirmPanel, "Message", "Retire to title?\nProgress will be lost.", new Vector2(0, 70), 36);
        CreatePanelButton(confirmPanel, "YesButton", "Yes", new Vector2(-120, -80), RetireToTitle);
        CreatePanelButton(confirmPanel, "NoButton", "No", new Vector2(120, -80), HideRetireConfirm);
    }
    
    GameObject CreatePanelText(GameObject parent, string name, string text, Vector2 position, int fontSize)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent.transform, false);
        
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(500, 120);
        
        Text textComp = textObj.AddComponent<Text>();
        textComp.text = text;
        textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComp.fontSize = fontSize;
        textComp.color = Color.white;
        textComp.alignment = TextAnchor.MiddleCenter;
        textComp.fontStyle = FontStyle.Bold;
        
        return textObj;
    }
    
    GameObject CreatePanelButton(GameObject parent, string name, string text, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent.transform, false);
        
        RectTransform rect = buttonObj.AddComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(220, 70);
        
        Image image = buttonObj.AddComponent<Image>();
        image.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        
        Button button = buttonObj.AddComponent<Button>();
        button.onClick.AddListener(action);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        Text textComp = textObj.AddComponent<Text>();
        textComp.text = text;
        textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComp.fontSize = 32;
        textComp.color = Color.white;
        textComp.alignment = TextAnchor.MiddleCenter;
        textComp.fontStyle = FontStyle.Bold;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        return buttonObj;
    }
    
    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0f;
        Debug.Log("<color=yellow>Game Paused</color>");
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        confirmPanel.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1f;
        Debug.Log("<color=green>Game Resumed</color>");
    }
    
    void OpenSettings()
    {
        Debug.Log("Settings menu (not implemented yet)");
    }
    
    void ShowRetireConfirm()
    {
        pausePanel.SetActive(false);
        confirmPanel.SetActive(true);
    }
    
    void HideRetireConfirm()
    {
        confirmPanel.SetActive(false);
        pausePanel.SetActive(true);
    }
    
    void RetireToTitle()
    {
        Time.timeScale = 1f;
        Debug.Log("<color=red>Retiring to Title</color>");
        SceneManager.LoadScene("TitleScene");
    }
}
