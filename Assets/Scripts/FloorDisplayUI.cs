// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;

public class FloorDisplayUI : MonoBehaviour
{
    [Header("UI References")]
    public Text floorText;
    public Text nextFloorText;

    private DungeonProgressManager progressManager;

    void Start()
    {
        progressManager = DungeonProgressManager.Instance;

        if (progressManager == null)
        {
            Debug.LogError("FloorDisplayUI: DungeonProgressManagerÇ™å©Ç¬Ç©ÇËÇ‹ÇπÇÒ");
            return;
        }

        // UIÉeÉLÉXÉgÇ™ê›íËÇ≥ÇÍÇƒÇ¢Ç»Ç¢èÍçáÇÕé©ìÆê∂ê¨
        if (floorText == null)
        {
            CreateFloorUI();
        }

        UpdateDisplay();
    }

    void CreateFloorUI()
    {
        // Canvas ÇíTÇ∑Ç‹ÇΩÇÕçÏê¨
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        // åªç›ÇÃäKëwï\é¶
        GameObject floorObj = new GameObject("FloorText");
        floorObj.transform.SetParent(canvas.transform, false);

        RectTransform rectTransform = floorObj.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 1);
        rectTransform.anchorMax = new Vector2(0, 1);
        rectTransform.pivot = new Vector2(0, 1);
        rectTransform.anchoredPosition = new Vector2(20, -20);
        rectTransform.sizeDelta = new Vector2(300, 50);

        floorText = floorObj.AddComponent<Text>();
        floorText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        floorText.fontSize = 24;
        floorText.fontStyle = FontStyle.Bold;
        floorText.color = Color.white;
        floorText.alignment = TextAnchor.UpperLeft;

        // âeÇí«â¡
        Shadow shadow = floorObj.AddComponent<Shadow>();
        shadow.effectColor = Color.black;
        shadow.effectDistance = new Vector2(2, -2);

        // éüÇÃäKëwï\é¶
        GameObject nextFloorObj = new GameObject("NextFloorText");
        nextFloorObj.transform.SetParent(canvas.transform, false);

        RectTransform nextRectTransform = nextFloorObj.AddComponent<RectTransform>();
        nextRectTransform.anchorMin = new Vector2(0, 1);
        nextRectTransform.anchorMax = new Vector2(0, 1);
        nextRectTransform.pivot = new Vector2(0, 1);
        nextRectTransform.anchoredPosition = new Vector2(20, -55);
        nextRectTransform.sizeDelta = new Vector2(300, 30);

        nextFloorText = nextFloorObj.AddComponent<Text>();
        nextFloorText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        nextFloorText.fontSize = 16;
        nextFloorText.color = new Color(0.8f, 0.8f, 0.8f);
        nextFloorText.alignment = TextAnchor.UpperLeft;

        // âeÇí«â¡
        Shadow nextShadow = nextFloorObj.AddComponent<Shadow>();
        nextShadow.effectColor = Color.black;
        nextShadow.effectDistance = new Vector2(1, -1);

        Debug.Log("FloorDisplayUI: UIóvëfÇé©ìÆê∂ê¨ÇµÇ‹ÇµÇΩ");
    }

    void Update()
    {
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (progressManager == null || floorText == null) return;

        // åªç›ÇÃäKëw
        floorText.text = progressManager.GetFloorDisplayName();

        // éüÇÃäKëw
        if (nextFloorText != null)
        {
            nextFloorText.text = $"éü: {progressManager.GetNextFloorDisplayName()}";
        }
    }
}