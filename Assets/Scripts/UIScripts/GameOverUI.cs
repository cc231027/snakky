using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;

    void Start()
    {
        finalScoreText.text = "Score: " + GameManager.Instance.FinalScore;
        MenuMusic.PlayMusic(); // Play menu music
    }

    public void RestartGame()
    {
        MenuMusic.StopMusic(); // Stop music before restarting
        SceneManager.LoadScene("GameScene");
    }

    public void ExitGame()
    {
        SceneManager.LoadScene("StartMenu");
        Debug.Log("Game exited");
    }
}
