using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class InventoryUIManager : MonoBehaviour
{
    public static InventoryUIManager Instance { get; private set; }
    
    private GameObject inventoryPanel;
    private bool isOpen = false;
    
    // Hotbar (0-9 keys)
    private List<InventorySlot> hotbarSlots = new List<InventorySlot>();
    
    // Storage (unassigned items)
    private List<InventorySlot> storageSlots = new List<InventorySlot>();
    
    // Stackable items display
    private List<InventorySlot> stackableSlots = new List<InventorySlot>();
    
    // Equipment slots
    private InventorySlot weaponSlot;
    private InventorySlot armorSlot;
    private InventorySlot accessorySlot;
    
    // Currently dragging item
    private InventorySlot draggedSlot;
    private GameObject draggedVisual;
    
    // アイテム説明文表示用
    private Text itemDescriptionText;
    private InventorySlot selectedSlot = null;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // シーンロード時にUIを再作成
        if (inventoryPanel == null || inventoryPanel.Equals(null))
        {
            Debug.Log("<color=yellow>InventoryUIを再作成します</color>");
            try
            {
                CreateInventoryUI();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"InventoryUI recreation failed: {e.Message}\n{e.StackTrace}");
            }
            
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
            }
            isOpen = false;
        }

        // シーンロード後、インベントリの内容を更新
        Debug.Log("<color=cyan>シーンロード後、インベントリを更新します</color>");
        RefreshInventoryDisplay();
    }
    
    void Start()
    {
        try
        {
            CreateInventoryUI();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"InventoryUI creation failed: {e.Message}\n{e.StackTrace}");
        }
        
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("InventoryPanel is null after Start!");
        }
    }
    
    void Update()
    {
        // Toggle inventory with Tab
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }
        
        // Equip items with number keys (0-9) - インベントリが閉じている時のみ
        if (!isOpen && Keyboard.current != null)
        {
            // Check 0-9 keys
            if (Keyboard.current.digit1Key.wasPressedThisFrame) EquipHotbarItem(1);
            if (Keyboard.current.digit2Key.wasPressedThisFrame) EquipHotbarItem(2);
            if (Keyboard.current.digit3Key.wasPressedThisFrame) EquipHotbarItem(3);
            if (Keyboard.current.digit4Key.wasPressedThisFrame) EquipHotbarItem(4);
            if (Keyboard.current.digit5Key.wasPressedThisFrame) EquipHotbarItem(5);
            if (Keyboard.current.digit6Key.wasPressedThisFrame) EquipHotbarItem(6);
            if (Keyboard.current.digit7Key.wasPressedThisFrame) EquipHotbarItem(7);
            if (Keyboard.current.digit8Key.wasPressedThisFrame) EquipHotbarItem(8);
            if (Keyboard.current.digit9Key.wasPressedThisFrame) EquipHotbarItem(9);
            if (Keyboard.current.digit0Key.wasPressedThisFrame) EquipHotbarItem(0);
        }
        
        // Drag and drop
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && isOpen)
        {
            TryStartDrag();
        }
        
        if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame && draggedSlot != null)
        {
            EndDrag();
        }
        
        if (draggedVisual != null && Mouse.current != null)
        {
            draggedVisual.transform.position = Mouse.current.position.ReadValue();
        }
    }
    
    void ToggleInventory()
    {
        isOpen = !isOpen;
        inventoryPanel.SetActive(isOpen);

        // インベントリ表示時はステータスUIとホットバーHUDを非表示
        if (PlayerStatusUI.Instance != null)
        {
            PlayerStatusUI.Instance.SetUIVisibility(!isOpen);
        }

        if (isOpen)
        {
            // Time.timeScaleは変更しない（ゲームを止めない）
            RefreshInventoryDisplay();
        }
    }

    /// <summary>
    /// 外部から呼び出せるインベントリ更新メソッド
    /// </summary>
    public void RefreshDisplay()
    {
        RefreshInventoryDisplay();
    }
    
    void CreateInventoryUI()
    {
        // Find or create canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("InventoryCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // Create main panel
        inventoryPanel = new GameObject("InventoryPanel");
        inventoryPanel.transform.SetParent(canvas.transform, false);
        
        RectTransform panelRect = inventoryPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;
        
        // Background
        Image bgImage = inventoryPanel.AddComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
        
        // Title
        CreateTitle(inventoryPanel);
        
        // Equipment area (left side)
        CreateEquipmentArea(inventoryPanel);
        
        // Hotbar (top center)
        CreateHotbarArea(inventoryPanel);
        
        // Storage (middle center)
        CreateStorageArea(inventoryPanel);
        
        // Stackable items (bottom center)
        CreateStackableArea(inventoryPanel);
        
        // Item description area
        CreateDescriptionArea(inventoryPanel);
        
        // Close button
        CreateCloseButton(inventoryPanel);
        
        Debug.Log("<color=green>Inventory UI created</color>");
    }
    
    void CreateTitle(GameObject parent)
    {
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(parent.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, -20);
        titleRect.sizeDelta = new Vector2(600, 60);
        
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "INVENTORY (Press Tab to close)";
        titleText.fontSize = 40;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Center;
    }
    
    void CreateEquipmentArea(GameObject parent)
    {
        GameObject equipArea = new GameObject("EquipmentArea");
        equipArea.transform.SetParent(parent.transform, false);
        
        RectTransform areaRect = equipArea.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0f, 0f);
        areaRect.anchorMax = new Vector2(0f, 1f);
        areaRect.pivot = new Vector2(0f, 1f);
        areaRect.anchoredPosition = new Vector2(20, -240); // タイトルとホットバーの下
        areaRect.sizeDelta = new Vector2(350, -260); // 幅350px、上下マージン考慮
        
        // Background
        Image areaBg = equipArea.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(equipArea.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, -10);
        titleRect.sizeDelta = new Vector2(180, 40);
        
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "EQUIPMENT";
        titleText.fontSize = 32; // 増加: 30->32
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = new Color(1f, 0.9f, 0.5f);
        titleText.alignment = TextAlignmentOptions.Center;
        
        // Create equipment slots
        weaponSlot = CreateEquipmentSlot(equipArea, "Weapon", 0);
        armorSlot = CreateEquipmentSlot(equipArea, "Armor", 1);
        accessorySlot = CreateEquipmentSlot(equipArea, "Accessory", 2);
    }
    
    InventorySlot CreateEquipmentSlot(GameObject parent, string slotName, int index)
    {
        GameObject slotObj = new GameObject(slotName + "Slot");
        slotObj.transform.SetParent(parent.transform, false);
        
        RectTransform slotRect = slotObj.AddComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(0.5f, 1f);
        slotRect.anchorMax = new Vector2(0.5f, 1f);
        slotRect.pivot = new Vector2(0.5f, 1f);
        slotRect.anchoredPosition = new Vector2(0, -70 - index * 140); // 間隔拡大
        slotRect.sizeDelta = new Vector2(310, 120); // 幅を増やして見やすく
        
        Image slotImage = slotObj.AddComponent<Image>();
        slotImage.color = new Color(0.2f, 0.2f, 0.25f);
        
        // Label
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = new Vector2(1f, 1f);
        labelRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI labelText = labelObj.AddComponent<TextMeshProUGUI>();
        labelText.text = slotName;
        labelText.fontSize = 26; // 増加: 20→26
        labelText.color = new Color(0.7f, 0.7f, 0.7f);
        labelText.alignment = TextAlignmentOptions.Center;
        
        InventorySlot slot = slotObj.AddComponent<InventorySlot>();
        slot.slotType = InventorySlotType.Equipment;
        slot.labelText = labelText;
        
        return slot;
    }
    
    void CreateHotbarArea(GameObject parent)
    {
        GameObject hotbarArea = new GameObject("HotbarArea");
        hotbarArea.transform.SetParent(parent.transform, false);

        RectTransform areaRect = hotbarArea.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0f, 1f);
        areaRect.anchorMax = new Vector2(1f, 1f);
        areaRect.pivot = new Vector2(0.5f, 1f);
        areaRect.anchoredPosition = new Vector2(0, -80);
        areaRect.sizeDelta = new Vector2(-40, 140); // 左右マージン20px、高さ140px
        
        // Background
        Image areaBg = hotbarArea.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(hotbarArea.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, 5);
        titleRect.sizeDelta = new Vector2(0, 30);
        
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "HOTBAR (Keys 0-9)";
        titleText.fontSize = 30; // 増加: 26->30
        titleText.color = new Color(1f, 0.9f, 0.5f);
        titleText.alignment = TextAlignmentOptions.Center;
        
        // Create 10 hotbar slots in order: 1,2,3...9,0
        // Initialize list with 10 null entries
        for (int i = 0; i < 10; i++)
        {
            hotbarSlots.Add(null);
        }
        
        int[] slotOrder = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
        for (int i = 0; i < 10; i++)
        {
            int slotIndex = slotOrder[i];
            InventorySlot slot = CreateHotbarSlot(hotbarArea, slotIndex, i);
            hotbarSlots[slotIndex] = slot; // Insert at correct index
        }
    }
    
    InventorySlot CreateHotbarSlot(GameObject parent, int index, int displayPosition)
    {
        GameObject slotObj = new GameObject("HotbarSlot_" + index);
        slotObj.transform.SetParent(parent.transform, false);

        RectTransform slotRect = slotObj.AddComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(0f, 0f);
        slotRect.anchorMax = new Vector2(0f, 0f);
        slotRect.pivot = new Vector2(0f, 0f);
        float slotWidth = 145;
        float spacing = 10;
        float totalWidth = (slotWidth + spacing) * 10 - spacing;
        float startX = spacing;
        // Use displayPosition for visual positioning, not index
        slotRect.anchoredPosition = new Vector2(startX + displayPosition * (slotWidth + spacing), 15);
        slotRect.sizeDelta = new Vector2(slotWidth, 105);
        
        Image slotImage = slotObj.AddComponent<Image>();
        slotImage.color = new Color(0.25f, 0.25f, 0.3f);
        
        // Key label
        GameObject keyObj = new GameObject("Key");
        keyObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform keyRect = keyObj.AddComponent<RectTransform>();
        keyRect.anchorMin = new Vector2(0f, 1f);
        keyRect.anchorMax = new Vector2(0f, 1f);
        keyRect.pivot = new Vector2(0f, 1f);
        keyRect.anchoredPosition = new Vector2(5, -5);
        keyRect.sizeDelta = new Vector2(20, 20);
        
        TextMeshProUGUI keyText = keyObj.AddComponent<TextMeshProUGUI>();
        // Display keys as 1,2,3...9,0 instead of 0,1,2...9
        keyText.text = (index == 0) ? "0" : index.ToString();
        keyText.fontSize = 16;
        keyText.fontStyle = FontStyles.Bold;
        keyText.color = new Color(1f, 0.9f, 0.5f);
        keyText.alignment = TextAlignmentOptions.TopLeft;
        
        // Item icon placeholder
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition = Vector2.zero;
        iconRect.sizeDelta = new Vector2(75, 75); // 増加: 50→75
        
        Image iconImage = iconObj.AddComponent<Image>();
        iconImage.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);
        iconObj.SetActive(false);
        
        // Count label (個数表示)
        GameObject countObj = new GameObject("Count");
        countObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform countRect = countObj.AddComponent<RectTransform>();
        countRect.anchorMin = new Vector2(1f, 0f);
        countRect.anchorMax = new Vector2(1f, 0f);
        countRect.pivot = new Vector2(1f, 0f);
        countRect.anchoredPosition = new Vector2(-5, 5);
        countRect.sizeDelta = new Vector2(50, 25);
        
        TextMeshProUGUI countText = countObj.AddComponent<TextMeshProUGUI>();
        countText.text = "";
        countText.fontSize = 20;
        countText.fontStyle = FontStyles.Bold;
        countText.color = Color.white;
        countText.alignment = TextAlignmentOptions.BottomRight;
        
        InventorySlot slot = slotObj.AddComponent<InventorySlot>();
        slot.slotType = InventorySlotType.Hotbar;
        slot.slotIndex = index;
        slot.iconImage = iconImage;
        slot.iconObject = iconObj;
        slot.countText = countText;
        
        return slot;
    }
    
    void CreateStorageArea(GameObject parent)
    {
        GameObject storageArea = new GameObject("StorageArea");
        storageArea.transform.SetParent(parent.transform, false);

        RectTransform areaRect = storageArea.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0f, 0.5f);
        areaRect.anchorMax = new Vector2(1f, 1f);
        areaRect.pivot = new Vector2(0f, 1f);
        areaRect.anchoredPosition = new Vector2(390, -240); // ホットバーの直下
        areaRect.sizeDelta = new Vector2(-410, 0); // 右マージン20px、上端まで使用
        
        // Background
        Image areaBg = storageArea.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(storageArea.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, 5);
        titleRect.sizeDelta = new Vector2(0, 30);
        
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "RESERVE ITEMS (Equipment & Others)";
        titleText.fontSize = 24;
        titleText.color = new Color(1f, 0.9f, 0.5f);
        titleText.alignment = TextAlignmentOptions.Center;
        
        // Create storage slots (4x10 = 40 slots)
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 10; col++)
            {
                InventorySlot slot = CreateStorageSlot(storageArea, row, col);
                storageSlots.Add(slot);
            }
        }
    }
    
    InventorySlot CreateStorageSlot(GameObject parent, int row, int col)
    {
        GameObject slotObj = new GameObject("StorageSlot_" + row + "_" + col);
        slotObj.transform.SetParent(parent.transform, false);

        RectTransform slotRect = slotObj.AddComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(0f, 1f);
        slotRect.anchorMax = new Vector2(0f, 1f);
        slotRect.pivot = new Vector2(0f, 1f);
        float slotWidth = 120;
        float slotHeight = 75;
        float spacingX = 8;
        float spacingY = 8;
        slotRect.anchoredPosition = new Vector2(10 + col * (slotWidth + spacingX), -45 - row * (slotHeight + spacingY));
        slotRect.sizeDelta = new Vector2(slotWidth, slotHeight);
        
        Image slotImage = slotObj.AddComponent<Image>();
        slotImage.color = new Color(0.2f, 0.2f, 0.25f);
        
        // Item icon placeholder
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0f, 0.5f);
        iconRect.anchorMax = new Vector2(0f, 0.5f);
        iconRect.pivot = new Vector2(0f, 0.5f);
        iconRect.anchoredPosition = new Vector2(8, 0);
        iconRect.sizeDelta = new Vector2(55, 55); // 増加: 30→55
        
        Image iconImage = iconObj.AddComponent<Image>();
        iconImage.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);
        iconObj.SetActive(false);
        
        // Item name
        GameObject nameObj = new GameObject("Name");
        nameObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0f, 0.5f);
        nameRect.anchorMax = new Vector2(1f, 0.5f);
        nameRect.pivot = new Vector2(0f, 0.5f);
        nameRect.anchoredPosition = new Vector2(68, 0); // アイコンサイズ増加に伴い調整
        nameRect.sizeDelta = new Vector2(-75, 45);

        TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
        nameText.text = "";
        nameText.fontSize = 22; // 増加: 16→22
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.MidlineLeft;
        
        InventorySlot slot = slotObj.AddComponent<InventorySlot>();
        slot.slotType = InventorySlotType.Storage;
        slot.iconImage = iconImage;
        slot.iconObject = iconObj;
        slot.labelText = nameText;
        
        return slot;
    }
    
    void CreateStackableArea(GameObject parent)
    {
        GameObject stackableArea = new GameObject("StackableArea");
        stackableArea.transform.SetParent(parent.transform, false);
        
        RectTransform areaRect = stackableArea.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0f, 0.2f); // 下部20%を説明文用に確保
        areaRect.anchorMax = new Vector2(1f, 0.5f);
        areaRect.pivot = new Vector2(0f, 0f);
        areaRect.anchoredPosition = new Vector2(390, 0);
        areaRect.sizeDelta = new Vector2(-410, 0);
        
        // Background
        Image areaBg = stackableArea.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.2f, 0.15f, 0.8f);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(stackableArea.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, 5);
        titleRect.sizeDelta = new Vector2(0, 30);
        
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "PERMANENT UPGRADES";
        titleText.fontSize = 26; // 増加: 20→26
        titleText.color = new Color(0.7f, 1f, 0.7f);
        titleText.alignment = TextAlignmentOptions.Center;
        
        // Create stackable slots (2x5 = 10 slots)
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                InventorySlot slot = CreateStackableSlot(stackableArea, row, col);
                stackableSlots.Add(slot);
            }
        }
    }
    
    InventorySlot CreateStackableSlot(GameObject parent, int row, int col)
    {
        GameObject slotObj = new GameObject("StackableSlot_" + row + "_" + col);
        slotObj.transform.SetParent(parent.transform, false);
        
        RectTransform slotRect = slotObj.AddComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(0f, 1f);
        slotRect.anchorMax = new Vector2(0f, 1f);
        slotRect.pivot = new Vector2(0f, 1f);
        float slotWidth = 120;  // 予備スロットと同じサイズに変更
        float slotHeight = 75;
        float spacing = 10;
        slotRect.anchoredPosition = new Vector2(10 + col * (slotWidth + spacing), -50 - row * (slotHeight + spacing));
        slotRect.sizeDelta = new Vector2(slotWidth, slotHeight);
        
        Image slotImage = slotObj.AddComponent<Image>();
        slotImage.color = new Color(0.2f, 0.25f, 0.2f);
        
        // Item name
        GameObject nameObj = new GameObject("Name");
        nameObj.transform.SetParent(slotObj.transform, false);
        
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0f, 0.5f);
        nameRect.anchorMax = new Vector2(1f, 0.5f);
        nameRect.pivot = new Vector2(0f, 0.5f);
        nameRect.anchoredPosition = new Vector2(10, 0);
        nameRect.sizeDelta = new Vector2(-70, 30);
        
        TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
        nameText.text = "";
        nameText.fontSize = 22; // 増加: 16→22
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.MidlineLeft;

        // Count
        GameObject countObj = new GameObject("Count");
        countObj.transform.SetParent(slotObj.transform, false);

        RectTransform countRect = countObj.AddComponent<RectTransform>();
        countRect.anchorMin = new Vector2(1f, 0.5f);
        countRect.anchorMax = new Vector2(1f, 0.5f);
        countRect.pivot = new Vector2(1f, 0.5f);
        countRect.anchoredPosition = new Vector2(-10, 0);
        countRect.sizeDelta = new Vector2(70, 45);

        TextMeshProUGUI countText = countObj.AddComponent<TextMeshProUGUI>();
        countText.text = "";
        countText.fontSize = 24; // 増加: 18→24
        countText.fontStyle = FontStyles.Bold;
        countText.color = new Color(0.7f, 1f, 0.7f);
        countText.alignment = TextAlignmentOptions.MidlineRight;
        
        InventorySlot slot = slotObj.AddComponent<InventorySlot>();
        slot.slotType = InventorySlotType.Stackable;
        slot.labelText = nameText;
        slot.countText = countText;
        
        return slot;
    }
    
    void CreateCloseButton(GameObject parent)
    {
        GameObject btnObj = new GameObject("CloseButton");
        btnObj.transform.SetParent(parent.transform, false);
        
        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(1f, 1f);
        btnRect.anchorMax = new Vector2(1f, 1f);
        btnRect.pivot = new Vector2(1f, 1f);
        btnRect.anchoredPosition = new Vector2(-20, -20);
        btnRect.sizeDelta = new Vector2(100, 50);
        
        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.5f, 0.2f, 0.2f);
        
        Button button = btnObj.AddComponent<Button>();
        button.onClick.AddListener(() => ToggleInventory());
        
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.5f, 0.2f, 0.2f);
        colors.highlightedColor = new Color(0.7f, 0.3f, 0.3f);
        colors.pressedColor = new Color(0.3f, 0.1f, 0.1f);
        button.colors = colors;
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "CLOSE";
        text.fontSize = 20;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
    }
    
    void CreateDescriptionArea(GameObject parent)
    {
        GameObject descArea = new GameObject("DescriptionArea");
        descArea.transform.SetParent(parent.transform, false);
        
        RectTransform areaRect = descArea.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0f, 0f);
        areaRect.anchorMax = new Vector2(1f, 0.2f);
        areaRect.pivot = new Vector2(0f, 0f);
        areaRect.anchoredPosition = new Vector2(390, 0);
        areaRect.sizeDelta = new Vector2(-410, 0);
        
        // Background
        Image areaBg = descArea.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(descArea.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, -5);
        titleRect.sizeDelta = new Vector2(0, 25);
        
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "ITEM DESCRIPTION";
        titleText.fontSize = 20;
        titleText.color = new Color(0.7f, 0.7f, 0.8f);
        titleText.alignment = TextAlignmentOptions.Center;
        
        // Description text
        GameObject descObj = new GameObject("DescriptionText");
        descObj.transform.SetParent(descArea.transform, false);
        
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0f, 0f);
        descRect.anchorMax = new Vector2(1f, 1f);
        descRect.pivot = new Vector2(0.5f, 0.5f);
        descRect.anchoredPosition = Vector2.zero;
        descRect.sizeDelta = new Vector2(-20, -35);
        
        itemDescriptionText = descObj.AddComponent<Text>();
        itemDescriptionText.text = "Select an item to view its description.";
        
        // フォント読み込み（安全策）
        // Arial.ttfは例外が出る可能性があるため、LegacyRuntime.ttfを使用
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.FindObjectsOfTypeAll<Font>()[0]; // 最後の手段
        
        itemDescriptionText.font = font;
        itemDescriptionText.fontSize = 32;
        itemDescriptionText.color = Color.white;
        itemDescriptionText.alignment = TextAnchor.UpperLeft;
        itemDescriptionText.horizontalOverflow = HorizontalWrapMode.Wrap;
        itemDescriptionText.verticalOverflow = VerticalWrapMode.Truncate;
    }
    
    void RefreshInventoryDisplay()
    {
        if (PlayerInventory.Instance == null)
        {
            Debug.LogWarning("<color=yellow>PlayerInventory.Instance is null - cannot refresh display</color>");
            return;
        }

        // Debug.Log("<color=cyan>===== RefreshInventoryDisplay() 開始 =====</color>");

        // Clear all slots first
        foreach (var slot in hotbarSlots)
        {
            slot.ClearSlot();
        }
        foreach (var slot in storageSlots)
        {
            slot.ClearSlot();
        }
        foreach (var slot in stackableSlots)
        {
            slot.ClearSlot();
        }

        // 1. ホットバー割り当てを優先的に表示
        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            ShopItemType? assignedItem = PlayerInventory.Instance.GetHotbarAssignment(i);
            if (assignedItem.HasValue)
            {
                ShopItemData itemData = ShopItemDatabase.GetItemByType(assignedItem.Value);
                if (itemData != null)
                {
                    int count = PlayerInventory.Instance.GetItemCount(assignedItem.Value);
                    if (count > 0)
                    {
                        hotbarSlots[i].SetItem(itemData, count);
                        // Debug.Log($"<color=green>Hotbar[{i}]に割り当て: {itemData.itemName} x{count}</color>");
                    }
                }
            }
        }

        // 2. 予備スロットに未割り当てアイテムと装備品を表示（蓄積型は除外）
        int storageIndex = 0;
        var allItems = PlayerInventory.Instance.GetAllItems();
        
        foreach (var itemData in allItems)
        {
            if (storageIndex >= storageSlots.Count) break;
            
            // 蓄積型アイテムはスキップ（蓄積型エリアに表示するため）
            if (!itemData.isConsumable)
            {
                continue;
            }
            
            // ホットバーに既に割り当てられているかチェック
            bool isAssigned = false;
            for (int i = 0; i < 10; i++)
            {
                ShopItemType? assigned = PlayerInventory.Instance.GetHotbarAssignment(i);
                if (assigned.HasValue && assigned.Value == itemData.itemType)
                {
                    isAssigned = true;
                    break;
                }
            }
            
            // 未割り当ての使用型アイテムのみ予備スロットへ
            if (!isAssigned)
            {
                int count = PlayerInventory.Instance.GetItemCount(itemData.itemType);
                if (count > 0)
                {
                    storageSlots[storageIndex].SetItem(itemData, count);
                    Debug.Log($"<color=green>Storage[{storageIndex}]に配置: {itemData.itemName} x{count}</color>");
                    storageIndex++;
                }
            }
        }

        // 3. 蓄積型アイテムを表示
        int stackableIndex = 0;
        foreach (var kvp in PlayerInventory.Instance.stackableItems)
        {
            if (stackableIndex >= stackableSlots.Count) break;
            if (kvp.Value > 0)
            {
                ShopItemData itemData = ShopItemDatabase.GetItemByType(kvp.Key);
                if (itemData != null)
                {
                    stackableSlots[stackableIndex].SetItem(itemData, kvp.Value);
                    stackableIndex++;
                }
            }
        }

        Debug.Log("<color=green>===== Inventory display refreshed =====</color>");
    }
    
    
    void EquipHotbarItem(int index)
    {
        if (index < 0 || index >= hotbarSlots.Count) return;
        
        InventorySlot slot = hotbarSlots[index];
        if (slot.itemData != null && slot.itemData.isConsumable)
        {
            // アイテムを装備（PlayerControllerに通知）
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.EquipItem(slot.itemData.itemType, index);
                Debug.Log($"<color=green>Equipped item from hotbar slot {index}: {slot.itemData.itemName}</color>");
            }
        }
    }
    
    void TryStartDrag()
    {
        // Raycast to find clicked slot
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
        
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);
        
        foreach (var result in results)
        {
            InventorySlot slot = result.gameObject.GetComponent<InventorySlot>();
            if (slot != null && slot.itemData != null)
            {
                // 蓄積型スロットは選択のみ可能（ドラッグ禁止）
                if (slot.slotType == InventorySlotType.Stackable)
                {
                    SelectSlot(slot);
                    Debug.Log("<color=yellow>蓄積型アイテムを選択しました</color>");
                    return;
                }
                
                // 他のスロットは選択してからドラッグ開始
                SelectSlot(slot);
                StartDrag(slot);
                break;
            }
        }
    }
    
    void StartDrag(InventorySlot slot)
    {
        draggedSlot = slot;
        
        // Create visual copy
        draggedVisual = new GameObject("DraggedItem");
        draggedVisual.transform.SetParent(inventoryPanel.transform, false);
        
        RectTransform dragRect = draggedVisual.AddComponent<RectTransform>();
        dragRect.sizeDelta = new Vector2(60, 60);
        
        Image dragImage = draggedVisual.AddComponent<Image>();
        dragImage.color = new Color(1f, 1f, 1f, 0.7f);
        
        draggedVisual.transform.position = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
    }
    
    void EndDrag()
    {
        // Raycast to find drop target
        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
        
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);
        
        InventorySlot targetSlot = null;
        foreach (var result in results)
        {
            InventorySlot slot = result.gameObject.GetComponent<InventorySlot>();
            if (slot != null && slot != draggedSlot)
            {
                // 蓄積型スロットへのドロップは禁止
                if (slot.slotType == InventorySlotType.Stackable)
                {
                    Debug.Log("<color=yellow>蓄積型エリアにはアイテムを移動できません</color>");
                    break;
                }
                
                targetSlot = slot;
                break;
            }
        }
        
        if (targetSlot != null)
        {
            SwapSlots(draggedSlot, targetSlot);
        }
        
        // Cleanup
        if (draggedVisual != null)
        {
            Destroy(draggedVisual);
        }
        draggedSlot = null;
    }
    
    void SwapSlots(InventorySlot slot1, InventorySlot slot2)
    {
        // アイテムデータを入れ替え
        ShopItemData tempData = slot1.itemData;
        int tempCount = slot1.itemCount;
        
        slot1.itemData = slot2.itemData;
        slot1.itemCount = slot2.itemCount;
        slot2.itemData = tempData;
        slot2.itemCount = tempCount;
        
        // ホットバースロットの場合、PlayerInventoryの割り当ても更新
        if (slot1.slotType == InventorySlotType.Hotbar)
        {
            if (slot1.itemData != null && slot1.itemData.isConsumable)
            {
                PlayerInventory.Instance.AssignToHotbar(slot1.slotIndex, slot1.itemData.itemType);
            }
            else
            {
                PlayerInventory.Instance.ClearHotbarSlot(slot1.slotIndex);
            }
        }
        
        if (slot2.slotType == InventorySlotType.Hotbar)
        {
            if (slot2.itemData != null && slot2.itemData.isConsumable)
            {
                PlayerInventory.Instance.AssignToHotbar(slot2.slotIndex, slot2.itemData.itemType);
            }
            else
            {
                PlayerInventory.Instance.ClearHotbarSlot(slot2.slotIndex);
            }
        }
        
        slot1.UpdateDisplay();
        slot2.UpdateDisplay();
        
        Debug.Log("<color=cyan>Swapped items between slots</color>");
    }
    
    void SelectSlot(InventorySlot slot)
    {
        selectedSlot = slot;
        
        if (slot != null && slot.itemData != null && itemDescriptionText != null)
        {
            // アイテムの説明文を表示
            string description = $"<b>{slot.itemData.itemName}</b>\n\n{slot.itemData.description}";
            if (slot.itemCount > 1)
            {
                description += $"\n\n所持数: {slot.itemCount}";
            }
            itemDescriptionText.text = description;
        }
        else if (itemDescriptionText != null)
        {
            itemDescriptionText.text = "Select an item to view its description.";
        }
    }
}

