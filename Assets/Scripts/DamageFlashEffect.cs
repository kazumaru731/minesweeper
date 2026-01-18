// 2026/01/12 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageFlashEffect : MonoBehaviour
{
    public static DamageFlashEffect Instance { get; private set; }

    private Canvas flashCanvas;
    private Image flashImage;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        CreateFlashUI();
    }

    void CreateFlashUI()
    {
        GameObject canvasObj = new GameObject("DamageFlashCanvas");
        canvasObj.transform.SetParent(transform);
        flashCanvas = canvasObj.AddComponent<Canvas>();
        flashCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        flashCanvas.sortingOrder = 9999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject flashObj = new GameObject("FlashImage");
        flashObj.transform.SetParent(canvasObj.transform, false);

        RectTransform rect = flashObj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        flashImage = flashObj.AddComponent<Image>();
        flashImage.color = new Color(1f, 0f, 0f, 0f);
        flashImage.raycastTarget = false;

        Debug.Log("<color=green>DamageFlashEffect initialized</color>");
    }

    public void PlayDamageFlash()
    {
        StartCoroutine(FlashCoroutine());
    }

    IEnumerator FlashCoroutine()
    {
        float flashDuration = 0.3f;
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / flashDuration;

            float alpha;
            if (t < 0.2f)
            {
                alpha = Mathf.Lerp(0f, 0.5f, t / 0.2f);
            }
            else
            {
                alpha = Mathf.Lerp(0.5f, 0f, (t - 0.2f) / 0.8f);
            }

            flashImage.color = new Color(1f, 0f, 0f, alpha);
            yield return null;
        }

        flashImage.color = new Color(1f, 0f, 0f, 0f);
    }
}