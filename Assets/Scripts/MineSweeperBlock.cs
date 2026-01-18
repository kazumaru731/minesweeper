// 2025/12/28 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class MineSweeperBlock : MonoBehaviour
{
    public int surroundingBombCount;
    public bool isBomb;
    public bool isRevealed;

    public void RevealBlock()
    {
        if (isBomb)
        {
            Debug.Log("Boom! You hit a bomb!");
            // 爆発のエフェクトやゲームオーバー処理を追加
        }
        else
        {
            Debug.Log($"周囲の爆弾の数: {surroundingBombCount}");
            isRevealed = true;
            // ブロックを壊す処理を追加
        }
    }
}
