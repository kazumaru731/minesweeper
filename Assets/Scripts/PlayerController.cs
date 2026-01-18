using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    private MazeGenerator mazeGenerator;
    private PlayerStats playerStats;
    private Vector2Int currentGridPos;
    private Vector3 targetPosition;
    private bool isMoving = false;
    public float moveSpeed = 25f;
    private CharacterAnimationController animController;
    private WalkingAnimation walkingAnim;
    private bool hasReachedGoal = false;
    
    // 装備中のアイテム（2段階使用システム）
    private ShopItemType? equippedItem = null;
    private int equippedSlotIndex = -1;

    void Start()
    {
        mazeGenerator = FindObjectOfType<MazeGenerator>();
        playerStats = GetComponent<PlayerStats>();
        animController = GetComponent<CharacterAnimationController>();
        walkingAnim = GetComponent<WalkingAnimation>();

        if (playerStats == null)
        {
            playerStats = gameObject.AddComponent<PlayerStats>();
        }

        currentGridPos = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );
        targetPosition = transform.position;

        if (playerStats != null)
        {
            playerStats.UpdateGridPosition(currentGridPos.x, currentGridPos.y);
        }

        Debug.Log($"<color=green>PlayerController initialized: position=({currentGridPos.x}, {currentGridPos.y})</color>");

        if (SceneTransitionEffect.Instance != null)
        {
            SceneTransitionEffect.Instance.SetAlpha(1f);
            SceneTransitionEffect.Instance.FadeIn(0.5f);
        }
    }

    void Update()
    {
        if (hasReachedGoal)
        {
            return;
        }

        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;

                // Stop walking animation
                if (walkingAnim != null)
                {
                    walkingAnim.StopWalking();
                }

                CheckGoalReached();

                if (!hasReachedGoal)
                {
                    // CRITICAL: Call PlayerAction to trigger monster turns
                    if (TurnManager.Instance != null)
                    {
                        Debug.Log("<color=cyan>Player movement complete, triggering enemy turn</color>");
                        TurnManager.Instance.PlayerAction();
                    }
                }
            }
            return;
        }

        if (TurnManager.Instance == null)
        {
            return;
        }

        if (!TurnManager.Instance.IsPlayerTurn())
        {
            return;
        }

        // Tキーで装備中のアイテムを使用
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
        {
            UseEquippedItem();
            return; 
        }

        HandleMovementInput();
    }

    void HandleMovementInput()
    {
        Vector2Int moveDirection = Vector2Int.zero;

        if (KeyBindingManager.Instance != null)
        {
            if (KeyBindingManager.Instance.IsKeyPressed(KeyBindingManager.Instance.moveUpKey))
            {
                moveDirection = new Vector2Int(0, 1);
            }
            else if (KeyBindingManager.Instance.IsKeyPressed(KeyBindingManager.Instance.moveDownKey))
            {
                moveDirection = new Vector2Int(0, -1);
            }
            else if (KeyBindingManager.Instance.IsKeyPressed(KeyBindingManager.Instance.moveLeftKey))
            {
                moveDirection = new Vector2Int(-1, 0);
            }
            else if (KeyBindingManager.Instance.IsKeyPressed(KeyBindingManager.Instance.moveRightKey))
            {
                moveDirection = new Vector2Int(1, 0);
            }
        }
        else
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.wasPressedThisFrame)
                {
                    moveDirection = new Vector2Int(0, 1);
                }
                else if (Keyboard.current.sKey.wasPressedThisFrame)
                {
                    moveDirection = new Vector2Int(0, -1);
                }
                else if (Keyboard.current.aKey.wasPressedThisFrame)
                {
                    moveDirection = new Vector2Int(-1, 0);
                }
                else if (Keyboard.current.dKey.wasPressedThisFrame)
                {
                    moveDirection = new Vector2Int(1, 0);
                }
            }
        }

        if (moveDirection != Vector2Int.zero)
        {
            TryMove(moveDirection);
        }
    }

    void TryMove(Vector2Int direction)
    {
        Vector2Int newGridPos = currentGridPos + direction;

        if (newGridPos.x < 0 || newGridPos.x >= mazeGenerator.width ||
            newGridPos.y < 0 || newGridPos.y >= mazeGenerator.height)
        {
            return;
        }

        GameObject block = mazeGenerator.GetBlockInstance(newGridPos.x, newGridPos.y);
        if (block != null)
        {
            return;
        }

        // 壊せない壁と穴のチェック
        if (ObstacleGenerator.Instance != null)
        {
            if (ObstacleGenerator.Instance.IsUnbreakableWall(newGridPos.x, newGridPos.y))
            {
                Debug.Log("<color=yellow>壊せない壁によって移動がブロックされました！</color>");
                return;
            }
            
            // 現在位置が穴の上の場合、板の向きをチェック
            if (ObstacleGenerator.Instance.IsPit(currentGridPos.x, currentGridPos.y))
            {
                if (ObstacleGenerator.Instance.HasBridgeOnPit(currentGridPos.x, currentGridPos.y))
                {
                    // 現在位置の穴に板がある場合、板の向きと移動方向をチェック
                    if (!ObstacleGenerator.Instance.CanCrossPit(currentGridPos.x, currentGridPos.y, newGridPos.x, newGridPos.y))
                    {
                        Debug.Log("<color=yellow>この方向には板がありません！</color>");
                        return;
                    }
                }
            }
            
            // 移動先が穴の場合のチェック
            if (ObstacleGenerator.Instance.IsPit(newGridPos.x, newGridPos.y))
            {
                // 板が設置されているかチェック
                if (ObstacleGenerator.Instance.HasBridgeOnPit(newGridPos.x, newGridPos.y))
                {
                    // 板がある場合、移動方向が板の向きと一致するかチェック
                    if (!ObstacleGenerator.Instance.CanCrossPit(currentGridPos.x, currentGridPos.y, newGridPos.x, newGridPos.y))
                    {
                        Debug.Log("<color=yellow>この方向には板がありません！</color>");
                        return;
                    }
                    // 板の向きが一致するので通過可能
                }
                else
                {
                    // 板がない場合は移動不可
                    Debug.Log("<color=yellow>穴によって移動がブロックされました！（Gキーで板を設置可能）</color>");
                    return;
                }
            }
        }

        Vector3 targetWorldPos = new Vector3(newGridPos.x, 0.5f, newGridPos.y);

        Collider[] colliders = Physics.OverlapSphere(targetWorldPos, 0.4f);
        foreach (Collider col in colliders)
        {
            Monster monster = col.GetComponent<Monster>();
            if (monster == null)
            {
                monster = col.GetComponentInParent<Monster>();
            }

            if (monster != null)
            {
                return;
            }
        }

        if (animController != null)
        {
            animController.FaceDirection(targetWorldPos);
        }

        // Start walking animation
        if (walkingAnim != null)
        {
            walkingAnim.StartWalking();
        }

        currentGridPos = newGridPos;
        targetPosition = targetWorldPos;
        isMoving = true;

        if (playerStats != null)
        {
            playerStats.UpdateGridPosition(currentGridPos.x, currentGridPos.y);
        }
    }

    void CheckGoalReached()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag("Goal") || obj.name.Contains("goal") || obj.name.Contains("Goal"))
            {
                GameObject rootGoal = obj;
                Transform parent = obj.transform.parent;
                while (parent != null)
                {
                    if (parent.CompareTag("Goal") || parent.name.Contains("goal") || parent.name.Contains("Goal"))
                    {
                        rootGoal = parent.gameObject;
                    }
                    parent = parent.parent;
                }

                Vector2Int goalGridPos = new Vector2Int(
                    Mathf.RoundToInt(rootGoal.transform.position.x),
                    Mathf.RoundToInt(rootGoal.transform.position.z)
                );

                Debug.Log($"<color=cyan>Goal grid: ({goalGridPos.x}, {goalGridPos.y}), Player grid: ({currentGridPos.x}, {currentGridPos.y})</color>");

                if (currentGridPos == goalGridPos)
                {
                    Debug.Log("<color=green>Goal reached! Moving to stairs</color>");
                    hasReachedGoal = true;
                    StartCoroutine(MoveToStairsAndDescend(rootGoal.transform.position));
                    return;
                }
            }
        }
    }

    IEnumerator MoveToStairsAndDescend(Vector3 goalPosition)
    {
        Debug.Log($"<color=cyan>Stairs position: {goalPosition}</color>");

        Vector3 startPos = transform.position;
        Vector3 stairsEntrance = new Vector3(goalPosition.x, transform.position.y, goalPosition.z);

        if (animController != null)
        {
            animController.FaceDirection(stairsEntrance);
        }

        float moveDuration = 0.8f;
        float elapsed = 0f;

        if (walkingAnim != null)
        {
            walkingAnim.StartWalking();
        }

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            transform.position = Vector3.Lerp(startPos, stairsEntrance, t);
            yield return null;
        }

        transform.position = stairsEntrance;

        if (walkingAnim != null)
        {
            walkingAnim.StopWalking();
        }

        yield return new WaitForSeconds(0.3f);

        StartCoroutine(DescendStairs(stairsEntrance));
    }

    IEnumerator DescendStairs(Vector3 startPos)
    {
        Debug.Log("<color=yellow>Descending stairs</color>");

        Vector3 endPos = startPos + new Vector3(0, -1.5f, 0.5f);
        float descendDuration = 1.5f;
        float elapsed = 0f;

        if (SceneTransitionEffect.Instance != null)
        {
            SceneTransitionEffect.Instance.FadeOut(descendDuration);
        }

        if (walkingAnim != null)
        {
            walkingAnim.StartWalking();
        }

        while (elapsed < descendDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / descendDuration;

            transform.position = Vector3.Lerp(startPos, endPos, t);
            transform.rotation = Quaternion.Euler(t * 15f, transform.rotation.eulerAngles.y, 0);

            yield return null;
        }

        if (walkingAnim != null)
        {
            walkingAnim.StopWalking();
        }

        yield return new WaitForSeconds(0.3f);

        TriggerStageClear();
    }

    void TriggerStageClear()
    {
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            uiManager.ShowStageClear(1);
        }
    }

    public Vector2Int GetGridPosition()
    {
        return currentGridPos;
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
    
    /// <summary>
    /// アイテムを装備（数字キー押下時）
    /// </summary>
    public void EquipItem(ShopItemType itemType, int slotIndex)
    {
        equippedItem = itemType;
        equippedSlotIndex = slotIndex;
        Debug.Log($"<color=cyan>アイテムを装備しました: {itemType} (スロット {slotIndex})</color>");
        Debug.Log("<color=yellow>Tキーを押して使用してください</color>");
    }
    
    /// <summary>
    /// 装備中のアイテムを使用（Tキー押下時）
    /// </summary>
    public void UseEquippedItem()
    {
        if (!equippedItem.HasValue)
        {
            Debug.Log("<color=yellow>アイテムが装備されていません</color>");
            return;
        }
        
        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.UseItem(equippedItem.Value);
            Debug.Log($"<color=green>アイテムを使用しました: {equippedItem.Value}</color>");
            
            // 使用後は装備解除
            equippedItem = null;
            equippedSlotIndex = -1;
        }
    }
    
    /// <summary>
    /// 現在装備中のアイテムを取得
    /// </summary>
    public ShopItemType? GetEquippedItem()
    {
        return equippedItem;
    }
    
    /// <summary>
    /// 現在装備中のスロット番号を取得
    /// </summary>
    public int GetEquippedSlotIndex()
    {
        return equippedSlotIndex;
    }
}