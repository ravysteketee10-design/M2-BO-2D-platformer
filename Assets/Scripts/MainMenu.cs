using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject startMainMenu;
    public GameObject LevelSelect;
    public void StartGame(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
        Time.timeScale = 1;
    }
    public void GoToLevelSelect()
    {
        startMainMenu.SetActive(false);
        LevelSelect.SetActive(true);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
