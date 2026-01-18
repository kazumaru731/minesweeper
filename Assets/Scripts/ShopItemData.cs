using UnityEngine;

/// <summary>
/// ショップアイテムの種類
/// </summary>
public enum ShopItemType
{
    // 使用型
    Fruit,      // 果物（体力回復）
    Heart,      // 心臓（復活）
    Shadow,     // 影（ステルス）
    Radar,      // レーダー（ボム可視化）
    
    // 蓄積型
    Power,      // 力（攻撃力UP）
    Defense,    // 守り（防御力UP）
    HealthUp,   // ハート（体力UP）
    Agility,    // 素早さ（回避力UP）
    Vision      // 目（視界UP）
}

/// <summary>
/// ショップアイテムのデータ
/// </summary>
[System.Serializable]
public class ShopItemData
{
    public ShopItemType itemType;
    public string itemName;
    public string description;
    public int price;
    public bool isConsumable; // 使用型かどうか
    public float rarity; // 出現率（高いほど出やすい）
    
    // 効果値
    public int healAmount;      // 回復量（果物用）
    public int attackBonus;     // 攻撃力ボーナス
    public int defenseBonus;    // 防御力ボーナス
    public int healthBonus;     // 体力ボーナス
    public int evasionBonus;    // 回避力ボーナス
    public int visionBonus;     // 視界ボーナス
    
    public ShopItemData(ShopItemType type, string name, string desc, int cost, bool consumable, float rarityValue)
    {
        itemType = type;
        itemName = name;
        description = desc;
        price = cost;
        isConsumable = consumable;
        rarity = rarityValue;
    }
}

/// <summary>
/// ショップアイテムのデータベース
/// </summary>
public static class ShopItemDatabase
{
    private static ShopItemData[] items;
    
    static ShopItemDatabase()
    {
        InitializeItems();
    }
    
    static void InitializeItems()
    {
        items = new ShopItemData[]
        {
            // Consumable items
            new ShopItemData(ShopItemType.Fruit, "Apple", "Restores 20 HP", 10, true, 30f)
            {
                healAmount = 20
            },
            new ShopItemData(ShopItemType.Fruit, "Orange", "Restores 30 HP", 10, true, 25f)
            {
                healAmount = 30
            },
            new ShopItemData(ShopItemType.Fruit, "Melon", "Restores 50 HP", 10, true, 15f)
            {
                healAmount = 50
            },
            new ShopItemData(ShopItemType.Heart, "Heart", "Revive on death (max 1)", 10, true, 5f),
            new ShopItemData(ShopItemType.Shadow, "Shadow", "Invisible to monsters this stage", 10, true, 10f),
            new ShopItemData(ShopItemType.Radar, "Radar", "Reveals bombs in 5 tile radius", 10, true, 15f),

            // Permanent upgrades
            new ShopItemData(ShopItemType.Power, "Power", "Attack +3", 10, false, 20f)
            {
                attackBonus = 3
            },
            new ShopItemData(ShopItemType.Defense, "Defense", "Defense +2", 10, false, 20f)
            {
                defenseBonus = 2
            },
            new ShopItemData(ShopItemType.HealthUp, "Heart Container", "Max HP +20", 10, false, 20f)
            {
                healthBonus = 20
            },
            new ShopItemData(ShopItemType.Agility, "Agility", "Evasion +5%", 10, false, 20f)
            {
                evasionBonus = 5
            },
            new ShopItemData(ShopItemType.Vision, "Vision", "Sight +1 tile", 10, false, 15f)
            {
                visionBonus = 1
            }
        };
    }
    
    public static ShopItemData[] GetAllItems()
    {
        if (items == null)
        {
            InitializeItems();
        }
        return items;
    }
    
    public static ShopItemData GetItemByType(ShopItemType type)
    {
        foreach (var item in items)
        {
            if (item.itemType == type)
            {
                return item;
            }
        }
        return null;
    }
    
    /// <summary>
    /// ランダムに3つのアイテムを選択
    /// </summary>
    public static ShopItemData[] GetRandomItems(int count = 3)
    {
        if (items == null)
        {
            InitializeItems();
        }
        
        // 重み付きランダム選択
        ShopItemData[] selectedItems = new ShopItemData[count];
        System.Collections.Generic.List<ShopItemData> availableItems = new System.Collections.Generic.List<ShopItemData>(items);
        
        for (int i = 0; i < count && availableItems.Count > 0; i++)
        {
            float totalRarity = 0f;
            foreach (var item in availableItems)
            {
                totalRarity += item.rarity;
            }
            
            float randomValue = Random.Range(0f, totalRarity);
            float currentSum = 0f;
            
            ShopItemData selectedItem = availableItems[0];
            foreach (var item in availableItems)
            {
                currentSum += item.rarity;
                if (randomValue <= currentSum)
                {
                    selectedItem = item;
                    break;
                }
            }
            
            selectedItems[i] = selectedItem;
            availableItems.Remove(selectedItem);
        }
        
        return selectedItems;
    }
}
