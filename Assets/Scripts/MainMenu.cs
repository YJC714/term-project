using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
  
    public void StartGame(int levelID)
    {
        LevelManager.SelectedLevelFromMenu = levelID;
        SceneManager.LoadScene("PlayScene");
    }
}