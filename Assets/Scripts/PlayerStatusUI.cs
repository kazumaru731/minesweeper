// 2026/01/12 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    public static PlayerStatusUI Instance { get; private set; }

    private Canvas statusCanvas;
    private GameObject statusPanel;
    private Image hpBarFill;
    private Text hpText;
    private Text attackText;
    private Text defenseText;
    private Text evasionText;
    private Text torchText;
    private Text bridgeText;
    private Text coinText;  // コイン表示
    private Image torchIcon;
    private Image bridgeIcon;
    
    // ホットバースロット（画面下部）
    private GameObject hotbarPanel;
    private GameObject[] hotbarSlots = new GameObject[10];
    private Image[] hotbarSlotImages = new Image[10];
    private Text[] hotbarSlotTexts = new Text[10]; // Count text
    //private Image[] hotbarSlotImages = new Image[10];
    //private Text[] hotbarSlotTexts = new Text[10]; // Count text
    private Image[] hotbarIconImages = new Image[10];
    private Outline[] hotbarOutlines = new Outline[10];

    private PlayerStats playerStats;
    private float displayedHP = 100f;
    private float targetHP = 100f;

    void Awake()
    {
        Debug.Log("<color=cyan>PlayerStatusUI Awake() called</color>");

        if (Instance == null)
        {
            Instance = this;
            Debug.Log("<color=green>PlayerStatusUI Instance set</color>");
        }
        else
        {
            Debug.LogWarning("Duplicate PlayerStatusUI detected, destroying");
            Destroy(gameObject);
            return;
        }
    }

    void OnDestroy()
    {
        Debug.Log("<color=red>PlayerStatusUI OnDestroy() called</color>");
        if (Instance == this)
        {
            Instance = null;
        }
    }

    void Start()
    {
        Debug.Log("<color=cyan>PlayerStatusUI Start() called</color>");
        EnsureEventSystem();
        CreateStatusUI();
        playerStats = FindObjectOfType<PlayerStats>();

        if (playerStats == null)
        {
            Debug.LogWarning("PlayerStats not found!");
        }
        else
        {
            Debug.Log("<color=green>PlayerStats found successfully</color>");
            displayedHP = playerStats.currentHealth;
            targetHP = playerStats.currentHealth;
        }
    }

    void EnsureEventSystem()
    {
        UnityEngine.EventSystems.EventSystem eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();

        if (eventSystem == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystem = eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            Debug.Log("<color=green>EventSystem created by PlayerStatusUI</color>");
        }
    }

    void Update()
    {
        // PlayerStatsが見つからない場合は再取得を試みる
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }
        
        if (playerStats != null)
        {
            UpdateStatusDisplay();
            UpdateHotbarHUD();
        }
    }

    void CreateStatusUI()
    {
        Debug.Log("<color=yellow>CreateStatusUI() called</color>");

        GameObject canvasObj = new GameObject("PlayerStatusCanvas");
        canvasObj.transform.SetParent(transform);
        statusCanvas = canvasObj.AddComponent<Canvas>();
        statusCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        statusCanvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObj.AddComponent<GraphicRaycaster>();

        statusPanel = CreatePanel();
        CreateHPBar(statusPanel);
        CreateStatDisplay(statusPanel);
        CreateHotbarHUD();

        Debug.Log("<color=green>PlayerStatusUI initialized successfully</color>");
    }

    GameObject CreatePanel()
    {
        GameObject panel = new GameObject("StatusPanel");
        panel.transform.SetParent(statusCanvas.transform, false);

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, -20);
        rect.sizeDelta = new Vector2(-40, 100);

        Image bg = panel.AddComponent<Image>();
        bg.sprite = CreateWhiteSprite();
        bg.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

        return panel;
    }

    void CreateHPBar(GameObject parent)
    {
        GameObject hpBg = new GameObject("HPBackground");
        hpBg.transform.SetParent(parent.transform, false);

        RectTransform bgRect = hpBg.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0.5f);
        bgRect.anchorMax = new Vector2(0, 0.5f);
        bgRect.pivot = new Vector2(0, 0.5f);
        bgRect.anchoredPosition = new Vector2(30, 0);
        bgRect.sizeDelta = new Vector2(400, 45);

        Image bgImage = hpBg.AddComponent<Image>();
        bgImage.sprite = CreateWhiteSprite();
        bgImage.color = new Color(0.3f, 0.1f, 0.1f, 1f);

        GameObject hpFill = new GameObject("HPFill");
        hpFill.transform.SetParent(hpBg.transform, false);

        RectTransform fillRect = hpFill.AddComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.pivot = new Vector2(0, 0.5f);
        fillRect.anchoredPosition = Vector2.zero;
        fillRect.sizeDelta = Vector2.zero;

        hpBarFill = hpFill.AddComponent<Image>();
        hpBarFill.sprite = CreateWhiteSprite();
        hpBarFill.color = new Color(0f, 0.8f, 0.2f, 1f);
        hpBarFill.type = Image.Type.Filled;
        hpBarFill.fillMethod = Image.FillMethod.Horizontal;
        hpBarFill.fillOrigin = 0;
        hpBarFill.fillAmount = 1f;

        Debug.Log($"<color=cyan>Player HP bar created - Sprite: {hpBarFill.sprite != null}, Type: {hpBarFill.type}</color>");

        GameObject hpTextObj = new GameObject("HPText");
        hpTextObj.transform.SetParent(hpBg.transform, false);

        RectTransform textRect = hpTextObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        hpText = hpTextObj.AddComponent<Text>();
        hpText.text = "HP: 100/100";
        hpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hpText.fontSize = 28;
        hpText.color = Color.white;
        hpText.alignment = TextAnchor.MiddleCenter;
        hpText.fontStyle = FontStyle.Bold;

        Outline hpOutline = hpTextObj.AddComponent<Outline>();
        hpOutline.effectColor = Color.black;
        hpOutline.effectDistance = new Vector2(2, -2);
    }

    void CreateStatDisplay(GameObject parent)
    {
        float startX = 460;
        float spacing = 180;

        attackText = CreateStatText(parent, "AttackText", new Vector2(startX, 0), "ATK: 10");
        defenseText = CreateStatText(parent, "DefenseText", new Vector2(startX + spacing, 0), "DEF: 5");
        evasionText = CreateStatText(parent, "EvasionText", new Vector2(startX + spacing * 2, 0), "EVA: 10%");
        
        // たいまつアイコン+数値
        CreateItemDisplay(parent, "Torch", new Vector2(startX + spacing * 3, 0), out torchIcon, out torchText);
        
        // 板アイコン+数値
        CreateItemDisplay(parent, "Bridge", new Vector2(startX + spacing * 4, 0), out bridgeIcon, out bridgeText);
        
        // コインアイコン+数値
        Image coinIcon;
        CreateItemDisplay(parent, "Coin", new Vector2(startX + spacing * 5, 0), out coinIcon, out coinText);
    }
    
    void CreateItemDisplay(GameObject parent, string itemName, Vector2 position, out Image iconImage, out Text textComp)
    {
        // Container
        GameObject container = new GameObject(itemName + "Display");
        container.transform.SetParent(parent.transform, false);
        
        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0, 0.5f);
        containerRect.anchorMax = new Vector2(0, 0.5f);
        containerRect.pivot = new Vector2(0, 0.5f);
        containerRect.anchoredPosition = position;
        containerRect.sizeDelta = new Vector2(150, 60);
        
        // Icon
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(container.transform, false);
        
        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0, 0.5f);
        iconRect.anchorMax = new Vector2(0, 0.5f);
        iconRect.pivot = new Vector2(0, 0.5f);
        iconRect.anchoredPosition = Vector2.zero;
        iconRect.sizeDelta = new Vector2(40, 40);
        
        iconImage = iconObj.AddComponent<Image>();
        
        // Load icon
        Sprite iconSprite = Resources.Load<Sprite>($"Icons/{itemName}");
        if (iconSprite != null)
        {
            iconImage.sprite = iconSprite;
            iconImage.color = Color.white;
        }
        else
        {
            iconImage.color = new Color(0.5f, 0.5f, 0.5f);
        }
        
        // Text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(container.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0.5f);
        textRect.anchorMax = new Vector2(0, 0.5f);
        textRect.pivot = new Vector2(0, 0.5f);
        textRect.anchoredPosition = new Vector2(50, 0);
        textRect.sizeDelta = new Vector2(100, 60);
        
        textComp = textObj.AddComponent<Text>();
        textComp.text = "0";
        textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComp.fontSize = 28;
        textComp.color = Color.white;
        textComp.alignment = TextAnchor.MiddleLeft;
        textComp.fontStyle = FontStyle.Bold;
        
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, -2);
    }

    Text CreateStatText(GameObject parent, string name, Vector2 position, string text)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent.transform, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0.5f);
        rect.anchorMax = new Vector2(0, 0.5f);
        rect.pivot = new Vector2(0, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(200, 60);

        Text textComp = textObj.AddComponent<Text>();
        textComp.text = text;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComp.font = font;
        textComp.fontSize = 28;
        textComp.color = Color.white;
        textComp.alignment = TextAnchor.MiddleLeft;
        textComp.fontStyle = FontStyle.Bold;

        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2, -2);

        return textComp;
    }

    void UpdateStatusDisplay()
    {
        int currentHP = playerStats.currentHealth;
        int maxHP = playerStats.maxHealth;

        targetHP = currentHP;
        displayedHP = Mathf.Lerp(displayedHP, targetHP, Time.deltaTime * 5f);

        float hpRatio = displayedHP / maxHP;
        hpBarFill.fillAmount = hpRatio;

        if (hpRatio > 0.5f)
        {
            hpBarFill.color = new Color(0f, 0.8f, 0.2f, 1f);
        }
        else if (hpRatio > 0.25f)
        {
            hpBarFill.color = new Color(0.9f, 0.7f, 0f, 1f);
        }
        else
        {
            hpBarFill.color = new Color(0.9f, 0.1f, 0.1f, 1f);
        }

        hpText.text = $"HP: {currentHP}/{maxHP}";
        attackText.text = $"ATK: {playerStats.GetTotalAttack()}";
        defenseText.text = $"DEF: {playerStats.GetTotalDefense()}";
        evasionText.text = $"EVA: {playerStats.GetTotalEvasion()}%";
        
        // アイテム表示を更新
        if (ItemManager.Instance != null)
        {
            torchText.text = $"{ItemManager.Instance.GetTorchCount()}";
            bridgeText.text = $"{ItemManager.Instance.GetBridgeCount()}";
        }
        
        // コイン表示を更新
        if (DungeonProgressManager.Instance != null)
        {
            coinText.text = $"{DungeonProgressManager.Instance.GetCoins()}";
        }
    }

    Sprite CreateWhiteSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
        return sprite;
    }
    
    /// <summary>
    /// アイテム表示を更新（ItemManagerから呼ばれる）
    /// </summary>
    public void UpdateItemDisplay(int torchCount, int bridgeCount)
    {
        if (torchText != null)
        {
            torchText.text = $"Torch: {torchCount}";
        }
        if (bridgeText != null)
        {
            bridgeText.text = $"Bridge: {bridgeCount}";
        }
    }

    void CreateHotbarHUD()
    {
        GameObject panel = new GameObject("HotbarHUD");
        panel.transform.SetParent(statusCanvas.transform, false);
        hotbarPanel = panel;

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0);
        rect.anchorMax = new Vector2(0.5f, 0);
        rect.pivot = new Vector2(0.5f, 0);
        rect.anchoredPosition = new Vector2(0, 20);
        rect.sizeDelta = new Vector2(800, 80);

        float slotSize = 70f;
        float spacing = 10f;
        float totalWidth = (slotSize * 10) + (spacing * 9);
        float startX = -totalWidth / 2f + slotSize / 2f;

        // 表示順序を定義: 1, 2, ..., 9, 0
        int[] displayOrder = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };

        for (int i = 0; i < 10; i++)
        {
            int slotIndex = displayOrder[i]; // Slot ID (Key Number)
            
            GameObject slot = new GameObject($"HotbarSlot_{slotIndex}");
            slot.transform.SetParent(panel.transform, false);

            RectTransform slotRect = slot.AddComponent<RectTransform>();
            slotRect.anchorMin = new Vector2(0.5f, 0.5f);
            slotRect.anchorMax = new Vector2(0.5f, 0.5f);
            slotRect.pivot = new Vector2(0.5f, 0.5f);
            // i (表示位置) に基づいて配置
            slotRect.anchoredPosition = new Vector2(startX + i * (slotSize + spacing), 0);
            slotRect.sizeDelta = new Vector2(slotSize, slotSize);

            Image slotBg = slot.AddComponent<Image>();
            slotBg.sprite = CreateWhiteSprite();
            slotBg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            // Store in array by Slot Index
            hotbarSlotImages[slotIndex] = slotBg;
            
            // Selection Border (Added)
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(slot.transform, false);
            RectTransform borderRect = borderObj.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero; 
            borderRect.anchorMax = Vector2.one;
            borderRect.sizeDelta = Vector2.zero;
            
            Outline border = borderObj.AddComponent<Outline>();
            border.effectColor = Color.yellow;
            border.effectDistance = new Vector2(3, -3);
            border.enabled = false; // Initially disabled
            hotbarOutlines[slotIndex] = border;

            // Key Number
            GameObject keyObj = new GameObject("KeyText");
            keyObj.transform.SetParent(slot.transform, false);
            RectTransform keyRect = keyObj.AddComponent<RectTransform>();
            keyRect.anchorMin = Vector2.zero;
            keyRect.anchorMax = Vector2.one;
            keyRect.offsetMin = new Vector2(5, 5);
            keyRect.offsetMax = new Vector2(-5, -5);
            
            Text keyText = keyObj.AddComponent<Text>();
            keyText.text = slotIndex.ToString(); // Display the key number
            keyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            keyText.fontSize = 14;
            keyText.color = Color.yellow;
            keyText.alignment = TextAnchor.UpperLeft;

            // Icon
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(slot.transform, false);
            RectTransform iconRect = iconObj.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.sizeDelta = new Vector2(50, 50);
            
            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.color = Color.clear; // Initially invisible
            hotbarIconImages[slotIndex] = iconImg;

            // Count
            GameObject countObj = new GameObject("CountText");
            countObj.transform.SetParent(slot.transform, false);
            RectTransform countRect = countObj.AddComponent<RectTransform>();
            countRect.anchorMin = Vector2.zero;
            countRect.anchorMax = Vector2.one;
            countRect.offsetMin = new Vector2(5, 5);
            countRect.offsetMax = new Vector2(-5, -5);

            Text countText = countObj.AddComponent<Text>();
            countText.text = "";
            countText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            countText.fontSize = 18;
            countText.color = Color.white;
            countText.alignment = TextAnchor.LowerRight;
            countText.fontStyle = FontStyle.Bold;
            hotbarSlotTexts[slotIndex] = countText;
            
            hotbarSlots[slotIndex] = slot;
        }
    }

    void UpdateHotbarHUD()
    {
        if (PlayerInventory.Instance == null) return;
        
        PlayerController player = FindObjectOfType<PlayerController>();
        int equippedSlot = -1;
        if (player != null)
        {
            equippedSlot = player.GetEquippedSlotIndex();
        }

        for (int i = 0; i < 10; i++)
        {
            // Highlight equipped slot
            bool isEquipped = (i == equippedSlot);
            
            if (hotbarOutlines[i] != null)
            {
                hotbarOutlines[i].enabled = isEquipped;
            }
            
            if (isEquipped)
            {
                // hotbarSlotImages[i].color = new Color(0.6f, 0.6f, 0.3f, 1f); // 背景色の変更は不要ならコメントアウト
                hotbarSlotImages[i].color = new Color(0.3f, 0.3f, 0.3f, 0.8f); // Slightly lighter background
            }
            else
            {
                hotbarSlotImages[i].color = new Color(0.2f, 0.2f, 0.2f, 0.8f); // Normal color
            }

            // Update item content
            ShopItemType? assignedItem = PlayerInventory.Instance.GetHotbarAssignment(i);
            if (assignedItem.HasValue)
            {
                // Item assigned
                int count = PlayerInventory.Instance.GetItemCount(assignedItem.Value);
                if (count > 0)
                {
                    // Update Icon
                    // Load Sprite from Resources
                    string iconPath = $"Icons/{assignedItem.Value}";
                    Sprite iconSprite = Resources.Load<Sprite>(iconPath);
                    
                    if (iconSprite != null)
                    {
                        Debug.Log($"<color=green>Hotbar icon loaded: {iconPath}</color>");
                        hotbarIconImages[i].sprite = iconSprite;
                        hotbarIconImages[i].color = Color.white;
                    }
                    else
                    {
                        Debug.LogWarning($"<color=yellow>Hotbar icon not found: {iconPath}</color>");
                        // Fallback
                        hotbarIconImages[i].color = GetItemColor(assignedItem.Value);
                        hotbarIconImages[i].sprite = CreateWhiteSprite(); 
                    }
                    
                    hotbarSlotTexts[i].text = count > 1 ? "x" + count : "";
                }
                else
                {
                    // Assigned but count 0 (consumed?)
                    hotbarIconImages[i].color = new Color(1,1,1,0.2f); // Faded
                    hotbarSlotTexts[i].text = "0";
                }
            }
            else
            {
                // Empty slot
                hotbarIconImages[i].color = Color.clear;
                hotbarSlotTexts[i].text = "";
            }
        }
    }

    Color GetItemColor(ShopItemType type)
    {
        // Simple color mapping for visualization
        switch (type)
        {
            case ShopItemType.Fruit: return new Color(1f, 0.4f, 0.7f); // Pink/Red
            case ShopItemType.Heart: return Color.red;
            case ShopItemType.Shadow: return new Color(0.3f, 0f, 0.5f); // Dark Purple
            case ShopItemType.Radar: return Color.green;
            case ShopItemType.Power: return new Color(1f, 0.2f, 0f); // Orange
            case ShopItemType.Defense: return Color.blue;
            case ShopItemType.HealthUp: return new Color(1f, 0.6f, 0.8f); // Light Pink
            case ShopItemType.Agility: return Color.cyan;
            case ShopItemType.Vision: return Color.yellow;
            default: return Color.white;
        }
    }
    
    /// <summary>
    /// ステータスUIとホットバーHUDの表示/非表示を切り替え
    /// </summary>
    public void SetUIVisibility(bool visible)
    {
        if (statusPanel != null)
        {
            statusPanel.SetActive(visible);
        }
        
        if (hotbarPanel != null)
        {
            hotbarPanel.SetActive(visible);
        }
    }
}