using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shown when the last life's health bar is emptied. Freezes the game and offers a full restart
// or a return to the main menu.
public class DeathScreenUI : MonoBehaviour
{
    public Text scoreText;
    public Button restartButton;
    public Button homeButton;

    void Awake()
    {
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (homeButton != null) homeButton.onClick.AddListener(Home);
    }

    void OnEnable()
    {
        Time.timeScale = 0f;
        if (scoreText != null) scoreText.text = ScoreSystem.Score.ToString("D6");
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    void Restart()
    {
        Time.timeScale = 1f;
        ScoreSystem.BeginRun();
        RunProgress.BeginRun();
        SceneManager.LoadScene("Stage01");
    }

    void Home()
    {
        Time.timeScale = 1f;
        ScoreSystem.ResetRun();
        RunProgress.ResetRun();
        SceneManager.LoadScene("MainMenu");
    }
}
