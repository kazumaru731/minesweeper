using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TestHealthBar : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
        {
            Debug.Log("<color=cyan>===== TEST: Finding health bar =====</color>");

            MonsterHealthBar[] healthBars = FindObjectsOfType<MonsterHealthBar>();
            Debug.Log($"Found {healthBars.Length} MonsterHealthBar components");

            foreach (MonsterHealthBar hb in healthBars)
            {
                Debug.Log($"<color=yellow>Checking {hb.gameObject.name}</color>");

                // Check all children
                Transform healthBarRoot = hb.transform.Find("HealthBar");
                if (healthBarRoot == null)
                {
                    Debug.LogError("HealthBar child not found!");
                    continue;
                }
                Debug.Log($"Found HealthBar at {healthBarRoot.position}");

                Transform canvas = healthBarRoot.Find("Canvas");
                if (canvas == null)
                {
                    Debug.LogError("Canvas not found!");
                    continue;
                }
                Debug.Log("Found Canvas");

                Transform background = canvas.Find("Background");
                if (background == null)
                {
                    Debug.LogError("Background not found!");
                    continue;
                }
                Debug.Log("Found Background");

                Transform fill = background.Find("Fill");
                if (fill == null)
                {
                    Debug.LogError("Fill not found!");
                    continue;
                }
                Debug.Log("Found Fill");

                // Check all components on Fill
                Component[] components = fill.GetComponents<Component>();
                Debug.Log($"Fill has {components.Length} components:");
                foreach (Component comp in components)
                {
                    Debug.Log($"  - {comp.GetType().Name}");
                }

                Image img = fill.GetComponent<Image>();
                if (img != null)
                {
                    Debug.Log($"<color=green>Image found!</color>");
                    Debug.Log($"  Type: {img.type}");
                    Debug.Log($"  FillMethod: {img.fillMethod}");
                    Debug.Log($"  FillAmount: {img.fillAmount}");
                    Debug.Log($"  Color: {img.color}");

                    // Try to change it
                    img.type = Image.Type.Filled;
                    img.fillMethod = Image.FillMethod.Horizontal;
                    img.fillAmount = 0.3f;
                    Debug.Log($"<color=cyan>Changed fillAmount to 0.3</color>");
                }
                else
                {
                    Debug.LogError("<color=red>Image component NOT FOUND on Fill object!</color>");
                }
            }
        }
    }
}