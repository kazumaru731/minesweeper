using UnityEngine;

/// <summary>
/// 障害物システムの診断ツール
/// 障害物が正しく生成されているか確認する
/// </summary>
public class ObstacleDiagnostics : MonoBehaviour
{
    void Start()
    {
        // 2秒後に診断を実行（障害物生成を待つ）
        Invoke("RunDiagnostics", 2f);
    }
    
    void Update()
    {
        // Oキーで診断を再実行
        if (Input.GetKeyDown(KeyCode.O))
        {
            Debug.Log("<color=cyan>===== 障害物診断を実行 =====</color>");
            RunDiagnostics();
        }
    }
    
    void RunDiagnostics()
    {
        Debug.Log("<color=cyan>━━━━━ 障害物システム診断開始 ━━━━━</color>");
        
        // 1. ObstacleGenerator の存在確認
        ObstacleGenerator generator = FindObjectOfType<ObstacleGenerator>();
        if (generator == null)
        {
            Debug.LogError("<color=red>❌ ObstacleGenerator が見つかりません！</color>");
            Debug.LogError("<color=red>   解決方法: 空のGameObjectを作成し、ObstacleGenerator.csをアタッチしてください</color>");
            return;
        }
        else
        {
            Debug.Log("<color=green>✓ ObstacleGenerator が見つかりました</color>");
            Debug.Log($"  - 壊せない壁の確率: {generator.unbreakableWallChance * 100}%");
            Debug.Log($"  - 穴の確率: {generator.pitChance * 100}%");
        }
        
        // 2. MazeGenerator の存在確認
        MazeGenerator mazeGen = FindObjectOfType<MazeGenerator>();
        if (mazeGen == null)
        {
            Debug.LogError("<color=red>❌ MazeGenerator が見つかりません！</color>");
            return;
        }
        else
        {
            Debug.Log($"<color=green>✓ MazeGenerator が見つかりました (サイズ: {mazeGen.width}x{mazeGen.height})</color>");
        }
        
        // 3. 障害物オブジェクトの検索
        GameObject[] unbreakableWalls = GameObject.FindGameObjectsWithTag("UnbreakableWall");
        GameObject[] pits = GameObject.FindGameObjectsWithTag("Pit");
        
        // タグで見つからない場合は名前で検索
        if (unbreakableWalls.Length == 0)
        {
            unbreakableWalls = FindObjectsByName("UnbreakableWall");
        }
        if (pits.Length == 0)
        {
            pits = FindObjectsByName("Pit");
        }
        
        Debug.Log($"<color=yellow>━━━━━ 障害物の数 ━━━━━</color>");
        Debug.Log($"  壊せない壁: {unbreakableWalls.Length}個");
        Debug.Log($"  穴: {pits.Length}個");
        
        if (unbreakableWalls.Length == 0 && pits.Length == 0)
        {
            Debug.LogWarning("<color=yellow>⚠ 障害物が1つも見つかりません！</color>");
            Debug.LogWarning("<color=yellow>  考えられる原因:</color>");
            Debug.LogWarning("<color=yellow>  1. ObstacleGenerator の生成確率が低すぎる（0%になっていないか確認）</color>");
            Debug.LogWarning("<color=yellow>  2. GenerateObstacles() が呼ばれていない</color>");
            Debug.LogWarning("<color=yellow>  3. マップサイズが小さすぎる</color>");
        }
        else
        {
            Debug.Log("<color=green>✓ 障害物が生成されています</color>");
            
            // 最初の数個の位置を表示
            if (unbreakableWalls.Length > 0)
            {
                Debug.Log("<color=cyan>  壊せない壁の位置:</color>");
                for (int i = 0; i < Mathf.Min(5, unbreakableWalls.Length); i++)
                {
                    Vector3 pos = unbreakableWalls[i].transform.position;
                    Debug.Log($"    [{i}] {unbreakableWalls[i].name} at ({pos.x:F1}, {pos.y:F1}, {pos.z:F1})");
                }
                if (unbreakableWalls.Length > 5)
                {
                    Debug.Log($"    ... 他 {unbreakableWalls.Length - 5}個");
                }
            }
            
            if (pits.Length > 0)
            {
                Debug.Log("<color=cyan>  穴の位置:</color>");
                for (int i = 0; i < Mathf.Min(5, pits.Length); i++)
                {
                    Vector3 pos = pits[i].transform.position;
                    Debug.Log($"    [{i}] {pits[i].name} at ({pos.x:F1}, {pos.y:F1}, {pos.z:F1})");
                }
                if (pits.Length > 5)
                {
                    Debug.Log($"    ... 他 {pits.Length - 5}個");
                }
            }
        }
        
        // 4. タグの確認
        Debug.Log("<color=yellow>━━━━━ タグの状態 ━━━━━</color>");
        bool unbreakableWallTagExists = CheckTagExists("UnbreakableWall");
        bool pitTagExists = CheckTagExists("Pit");
        
        if (unbreakableWallTagExists)
        {
            Debug.Log("<color=green>✓ UnbreakableWall タグが登録されています</color>");
        }
        else
        {
            Debug.LogWarning("<color=yellow>⚠ UnbreakableWall タグが未登録です</color>");
            Debug.LogWarning("<color=yellow>  Tools > Setup Obstacle Tags を実行してください</color>");
        }
        
        if (pitTagExists)
        {
            Debug.Log("<color=green>✓ Pit タグが登録されています</color>");
        }
        else
        {
            Debug.LogWarning("<color=yellow>⚠ Pit タグが未登録です</color>");
            Debug.LogWarning("<color=yellow>  Tools > Setup Obstacle Tags を実行してください</color>");
        }
        
        Debug.Log("<color=cyan>━━━━━ 診断完了 ━━━━━</color>");
        Debug.Log("<color=cyan>Oキーを押すと再診断できます</color>");
    }
    
    GameObject[] FindObjectsByName(string nameContains)
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        System.Collections.Generic.List<GameObject> found = new System.Collections.Generic.List<GameObject>();
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.Contains(nameContains))
            {
                found.Add(obj);
            }
        }
        
        return found.ToArray();
    }
    
    bool CheckTagExists(string tagName)
    {
        try
        {
            GameObject.FindGameObjectsWithTag(tagName);
            return true;
        }
        catch (UnityException)
        {
            return false;
        }
    }
    
    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 14;
        style.normal.textColor = Color.yellow;
        style.padding = new RectOffset(10, 10, 10, 10);
        
        GUI.Label(new Rect(10, Screen.height - 30, 300, 30), "[O] キー: 障害物診断", style);
    }
}
