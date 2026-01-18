
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDig : MonoBehaviour
{
    private MazeGenerator mazeGenerator;
    private GameManager gameManager;
    private GameObject targetedBlock;
    private Monster targetedMonster;
    private GameObject targetedPit;  // 選択中の穴
    private Renderer targetedRenderer;
    private Color originalColor;
    private Color originalCenterColor;  // Custom/Pitシェーダー用
    private Color originalEdgeColor;    // Custom/Pitシェーダー用
    private bool isCustomPitShader = false;  // Custom/Pitシェーダーかどうか
    private Vector3 lastPlayerPosition;
    private CharacterAnimationController animController;
    private Vector2Int targetedBlockPosition = new Vector2Int(-1, -1);
    private Vector2Int targetedPitPosition = new Vector2Int(-1, -1);  // 穴の位置

    public float digRange = 1.5f;
    public Color highlightColor = Color.yellow;

    void Start()
    {
        mazeGenerator = FindObjectOfType<MazeGenerator>();
        gameManager = FindObjectOfType<GameManager>();
        animController = GetComponent<CharacterAnimationController>();
        lastPlayerPosition = transform.position;

        if (mazeGenerator == null)
        {
            Debug.LogError("MazeGenerator not found in scene!");
        }

        if (animController == null)
        {
            Debug.LogWarning($"<color=orange>PlayerDig: CharacterAnimationController not found on {gameObject.name}!</color>");
        }
        else
        {
            Debug.Log($"<color=cyan>PlayerDig: AnimController found on {gameObject.name}</color>");
        }
    }

    void Update()
    {
        if (mazeGenerator == null)
        {
            return;
        }

        if (Vector3.Distance(transform.position, lastPlayerPosition) > 0.1f)
        {
            ClearTarget();
            lastPlayerPosition = transform.position;
        }

        if (targetedBlock != null)
        {
            if (Vector3.Distance(transform.position, targetedBlock.transform.position) > digRange)
            {
                ClearTarget();
            }
        }

        if (targetedMonster != null)
        {
            if (Vector3.Distance(transform.position, targetedMonster.transform.position) > digRange)
            {
                ClearTarget();
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());


            RaycastHit[] hits = Physics.RaycastAll(ray);
            if (hits.Length > 0)
            {
                // ヒットしたオブジェクトの中から優先順位に従って処理対象を決定
                // 優先順位: 1. Monster, 2. Goal, 3. Block/Pit/Wall

                GameObject finalTarget = null;
                Monster targetMonster = null;
                bool hitGoal = false;
                GameObject goalObj = null;

                // まずMonsterを探す（最優先）
                foreach (var hit in hits)
                {
                    GameObject obj = hit.collider.gameObject;
                    if (obj.layer == 2) continue; // Ignore Raycast layer

                    Monster m = obj.GetComponent<Monster>();
                    if (m == null) m = obj.GetComponentInParent<Monster>();

                    if (m != null)
                    {
                        targetMonster = m;
                        finalTarget = obj;
                        break; // Monsterが見つかれば即決定
                    }
                }

                // MonsterがいなければGoalを探す
                if (targetMonster == null)
                {
                    foreach (var hit in hits)
                    {
                        GameObject obj = hit.collider.gameObject;
                        if (obj.layer == 2) continue;

                        if (IsGoalObject(obj))
                        {
                            hitGoal = true;
                            goalObj = obj;
                            finalTarget = obj;
                            break;
                        }
                    }
                }

                // それもなければ一番近い有効なオブジェクト（ブロックなど）
                if (targetMonster == null && !hitGoal)
                {
                    float minDist = float.MaxValue;
                    foreach (var hit in hits)
                    {
                        GameObject obj = hit.collider.gameObject;
                        if (obj.layer == 2) continue;
                        if (mazeGenerator.IsBoundaryWall(obj)) continue;

                        if (hit.distance < minDist)
                        {
                            minDist = hit.distance;
                            finalTarget = obj;
                        }
                    }
                }

                if (finalTarget == null) return;

                // --- ターゲット別処理 ---

                if (targetMonster != null)
                {
                    Monster monster = targetMonster;
                    if (monster == targetedMonster)
                    {
                        ClearTarget();
                        return;
                    }

                    if (Vector3.Distance(transform.position, monster.transform.position) <= digRange)
                    {
                        ClearTarget();
                        targetedMonster = monster;

                        MonsterOutline outline = monster.GetComponent<MonsterOutline>();
                        if (outline != null)
                        {
                            outline.SetSelected(true);
                        }

                        if (animController != null)
                        {
                            animController.FaceDirection(monster.transform.position);
                        }

                        Debug.Log("Monster selected! Press E to attack!");
                    }
                    else
                    {
                        ClearTarget();
                    }
                    return;
                }

                if (hitGoal)
                {
                    Debug.Log("<color=cyan>This is the goal. Move to clear.</color>");
                    ClearTarget();
                    return;
                }
                
                // ブロックやその他の処理
                GameObject hitObject = finalTarget;


                if (hitObject == targetedBlock)
                {
                    ClearTarget();
                    return;
                }

                // 壊せない壁と穴のチェック（タグが未登録でもエラーにならないように）
                bool isUnbreakableWall = false;
                bool isPit = false;
                
                try
                {
                    isUnbreakableWall = hitObject.CompareTag("UnbreakableWall");
                }
                catch (UnityException)
                {
                    // タグが未登録の場合は名前でチェック
                    isUnbreakableWall = hitObject.name.Contains("UnbreakableWall");
                }
                
                try
                {
                    isPit = hitObject.CompareTag("Pit");
                }
                catch (UnityException)
                {
                    // タグが未登録の場合は名前でチェック
                    isPit = hitObject.name.Contains("Pit");
                }
                
                if (isUnbreakableWall)
                {
                    Debug.Log("<color=yellow>この壁は壊せません！</color>");
                    ClearTarget();
                    return;
                }
                
                if (isPit)
                {
                    // 穴を選択可能にする
                    Vector2Int pitPos = new Vector2Int(
                        Mathf.RoundToInt(hitObject.transform.position.x),
                        Mathf.RoundToInt(hitObject.transform.position.z)
                    );
                    
                    // プレイヤーの現在位置を取得
                    Vector2Int playerPos = new Vector2Int(
                        Mathf.RoundToInt(transform.position.x),
                        Mathf.RoundToInt(transform.position.z)
                    );
                    
                    // 斜め選択を禁止（マンハッタン距離で判定）
                    int manhattanDistance = Mathf.Abs(pitPos.x - playerPos.x) + Mathf.Abs(pitPos.y - playerPos.y);
                    if (manhattanDistance > 1)
                    {
                        Debug.Log("<color=yellow>穴は隣接するマス（上下左右）のみ選択できます！</color>");
                        ClearTarget();
                        return;
                    }
                    
                    if (ObstacleGenerator.Instance != null && ObstacleGenerator.Instance.HasBridgeOnPit(pitPos.x, pitPos.y))
                    {
                        Debug.Log("<color=yellow>この穴には既に板が設置されています！</color>");
                        ClearTarget();
                        return;
                    }
                    
                    // 穴を選択
                    float distance = Vector3.Distance(transform.position, hitObject.transform.position);
                    if (distance <= digRange)
                    {
                        ClearTarget();
                        
                        // 穴の親オブジェクトを取得（Pit_Quad）
                        GameObject pitParent = hitObject.transform.parent != null ? hitObject.transform.parent.gameObject : hitObject;
                        targetedPit = pitParent;
                        targetedPitPosition = pitPos;
                        
                        // Quadのレンダラーを取得
                        Renderer[] renderers = pitParent.GetComponentsInChildren<Renderer>();
                        foreach (Renderer r in renderers)
                        {
                            if (r.gameObject.name.Contains("Pit_") && !r.gameObject.name.Contains("Blocker"))
                            {
                                targetedRenderer = r;
                                
                                // シェーダーの種類をチェック
                                if (r.material.shader.name == "Custom/Pit")
                                {
                                    // Custom/Pitシェーダーの場合
                                    isCustomPitShader = true;
                                    originalCenterColor = r.material.GetColor("_CenterColor");
                                    originalEdgeColor = r.material.GetColor("_EdgeColor");
                                    
                                    // 黄色にハイライト
                                    r.material.SetColor("_CenterColor", Color.yellow);
                                    r.material.SetColor("_EdgeColor", Color.yellow * 0.8f);
                                }
                                else
                                {
                                    // 通常のシェーダーの場合
                                    isCustomPitShader = false;
                                    originalColor = r.material.color;
                                    r.material.color = Color.yellow;
                                }
                                break;
                            }
                        }
                        
                        // プレイヤーを穴の方向に向ける
                        if (animController != null)
                        {
                            animController.FaceDirection(pitParent.transform.position);
                        }
                        
                        Debug.Log($"<color=cyan>穴を選択しました ({pitPos.x}, {pitPos.y})。Gキーで板を設置！</color>");
                    }
                    return;
                }

                if (Vector3.Distance(transform.position, hitObject.transform.position) <= digRange)
                {
                    if (targetedRenderer != null)
                    {
                        targetedRenderer.material.color = originalColor;
                    }

                    targetedBlock = hitObject;
                    targetedMonster = null;
                    targetedRenderer = targetedBlock.GetComponent<Renderer>();

                    // Find block position
                    targetedBlockPosition = new Vector2Int(-1, -1);
                    for (int x = 0; x < mazeGenerator.width; x++)
                    {
                        for (int y = 0; y < mazeGenerator.height; y++)
                        {
                            GameObject block = mazeGenerator.GetBlockInstance(x, y);
                            if (block == targetedBlock)
                            {
                                targetedBlockPosition = new Vector2Int(x, y);
                                break;
                            }
                        }
                        if (targetedBlockPosition.x != -1) break;
                    }

                    if (targetedRenderer != null)
                    {
                        originalColor = targetedRenderer.material.color;
                        targetedRenderer.material.color = highlightColor;
                    }

                    if (animController != null)
                    {
                        animController.FaceDirection(hitObject.transform.position);
                    }
                }
                else
                {
                    ClearTarget();
                }
            }
            else
            {
                ClearTarget();
            }
        }

        // Flag toggle with Q key
        bool flagKeyPressed = Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;

        if (flagKeyPressed && targetedBlock != null && targetedBlockPosition.x != -1)
        {
            if (FlagManager.Instance != null)
            {
                bool flagPlaced = FlagManager.Instance.ToggleFlag(targetedBlockPosition.x, targetedBlockPosition.y);
                if (flagPlaced)
                {
                    Debug.Log($"<color=green>Flag placed at ({targetedBlockPosition.x}, {targetedBlockPosition.y})</color>");
                }
                else
                {
                    Debug.Log($"<color=yellow>Flag removed from ({targetedBlockPosition.x}, {targetedBlockPosition.y})</color>");
                }
            }
        }

        bool attackKeyPressed = false;
        if (KeyBindingManager.Instance != null)
        {
            attackKeyPressed = KeyBindingManager.Instance.IsKeyPressed(KeyBindingManager.Instance.attackKey);
        }
        else
        {
            attackKeyPressed = Keyboard.current.eKey.wasPressedThisFrame;
        }

        if (attackKeyPressed && targetedMonster != null)
        {
            AttackMonster();
        }

        bool digKeyPressed = false;
        if (KeyBindingManager.Instance != null)
        {
            digKeyPressed = KeyBindingManager.Instance.IsKeyPressed(KeyBindingManager.Instance.digKey);
        }
        else
        {
            digKeyPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
        }

        if (digKeyPressed && targetedBlock != null)
        {
            if (Vector3.Distance(transform.position, targetedBlock.transform.position) > digRange)
            {
                ClearTarget();
                return;
            }

            for (int x = 0; x < mazeGenerator.width; x++)
            {
                for (int y = 0; y < mazeGenerator.height; y++)
                {
                    GameObject block = mazeGenerator.GetBlockInstance(x, y);
                    if (block == targetedBlock)
                    {
                        // Check if flagged
                        if (FlagManager.Instance != null && FlagManager.Instance.IsFlagged(x, y))
                        {
                            Debug.Log($"<color=orange>Cannot dig flagged block at ({x}, {y})! Remove flag first (Q key)</color>");
                            return;
                        }

                        if (mazeGenerator.IsBomb(x, y))
                        {
                            GameOver();
                        }
                        else
                        {
                            Debug.Log($"<color=green>Digging block at ({x}, {y})</color>");

                            if (animController != null)
                            {
                                Debug.Log("<color=red>Calling PlayAttackAnimation for digging</color>");
                                animController.PlayAttackAnimation();
                            }

                            // ブロックの下にある障害物（もしあれば）を削除
                            if (ObstacleGenerator.Instance != null)
                            {
                                ObstacleGenerator.Instance.RemoveObstacleAt(x, y);
                            }

                            mazeGenerator.DigBlock(x, y);
                            TurnManager.Instance.PlayerAction();
                        }
                        ClearTarget();
                        return;
                    }
                }
            }
        }
    }

    void AttackMonster()
    {
        Debug.Log($"<color=red>===== AttackMonster() called =====</color>");

        if (targetedMonster == null)
        {
            Debug.LogWarning("<color=orange>targetedMonster is NULL!</color>");
            return;
        }

        Debug.Log($"<color=cyan>Attacking monster: {targetedMonster.name}</color>");

        if (Vector3.Distance(transform.position, targetedMonster.transform.position) > digRange)
        {
            Debug.LogWarning($"<color=orange>Monster out of range! Distance: {Vector3.Distance(transform.position, targetedMonster.transform.position)}</color>");
            ClearTarget();
            return;
        }

        if (animController != null)
        {
            Debug.Log("<color=red>Playing attack animation for monster attack</color>");
            animController.FaceDirection(targetedMonster.transform.position);
            animController.PlayAttackAnimation();
        }

        PlayerStats playerStats = PlayerStats.Instance;
        if (playerStats != null)
        {
            int damage = playerStats.GetTotalAttack();
            Debug.Log($"<color=red>===== Calling targetedMonster.TakeDamage({damage}) on {targetedMonster.name} =====</color>");
            targetedMonster.TakeDamage(damage);

            TurnManager.Instance.PlayerAction();
            ClearTarget();
        }
        else
        {
            Debug.LogError("<color=red>PlayerStats.Instance is NULL!</color>");
        }
    }

    private void ClearTarget()
    {
        if (targetedRenderer != null)
        {
            // Custom/Pitシェーダーか通常かで分岐
            if (isCustomPitShader)
            {
                targetedRenderer.material.SetColor("_CenterColor", originalCenterColor);
                targetedRenderer.material.SetColor("_EdgeColor", originalEdgeColor);
            }
            else
            {
                targetedRenderer.material.color = originalColor;
            }
        }

        if (targetedMonster != null)
        {
            MonsterOutline outline = targetedMonster.GetComponent<MonsterOutline>();
            if (outline != null)
            {
                outline.SetSelected(false);
            }
        }

        targetedBlock = null;
        targetedMonster = null;
        targetedPit = null;  // 穴の選択もクリア
        targetedRenderer = null;
        targetedBlockPosition = new Vector2Int(-1, -1);
        targetedPitPosition = new Vector2Int(-1, -1);  // 穴の位置もクリア
        isCustomPitShader = false;  // フラグもリセット
    }

    /// <summary>
    /// プレイヤーが向いている方向を取得
    /// </summary>
    private Vector2Int GetPlayerFacingDirection()
    {
        Vector3 forward = transform.forward;
        
        // 最も近い方向を返す
        if (Mathf.Abs(forward.x) > Mathf.Abs(forward.z))
        {
            // 東西方向
            return forward.x > 0 ? Vector2Int.right : Vector2Int.left;
        }
        else
        {
            // 南北方向
            return forward.z > 0 ? Vector2Int.up : Vector2Int.down;
        }
    }
    
    /// <summary>
    /// 選択中の穴に板を設置
    /// </summary>
    public bool TryPlaceBridgeOnSelectedPit()
    {
        Debug.Log($"<color=magenta>[TryPlaceBridgeOnSelectedPit] Called. targetedPit={targetedPit}, targetedPitPosition={targetedPitPosition}</color>");
        
        if (targetedPit == null || targetedPitPosition.x < 0)
        {
            Debug.Log("<color=yellow>[TryPlaceBridgeOnSelectedPit] No pit selected</color>");
            return false;
        }
        
        // プレイヤーが向いている方向を取得
        Vector2Int playerDirection = GetPlayerFacingDirection();
        Debug.Log($"<color=magenta>[TryPlaceBridgeOnSelectedPit] Player direction: {playerDirection}</color>");
        
        // 穴に板を設置
        if (ObstacleGenerator.Instance != null)
        {
            Debug.Log($"<color=magenta>[TryPlaceBridgeOnSelectedPit] Calling PlaceBridgeOnPit({targetedPitPosition.x}, {targetedPitPosition.y}, {playerDirection})</color>");
            ObstacleGenerator.Instance.PlaceBridgeOnPit(targetedPitPosition.x, targetedPitPosition.y, playerDirection);
            ClearTarget();
            return true;
        }
        
        Debug.LogError("<color=red>[TryPlaceBridgeOnSelectedPit] ObstacleGenerator.Instance is null!</color>");
        return false;
    }



    private void GameOver()
    {
        Debug.Log("Game Over! Hit a bomb!");
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }
    private bool IsGoalObject(GameObject obj)
    {
        if (obj == null) return false;
        GameObject checkObj = obj;
        while (checkObj != null)
        {
            if (checkObj.CompareTag("Goal") || checkObj.name.Contains("goal") || checkObj.name.Contains("Goal"))
            {
                return true;
            }
            checkObj = checkObj.transform.parent != null ? checkObj.transform.parent.gameObject : null;
        }
        return false;
    }
}