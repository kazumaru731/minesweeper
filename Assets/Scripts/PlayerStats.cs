using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }


    public int attackBonus = 0;
    public int defenseBonus = 0;
    public int maxHealthBonus = 0;
    public int evasionBonus = 0;

    [Header("Player Stats")]
    public int maxHealth = 100;
    public int currentHealth = 100;
    public int attackPower = 10;
    public int defense = 5;
    public float dodgeChance = 0.1f;

    [Header("Items")]
    public int bombReviveCount = 0;
    public bool hasVisionUpgrade = false;
    public float coinDropChance = 0.5f;

    [Header("Equipment")]
    public int weaponRarity = 0;
    public int armorRarity = 0;

    [Header("Grid Position")]
    public Vector2Int gridPosition;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        
        // PlayerInventoryからボーナスを取得して適用
        if (PlayerInventory.Instance != null)
        {
            Debug.Log("<color=cyan>PlayerStats initialized. Applying bonuses from PlayerInventory...</color>");
            PlayerInventory.Instance.ForceApplyBonuses();
        }
        else
        {
            Debug.LogWarning("<color=yellow>PlayerInventory.Instance not found in PlayerStats.Start()</color>");
        }
    }

    public void TakeDamage(int damage)
    {
        if (Random.value < dodgeChance)
        {
            Debug.Log("Attack evaded!");
            return;
        }

        int actualDamage = Mathf.Max(1, damage - defense);
        currentHealth -= actualDamage;

        Debug.Log($"Player took {actualDamage} damage! HP: {currentHealth}/{maxHealth}");

        // Damage flash effect
        if (DamageFlashEffect.Instance != null)
        {
            DamageFlashEffect.Instance.PlayDamageFlash();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log($"Player healed {amount}! HP: {currentHealth}/{maxHealth}");
    }
    
    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth += amount; // 最大体力増加時は現在体力も増加
        Debug.Log($"<color=green>Max health increased by {amount}! HP: {currentHealth}/{maxHealth}</color>");
    }

    void Die()
    {
        Debug.Log("Player defeated!");
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }

    public int GetTotalAttack()
    {
        int total = attackPower + attackBonus + (weaponRarity * 5);
        Debug.Log($"<color=cyan>GetTotalAttack: base={attackPower} + bonus={attackBonus} + weapon={weaponRarity * 5} = {total}</color>");
        return total;
    }

    public int GetTotalDefense()
    {
        return defense + defenseBonus + (armorRarity * 3);
    }

    public int GetTotalEvasion()
    {
        return Mathf.RoundToInt((dodgeChance * 100) + evasionBonus);
    }

    public void UpdateGridPosition(int x, int y)
    {
        gridPosition = new Vector2Int(x, y);
    }
}