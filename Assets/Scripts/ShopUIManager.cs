using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ShopUIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject shopPanel;
    public TextMeshProUGUI coinText;
    public Transform itemContainer;
    public Transform basicItemContainer;
    public Button exitButton;

    [Header("Basic Items")]
    public GameObject torchButtonPrefab;
    public GameObject bridgeButtonPrefab;

    private ItemManager itemManager;
    private int playerCoins = 0;
    private bool isInitialShop = false; // ゲーム開始時のショップかどうか

    // アイテム価格
    private const int TORCH_PRICE = 1;
    private const int BRIDGE_PRICE = 3;

    void Start()
    {
        Debug.Log("<color=blue>===== ShopUIManager.Start() 呼び出し =====</color>");
        itemManager = FindObjectOfType<ItemManager>();

        // ショップパネルは既に作成されて表示中の可能性があるため、
        // Start()では非表示にしない
        // if (shopPanel != null)
        // {
        //     shopPanel.SetActive(false);
        // }
        Debug.Log($"<color=blue>ShopUIManager.Start() 完了 (shopPanel: {shopPanel != null})</color>");
    }

    public void OpenShop(int coins)
    {
        // Debug.Log("<color=magenta>=== OpenShop called ===</color>");
        // Debug.Log($"<color=magenta>playerCoins: {coins}</color>");

        playerCoins = coins;

        // ゲーム開始時（地上階）かどうかをチェック
        if (DungeonProgressManager.Instance != null)
        {
            isInitialShop = (DungeonProgressManager.Instance.currentFloor == 0);
            Debug.Log($"<color=magenta>isInitialShop: {isInitialShop}, currentFloor: {DungeonProgressManager.Instance.currentFloor}</color>");
        }

        if (shopPanel == null)
        {
            Debug.Log("<color=yellow>shopPanel is null, creating...</color>");
            CreateShopUI();
        }
        else
        {
            Debug.Log("<color=yellow>shopPanel exists, reusing...</color>");
        }

        UpdateCoinDisplay();

        Debug.Log($"<color=magenta>Setting shopPanel active: {shopPanel != null}</color>");
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
            Debug.Log($"<color=green>shopPanel.activeSelf: {shopPanel.activeSelf}</color>");
            Debug.Log($"<color=green>shopPanel.transform.childCount: {shopPanel.transform.childCount}</color>");
        }
        else
        {
            Debug.LogError("<color=red>shopPanel is still null after CreateShopUI!</color>");
        }

        // Time.timeScale = 0f; // REMOVED - Do not pause game
        Debug.Log("<color=magenta>=== OpenShop complete (Time.timeScale NOT modified) ===</color>");
    }

    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        Debug.Log("<color=cyan>ショップを閉じました</color>");

        // インベントリUIを更新
        if (InventoryUIManager.Instance != null)
        {
            Debug.Log("<color=yellow>インベントリUIを更新します</color>");
            InventoryUIManager.Instance.RefreshDisplay();
        }

        if (DungeonProgressManager.Instance != null)
        {
            // 初回ショップ（地上階）の場合、階層を1つ進める
            if (DungeonProgressManager.Instance.currentFloor == 0)
            {
                Debug.Log("<color=yellow>初回ショップ終了：地下1階へ進みます</color>");
                DungeonProgressManager.Instance.currentFloor = -1; // 地下1階に設定
            }

            DungeonProgressManager.Instance.CloseShopAndReloadScene();
        }
        else
        {
            Debug.LogError("<color=red>DungeonProgressManager.Instanceがnullです！</color>");
        }
    }

    void CreateShopUI()
    {
        Debug.Log("<color=cyan>ショップUIを作成中...</color>");

        // Canvas取得または作成
        Canvas[] allCanvases = FindObjectsOfType<Canvas>();
        Canvas canvas = null;

        Debug.Log($"<color=yellow>現在のCanvas数: {allCanvases.Length}</color>");

        // 既存のCanvasを探す
        foreach (Canvas c in allCanvases)
        {
            if (c.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                canvas = c;
                Debug.Log($"<color=green>既存のCanvasを使用: {canvas.name}</color>");
                break;
            }
        }

        // Canvasがない場合は作成
        if (canvas == null)
        {
            Debug.LogWarning("Canvasが見つからないため、新規作成します");
            GameObject canvasObj = new GameObject("ShopCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200; // 最前面に表示

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            canvasObj.AddComponent<GraphicRaycaster>();

            Debug.Log("<color=green>Canvasを新規作成しました</color>");
        }

        // Canvasが有効か確認
        if (!canvas.gameObject.activeInHierarchy)
        {
            canvas.gameObject.SetActive(true);
            Debug.Log("<color=yellow>Canvasを有効化しました</color>");
        }

        // ショップパネル作成
        shopPanel = new GameObject("ShopPanel");
        shopPanel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = shopPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;

        // 背景（明るい色でテスト）
        Image bgImage = shopPanel.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.3f, 1f); // 完全不透明に変更

        Debug.Log($"<color=green>ShopPanel作成: Active={shopPanel.activeSelf}, Parent={canvas.name}</color>");

        // タイトル
        CreateTitle(shopPanel);

        // コイン表示（左下）
        CreateCoinDisplay(shopPanel);

        // ランダムアイテムエリア（中央上）
        CreateRandomItemArea(shopPanel);

        // 基本アイテムエリア（中央下）
        CreateBasicItemArea(shopPanel);

        // 終了ボタン（右下）
        CreateExitButton(shopPanel);

        // Debug.Log("<color=green>ショップUI作成完了</color>");
        Debug.Log($"<color=green>Canvas: {canvas.name}, Active: {canvas.gameObject.activeInHierarchy}, SortingOrder: {canvas.sortingOrder}</color>");
        Debug.Log($"<color=green>ShopPanel: {shopPanel.name}, Active: {shopPanel.activeSelf}, Parent: {shopPanel.transform.parent.name}</color>");
    }

    void CreateTitle(GameObject parent)
    {
        GameObject titleObj = new GameObject("ShopTitle");
        titleObj.transform.SetParent(parent.transform, false);

        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, -30);
        titleRect.sizeDelta = new Vector2(600, 80);

        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "SHOP";
        titleText.fontSize = 60;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = new Color(1f, 0.9f, 0.5f);
        titleText.alignment = TextAlignmentOptions.Center;
    }

    void CreateCoinDisplay(GameObject parent)
    {
        GameObject coinObj = new GameObject("CoinDisplay");
        coinObj.transform.SetParent(parent.transform, false);

        RectTransform coinRect = coinObj.AddComponent<RectTransform>();
        coinRect.anchorMin = new Vector2(0, 0);
        coinRect.anchorMax = new Vector2(0, 0);
        coinRect.pivot = new Vector2(0, 0);
        coinRect.anchoredPosition = new Vector2(30, 30);
        coinRect.sizeDelta = new Vector2(250, 60);

        // 背景パネル
        Image bgPanel = coinObj.AddComponent<Image>();
        bgPanel.color = new Color(0.2f, 0.15f, 0.1f, 0.8f);

        // コインアイコン（仮で■を使用）
        GameObject iconObj = new GameObject("CoinIcon");
        iconObj.transform.SetParent(coinObj.transform, false);

        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0, 0.5f);
        iconRect.anchorMax = new Vector2(0, 0.5f);
        iconRect.pivot = new Vector2(0, 0.5f);
        iconRect.anchoredPosition = new Vector2(10, 0);
        iconRect.sizeDelta = new Vector2(40, 40);

        Image iconImage = iconObj.AddComponent<Image>();
        
        // Load coin icon
        Sprite coinSprite = Resources.Load<Sprite>("Icons/Coin");
        if (coinSprite != null)
        {
            iconImage.sprite = coinSprite;
            iconImage.color = Color.white;
        }
        else
        {
            iconImage.color = new Color(1f, 0.84f, 0f); // ゴールドフォールバック
        }

        // コインテキスト
        GameObject textObj = new GameObject("CoinText");
        textObj.transform.SetParent(coinObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.sizeDelta = Vector2.zero;
        textRect.offsetMin = new Vector2(60, 0);

        coinText = textObj.AddComponent<TextMeshProUGUI>();
        coinText.text = "0";
        coinText.fontSize = 36;
        coinText.fontStyle = FontStyles.Bold;
        coinText.color = new Color(1f, 0.9f, 0.5f);
        coinText.alignment = TextAlignmentOptions.MidlineLeft;
    }

    void CreateRandomItemArea(GameObject parent)
    {
        GameObject areaObj = new GameObject("RandomItemArea");
        areaObj.transform.SetParent(parent.transform, false);

        RectTransform areaRect = areaObj.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0.5f, 0.65f);
        areaRect.anchorMax = new Vector2(0.5f, 0.65f);
        areaRect.pivot = new Vector2(0.5f, 0.5f);
        areaRect.anchoredPosition = Vector2.zero;
        areaRect.sizeDelta = new Vector2(900, 200);

        // 背景
        Image areaBg = areaObj.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.15f, 0.2f, 0.7f);

        // タイトル
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(areaObj.transform, false);

        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 1);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.pivot = new Vector2(0.5f, 1);
        titleRect.anchoredPosition = new Vector2(0, -10);
        titleRect.sizeDelta = new Vector2(0, 40);

        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "Random Items";
        titleText.fontSize = 28;
        titleText.color = new Color(1f, 0.9f, 0.5f);
        titleText.alignment = TextAlignmentOptions.Center;

        itemContainer = areaObj.transform;

        // ランダムに3つのアイテムを表示
        ShopItemData[] randomItems = ShopItemDatabase.GetRandomItems(3);
        for (int i = 0; i < randomItems.Length; i++)
        {
            CreateShopItemButton(areaObj, randomItems[i], i);
        }
    }

    void CreateItemSlot(GameObject parent, int index)
    {
        GameObject slotObj = new GameObject($"ItemSlot_{index}");
        slotObj.transform.SetParent(parent.transform, false);

        RectTransform slotRect = slotObj.AddComponent<RectTransform>();
        slotRect.anchorMin = new Vector2(0.5f, 0.5f);
        slotRect.anchorMax = new Vector2(0.5f, 0.5f);
        slotRect.pivot = new Vector2(0.5f, 0.5f);
        slotRect.anchoredPosition = new Vector2(-300 + index * 300, -20);
        slotRect.sizeDelta = new Vector2(250, 120);

        // 枠
        Image slotBg = slotObj.AddComponent<Image>();
        slotBg.color = new Color(0.25f, 0.25f, 0.3f, 0.5f);

        // 「？」マーク
        GameObject textObj = new GameObject("QuestionMark");
        textObj.transform.SetParent(slotObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "?";
        text.fontSize = 72;
        text.color = new Color(0.5f, 0.5f, 0.5f);
        text.alignment = TextAlignmentOptions.Center;
    }

    void CreateShopItemButton(GameObject parent, ShopItemData item, int index)
    {
        GameObject btnObj = new GameObject($"ShopItem_{item.itemName}");
        btnObj.transform.SetParent(parent.transform, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(-300 + index * 300, -20);
        btnRect.sizeDelta = new Vector2(250, 140);

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = item.isConsumable ? new Color(0.3f, 0.25f, 0.3f) : new Color(0.25f, 0.3f, 0.25f);

        Button button = btnObj.AddComponent<Button>();
        button.onClick.AddListener(() => BuyShopItem(item));

        // ボタン色設定
        ColorBlock colors = button.colors;
        colors.normalColor = btnImage.color;
        colors.highlightedColor = btnImage.color * 1.3f;
        colors.pressedColor = btnImage.color * 0.7f;
        button.colors = colors;

        // アイコン
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(btnObj.transform, false);

        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 1f);
        iconRect.anchorMax = new Vector2(0.5f, 1f);
        iconRect.pivot = new Vector2(0.5f, 1f);
        iconRect.anchoredPosition = new Vector2(0, -10);
        iconRect.sizeDelta = new Vector2(50, 50);

        Image iconImage = iconObj.AddComponent<Image>();
        
        // アイコンをロード
        Sprite iconSprite = Resources.Load<Sprite>($"Icons/{item.itemType}");
        if (iconSprite != null)
        {
            iconImage.sprite = iconSprite;
            iconImage.color = Color.white;
        }
        else
        {
            // フォールバック: カラーで表示
            iconImage.color = GetItemColor(item.itemType);
        }

        // アイテム名
        GameObject nameObj = new GameObject("ItemName");
        nameObj.transform.SetParent(btnObj.transform, false);

        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 1);
        nameRect.anchorMax = new Vector2(1, 1);
        nameRect.pivot = new Vector2(0.5f, 1);
        nameRect.anchoredPosition = new Vector2(0, -70); // アイコンの下に配置
        nameRect.sizeDelta = new Vector2(-20, 30);

        TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
        nameText.text = item.itemName;
        nameText.fontSize = 28;
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Center;

        // 説明
        GameObject descObj = new GameObject("Description");
        descObj.transform.SetParent(btnObj.transform, false);

        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0, 0.5f);
        descRect.anchorMax = new Vector2(1, 0.5f);
        descRect.pivot = new Vector2(0.5f, 0.5f);
        descRect.anchoredPosition = Vector2.zero;
        descRect.sizeDelta = new Vector2(-20, 50);

        TextMeshProUGUI descText = descObj.AddComponent<TextMeshProUGUI>();
        descText.text = item.description;
        descText.fontSize = 16;
        descText.color = new Color(0.9f, 0.9f, 0.9f);
        descText.alignment = TextAlignmentOptions.Center;
        descText.enableWordWrapping = true;

        // 価格
        GameObject priceObj = new GameObject("Price");
        priceObj.transform.SetParent(btnObj.transform, false);

        RectTransform priceRect = priceObj.AddComponent<RectTransform>();
        priceRect.anchorMin = new Vector2(0.5f, 0);
        priceRect.anchorMax = new Vector2(0.5f, 0);
        priceRect.pivot = new Vector2(0.5f, 0);
        priceRect.anchoredPosition = new Vector2(0, 10);
        priceRect.sizeDelta = new Vector2(150, 30);

        TextMeshProUGUI priceText = priceObj.AddComponent<TextMeshProUGUI>();
        priceText.text = $"{item.price} COIN";
        priceText.fontSize = 24;
        priceText.fontStyle = FontStyles.Bold;
        priceText.color = new Color(1f, 0.84f, 0f);
        priceText.alignment = TextAlignmentOptions.Center;
    }

    void CreateBasicItemArea(GameObject parent)
    {
        GameObject areaObj = new GameObject("BasicItemArea");
        areaObj.transform.SetParent(parent.transform, false);

        RectTransform areaRect = areaObj.AddComponent<RectTransform>();
        areaRect.anchorMin = new Vector2(0.5f, 0.35f);
        areaRect.anchorMax = new Vector2(0.5f, 0.35f);
        areaRect.pivot = new Vector2(0.5f, 0.5f);
        areaRect.anchoredPosition = Vector2.zero;
        areaRect.sizeDelta = new Vector2(900, 220);

        // 背景
        Image areaBg = areaObj.AddComponent<Image>();
        areaBg.color = new Color(0.15f, 0.15f, 0.2f, 0.7f);

        // タイトル
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(areaObj.transform, false);

        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 1);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.pivot = new Vector2(0.5f, 1);
        titleRect.anchoredPosition = new Vector2(0, -10);
        titleRect.sizeDelta = new Vector2(0, 40);

        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "Basic Items";
        titleText.fontSize = 28;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Center;

        basicItemContainer = areaObj.transform;

        // たいまつボタン
        CreateTorchButton(areaObj);

        // 板ボタン
        CreateBridgeButton(areaObj);
    }

    void CreateTorchButton(GameObject parent)
    {
        GameObject btnObj = new GameObject("TorchButton");
        btnObj.transform.SetParent(parent.transform, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(-230, -25);
        btnRect.sizeDelta = new Vector2(380, 140);

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.3f, 0.25f, 0.2f);

        Button button = btnObj.AddComponent<Button>();
        button.onClick.AddListener(() => BuyTorch());

        // ボタン色設定
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.3f, 0.25f, 0.2f);
        colors.highlightedColor = new Color(0.4f, 0.35f, 0.3f);
        colors.pressedColor = new Color(0.2f, 0.15f, 0.1f);
        button.colors = colors;

        // アイコン（炎） - Imageで表現
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(btnObj.transform, false);

        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0, 0.5f);
        iconRect.anchorMax = new Vector2(0, 0.5f);
        iconRect.pivot = new Vector2(0, 0.5f);
        iconRect.anchoredPosition = new Vector2(20, 0);
        iconRect.sizeDelta = new Vector2(60, 60);

        Image iconImage = iconObj.AddComponent<Image>();
        
        // Load torch icon
        Sprite torchSprite = Resources.Load<Sprite>("Icons/Torch");
        if (torchSprite != null)
        {
            iconImage.sprite = torchSprite;
            iconImage.color = Color.white;
        }
        else
        {
            iconImage.color = new Color(1f, 0.5f, 0f); // オレンジ色（炎）フォールバック
        }

        // テキスト
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.3f, 0.5f);
        textRect.anchorMax = new Vector2(0.7f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = new Vector2(0, 100);

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "Torch";
        text.fontSize = 32;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;

        // 価格
        GameObject priceObj = new GameObject("Price");
        priceObj.transform.SetParent(btnObj.transform, false);

        RectTransform priceRect = priceObj.AddComponent<RectTransform>();
        priceRect.anchorMin = new Vector2(1, 0);
        priceRect.anchorMax = new Vector2(1, 0);
        priceRect.pivot = new Vector2(1, 0);
        priceRect.anchoredPosition = new Vector2(-15, 15);
        priceRect.sizeDelta = new Vector2(100, 40);

        TextMeshProUGUI priceText = priceObj.AddComponent<TextMeshProUGUI>();
        priceText.text = $"{TORCH_PRICE} COIN";
        priceText.fontSize = 28;
        priceText.fontStyle = FontStyles.Bold;
        priceText.color = new Color(1f, 0.84f, 0f);
        priceText.alignment = TextAlignmentOptions.BottomRight;
    }

    void CreateBridgeButton(GameObject parent)
    {
        GameObject btnObj = new GameObject("BridgeButton");
        btnObj.transform.SetParent(parent.transform, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(230, -25);
        btnRect.sizeDelta = new Vector2(380, 140);

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.25f, 0.2f, 0.15f);

        Button button = btnObj.AddComponent<Button>();
        button.onClick.AddListener(() => BuyBridge());

        // ボタン色設定
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.25f, 0.2f, 0.15f);
        colors.highlightedColor = new Color(0.35f, 0.3f, 0.25f);
        colors.pressedColor = new Color(0.15f, 0.1f, 0.05f);
        button.colors = colors;

        // アイコン（板）
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(btnObj.transform, false);

        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0, 0.5f);
        iconRect.anchorMax = new Vector2(0, 0.5f);
        iconRect.pivot = new Vector2(0, 0.5f);
        iconRect.anchoredPosition = new Vector2(20, 0);
        iconRect.sizeDelta = new Vector2(80, 60);

        Image iconImage = iconObj.AddComponent<Image>();
        
        // Load bridge icon
        Sprite bridgeSprite = Resources.Load<Sprite>("Icons/Bridge");
        if (bridgeSprite != null)
        {
            iconImage.sprite = bridgeSprite;
            iconImage.color = Color.white;
        }
        else
        {
            iconImage.color = new Color(0.6f, 0.4f, 0.2f); // 茶色フォールバック
        }

        // テキスト
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.3f, 0.5f);
        textRect.anchorMax = new Vector2(0.7f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = new Vector2(0, 100);

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "Bridge";
        text.fontSize = 32;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;

        // 価格
        GameObject priceObj = new GameObject("Price");
        priceObj.transform.SetParent(btnObj.transform, false);

        RectTransform priceRect = priceObj.AddComponent<RectTransform>();
        priceRect.anchorMin = new Vector2(1, 0);
        priceRect.anchorMax = new Vector2(1, 0);
        priceRect.pivot = new Vector2(1, 0);
        priceRect.anchoredPosition = new Vector2(-15, 15);
        priceRect.sizeDelta = new Vector2(100, 40);

        TextMeshProUGUI priceText = priceObj.AddComponent<TextMeshProUGUI>();
        priceText.text = $"{BRIDGE_PRICE} COIN";
        priceText.fontSize = 28;
        priceText.fontStyle = FontStyles.Bold;
        priceText.color = new Color(1f, 0.84f, 0f);
        priceText.alignment = TextAlignmentOptions.BottomRight;
    }

    void CreateExitButton(GameObject parent)
    {
        GameObject btnObj = new GameObject("ExitButton");
        btnObj.transform.SetParent(parent.transform, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(1, 0);
        btnRect.anchorMax = new Vector2(1, 0);
        btnRect.pivot = new Vector2(1, 0);
        btnRect.anchoredPosition = new Vector2(-30, 120);
        btnRect.sizeDelta = new Vector2(220, 70);

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.5f, 0.2f, 0.2f);

        exitButton = btnObj.AddComponent<Button>();
        exitButton.onClick.AddListener(() => CloseShop());

        // ボタン色設定
        ColorBlock colors = exitButton.colors;
        colors.normalColor = new Color(0.5f, 0.2f, 0.2f);
        colors.highlightedColor = new Color(0.7f, 0.3f, 0.3f);
        colors.pressedColor = new Color(0.3f, 0.1f, 0.1f);
        exitButton.colors = colors;

        // テキスト
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = "EXIT";
        text.fontSize = 32;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
    }

    void BuyTorch()
    {
        if (playerCoins >= TORCH_PRICE)
        {
            playerCoins -= TORCH_PRICE;

            if (itemManager != null)
            {
                itemManager.AddTorch(1);  // 1個追加
            }

            UpdateCoinDisplay();
            Debug.Log($"<color=green>たいまつを購入しました（残りコイン: {playerCoins}）</color>");
        }
        else
        {
            Debug.Log("<color=red>コインが足りません！</color>");
        }
    }

    void BuyBridge()
    {
        if (playerCoins >= BRIDGE_PRICE)
        {
            playerCoins -= BRIDGE_PRICE;

            if (itemManager != null)
            {
                itemManager.AddBridge(1);  // 1個追加（板はbridgeと同じ）
            }

            UpdateCoinDisplay();
            Debug.Log($"<color=green>板を購入しました（残りコイン: {playerCoins}）</color>");
        }
        else
        {
            Debug.Log("<color=red>コインが足りません！</color>");
        }
    }

    void BuyShopItem(ShopItemData item)
    {
        if (item == null)
        {
            Debug.LogError("<color=red>BuyShopItem: item is null!</color>");
            return;
        }

        Debug.Log($"<color=cyan>===== BuyShopItem called: {item.itemName} =====</color>");
        Debug.Log($"<color=cyan>PlayerCoins: {playerCoins}, Item Price: {item.price}</color>");

        if (playerCoins >= item.price)
        {
            // インベントリに追加
            if (PlayerInventory.Instance != null)
            {
                Debug.Log($"<color=yellow>PlayerInventory.Instance found, calling AddItem...</color>");
                bool added = PlayerInventory.Instance.AddItem(item);
                Debug.Log($"<color=yellow>AddItem returned: {added}</color>");

                if (added)
                {
                    playerCoins -= item.price;
                    UpdateCoinDisplay();
                    Debug.Log($"<color=green>{item.itemName}を購入しました（残りコイン: {playerCoins}）</color>");

                    // 購入後、すぐにインベントリの状態を確認
                    int itemCount = PlayerInventory.Instance.GetItemCount(item.itemType);
                    Debug.Log($"<color=green>現在のインベントリ内 {item.itemName} の数: {itemCount}</color>");
                }
                else
                {
                    Debug.LogWarning($"<color=orange>AddItem failed for {item.itemName}</color>");
                }
            }
            else
            {
                Debug.LogError("<color=red>PlayerInventory.Instance is null!</color>");
            }
        }
        else
        {
            Debug.Log($"<color=red>コインが足りません！ (必要: {item.price}, 所持: {playerCoins})</color>");
        }
    }

    void UpdateCoinDisplay()
    {
        if (coinText != null)
        {
            coinText.text = playerCoins.ToString();
        }

        // DungeonProgressManagerにコイン数を反映
        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.SetCoins(playerCoins);
        }
    }

    public int GetCoins()
    {
        return playerCoins;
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