using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraDiagnostics : MonoBehaviour
{
    void Start()
    {
        InvokeRepeating("CheckCameras", 0f, 2f);
    }

    void CheckCameras()
    {
        Camera[] allCameras = FindObjectsOfType<Camera>();
        
        Debug.Log($"<color=cyan>===== カメラ診断 =====</color>");
        Debug.Log($"現在のシーン: {SceneManager.GetActiveScene().name}");
        Debug.Log($"カメラ総数: {allCameras.Length}");
        
        for (int i = 0; i < allCameras.Length; i++)
        {
            Camera cam = allCameras[i];
            string status = cam.enabled ? "<color=green>有効</color>" : "<color=red>無効</color>";
            string isMain = cam == Camera.main ? "<color=yellow>[MAIN]</color>" : "";
            
            Debug.Log($"  カメラ {i}: {cam.name} {status} {isMain}");
            Debug.Log($"    位置: {cam.transform.position}");
            Debug.Log($"    親: {(cam.transform.parent != null ? cam.transform.parent.name : "なし")}");
            
            CameraFollow followScript = cam.GetComponent<CameraFollow>();
            if (followScript != null)
            {
                Debug.Log($"    CameraFollow: あり");
                Debug.Log($"    プレイヤー参照: {(followScript.player != null ? followScript.player.name : "なし")}");
            }
        }
        
        // プレイヤーを確認
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Debug.Log($"<color=green>プレイヤー検出: {player.name} at {player.transform.position}</color>");
        }
        else
        {
            Debug.Log($"<color=red>プレイヤーが見つかりません</color>");
        }
        
        Debug.Log($"<color=cyan>===================</color>");
    }
}
