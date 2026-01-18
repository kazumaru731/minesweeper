// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class FogOfWarDebug : MonoBehaviour
{
    private FogOfWar fogOfWar;
    
    void Start()
    {
        fogOfWar = FindObjectOfType<FogOfWar>();
    }
    
    void OnGUI()
    {
        if (fogOfWar == null) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label($"Vision Range: {fogOfWar.visionRange:F1}");
        GUILayout.Label($"Fade Distance: {fogOfWar.fadeDistance:F1}");
        
        GUILayout.Label("デバッグコントロール:");
        if (GUILayout.Button("Vision Range +0.5"))
        {
            fogOfWar.visionRange += 0.5f;
        }
        if (GUILayout.Button("Vision Range -0.5"))
        {
            fogOfWar.visionRange = Mathf.Max(1f, fogOfWar.visionRange - 0.5f);
        }
        if (GUILayout.Button("Fade Distance +0.2"))
        {
            fogOfWar.fadeDistance += 0.2f;
        }
        if (GUILayout.Button("Fade Distance -0.2"))
        {
            fogOfWar.fadeDistance = Mathf.Max(0.2f, fogOfWar.fadeDistance - 0.2f);
        }
        
        GUILayout.EndArea();
    }
}
