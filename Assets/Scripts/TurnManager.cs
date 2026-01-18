// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum TurnState
{
    PlayerTurn,
    EnemyTurn,
    Processing
}

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }
    
    public TurnState currentTurnState = TurnState.PlayerTurn;
    private List<Monster> monsters = new List<Monster>();
    private bool isProcessingEnemyTurn = false;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Debug.Log("<color=green>TurnManager初期化完了</color>");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        StartPlayerTurn();
    }
    
    public void RegisterMonster(Monster monster)
    {
        if (!monsters.Contains(monster))
        {
            monsters.Add(monster);
            Debug.Log($"Monster registered: {monster.name}, Total: {monsters.Count}");
        }
    }
    
    public void UnregisterMonster(Monster monster)
    {
        monsters.Remove(monster);
        Debug.Log($"Monster unregistered: {monster.name}, Remaining: {monsters.Count}");
    }
    
    public void StartPlayerTurn()
    {
        currentTurnState = TurnState.PlayerTurn;
        isProcessingEnemyTurn = false;
        Debug.Log("<color=cyan>--- Player Turn Start ---</color>");
    }
    
    public void PlayerAction()
    {
        if (currentTurnState == TurnState.PlayerTurn)
        {
            Debug.Log("<color=cyan>Player action completed, starting enemy turn</color>");
            StartCoroutine(ProcessEnemyTurn());
        }
    }
    
    IEnumerator ProcessEnemyTurn()
    {
        if (isProcessingEnemyTurn)
        {
            Debug.LogWarning("Enemy turn already processing!");
            yield break;
        }
        
        currentTurnState = TurnState.EnemyTurn;
        isProcessingEnemyTurn = true;
        
        Debug.Log($"<color=yellow>--- Enemy Turn Start ({monsters.Count} monsters) ---</color>");
        
        // モンスターがいない場合
        if (monsters.Count == 0)
        {
            Debug.Log("No monsters, returning to player turn");
            StartPlayerTurn();
            yield break;
        }
        
        // すべてのモンスターに同時に行動指示を出す（並列処理）
        int movingMonsters = 0;
        for (int i = 0; i < monsters.Count; i++)
        {
            Monster monster = monsters[i];
            
            if (monster != null && monster.gameObject.activeSelf)
            {
                // Debug.Log($"<color=yellow>Monster {i+1}/{monsters.Count} taking turn...</color>");
                monster.TakeTurn();
                
                if (monster.IsMoving())
                {
                    movingMonsters++;
                }
            }
        }
        
        // すべてのモンスターの移動が完了するまで待つ（並列処理）
        if (movingMonsters > 0)
        {
            float waitTime = 0f;
            float maxWaitTime = 0.5f;  // 最大待機時間を短縮（1秒 → 0.5秒）
            
            while (waitTime < maxWaitTime)
            {
                bool anyMoving = false;
                
                foreach (Monster monster in monsters)
                {
                    if (monster != null && monster.IsMoving())
                    {
                        anyMoving = true;
                        break;
                    }
                }
                
                if (!anyMoving)
                {
                    break;  // すべてのモンスターが移動完了
                }
                
                waitTime += Time.deltaTime;
                yield return null;
            }
        }
        
        // 少しだけ待って視覚的な余韻を持たせる（0.1秒 → 0.05秒に短縮）
        yield return new WaitForSeconds(0.05f);
        
        Debug.Log("<color=yellow>--- Enemy Turn End ---</color>");
        
        // プレイヤーターンに戻る
        StartPlayerTurn();
    }
    
    public bool IsPlayerTurn()
    {
        return currentTurnState == TurnState.PlayerTurn;
    }
}
