// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // プレイヤーのTransform
    public Vector3 offset = new Vector3(0, 8, -3); // カメラのオフセット（デフォルト）
    public float smoothSpeed = 0.125f; // カメラの追従速度
    
    [Header("Zoom Settings")]
    public float minHeight = 5f; // 最小の高さ（近い）
    public float maxHeight = 15f; // 最大の高さ（遠い）
    public float zoomSpeed = 2f; // ズーム速度
    
    private float currentHeight = 8f;
    private bool hasLoggedNullWarning = false; // 警告を一度だけ出すためのフラグ

    void Start()
    {
        Debug.Log("<color=cyan>===== CameraFollow.Start() called =====</color>");
        currentHeight = offset.y;
        
        // プレイヤーが生成された位置にカメラを初期配置
        if (player != null)
        {
            Debug.Log($"<color=green>CameraFollow: player found = {player.name}</color>");
            transform.position = player.position + offset;
            transform.LookAt(player);
            hasLoggedNullWarning = false; // プレイヤーが見つかったのでフラグをリセット
        }
        else
        {
            Debug.LogWarning("<color=red>CameraFollow: player is NULL!</color>");
        }
    }

    void Update()
    {
        // 矢印キーでカメラの高さを調整
        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.isPressed)
            {
                // 上矢印: カメラを遠ざける（高くする）
                currentHeight += zoomSpeed * Time.deltaTime;
                currentHeight = Mathf.Clamp(currentHeight, minHeight, maxHeight);
            }
            else if (Keyboard.current.downArrowKey.isPressed)
            {
                // 下矢印: カメラを近づける（低くする）
                currentHeight -= zoomSpeed * Time.deltaTime;
                currentHeight = Mathf.Clamp(currentHeight, minHeight, maxHeight);
            }
        }
        
        // オフセットのY値を更新（高さの変化に応じてZ値も調整）
        float heightRatio = (currentHeight - minHeight) / (maxHeight - minHeight);
        offset.y = currentHeight;
        offset.z = Mathf.Lerp(-2f, -5f, heightRatio); // 高さに応じて距離も調整
    }

    void LateUpdate()
    {
        if (player != null)
        {
            // プレイヤーの位置にオフセットを加えた位置を計算
            Vector3 desiredPosition = player.position + offset;

            // スムーズにカメラを移動
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;

            // カメラをプレイヤーの方向に向ける
            transform.LookAt(player);
            hasLoggedNullWarning = false; // プレイヤーが見つかったのでフラグをリセット
        }
        else
        {
            // 警告を一度だけ出す
            if (!hasLoggedNullWarning)
            {
                Debug.LogWarning("<color=red>CameraFollow.LateUpdate: player is NULL! Camera not following!</color>");
                hasLoggedNullWarning = true;
            }
        }
    }
}