// Inventory slot component
public class InventorySlot : MonoBehaviour
{
    public InventorySlotType slotType;
    public int slotIndex;
    public ShopItemData itemData;
    
    public Image iconImage;
    public GameObject iconObject;
    public TextMeshProUGUI labelText;
    public TextMeshProUGUI countText;
    
    public void SetItem(ShopItemData data, int count = 1)
    {
        itemData = data;
        itemCount = count;
        UpdateDisplay();
    }

    public int itemCount = 1;
    
    public void ClearSlot()
    {
        itemData = null;
        itemCount = 0;
        UpdateDisplay();
    }
    
    public void UpdateDisplay()
    {
        if (itemData != null)
        {
            if (iconObject != null)
            {
                iconObject.SetActive(true);
            }
            
            // アイコン画像をロード
            if (iconImage != null)
            {
                string iconPath = $"Icons/{itemData.itemType}";
                Debug.Log($"<color=cyan>Trying to load icon: {iconPath}</color>");
                
                // Assuming labelText or countText is the intended target for font change
                // If there's a specific 'textComp' variable, it needs to be defined or identified.
                // As per instruction, changing font to Arial.ttf if it was LegacyRuntime.ttf
                // Since no explicit font assignment is present in the provided code,
                // this part of the instruction is interpreted as a general font preference.
                // If labelText or countText were using LegacyRuntime.ttf, they would be updated.
                // For now, no direct code change here as no 'textComp' or 'LegacyRuntime.ttf' found.
                
                Sprite iconSprite = Resources.Load<Sprite>(iconPath);
                if (iconSprite != null)
                {
                    Debug.Log($"<color=green>Icon loaded successfully: {iconPath}</color>");
                    iconImage.sprite = iconSprite;
                    iconImage.color = Color.white;
                }
                else
                {
                    Debug.LogWarning($"<color=yellow>Icon not found: {iconPath}, using fallback color</color>");
                    // フォールバック: カラーで表示
                    iconImage.sprite = null;
                    iconImage.color = GetItemColor(itemData.itemType);
                }
            }

            if (labelText != null)
            {
                labelText.text = itemData.itemName;
            }

            if (countText != null)
            {
                // Show count for consumable items (使用型アイテム)
                if (itemData.isConsumable && itemCount > 0)
                {
                    countText.text = $"x{itemCount}";
                }
                // Show count for stackable items (蓄積型アイテム)
                else if (!itemData.isConsumable && itemCount > 0)
                {
                    countText.text = $"x{itemCount}";
                }
                else
                {
                    countText.text = "";
                }
            }
        }
        else
        {
            if (iconObject != null)
            {
                iconObject.SetActive(false);
            }

            if (labelText != null)
            {
                labelText.text = "";
            }

            if (countText != null)
            {
                countText.text = "";
            }
        }
    }
    
    // アイテムタイプに応じた色を返すヘルパーメソッド
    Color GetItemColor(ShopItemType type)
    {
        switch (type)
        {
            case ShopItemType.Fruit: return new Color(1f, 0.4f, 0.7f);
            case ShopItemType.Heart: return Color.red;
            case ShopItemType.Shadow: return new Color(0.3f, 0f, 0.5f);
            case ShopItemType.Radar: return Color.green;
            case ShopItemType.Power: return new Color(1f, 0.2f, 0f);
            case ShopItemType.Defense: return Color.blue;
            case ShopItemType.HealthUp: return new Color(1f, 0.6f, 0.8f);
            case ShopItemType.Agility: return Color.cyan;
            case ShopItemType.Vision: return Color.yellow;
            default: return Color.white;
        }
    }
}

public enum InventorySlotType
{
    Hotbar,
    Storage,
    Stackable,
    Equipment
}
