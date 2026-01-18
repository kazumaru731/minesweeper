
using UnityEngine;
using System.Collections.Generic;

public class FlagManager : MonoBehaviour
{
    public static FlagManager Instance { get; private set; }

    private Dictionary<Vector2Int, GameObject> flags = new Dictionary<Vector2Int, GameObject>();
    private HashSet<Vector2Int> flaggedPositions = new HashSet<Vector2Int>();
    private PlayerController player;
    public float visibilityRadius = 8f;  // 視界半径

    public GameObject flagPrefab;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("<color=green>FlagManager initialized</color>");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CreateFlagPrefab();
        player = FindObjectOfType<PlayerController>();
    }
    
    void Update()
    {
        UpdateFlagVisibility();
    }
    
    void UpdateFlagVisibility()
    {
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
            if (player == null) return;
        }
        
        Vector2Int playerPos = player.GetGridPosition();
        
        foreach (var kvp in flags)
        {
            Vector2Int flagPos = kvp.Key;
            GameObject flag = kvp.Value;
            
            if (flag != null)
            {
                // プレイヤーからの距離を計算
                float distance = Vector2Int.Distance(playerPos, flagPos);
                
                // 視界内なら表示、外なら非表示
                flag.SetActive(distance <= visibilityRadius);
            }
        }
    }

    void CreateFlagPrefab()
    {
        // Create flag prefab programmatically
        flagPrefab = new GameObject("FlagPrefab");
        flagPrefab.SetActive(false);

        // Create pole
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Pole";
        pole.transform.SetParent(flagPrefab.transform);
        pole.transform.localPosition = new Vector3(0, 0.5f, 0);
        pole.transform.localScale = new Vector3(0.05f, 0.5f, 0.05f);
        pole.GetComponent<Renderer>().material.color = new Color(0.3f, 0.2f, 0.1f); // Brown
        Destroy(pole.GetComponent<Collider>());

        // Create flag
        GameObject flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
        flag.name = "Flag";
        flag.transform.SetParent(flagPrefab.transform);
        flag.transform.localPosition = new Vector3(0.15f, 0.8f, 0);
        flag.transform.localScale = new Vector3(0.3f, 0.2f, 0.05f);
        flag.GetComponent<Renderer>().material.color = Color.red;
        Destroy(flag.GetComponent<Collider>());

        Debug.Log("<color=green>Flag prefab created</color>");
    }

    public bool ToggleFlag(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        if (flaggedPositions.Contains(pos))
        {
            // Remove flag
            RemoveFlag(x, y);
            
            // ミニマップに旗削除を通知
            if (MinimapSystem.Instance != null)
            {
                MinimapSystem.Instance.OnFlagPlaced(x, y);  // 削除も同じメソッドでOK
            }
            
            Debug.Log($"<color=yellow>Flag removed at ({x}, {y})</color>");
            return false;
        }
        else
        {
            // Add flag
            AddFlag(x, y);
            
            // ミニマップに旗追加を通知
            if (MinimapSystem.Instance != null)
            {
                MinimapSystem.Instance.OnFlagPlaced(x, y);
            }
            
            Debug.Log($"<color=green>Flag placed at ({x}, {y})</color>");
            return true;
        }
    }

    void AddFlag(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        if (flaggedPositions.Contains(pos))
        {
            Debug.LogWarning($"Flag already exists at ({x}, {y})");
            return;
        }

        // Instantiate flag
        GameObject newFlag = Instantiate(flagPrefab);
        newFlag.SetActive(true);
        // ブロックのすぐ上に配置（Y=1.5がブロックの上面）
        newFlag.transform.position = new Vector3(x, 0, y);  // 0.7f → 1.5f
        newFlag.name = $"Flag_({x},{y})";

        flags[pos] = newFlag;
        flaggedPositions.Add(pos);
        
        // 追加後すぐに視界チェック
        UpdateFlagVisibility();
    }

    void RemoveFlag(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);

        if (!flaggedPositions.Contains(pos))
        {
            Debug.LogWarning($"No flag at ({x}, {y})");
            return;
        }

        if (flags.ContainsKey(pos))
        {
            Destroy(flags[pos]);
            flags.Remove(pos);
        }

        flaggedPositions.Remove(pos);
    }

    public bool IsFlagged(int x, int y)
    {
        return flaggedPositions.Contains(new Vector2Int(x, y));
    }
    
    public bool HasFlag(int x, int y)
    {
        return flaggedPositions.Contains(new Vector2Int(x, y));
    }

    public int GetFlagCount()
    {
        return flaggedPositions.Count;
    }

    public void ClearAllFlags()
    {
        foreach (var flag in flags.Values)
        {
            if (flag != null)
            {
                Destroy(flag);
            }
        }

        flags.Clear();
        flaggedPositions.Clear();

        Debug.Log("<color=yellow>All flags cleared</color>");
    }
}