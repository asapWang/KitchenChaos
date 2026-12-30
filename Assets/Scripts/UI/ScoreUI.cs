using TMPro;
using Unity.Netcode;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;

    private NetworkVariable<ScoreData> scoreData;

    private void Start()
    {
        scoreData = DeliveryManager.Instance.GetScoreData();
        scoreData.OnValueChanged += OnScoreChanged;
        //初次显示或中途加入时，先按当前分数刷新一次
        Refresh(scoreData.Value);
    }

    private void OnDestroy()
    {
        if (scoreData != null)
        {
            scoreData.OnValueChanged -= OnScoreChanged;
        }
    }

    private void OnScoreChanged(ScoreData previousValue, ScoreData newValue)
    {
        Refresh(newValue);
    }

    private void Refresh(ScoreData data)
    {
        scoreText.text = $"SCORE: {data.score}";
        float multiplier = ScoreCalculator.CalculateComboMultiplier(data.comboCount, DeliveryManager.Instance.GetScoreRules());
        comboText.text = $"COMBO: {data.comboCount}  x{multiplier:0.00}";
    }
}
