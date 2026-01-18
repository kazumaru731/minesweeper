// 2026/01/12 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.UI;

public class MonsterHealthBar : MonoBehaviour
{
    private Monster monster;
    private Canvas canvas;
    private Image hpBarFill;
    private GameObject hpBarObject;

    private bool isInitialized = false;
    private bool hasBeenAttacked = false;
    private float displayedHP = 1f;
    private float targetHP = 1f;

    void Awake()
    {
        monster = GetComponent<Monster>();
        if (monster == null)
        {
            Debug.LogError("MonsterHealthBar requires Monster component!");
            enabled = false;
            return;
        }
        Debug.Log($"<color=cyan>===== MonsterHealthBar Awake for {gameObject.name} =====</color>");
    }

    void Update()
    {
        if (hasBeenAttacked && hpBarObject != null && hpBarObject.activeSelf)
        {
            if (Camera.main != null)
            {
                hpBarObject.transform.LookAt(Camera.main.transform);
                hpBarObject.transform.Rotate(0, 180, 0);
            }

            UpdateHealthBar();
        }
    }

    public void ShowHealthBar()
    {
        Debug.Log($"<color=yellow>===== ShowHealthBar called for {gameObject.name} =====</color>");

        // Ensure monster is set
        if (monster == null)
        {
            monster = GetComponent<Monster>();
            Debug.Log($"<color=orange>Monster was null, re-fetching component</color>");
        }

        if (!isInitialized)
        {
            Debug.Log($"<color=yellow>Creating health bar for {gameObject.name}</color>");
            CreateHealthBar();
            isInitialized = true;

            if (monster != null)
            {
                float hpRatio = (float)monster.currentHealth / monster.maxHealth;
                displayedHP = hpRatio;
                targetHP = hpRatio;

                // CRITICAL: Set the initial fillAmount immediately
                if (hpBarFill != null)
                {
                    // Ensure type is Filled
                    hpBarFill.type = Image.Type.Filled;
                    hpBarFill.fillMethod = Image.FillMethod.Horizontal;
                    hpBarFill.fillOrigin = 0;

                    hpBarFill.fillAmount = hpRatio;
                    Debug.Log($"<color=cyan>===== Initial HP setup: HP={monster.currentHealth}/{monster.maxHealth}, Ratio={hpRatio:F2}, FillAmount set to {hpBarFill.fillAmount:F2}, Type={hpBarFill.type} =====</color>");
                }
                else
                {
                    Debug.LogError($"<color=red>hpBarFill is NULL after CreateHealthBar!</color>");
                }
            }
            else
            {
                Debug.LogError($"<color=red>monster is NULL in ShowHealthBar!</color>");
            }
        }
        else
        {
            Debug.Log($"<color=green>Health bar already initialized for {gameObject.name}</color>");
            if (monster != null)
            {
                targetHP = (float)monster.currentHealth / monster.maxHealth;
                Debug.Log($"<color=cyan>===== Updated targetHP={targetHP:F2} (current HP: {monster.currentHealth}/{monster.maxHealth}) =====</color>");
            }
        }

        hasBeenAttacked = true;

        if (hpBarObject != null)
        {
            hpBarObject.SetActive(true);
            Debug.Log($"<color=green>===== Health bar ACTIVATED for {gameObject.name} =====</color>");
        }
        else
        {
            Debug.LogError($"<color=red>===== hpBarObject is NULL for {gameObject.name}! =====</color>");
        }
    }

    void CreateHealthBar()
    {
        Debug.Log($"<color=yellow>===== CreateHealthBar START for {gameObject.name} =====</color>");

        hpBarObject = new GameObject("HealthBar");
        hpBarObject.transform.SetParent(transform);
        hpBarObject.transform.localPosition = new Vector3(0, 1.5f, 0);
        hpBarObject.transform.localRotation = Quaternion.identity;

        GameObject canvasObj = new GameObject("Canvas");
        canvasObj.transform.SetParent(hpBarObject.transform, false);
        canvasObj.transform.localPosition = Vector3.zero;
        canvasObj.transform.localRotation = Quaternion.identity;

        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(2f, 0.3f);
        canvasObj.transform.localScale = new Vector3(1f, 1f, 1f);

        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);

        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.5f, 0.5f);
        bgRect.anchorMax = new Vector2(0.5f, 0.5f);
        bgRect.pivot = new Vector2(0.5f, 0.5f);
        bgRect.anchoredPosition = Vector2.zero;
        bgRect.sizeDelta = new Vector2(2f, 0.3f);

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = CreateWhiteSprite();
        bgImage.type = Image.Type.Simple;
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        Debug.Log($"<color=cyan>Background created with sprite: {bgImage.sprite != null}</color>");

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(bgObj.transform, false);

        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0);
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.pivot = new Vector2(0, 0.5f);
        fillRect.anchoredPosition = Vector2.zero;
        fillRect.sizeDelta = Vector2.zero;

        hpBarFill = fillObj.AddComponent<Image>();

        // Set white sprite
        hpBarFill.sprite = CreateWhiteSprite();
        hpBarFill.color = new Color(0.8f, 0.1f, 0.1f, 1f);

        // Force Filled type BEFORE setting fillAmount
        hpBarFill.type = Image.Type.Filled;
        hpBarFill.fillMethod = Image.FillMethod.Horizontal;
        hpBarFill.fillOrigin = 0; // Fill from left
        hpBarFill.fillAmount = 1f;

        Debug.Log($"<color=cyan>Fill bar created - Sprite: {hpBarFill.sprite != null}, Type: {hpBarFill.type}, Method: {hpBarFill.fillMethod}, Amount: {hpBarFill.fillAmount}</color>");

        hpBarObject.SetActive(false);

        Debug.Log($"<color=green>===== CreateHealthBar COMPLETE for {gameObject.name} =====</color>");
    }

    void UpdateHealthBar()
    {
        if (monster == null || hpBarFill == null)
        {
            return;
        }

        // Smoothly lerp to target
        float previousDisplayedHP = displayedHP;
        displayedHP = Mathf.Lerp(displayedHP, targetHP, Time.deltaTime * 5f);
        hpBarFill.fillAmount = displayedHP;

        // Log when there's significant change
        if (Mathf.Abs(previousDisplayedHP - displayedHP) > 0.01f)
        {
            Debug.Log($"<color=magenta>HP Update: {monster.currentHealth}/{monster.maxHealth}, Target={targetHP:F2}, Displayed={displayedHP:F2}, Fill={hpBarFill.fillAmount:F2}</color>");
        }

        // Update color based on HP ratio
        if (displayedHP > 0.5f)
        {
            hpBarFill.color = new Color(0.8f, 0.1f, 0.1f, 1f);
        }
        else if (displayedHP > 0.25f)
        {
            hpBarFill.color = new Color(0.9f, 0.4f, 0f, 1f);
        }
        else
        {
            hpBarFill.color = new Color(0.6f, 0f, 0f, 1f);
        }
    }

    void OnDestroy()
    {
        if (hpBarObject != null)
        {
            Destroy(hpBarObject);
        }
    }

    Sprite CreateWhiteSprite()
    {
        // Create a 1x1 white texture
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();

        // Create sprite from texture
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
        return sprite;
    }
}