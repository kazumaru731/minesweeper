// 2025/12/28 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject[] items; // ショップに並ぶアイテムのプレハブ
    public int[] itemPrices; // アイテムの価格
    public int playerCoins;

    public void PurchaseItem(int itemIndex)
    {
        if (playerCoins >= itemPrices[itemIndex])
        {
            playerCoins -= itemPrices[itemIndex];
            Debug.Log($"アイテム {items[itemIndex].name} を購入しました！");
            // アイテムをプレイヤーに渡す処理を追加
        }
        else
        {
            Debug.Log("コインが足りません！");
        }
    }
}
