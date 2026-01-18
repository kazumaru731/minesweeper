// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SceneTransitionEffect : MonoBehaviour
{
    public static SceneTransitionEffect Instance { get; private set; }
    
    private Image fadeImage;
    private Canvas canvas;
    
    void Awake()
    {
        // シングルトン設定
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        Debug.Log("<color=cyan>★ SceneTransitionEffect Awake called</color>");
        CreateFadeCanvas();
    }
    
    void CreateFadeCanvas()
    {
        // 既存のCanvasがあれば削除
        Canvas existingCanvas = GetComponentInChildren<Canvas>();
        if (existingCanvas != null)
        {
            Destroy(existingCanvas.gameObject);
        }
        
        // Canvas作成
        GameObject canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform);
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999; // 最前面
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();
        
        // フェード用Image
        GameObject imageObj = new GameObject("FadeImage");
        imageObj.transform.SetParent(canvasObj.transform, false);
        
        fadeImage = imageObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0); // 完全透明から開始
        fadeImage.raycastTarget = false; // クリック判定なし
        
        RectTransform rect = imageObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        
        Debug.Log("<color=green>★ SceneTransitionEffect initialized successfully</color>");
    }
    
    public void FadeOut(float duration, System.Action onComplete = null)
    {
        Debug.Log($"<color=yellow>FadeOut called: duration={duration}</color>");
        StartCoroutine(FadeCoroutine(0, 1, duration, onComplete));
    }
    
    public void FadeIn(float duration, System.Action onComplete = null)
    {
        Debug.Log($"<color=yellow>FadeIn called: duration={duration}</color>");
        StartCoroutine(FadeCoroutine(1, 0, duration, onComplete));
    }
    
    IEnumerator FadeCoroutine(float startAlpha, float endAlpha, float duration, System.Action onComplete)
    {
        if (fadeImage == null)
        {
            Debug.LogError("<color=red>fadeImage is null in FadeCoroutine!</color>");
            yield break;
        }
        
        float elapsed = 0f;
        Color color = fadeImage.color;
        
        Debug.Log($"<color=cyan>Fade start: {startAlpha} → {endAlpha}</color>");
        
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // Time.timeScaleに影響されない
            float t = elapsed / duration;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            fadeImage.color = color;
            yield return null;
        }
        
        color.a = endAlpha;
        fadeImage.color = color;
        
        Debug.Log($"<color=green>Fade complete: alpha={endAlpha}</color>");
        
        onComplete?.Invoke();
    }
    
    public void SetAlpha(float alpha)
    {
        if (fadeImage != null)
        {
            Color color = fadeImage.color;
            color.a = alpha;
            fadeImage.color = color;
            Debug.Log($"<color=cyan>SetAlpha: {alpha}</color>");
        }
        else
        {
            Debug.LogError("<color=red>fadeImage is null in SetAlpha!</color>");
        }
    }
}
