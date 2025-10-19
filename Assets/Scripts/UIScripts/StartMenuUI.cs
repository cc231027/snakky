using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuUI : MonoBehaviour
{
    public void PlayGame()
    {
        MenuMusic.StopMusic();                 // stop menu music
        SceneManager.LoadScene("GameScene");   // load gameplay
    }

    public void ExitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
