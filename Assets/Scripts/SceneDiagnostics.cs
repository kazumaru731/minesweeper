using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneDiagnostics : MonoBehaviour
{
    void Start()
    {
        InvokeRepeating("CheckEverything", 0f, 3f);
    }

    void CheckEverything()
    {
        Debug.Log($"<color=magenta>========================================</color>");
        Debug.Log($"<color=magenta>===== 完全診断 =====</color>");
        Debug.Log($"<color=magenta>現在のシーン: {SceneManager.GetActiveScene().name}</color>");
        Debug.Log($"<color=magenta>========================================</color>");
        
        CheckCameras();
        CheckCanvases();
        CheckPlayers();
        
        Debug.Log($"<color=magenta>========================================</color>");
    }

    void CheckCameras()
    {
        Camera[] allCameras = FindObjectsOfType<Camera>();
        
        Debug.Log($"<color=yellow>----- カメラ診断 -----</color>");
        Debug.Log($"カメラ総数: {allCameras.Length}");
        Debug.Log($"Camera.main: {(Camera.main != null ? Camera.main.name : "null")}");
        
        for (int i = 0; i < allCameras.Length; i++)
        {
            Camera cam = allCameras[i];
            string status = cam.enabled ? "<color=green>有効</color>" : "<color=red>無効</color>";
            string active = cam.gameObject.activeInHierarchy ? "<color=green>アクティブ</color>" : "<color=red>非アクティブ</color>";
            string isMain = cam == Camera.main ? "<color=yellow>[MAIN]</color>" : "";
            
            Debug.Log($"  [{i}] {cam.name}");
            Debug.Log($"      状態: {status} / {active} {isMain}");
            Debug.Log($"      位置: {cam.transform.position}");
            Debug.Log($"      Depth: {cam.depth}");
            
            CameraFollow followScript = cam.GetComponent<CameraFollow>();
            if (followScript != null)
            {
                Debug.Log($"      <color=cyan>CameraFollow: あり (プレイヤー: {(followScript.player != null ? followScript.player.name : "null")})</color>");
            }
            else
            {
                Debug.Log($"      <color=gray>CameraFollow: なし</color>");
            }
        }
    }
    
    void CheckCanvases()
    {
        Canvas[] allCanvases = FindObjectsOfType<Canvas>(true);
        
        Debug.Log($"<color=yellow>----- Canvas診断 -----</color>");
        Debug.Log($"Canvas総数: {allCanvases.Length}");
        
        for (int i = 0; i < allCanvases.Length; i++)
        {
            Canvas canvas = allCanvases[i];
            string active = canvas.gameObject.activeInHierarchy ? "<color=green>アクティブ</color>" : "<color=red>非アクティブ</color>";
            
            Debug.Log($"  [{i}] {canvas.name} - {active}");
            Debug.Log($"      RenderMode: {canvas.renderMode}");
            Debug.Log($"      SortOrder: {canvas.sortingOrder}");
            
            // 直接の子オブジェクトをチェック
            int childCount = canvas.transform.childCount;
            Debug.Log($"      子オブジェクト数: {childCount}");
            
            for (int j = 0; j < childCount && j < 5; j++) // 最初の5個まで
            {
                Transform child = canvas.transform.GetChild(j);
                string childActive = child.gameObject.activeInHierarchy ? "<color=green>●</color>" : "<color=red>○</color>";
                Debug.Log($"        {childActive} {child.name}");
            }
        }
    }
    
    void CheckPlayers()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        
        Debug.Log($"<color=yellow>----- プレイヤー診断 -----</color>");
        Debug.Log($"プレイヤー数: {players.Length}");
        
        foreach (GameObject player in players)
        {
            string active = player.activeInHierarchy ? "<color=green>アクティブ</color>" : "<color=red>非アクティブ</color>";
            Debug.Log($"  {player.name} - {active}");
            Debug.Log($"    位置: {player.transform.position}");
        }
    }
}
