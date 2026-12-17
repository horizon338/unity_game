using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Final-stage overlay: freezes the run and shows the total score, with replay and home actions.
public class SettlementUI : MonoBehaviour
{
    public Text scoreText;
    public Button replayButton;
    public Button homeButton;

    void Awake()
    {
        if (replayButton != null) replayButton.onClick.AddListener(Replay);
        if (homeButton != null) homeButton.onClick.AddListener(Home);
    }

    void OnEnable()
    {
        Time.timeScale = 0f;
        if (scoreText != null) scoreText.text = ScoreSystem.Score.ToString("D6");
    }

    void Replay()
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
