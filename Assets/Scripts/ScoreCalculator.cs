using UnityEngine;
using TMPro;

public class ScoreCalculator : MonoBehaviour
{
    [SerializeField] private BallMerger _ballMerger;
    [SerializeField] private TextMeshProUGUI _scoreText; 

    private int[] _scoreTable = { 0, 100, 300, 600, 1000, 1500, 2100, 2800, 3600, 4500, 5500 };
    private int _score = 0;

    private void Awake()
    {
        _ballMerger.OnMerged += AddScore;
        UpdateScoreText();
    }

    private void AddScore(int mergedBallSize)
    {
        _score += _scoreTable[mergedBallSize];
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        _scoreText.text = "Score: " + _score.ToString("0000000");
    }
}