using UnityEngine;
using TMPro;
using System;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI detailsText;

    private void Start()
    {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
        Hide();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= GameManager_OnStateChanged;
        }
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (GameManager.Instance.IsOver())
        {
            ScoreData data = DeliveryManager.Instance.GetScoreData().Value;
            ScoreRulesSO rules = DeliveryManager.Instance.GetScoreRules();
            int stars = ScoreCalculator.CalculateStars(data.score, rules);

            scoreText.text = data.score.ToString();
            detailsText.text = $"Delivered: {data.deliveredCount}\nMax Combo: {data.maxCombo}\nStars: {stars} / {rules.starThresholds.Length}";
            Show();
        }
        else
        {
            Hide();
        }
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
}
