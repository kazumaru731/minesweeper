// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

public class StairsGenerator : MonoBehaviour
{
    [Header("Stairs Settings")]
    public int stepCount = 5;
    public float stepHeight = 0.2f;
    public float stepDepth = 0.3f;
    public float startDepth = -0.5f;
    public Color stairsColor = new Color(0.4f, 0.3f, 0.2f);
    
    [Header("Visual Effects")]
    public bool enableDarknessEffect = true;
    public bool enableGoalLight = true;
    
    private bool hasGenerated = false;
    private GameObject darknessPlane;
    private Light goalLight;
    
    void Start()
    {
        if (!Application.isPlaying) return;
        
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        int sceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        
        if (sceneName == "TitleScene" || sceneIndex == 0)
        {
            Debug.Log("<color=yellow>TitleScene detected - skipping stairs generation</color>");
            return;
        }
        
        if (!hasGenerated)
        {
            SetupGoalCollider();
            RemoveFloorTile();
            GenerateStairs();
            CreateDarknessEffect();
            CreateGoalLight();
            hasGenerated = true;
        }
    }
    
    void SetupGoalCollider()
    {
        Collider goalCollider = GetComponent<Collider>();
        
        if (goalCollider == null)
        {
            BoxCollider boxCol = gameObject.AddComponent<BoxCollider>();
            boxCol.isTrigger = true;
            boxCol.size = new Vector3(1f, 1f, 1f);
            Debug.Log("<color=cyan>Goal Collider added as Trigger</color>");
        }
        else
        {
            goalCollider.isTrigger = true;
            Debug.Log("<color=cyan>Goal Collider set to Trigger mode</color>");
        }
    }
    
    void RemoveFloorTile()
    {
        // ゴール位置のグリッド座標
        Vector2Int goalGridPos = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );
        
        // 床を探して削除
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "Floor")
            {
                Vector2Int objGridPos = new Vector2Int(
                    Mathf.RoundToInt(obj.transform.position.x),
                    Mathf.RoundToInt(obj.transform.position.z)
                );
                
                if (objGridPos == goalGridPos)
                {
                    Destroy(obj);
                    Debug.Log($"<color=green>Floor tile removed at ({goalGridPos.x}, {goalGridPos.y})</color>");
                    break;
                }
            }
        }
    }
    
    void GenerateStairs()
    {
        // 既存の階段を削除
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("Step_") || child.name == "Entrance" || 
                child.name == "DarknessPlane" || child.name == "GoalLight")
            {
                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }
        
        // 階段の各段を生成
        for (int i = 0; i < stepCount; i++)
        {
            GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
            step.name = $"Step_{i}";
            step.transform.SetParent(transform);
            step.layer = 2; // Ignore Raycast
            
            float yPos = startDepth - (i * stepHeight);
            float zPos = i * stepDepth;
            float height = stepHeight * (stepCount - i);
            
            step.transform.localPosition = new Vector3(0, yPos - height / 2f, zPos);
            step.transform.localScale = new Vector3(1f, height, stepDepth);
            
            Renderer renderer = step.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = stairsColor;
            renderer.material = mat;
            
            // Colliderを完全に削除
            Collider stepCollider = step.GetComponent<Collider>();
            if (stepCollider != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(stepCollider);
                }
                else
                {
                    DestroyImmediate(stepCollider);
                }
            }
        }
        
        // 入り口部分（地面より下）
        GameObject entrance = GameObject.CreatePrimitive(PrimitiveType.Cube);
        entrance.name = "Entrance";
        entrance.transform.SetParent(transform);
        entrance.transform.localPosition = new Vector3(0, -0.15f, -0.15f); // 地面より下
        entrance.transform.localScale = new Vector3(1f, 0.15f, 0.25f);
        entrance.layer = 2; // Ignore Raycast
        
        Renderer entranceRenderer = entrance.GetComponent<Renderer>();
        Material entranceMat = new Material(Shader.Find("Standard"));
        entranceMat.color = new Color(0.35f, 0.25f, 0.15f); // やや暗い茶色
        entranceRenderer.material = entranceMat;
        
        // Colliderを完全に削除
        Collider entranceCollider = entrance.GetComponent<Collider>();
        if (entranceCollider != null)
        {
            if (Application.isPlaying)
            {
                Destroy(entranceCollider);
            }
            else
            {
                DestroyImmediate(entranceCollider);
            }
        }
        
        Debug.Log("<color=green>階段を生成しました（全Collider削除、Goal=Trigger）</color>");
    }
    
    void CreateDarknessEffect()
    {
        if (!enableDarknessEffect) return;
        
        // 暗い円形の平面を作成（地下の入り口感）
        darknessPlane = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        darknessPlane.name = "DarknessPlane";
        darknessPlane.transform.SetParent(transform);
        darknessPlane.transform.localPosition = new Vector3(0, -0.45f, 0);
        darknessPlane.transform.localScale = new Vector3(1.2f, 0.05f, 1.2f);
        darknessPlane.layer = 2; // Ignore Raycast
        
        // マテリアル設定（黒っぽい）
        Renderer renderer = darknessPlane.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.1f, 0.1f, 0.1f, 1f); // ほぼ黒
        mat.SetFloat("_Metallic", 0.2f);
        mat.SetFloat("_Glossiness", 0.1f);
        renderer.material = mat;
        
        // Colliderを削除
        Collider col = darknessPlane.GetComponent<Collider>();
        if (col != null)
        {
            Destroy(col);
        }
        
        Debug.Log("<color=magenta>暗闇エフェクトを追加</color>");
    }
    
    void CreateGoalLight()
    {
        if (!enableGoalLight) return;
        
        // ライトオブジェクト作成
        GameObject lightObj = new GameObject("GoalLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = new Vector3(0, 0.5f, 0);
        
        goalLight = lightObj.AddComponent<Light>();
        goalLight.type = LightType.Point;
        goalLight.color = new Color(1f, 0.9f, 0.5f); // 温かい黄色
        goalLight.range = 3f;
        goalLight.intensity = 2f;
        goalLight.shadows = LightShadows.Soft;
        
        // パーティクルエフェクト（光の粒）
        GameObject particleObj = new GameObject("GoalParticles");
        particleObj.transform.SetParent(lightObj.transform);
        particleObj.transform.localPosition = Vector3.zero;
        
        ParticleSystem particles = particleObj.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.startLifetime = 2f;
        main.startSpeed = 0.5f;
        main.startSize = 0.1f;
        main.startColor = new Color(1f, 0.9f, 0.5f, 0.8f);
        main.maxParticles = 20;
        
        var emission = particles.emission;
        emission.rateOverTime = 10f;
        
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;
        
        // ライトの点滅アニメーション
        StartCoroutine(PulsateLight());
        
        Debug.Log("<color=yellow>ゴールライトを追加</color>");
    }
    
    System.Collections.IEnumerator PulsateLight()
    {
        if (goalLight == null) yield break;
        
        float baseIntensity = 2f;
        float time = 0f;
        
        while (goalLight != null)
        {
            time += Time.deltaTime * 2f;
            goalLight.intensity = baseIntensity + Mathf.Sin(time) * 0.5f;
            yield return null;
        }
    }
}
