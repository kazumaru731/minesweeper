// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public int bombCount = 10;
    public GameObject blockPrefab;
    public GameObject playerPrefab;
    public GameObject goalPrefab;
    public GameObject wallPrefab;
    public GameObject monsterPrefab;
    public Font customFont;
    
    [Header("Generation Settings")]
    [Range(0f, 0.5f)]
    public float emptySpaceChance = 0.3f; // 空きマスの確率
    public int monsterCount = 3;

    private int[,] maze;
    private GameObject[,] blockInstances;
    private GameObject[,] textInstances;
    private GameObject playerInstance;
    private GameObject goalInstance;
    private List<GameObject> monsterInstances = new List<GameObject>();
    private Vector2Int playerStartPos;

    void Start()
    {
        // GameManagerが明示的に呼び出すため、Start()では何もしない
        Debug.Log("<color=yellow>MazeGenerator.Start() - GameManagerからの呼び出しを待機中</color>");

        // 以下はGameManager.StartNewLevel()から呼び出される
        // GenerateMaze();
        // PlacePlayerRandomly(); // プレイヤーを先に配置
        // PlaceBombs(bombCount); // その後ボムを配置（プレイヤー周辺を避ける）
        // CreateBoundaryWalls();
        // GenerateFloor();
        // RenderMaze();
        // PlaceGoal();
        // PlaceMonsters();
    }

    public void GenerateFloor()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.layer = 2;
        floor.transform.position = new Vector3((width - 1) / 2f, -0.01f, (height - 1) / 2f);
        floor.transform.localScale = new Vector3(width / 10f, 1, height / 10f);
        
        Material defaultMaterial = new Material(Shader.Find("Standard"));
        defaultMaterial.color = new Color(0.85f, 0.85f, 0.85f);
        
        Texture2D tileTexture = CreateTileTexture();
        defaultMaterial.mainTexture = tileTexture;
        defaultMaterial.mainTextureScale = new Vector2(width, height);
        
        floor.GetComponent<Renderer>().material = defaultMaterial;
    }
    
    Texture2D CreateTileTexture()
    {
        int size = 64;
        Texture2D texture = new Texture2D(size, size);
        
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                if (x == 0 || y == 0 || x == size - 1 || y == size - 1)
                {
                    texture.SetPixel(x, y, new Color(0.6f, 0.6f, 0.6f));
                }
                else
                {
                    texture.SetPixel(x, y, new Color(0.9f, 0.9f, 0.9f));
                }
            }
        }
        
        texture.Apply();
        texture.filterMode = FilterMode.Point;
        return texture;
    }

    public void GenerateMaze()
    {
        maze = new int[width, height];
        blockInstances = new GameObject[width, height];
        textInstances = new GameObject[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                maze[x, y] = 0;
            }
        }
    }

    public void PlaceBombs(int bombCount)
    {
        int placedBombs = 0;

        while (placedBombs < bombCount)
        {
            int x = UnityEngine.Random.Range(0, width);
            int y = UnityEngine.Random.Range(0, height);

            // プレイヤーの周囲（3x3マス）はボム配置禁止
            bool isNearPlayer = false;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (x == playerStartPos.x + dx && y == playerStartPos.y + dy)
                    {
                        isNearPlayer = true;
                        break;
                    }
                }
                if (isNearPlayer) break;
            }

            if (!isNearPlayer && maze[x, y] == 0)
            {
                maze[x, y] = -1;
                placedBombs++;
            }
        }
        
        Debug.Log($"{placedBombs}個のボムを配置しました（プレイヤー周辺を除外）");
    }

    public void PlacePlayerRandomly()
    {
        if (playerPrefab != null)
        {
            bool placed = false;
            while (!placed)
            {
                int x = UnityEngine.Random.Range(1, width - 1);
                int y = UnityEngine.Random.Range(1, height - 1);

                // 中央付近に配置
                if (maze[x, y] == 0)
                {
                    playerStartPos = new Vector2Int(x, y);
                    Vector3 startPosition = new Vector3(x, 0.5f, y);
                    playerInstance = Instantiate(playerPrefab, startPosition, Quaternion.identity);
                    playerInstance.layer = 2;

                    // カメラを探して設定
                    Debug.Log("<color=cyan>プレイヤー配置後、カメラを探しています...</color>");
                    CameraFollow[] cameraFollows = FindObjectsOfType<CameraFollow>();
                    
                    if (cameraFollows.Length > 0)
                    {
                        foreach (CameraFollow follow in cameraFollows)
                        {
                            follow.player = playerInstance.transform;
                            follow.enabled = true;
                            follow.gameObject.GetComponent<Camera>().enabled = true;
                            Debug.Log($"<color=green>カメラにプレイヤーを設定: {follow.gameObject.name}</color>");
                        }
                    }
                    else
                    {
                        Debug.LogWarning("<color=orange>CameraFollowが見つかりません！Camera.mainを試します</color>");
                        if (Camera.main != null)
                        {
                            CameraFollow followScript = Camera.main.GetComponent<CameraFollow>();
                            if (followScript != null)
                            {
                                followScript.player = playerInstance.transform;
                                Debug.Log($"<color=green>Camera.mainにプレイヤーを設定</color>");
                            }
                        }
                    }
                    
                    placed = true;
                    Debug.Log($"プレイヤーを配置: ({x}, {y})");
                }
            }
        }
        else
        {
            Debug.LogError("Player prefab is not assigned!");
        }
    }

    public void PlaceGoal()
    {
        if (goalPrefab != null)
        {
            bool placed = false;
            int attempts = 0;
            int maxAttempts = width * height;
            int minDistanceFromPlayer = 6; // プレイヤーから最低6マス以上離す

            while (!placed && attempts < maxAttempts)
            {
                attempts++;

                // マップ全体からランダムに選択
                int x = UnityEngine.Random.Range(0, width);
                int y = UnityEngine.Random.Range(0, height);

                // プレイヤーからの距離をチェック（マンハッタン距離）
                int distanceFromPlayer = Mathf.Abs(x - playerStartPos.x) + Mathf.Abs(y - playerStartPos.y);

                // 条件：ボムでない、プレイヤーから十分離れている
                if (maze[x, y] == 0 && distanceFromPlayer >= minDistanceFromPlayer)
                {
                    Vector3 goalPosition = new Vector3(x, 0.5f, y);
                    goalInstance = Instantiate(goalPrefab, goalPosition, Quaternion.identity);

                    // その場所にブロックがあれば削除
                    if (blockInstances[x, y] != null)
                    {
                        Destroy(blockInstances[x, y]);
                        blockInstances[x, y] = null;
                    }

                    placed = true;
                    Debug.Log($"ゴールを配置: ({x}, {y}), プレイヤーからの距離: {distanceFromPlayer}マス");
                }
            }

            // どうしても配置できない場合は距離を緩和
            if (!placed)
            {
                Debug.LogWarning("ゴール配置失敗、距離条件を緩和します");
                minDistanceFromPlayer = 4;

                while (!placed && attempts < maxAttempts * 2)
                {
                    attempts++;
                    int x = UnityEngine.Random.Range(0, width);
                    int y = UnityEngine.Random.Range(0, height);
                    int distanceFromPlayer = Mathf.Abs(x - playerStartPos.x) + Mathf.Abs(y - playerStartPos.y);

                    if (maze[x, y] == 0 && distanceFromPlayer >= minDistanceFromPlayer)
                    {
                        Vector3 goalPosition = new Vector3(x, 0.5f, y);
                        goalInstance = Instantiate(goalPrefab, goalPosition, Quaternion.identity);

                        if (blockInstances[x, y] != null)
                        {
                            Destroy(blockInstances[x, y]);
                            blockInstances[x, y] = null;
                        }

                        placed = true;
                        Debug.Log($"ゴールを配置（緩和条件）: ({x}, {y}), 距離: {distanceFromPlayer}");
                    }
                }
            }
        }
        else
        {
            Debug.LogError("Goal prefab is not assigned!");
        }
    }

    public void PlaceMonsters()
    {
        if (monsterPrefab == null)
        {
            Debug.LogWarning("Monster prefab is not assigned!");
            return;
        }

        int placedMonsters = 0;
        int attempts = 0;
        int maxAttempts = width * height;

        while (placedMonsters < monsterCount && attempts < maxAttempts)
        {
            attempts++;
            int x = UnityEngine.Random.Range(0, width);
            int y = UnityEngine.Random.Range(0, height);

            if (maze[x, y] == 0 && blockInstances[x, y] == null)
            {
                if (playerInstance != null)
                {
                    Vector3 playerPos = playerInstance.transform.position;
                    if (Mathf.Abs(x - playerPos.x) < 4 && Mathf.Abs(y - playerPos.z) < 4)
                    {
                        continue;
                    }
                }

                Vector3 monsterPosition = new Vector3(x, 0.5f, y);
                GameObject monster = Instantiate(monsterPrefab, monsterPosition, Quaternion.identity);
                
                Monster monsterScript = monster.GetComponent<Monster>();
                if (monsterScript == null)
                {
                    monsterScript = monster.AddComponent<Monster>();
                }
                
                GameManager gameManager = FindObjectOfType<GameManager>();
                if (gameManager != null)
                {
                    monsterScript.InitializeForStage(gameManager.GetCurrentLevel());
                }
                
                monsterInstances.Add(monster);
                placedMonsters++;
                
                Debug.Log($"モンスターを配置: ({x}, {y})");
            }
        }

        Debug.Log($"合計 {placedMonsters} 体のモンスターを配置しました");
    }

    public void CreateBoundaryWalls()
    {
        GameObject prefabToUse = wallPrefab != null ? wallPrefab : blockPrefab;
        
        if (prefabToUse == null)
        {
            Debug.LogError("No prefab available for boundary walls!");
            return;
        }

        for (int x = -1; x <= width; x++)
        {
            Vector3 topWallPos = new Vector3(x, 0, -1);
            GameObject topWall = Instantiate(prefabToUse, topWallPos, Quaternion.identity);
            topWall.name = "BoundaryWall";
            
            Renderer wallRenderer = topWall.GetComponent<Renderer>();
            if (wallRenderer != null)
            {
                wallRenderer.material.color = new Color(0.3f, 0.3f, 0.3f);
            }

            Vector3 bottomWallPos = new Vector3(x, 0, height);
            GameObject bottomWall = Instantiate(prefabToUse, bottomWallPos, Quaternion.identity);
            bottomWall.name = "BoundaryWall";
            
            wallRenderer = bottomWall.GetComponent<Renderer>();
            if (wallRenderer != null)
            {
                wallRenderer.material.color = new Color(0.3f, 0.3f, 0.3f);
            }
        }

        for (int y = -1; y <= height; y++)
        {
            Vector3 leftWallPos = new Vector3(-1, 0, y);
            GameObject leftWall = Instantiate(prefabToUse, leftWallPos, Quaternion.identity);
            leftWall.name = "BoundaryWall";
            
            Renderer wallRenderer = leftWall.GetComponent<Renderer>();
            if (wallRenderer != null)
            {
                wallRenderer.material.color = new Color(0.3f, 0.3f, 0.3f);
            }

            Vector3 rightWallPos = new Vector3(width, 0, y);
            GameObject rightWall = Instantiate(prefabToUse, rightWallPos, Quaternion.identity);
            rightWall.name = "BoundaryWall";
            
            wallRenderer = rightWall.GetComponent<Renderer>();
            if (wallRenderer != null)
            {
                wallRenderer.material.color = new Color(0.3f, 0.3f, 0.3f);
            }
        }
    }

    public void RenderMaze()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // プレイヤーの周囲（3x3マス）は空きマスにする
                bool isNearPlayer = false;
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (x == playerStartPos.x + dx && y == playerStartPos.y + dy)
                        {
                            isNearPlayer = true;
                            break;
                        }
                    }
                    if (isNearPlayer) break;
                }

                // ブロック配置判定
                bool shouldPlaceBlock = false;
                if (!isNearPlayer)
                {
                    // ボムの場所には必ずブロックを配置
                    if (maze[x, y] == -1)
                    {
                        shouldPlaceBlock = true;
                    }
                    else
                    {
                        // 周囲にボムがある場所は必ずブロック配置
                        int bombsAround = CountSurroundingBombs(x, y);
                        if (bombsAround > 0)
                        {
                            shouldPlaceBlock = true;
                        }
                        else
                        {
                            shouldPlaceBlock = Random.value > emptySpaceChance;
                        }
                    }
                }

                if (shouldPlaceBlock)
                {
                    GameObject block = Instantiate(blockPrefab, new Vector3(x, 0, y), Quaternion.identity);
                    blockInstances[x, y] = block;
                }

                // 数字テキストは常に作成（非表示状態）
                GameObject textObject = new GameObject($"Text_{x}_{y}");
                textObject.transform.position = new Vector3(x, 0.01f, y);
                textObject.transform.rotation = Quaternion.Euler(90, 0, 0);
                textObject.layer = 2;
                TextMesh textMesh = textObject.AddComponent<TextMesh>();

                int surroundingBombs = CountSurroundingBombs(x, y);
                textMesh.text = surroundingBombs > 0 ? surroundingBombs.ToString() : "";
                textMesh.color = surroundingBombs > 0 ? GetColorForBombCount(surroundingBombs) : Color.clear;
                textMesh.fontSize = 200;
                textMesh.characterSize = 0.05f;
                textMesh.anchor = TextAnchor.MiddleCenter;
                textMesh.fontStyle = FontStyle.Bold;
                textMesh.alignment = TextAlignment.Center;
                
                if (customFont != null)
                {
                    textMesh.font = customFont;
                    MeshRenderer meshRenderer = textObject.GetComponent<MeshRenderer>();
                    if (meshRenderer != null)
                    {
                        meshRenderer.material = customFont.material;
                    }
                }
                else
                {
                    textMesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }
                
                MeshRenderer textRenderer = textObject.GetComponent<MeshRenderer>();
                if (textRenderer != null)
                {   
                    textRenderer.sortingOrder = 1;
                }
                
                MeshCollider meshCollider = textObject.GetComponent<MeshCollider>();
                if (meshCollider != null)
                {
                    Destroy(meshCollider);
                }
                
                // プレイヤー周辺は最初から表示
                if (isNearPlayer)
                {
                    textObject.SetActive(true);
                }
                else
                {
                    textObject.SetActive(false);
                }
                
                textInstances[x, y] = textObject;
            }
        }
    }

    public void DigBlock(int x, int y)
    {
        if (maze[x, y] == -1)
        {
            Debug.Log("Game Over! You hit a bomb!");
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                uiManager.ShowGameOver();
            }
        }
        else if (maze[x, y] == 0)
        {
            int surroundingBombs = CountSurroundingBombs(x, y);

            GameObject textObject = textInstances[x, y];
            if (textObject != null)
            {
                TextMesh textMesh = textObject.GetComponent<TextMesh>();
                if (textMesh != null)
                {
                    textMesh.text = surroundingBombs > 0 ? surroundingBombs.ToString() : "";
                    textMesh.color = surroundingBombs > 0 ? GetColorForBombCount(surroundingBombs) : Color.clear;
                }
                textObject.SetActive(true);
            }

            GameObject block = blockInstances[x, y];
            if (block != null)
            {
                Vector3 blockPos = block.transform.position;
                Destroy(block);
                blockInstances[x, y] = null;
                
                // ミニマップにブロック破壊を通知
                if (MinimapSystem.Instance != null)
                {
                    MinimapSystem.Instance.OnBlockDestroyed(x, y);
                }
                
                // コイン獲得（1コイン）
                if (DungeonProgressManager.Instance != null)
                {
                    DungeonProgressManager.Instance.AddCoins(1, blockPos);
                }
                
                PlayerStats playerStats = PlayerStats.Instance;
                if (playerStats != null && Random.value < playerStats.coinDropChance)
                {
                    ShopManager shopManager = FindObjectOfType<ShopManager>();
                    if (shopManager != null)
                    {
                        shopManager.playerCoins += 1;
                        Debug.Log("コインを獲得！");
                    }
                }
            }
        }
    }

    int CountSurroundingBombs(int x, int y)
    {
        int count = 0;

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && nx < width && ny >= 0 && ny < height && maze[nx, ny] == -1)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public void DisplaySurroundingBombs(int x, int y)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                {
                    int surroundingBombs = CountSurroundingBombs(nx, ny);
                    GameObject textObject = textInstances[nx, ny];
                    if (textObject != null)
                    {
                        TextMesh textMesh = textObject.GetComponent<TextMesh>();
                        if (textMesh != null)
                        {
                            textMesh.text = surroundingBombs > 0 ? surroundingBombs.ToString() : "";
                            textMesh.color = surroundingBombs > 0 ? GetColorForBombCount(surroundingBombs) : Color.clear;
                        }
                        textObject.SetActive(true);
                    }
                }
            }
        }
    }

    public void ClearSurroundingBlocks(int x, int y)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                {
                    if (maze[nx, ny] != -1 && blockInstances[nx, ny] != null)
                    {
                        Destroy(blockInstances[nx, ny]);
                        blockInstances[nx, ny] = null;
                    }
                    
                    if (textInstances[nx, ny] != null)
                    {
                        textInstances[nx, ny].SetActive(true);
                    }
                }
            }
        }
    }

    public GameObject GetBlockInstance(int x, int y)
    {
        if (blockInstances == null)
        {
            Debug.LogWarning("blockInstancesがまだ初期化されていません");
            return null;
        }

        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            Debug.LogWarning($"座標が範囲外です: x={x}, y={y}");
            return null;
        }

        return blockInstances[x, y];
    }

    public bool IsBomb(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return maze[x, y] == -1;
        }
        return false;
    }

    public bool IsGoal(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return blockInstances[x, y] == goalInstance;
        }
        return false;
    }
    
    public bool IsGoalObject(GameObject obj)
    {
        return obj != null && obj == goalInstance;
    }

    private Color GetColorForBombCount(int count)
    {
        switch (count)
        {
            case 1: return new Color(0f, 0f, 1f);
            case 2: return new Color(0f, 0.5f, 0f);
            case 3: return new Color(1f, 0f, 0f);
            case 4: return new Color(0f, 0f, 0.5f);
            case 5: return new Color(0.5f, 0f, 0f);
            case 6: return new Color(0f, 0.5f, 0.5f);
            case 7: return new Color(0f, 0f, 0f);
            case 8: return new Color(0.5f, 0.5f, 0.5f);
            default: return Color.white;
        }
    }

    public bool IsBoundaryWall(GameObject obj)
    {
        return obj != null && obj.name == "BoundaryWall";
    }
}
