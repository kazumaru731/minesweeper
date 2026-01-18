using UnityEngine;

/// <summary>
/// はしごのクラス
/// 穴を渡るために使用される（将来実装）
/// 水平方向にのみ移動可能
/// </summary>
public class Ladder : MonoBehaviour
{
    [Header("Ladder Settings")]
    public Vector2Int direction;  // はしごの向き（水平方向）
    public Vector2Int position;   // グリッド上の位置
    
    void Start()
    {
        // グリッド位置を記録
        position = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );
        
        Debug.Log($"<color=cyan>Ladder placed at ({position.x}, {position.y}) with direction ({direction.x}, {direction.y})</color>");
    }
    
    /// <summary>
    /// 指定された方向への移動が可能かチェック
    /// </summary>
    public bool CanMoveInDirection(Vector2Int moveDir)
    {
        // はしごの向きと移動方向が一致するかチェック
        return moveDir == direction || moveDir == -direction;
    }
    
    /// <summary>
    /// はしごの向きを設定
    /// </summary>
    public void SetDirection(Vector2Int dir)
    {
        direction = dir;
        
        // 向きに応じて回転
        if (dir == Vector2Int.up || dir == Vector2Int.down)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);  // 縦向き
        }
        else if (dir == Vector2Int.left || dir == Vector2Int.right)
        {
            transform.rotation = Quaternion.Euler(0, 90, 0);  // 横向き
        }
    }
}
