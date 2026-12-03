using UnityEngine;
using UnityEngine.UI;

// Draws the run score in the top-left HUD and gives it a short pulse whenever it changes.
public class ScoreUI : MonoBehaviour
{
    public Text label;

    readonly Color gold = new Color(1f, 0.84f, 0.30f);
    int lastScore;
    float pulse;

    void Awake()
    {
        ScoreSystem.EnsureRunStarted();
        if (label == null) label = GetComponent<Text>();
        lastScore = ScoreSystem.Score;
        Refresh();
    }

    void Update()
    {
        int score = ScoreSystem.Score;
        if (score != lastScore)
        {
            lastScore = score;
            pulse = 0.18f;
            Refresh();
        }

        if (pulse > 0f && label != null)
        {
            pulse -= Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(pulse / 0.18f);
            label.rectTransform.localScale = Vector3.one * (1f + 0.12f * k);
            label.color = Color.Lerp(gold, Color.white, k);
            if (pulse <= 0f)
            {
                label.rectTransform.localScale = Vector3.one;
                label.color = gold;
            }
        }
    }

    void Refresh()
    {
        if (label != null) label.text = "SCORE  " + ScoreSystem.Score.ToString("D6");
    }
}
