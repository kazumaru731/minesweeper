// 2026/01/11 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject stageClearPanel;
    public GameObject shopPanel;

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (stageClearPanel != null) stageClearPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        Debug.Log("UIManager: ゲームオーバー → リザルト画面へ");
        
        // リザルト画面を表示
        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.GameOver();
        }
        else
        {
            // フォールバック: 古いゲームオーバーパネル
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                Debug.LogWarning("GameOverPanel is not assigned!");
            }
        }
    }

    public void ShowStageClear(int stage)
    {
        Debug.Log($"UIManager: ステージクリア → 次の階層へ");
        
        // 次の階層へ進む
        if (DungeonProgressManager.Instance != null)
        {
            // 1秒待ってから次の階層へ
            Invoke("ProgressToNextFloor", 1.0f);
        }
        else
        {
            // フォールバック: 古いステージクリアパネル
            if (stageClearPanel != null)
            {
                stageClearPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                Debug.LogWarning("StageClearPanel is not assigned!");
            }
        }
    }
    
    void ProgressToNextFloor()
    {
        if (DungeonProgressManager.Instance != null)
        {
            DungeonProgressManager.Instance.ProgressToNextFloor();
        }
    }

    public void OpenShop()
    {
        if (stageClearPanel != null) stageClearPanel.SetActive(false);
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }
    }

    public void CloseShopAndContinue()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        Time.timeScale = 1f;
        
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.OnLevelComplete();
        }
    }

    public void RestartGame()
    {
        Debug.Log("<color=yellow>===== RestartGame開始 =====</color>");
        
        Time.timeScale = 1f;
        
        // 全てのUIパネルを非表示
        if (gameOverPanel != null)
        {
            Debug.Log("<color=yellow>GameOverPanelを非表示</color>");
            gameOverPanel.SetActive(false);
        }
        
        if (stageClearPanel != null)
        {
            Debug.Log("<color=yellow>StageClearPanelを非表示</color>");
            stageClearPanel.SetActive(false);
        }
        
        if (shopPanel != null)
        {
            Debug.Log("<color=yellow>ShopPanelを非表示</color>");
            shopPanel.SetActive(false);
        }
        
        // 全シングルトンマネージャーを破棄
        if (DungeonProgressManager.Instance != null)
        {
            Debug.Log("<color=yellow>DungeonProgressManagerを破棄</color>");
            Destroy(DungeonProgressManager.Instance.gameObject);
        }
        
        if (TurnManager.Instance != null)
        {
            Debug.Log("<color=yellow>TurnManagerを破棄</color>");
            Destroy(TurnManager.Instance.gameObject);
        }
        
        if (MinimapSystem.Instance != null)
        {
            Debug.Log("<color=yellow>MinimapSystemを破棄</color>");
            Destroy(MinimapSystem.Instance.gameObject);
        }
        
        Debug.Log("<color=cyan>タイトルシーンへ戻ります...</color>");
        
        // タイトルシーンをロード
        SceneManager.LoadScene("TitleScene");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
