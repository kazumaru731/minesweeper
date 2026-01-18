using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// プレイヤーのインベントリ管理
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }
    
    // 使用型アイテムの所持数
    public Dictionary<ShopItemType, int> consumableItems = new Dictionary<ShopItemType, int>();
    
    // 蓄積型アイテムの所持数
    public Dictionary<ShopItemType, int> stackableItems = new Dictionary<ShopItemType, int>();
    
    // ホットバースロット割り当て（スロット番号0-9 → アイテムタイプ）
    public Dictionary<int, ShopItemType> hotbarAssignments = new Dictionary<int, ShopItemType>();
    
    // ステータスボーナス
    public int attackBonus = 0;
    public int defenseBonus = 0;
    public int healthBonus = 0;
    public int evasionBonus = 0;
    public int visionBonus = 0;
    
    // 特殊フラグ
    public bool hasHeart = false; // 心臓を所持しているか
    public bool isShadowActive = false; // 影が有効か
    public bool isRadarActive = false; // レーダーが有効か
    
    void Awake()
    {


        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"<color=green>PlayerInventory: 新しいインスタンスを作成、DontDestroyOnLoad設定完了</color>");
        }

    }
    
    /// <summary>
    /// アイテムを追加
    /// </summary>
    public bool AddItem(ShopItemData item)
    {
        if (item == null) return false;
        
        // 心臓は1個のみ
        if (item.itemType == ShopItemType.Heart && hasHeart)
        {
            Debug.Log("<color=yellow>心臓は既に所持しています</color>");
            return false;
        }
        
        if (item.isConsumable)
        {
            // 使用型アイテム
            if (!consumableItems.ContainsKey(item.itemType))
            {
                consumableItems[item.itemType] = 0;
            }
            consumableItems[item.itemType]++;
            
            if (item.itemType == ShopItemType.Heart)
            {
                hasHeart = true;
            }
            
            
            Debug.Log($"<color=green>{item.itemName}を入手しました（所持数: {consumableItems[item.itemType]}）</color>");
            
            // 使用型アイテムは自動的にホットバーに割り当て
            AutoAssignToHotbar(item.itemType);
        }
        else
        {
            // 蓄積型アイテム
            if (!stackableItems.ContainsKey(item.itemType))
            {
                stackableItems[item.itemType] = 0;
            }
            stackableItems[item.itemType]++;
            
            // ステータス加算
            Debug.Log($"<color=cyan>=== Stackable Item: {item.itemName} ===</color>");
            Debug.Log($"<color=cyan>Item bonuses - ATK:{item.attackBonus}, DEF:{item.defenseBonus}, HP:{item.healthBonus}, EVA:{item.evasionBonus}</color>");
            
            attackBonus += item.attackBonus;
            defenseBonus += item.defenseBonus;
            healthBonus += item.healthBonus;
            evasionBonus += item.evasionBonus;
            visionBonus += item.visionBonus;
            
            Debug.Log($"<color=yellow>Total bonuses now - ATK:{attackBonus}, DEF:{defenseBonus}, HP:{healthBonus}, EVA:{evasionBonus}</color>");
            
            // PlayerStatsに反映
            ApplyBonusToStats();
            
            Debug.Log($"<color=green>{item.itemName}を入手しました（所持数: {stackableItems[item.itemType]}）</color>");
        }
        
        return true;
    }
    
    /// <summary>
    /// アイテムを使用
    /// </summary>
    public bool UseItem(ShopItemType itemType)
    {
        if (!consumableItems.ContainsKey(itemType) || consumableItems[itemType] <= 0)
        {
            Debug.Log($"<color=yellow>{itemType}を所持していません</color>");
            return false;
        }
        
        ShopItemData itemData = ShopItemDatabase.GetItemByType(itemType);
        if (itemData == null) return false;
        
        switch (itemType)
        {
            case ShopItemType.Fruit:
                // 体力回復
                if (PlayerStats.Instance != null)
                {
                    PlayerStats.Instance.Heal(itemData.healAmount);
                    Debug.Log($"<color=green>{itemData.itemName}を使用！体力を{itemData.healAmount}回復</color>");
                }
                break;
                
            case ShopItemType.Shadow:
                // 影を有効化
                isShadowActive = true;
                Debug.Log("<color=cyan>影を使用！このステージではモンスターに視認されません</color>");
                break;
                
            case ShopItemType.Radar:
                // レーダーを有効化
                isRadarActive = true;
                ActivateRadar();
                Debug.Log("<color=cyan>レーダーを使用！周囲5マスのボムが可視化されます</color>");
                break;
        }
        
        // アイテム消費
        consumableItems[itemType]--;
        
        return true;
    }
    
    /// <summary>
    /// 心臓による復活処理
    /// </summary>
    public bool TryRevive()
    {
        if (hasHeart)
        {
            hasHeart = false;
            if (consumableItems.ContainsKey(ShopItemType.Heart))
            {
                consumableItems[ShopItemType.Heart]--;
            }
            
            Debug.Log("<color=green>心臓の力で復活しました！</color>");
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// レーダーを有効化（周囲5マスのボムを可視化）
    /// </summary>
    void ActivateRadar()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        MazeGenerator maze = FindObjectOfType<MazeGenerator>();
        
        if (player == null || maze == null) return;
        
        Vector2Int playerPos = player.GetGridPosition();
        
        // 周囲5マスをチェック
        for (int dx = -5; dx <= 5; dx++)
        {
            for (int dy = -5; dy <= 5; dy++)
            {
                int x = playerPos.x + dx;
                int y = playerPos.y + dy;
                
                if (maze.IsBomb(x, y))
                {
                    // ボムのブロックを赤く光らせる
                    GameObject block = maze.GetBlockInstance(x, y);
                    if (block != null)
                    {
                        Renderer renderer = block.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material.color = new Color(1f, 0.2f, 0.2f, 0.7f);
                            renderer.material.EnableKeyword("_EMISSION");
                            renderer.material.SetColor("_EmissionColor", new Color(1f, 0f, 0f) * 0.5f);
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
/// ボーナスをPlayerStatsに適用
/// </summary>
void ApplyBonusToStats()
{
    Debug.Log("<color=orange>===== ApplyBonusToStats() called =====</color>");
    
    if (PlayerStats.Instance == null)
    {
        Debug.LogWarning("<color=yellow>PlayerStats.Instance is NULL (player not spawned yet). Bonuses will be applied when player spawns.</color>");
        return;
    }
    
    Debug.Log("<color=green>PlayerStats.Instance found, applying bonuses...</color>");
    
    // 前回の体力ボーナスを保存
    int previousHealthBonus = PlayerStats.Instance.maxHealthBonus;
    
    PlayerStats.Instance.attackBonus = attackBonus;
    PlayerStats.Instance.defenseBonus = defenseBonus;
    PlayerStats.Instance.maxHealthBonus = healthBonus;
    PlayerStats.Instance.evasionBonus = evasionBonus;
    
    Debug.Log($"<color=magenta>PlayerStats updated - ATK bonus:{PlayerStats.Instance.attackBonus}, DEF bonus:{PlayerStats.Instance.defenseBonus}, HP bonus:{PlayerStats.Instance.maxHealthBonus}, EVA bonus:{PlayerStats.Instance.evasionBonus}</color>");
    
    // 最大体力が増えた場合はIncreaseMaxHealthを呼び出す
    int healthIncrease = healthBonus - previousHealthBonus;
    if (healthIncrease > 0)
    {
        PlayerStats.Instance.IncreaseMaxHealth(healthIncrease);
    }
    
    Debug.Log("<color=cyan>ステータスボーナスを適用しました</color>");
}

/// <summary>
/// 外部から呼び出してボーナスを強制的に再適用（PlayerStats生成後）
/// </summary>
public void ForceApplyBonuses()
{
    Debug.Log("<color=yellow>ForceApplyBonuses() called from external source</color>");
    ApplyBonusToStats();
}
    
    /// <summary>
    /// 視界ボーナスを取得
    /// </summary>
    public int GetVisionBonus()
    {
        return visionBonus;
    }
    
    /// <summary>
    /// モンスターから見えないか
    /// </summary>
    public bool IsInvisibleToMonsters()
    {
        return isShadowActive;
    }
    
    /// <summary>
    /// ステージクリア時のリセット
    /// </summary>
    public void OnStageComplete()
    {
        // ステージ限定効果をリセット
        isShadowActive = false;
        isRadarActive = false;
    }
    
    /// <summary>
    /// アイテム所持数を取得
    /// </summary>
    public int GetItemCount(ShopItemType itemType)
    {
        if (consumableItems.ContainsKey(itemType))
        {
            return consumableItems[itemType];
        }
        if (stackableItems.ContainsKey(itemType))
        {
            return stackableItems[itemType];
        }
        return 0;
    }

    /// <summary>
    /// 所持している全アイテムのリストを取得（UI表示用）
    /// </summary>
    public List<ShopItemData> GetAllItems()
    {
        List<ShopItemData> allItems = new List<ShopItemData>();



        // 使用型アイテム
        foreach (var kvp in consumableItems)
        {
            Debug.Log($"<color=yellow>Consumable: {kvp.Key}, Count: {kvp.Value}</color>");
            if (kvp.Value > 0)
            {
                // ShopItemDatabaseから対応するアイテムデータを取得
                ShopItemData itemData = ShopItemDatabase.GetItemByType(kvp.Key);
                if (itemData != null)
                {
                    allItems.Add(itemData);
                    Debug.Log($"<color=green>追加: {itemData.itemName} (count: {kvp.Value})</color>");
                }
                else
                {
                    Debug.LogWarning($"<color=orange>ShopItemDatabase.GetItemByType({kvp.Key}) returned null</color>");
                }
            }
        }

        // 蓄積型アイテム
        foreach (var kvp in stackableItems)
        {
            Debug.Log($"<color=yellow>Stackable: {kvp.Key}, Count: {kvp.Value}</color>");
            if (kvp.Value > 0)
            {
                ShopItemData itemData = ShopItemDatabase.GetItemByType(kvp.Key);
                if (itemData != null)
                {
                    allItems.Add(itemData);
                    Debug.Log($"<color=green>追加: {itemData.itemName} (count: {kvp.Value})</color>");
                }
                else
                {
                    Debug.LogWarning($"<color=orange>ShopItemDatabase.GetItemByType({kvp.Key}) returned null</color>");
                }
            }
        }

        Debug.Log($"<color=cyan>GetAllItems: {allItems.Count}個のアイテムを返します</color>");
        return allItems;
    }
    
    /// <summary>
    /// ホットバースロットにアイテムを割り当て
    /// </summary>
    public void AssignToHotbar(int slotIndex, ShopItemType itemType)
    {
        if (slotIndex < 0 || slotIndex > 9)
        {
            Debug.LogWarning($"<color=yellow>無効なスロット番号: {slotIndex}</color>");
            return;
        }
        
        // アイテムを所持しているか確認
        if (!consumableItems.ContainsKey(itemType) || consumableItems[itemType] <= 0)
        {
            Debug.LogWarning($"<color=yellow>アイテム {itemType} を所持していません</color>");
            return;
        }
        
        hotbarAssignments[slotIndex] = itemType;
        Debug.Log($"<color=green>スロット {slotIndex} に {itemType} を割り当てました</color>");
    }
    
    /// <summary>
    /// ホットバースロットの割り当てを取得
    /// </summary>
    public ShopItemType? GetHotbarAssignment(int slotIndex)
    {
        if (hotbarAssignments.ContainsKey(slotIndex))
        {
            return hotbarAssignments[slotIndex];
        }
        return null;
    }
    
    /// <summary>
    /// ホットバースロットをクリア
    /// </summary>
    public void ClearHotbarSlot(int slotIndex)
    {
        if (hotbarAssignments.ContainsKey(slotIndex))
        {
            hotbarAssignments.Remove(slotIndex);
            Debug.Log($"<color=cyan>スロット {slotIndex} をクリアしました</color>");
        }
    }
    
    /// <summary>
    /// 新しいアイテムを自動的に空いているホットバースロットに割り当て
    /// </summary>
    public void AutoAssignToHotbar(ShopItemType itemType)
    {
        // 既に割り当てられているか確認
        foreach (var kvp in hotbarAssignments)
        {
            if (kvp.Value == itemType)
            {
                Debug.Log($"<color=yellow>{itemType} は既にスロット {kvp.Key} に割り当てられています</color>");
                return;
            }
        }
        
        // 空いているスロットを探す（1から9、最後に0）
        for (int i = 1; i <= 9; i++)
        {
            if (!hotbarAssignments.ContainsKey(i))
            {
                AssignToHotbar(i, itemType);
                return;
            }
        }
        
        // スロット0もチェック
        if (!hotbarAssignments.ContainsKey(0))
        {
            AssignToHotbar(0, itemType);
            return;
        }
        
        Debug.Log($"<color=yellow>ホットバーに空きスロットがありません: {itemType}</color>");
    }
}
