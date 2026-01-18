// 2026/01/12 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using System.Collections.Generic;

public class Monster : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 30;
    public int currentHealth = 30;
    public int attackPower = 5;
    public int coinDropAmount = 2;

    [Header("Grid Position")]
    public Vector2Int gridPosition;
    
    [Header("Optimization")]
    public float visibilityCheckRadius = 10f;  // プレイヤーからこの距離以内でアニメーション有効

    private MazeGenerator mazeGenerator;
    private PlayerController player;
    private Vector3 targetPosition;
    private bool isMoving = false;
    public float moveSpeed = 10f;  // 移動速度を上げてレスポンス向上
    private CharacterAnimationController animController;
    private WalkingAnimation walkingAnim;
    private bool isAnimationEnabled = true;

    void Start()
    {
        mazeGenerator = FindObjectOfType<MazeGenerator>();
        player = FindObjectOfType<PlayerController>();
        animController = GetComponent<CharacterAnimationController>();
        walkingAnim = GetComponent<WalkingAnimation>();

        currentHealth = maxHealth;
        targetPosition = transform.position;

        gridPosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );

        // Check for duplicate monsters at same position
        Monster[] allMonsters = FindObjectsOfType<Monster>();
        foreach (Monster other in allMonsters)
        {
            if (other == this) continue;
            if (other.gridPosition == gridPosition)
            {
                Debug.LogWarning($"<color=orange>Duplicate monster at ({gridPosition.x}, {gridPosition.y})! Destroying {gameObject.name}</color>");
                Destroy(gameObject);
                return;
            }
        }

        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.RegisterMonster(this);
        }

        Debug.Log($"<color=yellow>Monster initialized at ({gridPosition.x}, {gridPosition.y})</color>");
    }

    void OnDestroy()
    {
        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.UnregisterMonster(this);
        }
    }

    void Update()
    {
        // 視界範囲チェック（アニメーション最適化）
        UpdateAnimationState();
        
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;

                if (walkingAnim != null && isAnimationEnabled)
                {
                    walkingAnim.StopWalking();
                }
            }
        }
    }
    
    void UpdateAnimationState()
    {
        if (player == null)
        {
            player = FindObjectOfType<PlayerController>();
            if (player == null) return;
        }
        
        // プレイヤーからの距離を計算
        float distance = Vector2Int.Distance(gridPosition, player.GetGridPosition());
        bool shouldEnableAnimation = distance <= visibilityCheckRadius;
        
        // 状態が変わった場合のみ更新
        if (shouldEnableAnimation != isAnimationEnabled)
        {
            isAnimationEnabled = shouldEnableAnimation;
            
            if (animController != null)
            {
                animController.enabled = isAnimationEnabled;
            }
            
            if (walkingAnim != null)
            {
                walkingAnim.enabled = isAnimationEnabled;
            }
        }
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public void TakeTurn()
    {
        if (player == null) return;

        // Shadowアイテムでステルス状態の場合は何もしない
        if (PlayerInventory.Instance != null && PlayerInventory.Instance.IsInvisibleToMonsters())
        {
            Debug.Log($"<color=cyan>{gameObject.name} cannot detect player (Shadow active)</color>");
            return;
        }

        Vector2Int playerPos = player.GetGridPosition();
        float distance = Vector2Int.Distance(gridPosition, playerPos);

        if (distance <= 1.5f)
        {
            AttackPlayer();
        }
        else
        {
            MoveTowardsPlayer();
        }
    }

    void MoveTowardsPlayer()
    {
        if (player == null || mazeGenerator == null) return;

        Vector2Int playerPos = player.GetGridPosition();

        List<Vector2Int> path = FindPath(gridPosition, playerPos);

        if (path != null && path.Count > 1)
        {
            Vector2Int nextPos = path[1];

            if (nextPos != playerPos)
            {
                if (!IsMonsterAtPosition(nextPos))
                {
                    if (animController != null && isAnimationEnabled)
                    {
                        Vector3 targetWorldPos = new Vector3(nextPos.x, transform.position.y, nextPos.y);
                        animController.FaceDirection(targetWorldPos);
                    }

                    if (walkingAnim != null && isAnimationEnabled)
                    {
                        walkingAnim.StartWalking();
                    }

                    gridPosition = nextPos;
                    targetPosition = new Vector3(nextPos.x, 0.5f, nextPos.y);
                    isMoving = true;
                    Debug.Log($"Monster moving to ({gridPosition.x}, {gridPosition.y})");
                }
                else
                {
                    Debug.Log($"<color=orange>Monster cannot move: another monster at ({nextPos.x}, {nextPos.y})</color>");
                }
            }
        }
    }

    bool IsMonsterAtPosition(Vector2Int position)
    {
        Monster[] allMonsters = FindObjectsOfType<Monster>();
        foreach (Monster monster in allMonsters)
        {
            if (monster == this) continue;

            if (monster.gridPosition == position)
            {
                return true;
            }

            if (monster.isMoving)
            {
                Vector2Int targetGridPos = new Vector2Int(
                    Mathf.RoundToInt(monster.targetPosition.x),
                    Mathf.RoundToInt(monster.targetPosition.z)
                );
                if (targetGridPos == position)
                {
                    return true;
                }
            }
        }
        return false;
    }

    List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        List<PathNode> openList = new List<PathNode>();
        HashSet<Vector2Int> closedList = new HashSet<Vector2Int>();

        PathNode startNode = new PathNode(start, null, 0, GetHeuristic(start, goal));
        openList.Add(startNode);

        int maxIterations = 1000;
        int iterations = 0;

        while (openList.Count > 0 && iterations < maxIterations)
        {
            iterations++;

            PathNode currentNode = GetLowestFNode(openList);

            if (currentNode.position == goal)
            {
                return ReconstructPath(currentNode);
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode.position);

            Vector2Int[] directions = {
                new Vector2Int(0, 1),
                new Vector2Int(0, -1),
                new Vector2Int(-1, 0),
                new Vector2Int(1, 0)
            };

            foreach (Vector2Int dir in directions)
            {
                Vector2Int neighborPos = currentNode.position + dir;

                if (neighborPos.x < 0 || neighborPos.x >= mazeGenerator.width ||
                    neighborPos.y < 0 || neighborPos.y >= mazeGenerator.height)
                {
                    continue;
                }

                if (closedList.Contains(neighborPos))
                {
                    continue;
                }

                if (neighborPos != goal)
                {
                    GameObject block = mazeGenerator.GetBlockInstance(neighborPos.x, neighborPos.y);
                    if (block != null)
                    {
                        continue;
                    }
                    
                    // 壊せない壁のチェック：モンスターは壊せない壁を通れない
                    if (ObstacleGenerator.Instance != null && 
                        ObstacleGenerator.Instance.IsUnbreakableWall(neighborPos.x, neighborPos.y))
                    {
                        continue;
                    }
                    
                    // 穴のチェック：モンスターは穴を通れない
                    if (ObstacleGenerator.Instance != null && 
                        ObstacleGenerator.Instance.IsPit(neighborPos.x, neighborPos.y))
                    {
                        // 板が設置されていても、モンスターは穴を通れない
                        continue;
                    }

                    // REMOVED: Monster position check during pathfinding
                    // Monsters can plan paths through other monsters
                    // They just cannot actually move to occupied tiles (checked in MoveTowardsPlayer)
                }

                float newG = currentNode.g + 1;
                float h = GetHeuristic(neighborPos, goal);

                PathNode existingNode = openList.Find(n => n.position == neighborPos);

                if (existingNode == null)
                {
                    PathNode newNode = new PathNode(neighborPos, currentNode, newG, h);
                    openList.Add(newNode);
                }
                else if (newG < existingNode.g)
                {
                    existingNode.parent = currentNode;
                    existingNode.g = newG;
                }
            }
        }

        return null;
    }

    float GetHeuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    PathNode GetLowestFNode(List<PathNode> list)
    {
        PathNode lowest = list[0];
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i].f < lowest.f)
            {
                lowest = list[i];
            }
        }
        return lowest;
    }

    List<Vector2Int> ReconstructPath(PathNode endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        PathNode current = endNode;

        while (current != null)
        {
            path.Add(current.position);
            current = current.parent;
        }

        path.Reverse();
        return path;
    }

    void AttackPlayer()
    {
        if (player != null && animController != null && isAnimationEnabled)
        {
            animController.FaceDirection(player.transform.position);
            animController.PlayAttackAnimation();
        }

        PlayerStats playerStats = PlayerStats.Instance;
        if (playerStats != null)
        {
            Debug.Log($"Monster attacks player! Damage: {attackPower}");
            playerStats.TakeDamage(attackPower);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"<color=red>===== Monster.TakeDamage called on {gameObject.name} =====</color>");
        Debug.Log($"Monster takes {damage} damage! HP: {currentHealth}/{maxHealth}");

        MonsterHealthBar healthBar = GetComponent<MonsterHealthBar>();
        if (healthBar == null)
        {
            Debug.Log($"<color=yellow>MonsterHealthBar not found, adding component to {gameObject.name}</color>");
            healthBar = gameObject.AddComponent<MonsterHealthBar>();
            Debug.Log($"<color=green>MonsterHealthBar added to {gameObject.name}</color>");
        }
        else
        {
            Debug.Log($"<color=green>MonsterHealthBar already exists on {gameObject.name}</color>");
        }

        Debug.Log($"<color=cyan>Calling ShowHealthBar() on {gameObject.name}</color>");
        healthBar.ShowHealthBar();

        if (animController != null && isAnimationEnabled)
        {
            animController.PlayHitAnimation();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Monster defeated!");
        
        Vector3 deathPos = transform.position;

        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.RecordMonsterDefeated();
            
            // コイン獲得（3コイン）
            DungeonProgressManager.Instance.AddCoins(3, deathPos);
        }

        ShopManager shopManager = FindObjectOfType<ShopManager>();
        if (shopManager != null)
        {
            shopManager.playerCoins += coinDropAmount;

            if (DungeonProgressManager.Instance != null)
            {
                DungeonProgressManager.Instance.RecordCoinCollected(coinDropAmount);
            }

            Debug.Log($"Gained {coinDropAmount} coins!");
        }

        Destroy(gameObject);
    }

    public void InitializeForStage(int stageLevel)
    {
        maxHealth = 30 + (stageLevel * 10);
        currentHealth = maxHealth;
        attackPower = 5 + (stageLevel * 2);
        coinDropAmount = 2 + stageLevel;
    }
}

public class PathNode
{
    public Vector2Int position;
    public PathNode parent;
    public float g;
    public float h;
    public float f { get { return g + h; } }

    public PathNode(Vector2Int position, PathNode parent, float g, float h)
    {
        this.position = position;
        this.parent = parent;
        this.g = g;
        this.h = h;
    }
}