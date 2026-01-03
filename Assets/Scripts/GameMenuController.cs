using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameMenuController : MonoBehaviour
{
    public GameObject pausePanel; 

    // 打開或關閉選單
    public void ToggleMenu()
    {
        bool isActive = !pausePanel.activeSelf;
        pausePanel.SetActive(isActive);

        // 暫停遊戲時間 (1 = 正常, 0 = 暫停)
        Time.timeScale = isActive ? 0f : 1f;
    }

    // 重新開始當前關卡
    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 回到主選單
    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScene"); 
    }
}